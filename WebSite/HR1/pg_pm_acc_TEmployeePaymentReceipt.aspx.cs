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
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;



namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TEmployeePaymentReceipt : System.Web.UI.Page
    {
        #region Variable Declaration
        const byte pconstDataSet_Table_PM_ACC_TEmployeePayment = 0;
        const byte pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet = 0;
        const byte pconstDataSet_Table_GroupTCDDetail = 1;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different

        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const byte varConstNewRow = 0;
        const byte varConstOrganizationUnit = 1;
        const byte varConstWarehouse = 2;
        const byte varConstStorageLocation = 3;

        const string pconst_grdPaymentInformation_Edit = "Edit";
        const string pconst_grdPaymentInformation_Delete = "Delete";
        const string pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID = "ProcessEmployeePaymentReceiptDetailID";
        const string pconst_grdPaymentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptID = "ProcessEmployeePaymentReceiptID";
        const string pconst_grdPaymentInformation_EmployeeID = "EmployeeID#";
        const string pconst_grdPaymentInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdPaymentInformation_Employee = "Employee";
        const string pconst_grdPaymentInformation_Department = "Department";
        const string pconst_grdPaymentInformation_Process = "Process";
        const string pconst_grdPaymentInformation_PresentDays = "PresentDays";

        const string pconst_grdPaymentInformation_AbsentDays = "AbsentDays";
        const string pconst_grdPaymentInformation_Salary = "Salary";
        const string pconst_grdPaymentInformation_ShiftOT = "ShiftOT";
        const string pconst_grdPaymentInformation_ShiftDeduction = "ShiftDeduction";
        const string pconst_grdPaymentInformation_ShiftOT_Original = "ShiftOT_Original";
        const string pconst_grdPaymentInformation_ShiftDeduction_Original = "ShiftDeduction_Original";

        const string pconst_grdPaymentInformation_LateCommingDeduction = "LateCommingDeduction";
        const string pconst_grdPaymentInformation_AbsentDeduction = "AbsentDeduction";
        const string pconst_grdPaymentInformation_LateCommingDeduction_Original = "LateCommingDeduction_Original";
        const string pconst_grdPaymentInformation_AbsentDeduction_Original = "AbsentDeduction_Original";

        const string pconst_grdPaymentInformation_Earning = "Earning";
        const string pconst_grdPaymentInformation_Deduction = "Deduction";
        const string pconst_grdPaymentInformation_SaleCommision = "SaleCommission";
        const string pconst_grdPaymentInformation_Penalty = "Penalty";
        const string pconst_grdPaymentInformation_Amount = "Amount";

        const string pconst_grdPaymentInformation_NetSalary = "NetSalary";
        const string pconst_grdPaymentInformation_AdjustmentAmount = "Adjustment";

        const string pconst_grdPaymentInformation_VacationAllowenceAmount = "VacationAllowenceAmount";
        const string pconst_grdPaymentInformation_AirTicketAmount = "AirTicketAmount";
        const string pconst_grdPaymentInformation_ExtraEarning = "ExtraEarning";
        const string pconst_grdPaymentInformation_ExtraDeduction = "ExtraDeduction";
        const string pconst_grdPaymentInformation_SeperationAmount = "SeperationAmount";
        const string pconst_grdPaymentInformation_EmployeeNetPayableAmount = "EmployeeNetPayableAmount";

        const string pconst_grdPaymentInformation_NetPaymentReceipt = "NetPaymentReceipt";
        const string pconst_grdPaymentInformation_IncludeSalary = "IncludeSalary";
        const string pconst_grdPaymentInformation_CostCenter = "CostCenter";
        const string pconst_grdPaymentInformation_Createdby = "Createdby";
        const string pconst_grdPaymentInformation_CreationDate = "CreationDate";
        const string pconst_grdPaymentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdPaymentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdPaymentInformation_DebitCreditID = "DebitCreditID";

        const int pconst_grdPaymentInformation_ColIndex_Edit = 0;
        const int pconst_grdPaymentInformation_ColIndex_Delete = 1;
        const int pconst_grdPaymentInformation_ColIndex_ProcessEmployeePaymentReceiptDetailID = 2;
        const int pconst_grdPaymentInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdPaymentInformation_ColIndex_ProcessEmployeePaymentReceiptID = 4;
        const int pconst_grdPaymentInformation_ColIndex_EmployeeID = 5;
        const int pconst_grdPaymentInformation_ColIndex_EmployeeCode = 6;
        const int pconst_grdPaymentInformation_ColIndex_Employee = 7;
        const int pconst_grdPaymentInformation_ColIndex_Department = 8;
        const int pconst_grdPaymentInformation_ColIndex_Process = 9;
        const int pconst_grdPaymentInformation_ColIndex_PresentDays = 10;
        const int pconst_grdPaymentInformation_ColIndex_AbsentDays =11;
        const int pconst_grdPaymentInformation_ColIndex_Salary = 12;
        const int pconst_grdPaymentInformation_ColIndex_ShiftOT = 13;
        const int pconst_grdPaymentInformation_ColIndex_ShiftDeduction = 14;
        const int pconst_grdPaymentInformation_ColIndex_LateCommingDeduction = 15;
        const int pconst_grdPaymentInformation_ColIndex_AbsentDeduction = 16;
        const int pconst_grdPaymentInformation_ColIndex_LateCommingDeduction_Original = 17;
        const int pconst_grdPaymentInformation_ColIndex_AbsentDeduction_Original = 18;

        const int pconst_grdPaymentInformation_ColIndex_Earning = 19;
        const int pconst_grdPaymentInformation_ColIndex_Deduction = 20;
        const int pconst_grdPaymentInformation_ColIndex_SalesmanCommision = 21;
        const int pconst_grdPaymentInformation_ColIndex_SalesmanPenalty = 22;
        const int pconst_grdPaymentInformation_ColIndex_NetSalary = 23;
        const int pconst_grdPaymentInformation_ColIndex_AdjustmentAmount = 24;

        const int pconst_grdPaymentInformation_ColIndex_VacationAllowenceAmount = 25;
        const int pconst_grdPaymentInformation_ColIndex_AirTicketAmount = 26;
        const int pconst_grdPaymentInformation_ColIndex_ExtraEarning = 27;
        const int pconst_grdPaymentInformation_ColIndex_ExtraDeduction = 28;
        const int pconst_grdPaymentInformation_ColIndex_SeperationAmount = 29;
        const int pconst_grdPaymentInformation_ColIndex_EmployeeNetPayableAmount = 30;
        const int pconst_grdPaymentInformation_ColIndex_NetPaymentReceipt = 31;
        const int pconst_grdPaymentInformation_ColIndex_CostCenter = 32;
        const int pconst_grdPaymentInformation_ColIndex_Createdby = 33;
        const int pconst_grdPaymentInformation_ColIndex_CreationDate = 34;
        const int pconst_grdPaymentInformation_ColIndex_ModifyBy = 35;
        const int pconst_grdPaymentInformation_ColIndex_ModificationDate = 36;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
            decimal varNetPaymentReceipt = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            try
            {


                if (cmbMonth.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    ajxmngr.Alert("Please Select Month");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentRoute.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                    ajxmngr.Alert("Please Select Payment Route");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentRoute.SelectedValue == "2" && txtCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);

                    ajxmngr.Alert("Please Provide Cash Code");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (cmbPaymentRoute.SelectedValue == "1" && txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    ajxmngr.Alert("Please Provide Bank Code");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque)) || cmbPaymentMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque)))
                {
                    if (txtInstrumentNumber.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Instrument Number");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (dtpInstrumentDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                        ajxmngr.Alert("Please Provide Instrument Date");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                //if (txtBankCode.Text != "" && dtpInstrumentDate.SelectedDate == null)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                //    ajxmngr.Alert("Please Provide Instrument Date");
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (Convert.ToInt16(ViewState["RefDocSoftwaresubcomponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation || Convert.ToInt16(ViewState["RefDocSoftwaresubcomponentID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ Check Privileges
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{

                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Check Privileges

                //$$ Reversal date Validation
                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    if (dtpReversalDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblProcessDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString())), Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }

                //    objWS_Account = new WS_DentaSoft.WS_Account();
                //    int varReturnValue = 0;
                //    varReturnValue = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Reverse(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]));

                //    switch (varReturnValue)
                //    {

                //        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse:
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Reference_Found_For_Invoice_Reverse]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }
                //}

                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = SQL_MyDataSet_MultiLanguage_Information;

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPaymentInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0], pconst_grdPaymentInformation_EmployeeCode, pconst_grdPaymentInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPaymentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdPaymentInformation, (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdPaymentInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPaymentInformation_ColIndex_EmployeeID) == false)
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                bool varIsExists;
                BL_Common.Form_Common_Method.IsSalarySetup(Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue), out varIsExists);
                if (varIsExists == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
                    ajxmngr.Alert("Please add General Ledger Account in 'Salary Setup' form.");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse))))
                //{
                //    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblReversalDate, lblProcessDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReversalDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(DtpProcessDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReversalDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                //if ((bool)ViewState["ScreenInEditMode"] == true)
                //{
                //    DataSet Sql_MyDataSet = new DataSet();
                //    Sql_MyDataSet = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet);
                //    if (Convert.ToInt16(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["CalendarDetailID"]) ||
                //        Convert.ToInt16(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[(int)ViewState["DataSet_RowCounter"]]["CalendarID"]))
                //    {
                //        ViewState["RecordToBeDeleted"] = true;
                //    }
                //    else
                //    {
                //        ViewState["RecordToBeDeleted"] = false;
                //    }
                //}

                //$$ Grid Validation                

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                //    {
                //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_NetSalary] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Salary]) +
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftOT]) -
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftDeduction]);

                //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_NetPaymentReceipt] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Salary]) +
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftOT]) -
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftDeduction]) +
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Earning]) -
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Deduction]) +
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_SaleCommision]) -
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Penalty]) +
                //                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_AdjustmentAmount]);
                //    }
                //}

                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                // need to confirm
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                    {
                        varNetPaymentReceipt = varNetPaymentReceipt + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_NetPaymentReceipt]);
                    }
                    if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                    {
                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                                       Convert.ToDateTime(DtpProcessDate.SelectedDate),
                                       Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Professional_Fees_Receivable), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Director))
                    {
                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                                       Convert.ToDateTime(DtpProcessDate.SelectedDate),
                                       Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Directors_Remuneration_Receivable), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                txtAmount.Text = (varNetPaymentReceipt).ToString();
                if (varNetPaymentReceipt < 0 && Convert.ToByte(cmbCalculationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Payment))
                {
                    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (varNetPaymentReceipt > 0 && Convert.ToByte(cmbCalculationType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Receipt))
                {
                    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                //<<<<<<  CHECKING FOR DETAILED DATA............... VERY IMPORTANT --------NEED TO HANDLE WITH SO MUCH CARE

                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                // need to confirm
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Earning]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Deduction]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftOT]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftDeduction]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_SaleCommision]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Penalty]) != 0)
                        {
                            GetDetailedData(i, 0,
                                              Convert.ToInt32(ViewState["ReferenceID"]),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]),
                                              Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty),
                                              Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                                              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]),
                                              Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value));
                        }
                    }
                }


                //>>>>>>>>>>>>>.


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                    {
                        int varContraDetailID;
                        decimal varNetPaymentReceiptAmount, varSalaryAmount, varShiftOTAmount, varShiftDeductionAmount, varCommissionAmount, varPenaltyAmount;
                        varContraDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID]);
                        varSalaryAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Salary]);
                        varShiftOTAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftOT]);
                        varShiftDeductionAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_ShiftDeduction]);
                        varCommissionAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_SaleCommision]);
                        varPenaltyAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Penalty]);
                        varNetPaymentReceiptAmount = varSalaryAmount + varShiftOTAmount + varShiftDeductionAmount + varCommissionAmount + varPenaltyAmount;
                        if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] == null || (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Tables.Contains(i.ToString()) == false)
                        {
                            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
                            SQL_MyDataSet_CostCenterDetail_Information = objWS_General.Common_CostCenterDetail_Search(0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), varContraDetailID, false);

                            if (SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Rows.Count > 0)
                            {

                                if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Math.Abs(varNetPaymentReceiptAmount), SQL_MyDataSet_CostCenterDetail_Information.Tables[0], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPaymentInformation_DebitCreditID, pconst_grdPaymentInformation_Amount, pconst_grdPaymentInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_CostCenter, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else if (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] != null && (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Tables.Contains(i.ToString()) == true)
                        {
                            if (BL_Common.Form_Common_Method.CostCenterDetail_Validation(Session, ajxmngr, Math.Abs(varNetPaymentReceiptAmount), (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Tables[i.ToString()], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPaymentInformation_DebitCreditID, pconst_grdPaymentInformation_Amount, pconst_grdPaymentInformation_Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Salary, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                //$$ Date Validations & Amount Validations***
                // if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                {
                    //Date Validations
                    //varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    //varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    //if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblProcessDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblProcessDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations(0, Convert.ToInt32(ViewState["ReferenceID"]));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    // checking related to employee..........
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    int varEmployeeID = 0;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                        {

                            varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]);
                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(varEmployeeID, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, 0, 0, 0, 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                    //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    //    {
                                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned]["Description"].ToString());
                                    //        if (objLogin_Information.MultiLanguageSupported == true)
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //        }
                                    //        else
                                    //        {
                                    //            BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //        }
                                    //    }

                            }

                        }
                    }

                    // << detail validation ...............
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                        {
                            varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]);
                            decimal varSalary = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Salary]);

                            varReturnValue = 0;
                            varReturnValue = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Detail(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value), varEmployeeID, varSalary,
                             (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet),
                             (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet),
                             (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet),
                             (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet));
                            if (varReturnValue != 0)
                            {
                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                                            }

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                                            }
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                                        {
                                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        //>>
                                }
                            }
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        private void GetDetailedData(int varRowIndex, int varOrganizationUnitID, int varReferenceID, int varProcessEmployeePaymentReceiptDetailID, byte varOtherPaymentDeductionID, int varCalenderID, int varEmployeeID, int varCalenderPeriodID)
        {
            DataSet SQL_MyDataSet_DetailInformation = new DataSet();
            DataSet SQL_MyDataSet_DetailInformation_Out = new DataSet();
            try
            {

                if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }

                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }
                else if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Contains(varRowIndex.ToString()) == true && GetSelectedColumn((Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables[varRowIndex.ToString()]) == true)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(varOrganizationUnitID, 0, varReferenceID, varProcessEmployeePaymentReceiptDetailID, varOtherPaymentDeductionID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), varCalenderID, varEmployeeID, varCalenderPeriodID);
                        SetSelectColumn(SQL_MyDataSet_DetailInformation, out SQL_MyDataSet_DetailInformation);
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = varRowIndex.ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Remove(varRowIndex.ToString());
                        (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[varRowIndex.ToString()].Copy());
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void SetSelectColumn(DataSet SQL_MyDataSet_DetailInformation, out DataSet SQL_MyDataSet_DetailInformation_Out)
        {
            for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
            {
                SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] = true;
            }
            SQL_MyDataSet_DetailInformation_Out = SQL_MyDataSet_DetailInformation;
        }

        private bool GetSelectedColumn(DataTable SQL_MyDataTable_DetailInformation)
        {
            bool varAllUnSelected = true;
            for (int i = 0; i < SQL_MyDataTable_DetailInformation.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_DetailInformation.Rows[i]["Select"]) == true)
                {
                    varAllUnSelected = false;
                }

            }
            return varAllUnSelected;
        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes              
                //rqfvOrganizationUnit.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvNumberingType.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvProcessNo.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvProcessDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvReversalDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCalculationType.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvYear.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvPeriod.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvCurrency.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();
                //rqfvInstrumentNumber.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                //rqfvInstrumentDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                //rqfvCaseDetail.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                //rqfvBankDetail.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                //rqfvPaymentRoute.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] == null ? null : (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] == null ? null : (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Fill_Combo();
            paymentMode();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            txtYearcode.Text = objLogin_Information.LoginFinancialYear.ToString();// LoginPayrollCalendarCode.ToString();
            txtYear.Text = objLogin_Information.LoginFinancialYear;
            ViewState["Yearcode"] = txtYearcode.Text.Trim();

            hdfPeriodID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            txtPeriodcode.Text = objLogin_Information.LoginFinancialYear.ToString();
            txtPeriod.Text = objLogin_Information.LoginFinancialYear;
            ViewState["Periodcode"] = txtYearcode.Text.Trim();

            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            cmbCalculationType.SelectedValue = "2";
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            ChkIncludeSalary.Checked = true;
            Set_Value_To_DateTime_Controls();
            //SetLoginOrganizationUnitDetail();
            ViewState["Currency"] = cmbCurrency.SelectedValue;
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
            }
            SetPaymentModeControls(false);

        }

        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            // DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(DtpProcessDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(DtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }
        #endregion

        //private void SetLoginOrganizationUnitDetail()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
        //    {
        //        //txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
        //        //txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
        //        //hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
        //        //hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

        //        hdfPeriodID.Value = objLogin_Information.LoginFinancialYearID.ToString();
        //        txtPeriodcode.Text = objLogin_Information.LoginFinancialYear.ToString();
        //        txtPeriod.Text = objLogin_Information.LoginFinancialYear;
        //        //txtOrganizationUnitCode.ReadOnly = true;
        //        //imgbtnOrganizationUnit.Enabled = false;
        //        //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            Set_Numbering_System_ViewState();
        //        }
        //        else
        //        {
        //            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
        //    }
        //    else
        //    {
        //        //txtOrganizationUnitCode.Text = "";
        //        //txtOrganizationUnit.Text = "";
        //        //hdfOrganizationUnitID.Value = "";
        //        //txtOrganizationUnitCode.ReadOnly = false;
        //        //imgbtnOrganizationUnit.Enabled = true;
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, txtProcessNumber, txtProcessNumber.ID, imgbtnProcessNumber.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPosition.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJob.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunitCode, txtOrgunitCode.ID, imgbtnOrgunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGrade.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtPeriodcode, txtPeriodcode.ID, imgbtnPeriod.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode, txtYearcode.ID, imgbtnYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode, txtCashCode.ID, imgbtnCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
            // By Vikram
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");

        }

        #endregion

        #region Set_Control_Value_From_DataSet
        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ProcessEmployeePaymentReceiptID"] = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessEmployeePaymentReceiptID"].ToString();
                ViewState["RefDocSoftwaresubcomponentID"] = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"].ToString();
                ViewState["ReferenceID"] = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //hdf.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessEmployeePaymentReceiptID"].ToString();
                //hdfOrganizationUnitID.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                //txtOrganizationUnitCode.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                //txtOrganizationUnit.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                //txtOrganizationUnitCode.ReadOnly = true;
                //imgbtnOrganizationUnit.Enabled = false;
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, 0, 0, true, true);
                //cmbNumberingSystem.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                //txtNumberingSystem.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                //cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();
                txtProcessNumber.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                // DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                DtpProcessDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                //if (Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ActualTransfer"].ToString()) == true)
                //{
                //    cmbStatus.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //    cmbStatus.Enabled = false;
                //}
                //else
                //{
                //    cmbStatus.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                //    cmbStatus.Enabled = true;
                //}               
                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                lblStatusSet.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                txtReferenceEntryNumber.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                // DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                DtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                dtpOperationalDate_Top.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"].ToString();
                dtpOperationalDate.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"].ToString();

                cmbCalculationType.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptID"].ToString();
                cmbMonth.SelectedIndex = cmbMonth.FindItemIndexByText((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Month"].ToString());
                hdfYearID.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarID"].ToString();
                txtYearcode.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarCode"].ToString();
                txtYear.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Calendar"].ToString();

                hdfPeriodID.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetailID"].ToString();
                txtPeriodcode.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetailCode"].ToString();
                txtPeriod.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetail"].ToString();
                //**
                hdfCashID.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                txtCashCode.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                txtCashDescription.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                hdfBankID.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                txtInstrumentNumber.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                cmbPaymentRoute.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"].ToString();
                cmbPaymentMode.SelectedValue = "";
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                cmbPaymentMode.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"].ToString();
                ViewState["Currency"] = cmbCurrency.SelectedValue;
                cmbCurrency.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());

                cmbCategory.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EmployeeCategoryID"].ToString();

                //if (Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EmployeeCategoryID"].ToString()) == 0 )
                //{
                //    cmbCategory.Items.Clear();
                //    cmbCategory.SelectedValue = "";
                //}
                //else
                //{
                //    cmbCategory.SelectedValue = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EmployeeCategoryID"].ToString();
                //}
                //**
                btnAccountEffect.Visible = true;
                btnAccountEffect_Top.Visible = true;
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                cmbMonth.Enabled = false;
                btnGetDetail.Enabled = false;
                cmbPaymentRoute.Enabled = false;
                cmbPaymentMode.Enabled = false;
                cmbCategory.Enabled = false;
                //Status_change();
                txtRemark.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                if ((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() != "")
                {
                    if (Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == objLogin_Information.NullDate)
                    {
                        dtpReversalDate.SelectedDate = null;
                    }
                    else
                    {
                        //dtpReversalDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                        dtpReversalDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);

                    }
                }

                if ((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["DueDate"] == DBNull.Value)
                {
                    dtpDueDate.SelectedDate = null;
                }
                else
                {
                    // dtpDueDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["DueDate"]).ToShortDateString());
                    dtpDueDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["DueDate"]);
                }
                if ((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    txtBankDate.SelectedDate = null;
                }
                else
                {
                    txtBankDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"]);
                    //txtBankDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"]).ToString("dd-MM-yyyy"));
                }
                if (txtBankDate.SelectedDate != null)
                {
                    DtpProcessDate.Enabled = false;
                }
                else
                {
                    DtpProcessDate.Enabled = true;
                }
                if ((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                    //Set_Calendar_Property(dtpInstrumentDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                    //Set_Calendar_Property(dtpInstrumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]));
                }
                txtReversalRemark.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                //Set_Reversal_Information();

                SetPaymentModeControls(false);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();
                Session["Earning_Amount"] = null;
                Session["Deduction_Amount"] = null;
                Session["Shift_OT_Amount"] = null;
                Session["Shift_Deduction_Amount"] = null;
                Session["Commission_Amount"] = null;
                Session["Penalty_Amount"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;

                Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] = null;

                ViewState["RowIndex"] = 0;
                lblCreatedBy.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                ViewState["RecordToBeDeleted"] = false;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        //protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

        //    Set_Numbering_System_ViewState();
        //}

        # region Update_Into_DataSet
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                // *** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtProcessNumber.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()));

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptID"] = cmbCalculationType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarID"] = hdfYearID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarCode"] = txtYearcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Calendar"] = txtYear.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetailID"] = hdfPeriodID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetailCode"] = txtPeriodcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CalendarDetail"] = txtPeriod.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Month"] = cmbMonth.SelectedItem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim());

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"] = hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtCashCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtCashDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"] = hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBank.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text.Trim();
                //if (txtBankDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBankDate.Text));
                //}
                //**
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptModeID"] = cmbPaymentMode.SelectedValue;

                if (dtpDueDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["DueDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["DueDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpDueDate.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();


                if (dtpReversalDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAmount.Text.Trim());
                //Set_Reversal_Information();
                Sql_MyDataSet.AcceptChanges();
                Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] = Sql_MyDataSet;
                //Status_change();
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

        private void Set_Grid_Value_From_DataSet(int varProcessEmployeePaymentReceiptID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varProcessEmployeePaymentReceiptID, varReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdPaymentInformation);

                    //grdPaymentInformation.VirtualItemCount = (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    //grdPaymentInformation.CurrentPageIndex = 0;
                    grdPaymentInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    grdPaymentInformation.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varProcessEmployeePaymentReceiptID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPaymentInformation);
                    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }

                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    returnVal = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_Detail_Information(0, varReferenceID, varProcessEmployeePaymentReceiptID, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToBoolean(ChkIncludeCommision.Checked), Convert.ToBoolean(ChkIncludeSalary.Checked),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value), Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))),
                    varSituationID, varSelectedMonth, varSelectedYear,
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
                    out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter
                    , Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue)
                      , Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue)
                      ,  objLogin_Information.LoginCompanyID);

                    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdPaymentInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    grdPaymentInformation.DataBind();


                    // if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    // {
                    //if (varSituationID == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    CheckForExistingDataAndAddNew(SQL_MyDataSet_Detail_Information);
                    //}
                    //else
                    //{
                    //    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //}
                    //  }
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPaymentInformation);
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

        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            DataRow[] dr_Existing = null;
            int varEmployeeID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varEmployeeID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("EmployeeID =" + varEmployeeID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("EmployeeID =" + varEmployeeID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                    else
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("EmployeeID =" + varEmployeeID);
                        dr_Existing = SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("EmployeeID =" + varEmployeeID);

                        dr_Existing[0][pconst_grdPaymentInformation_Salary] = dr_New[0][pconst_grdPaymentInformation_Salary];
                        dr_Existing[0][pconst_grdPaymentInformation_SaleCommision] = dr_New[0][pconst_grdPaymentInformation_SaleCommision];
                        dr_Existing[0][pconst_grdPaymentInformation_Penalty] = dr_New[0][pconst_grdPaymentInformation_Penalty];
                        dr_Existing[0][pconst_grdPaymentInformation_Delete] = false;
                        dr_Existing[0][pconst_grdPaymentInformation_NetSalary] = (Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_Salary]) +
                                                                                 Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_ShiftOT]) -
                                                                                 Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_ShiftDeduction])).ToString();

                        dr_Existing[0][pconst_grdPaymentInformation_NetPaymentReceipt] = (Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_Salary]) +
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_ShiftOT]) -
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_ShiftDeduction]) +
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_Earning]) -
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_Deduction]) +
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_SaleCommision]) -
                                                                                          Convert.ToDecimal(dr_New[0][pconst_grdPaymentInformation_Penalty])).ToString();

                    }
                }
                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }


        }


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            //if (hdfOrganizationUnitID.Value == "")
            //{
            //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return;
            //}
            if (hdfYearID.Value == "")
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                return;

            }
            if (hdfPeriodID.Value == "")
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                return;
            }

            if (DtpProcessDate.SelectedDate == null)
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                return;
            }
            //if (ChkIncludeSalary.Checked == false && ChkIncludeCommision.Checked == false)
            //{
            //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkIncludeCommision);
            //    return;
            //}
            if (cmbMonth.SelectedValue == "0")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                ajxmngr.Alert("Please Select Month");
                return;
            }

            if (cmbPaymentMode.SelectedValue == "0")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                ajxmngr.Alert("Please Select Payment Mode");
                return;
            }

            if (cmbCategory.SelectedValue == "0" || cmbCategory.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
                ajxmngr.Alert("Please Select Type");
                return;
            }
            bool varIsExists;
            BL_Common.Form_Common_Method.IsSalarySetup(Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue), out varIsExists);
            if (varIsExists == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
                ajxmngr.Alert("Please add General Ledger Account in 'Salary Setup' form.");
                return;
            }
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

        }

        #region  Grid EmployeePayment

        protected void grdPaymentInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPaymentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPaymentInformation, (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet], pconst_grdPaymentInformation_Edit, pconst_grdPaymentInformation_Delete, i);

                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Earning].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Earning].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Earning].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Earning].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Earning].Controls[j] as TextBox).Text);
                            }
                        }
                    }

                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Deduction].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Deduction].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Deduction].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Deduction].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Deduction].Controls[j] as TextBox).Text);
                            }
                        }
                    }

                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_SaleCommision].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_SaleCommision].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_SaleCommision].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_SaleCommision].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_SaleCommision].Controls[j] as TextBox).Text);
                            }
                        }
                    }

                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Penalty].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Penalty].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Penalty].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Penalty].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_Penalty].Controls[j] as TextBox).Text);
                            }
                        }
                    }


                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftOT].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftOT].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftOT].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftOT].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftOT].Controls[j] as TextBox).Text);
                            }
                        }
                    }
                    for (int j = 0; j < (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftDeduction].Controls.Count); j++)
                    {
                        if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftDeduction].Controls[j] is TextBox))
                        {
                            if ((grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftDeduction].Controls[j] as TextBox).Text != "")
                            {
                                (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftDeduction].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (grdPaymentInformation.Items[i][pconst_grdPaymentInformation_ShiftDeduction].Controls[j] as TextBox).Text);
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, null, grdPaymentInformation,
            pconst_grdPaymentInformation_PresentDays,
            pconst_grdPaymentInformation_AbsentDays,
            pconst_grdPaymentInformation_Salary,
            pconst_grdPaymentInformation_NetSalary,
            pconst_grdPaymentInformation_NetPaymentReceipt,
            pconst_grdPaymentInformation_VacationAllowenceAmount,
            pconst_grdPaymentInformation_AirTicketAmount,
            pconst_grdPaymentInformation_ExtraEarning,
            pconst_grdPaymentInformation_ExtraDeduction,
            pconst_grdPaymentInformation_SeperationAmount,
            pconst_grdPaymentInformation_EmployeeNetPayableAmount,
            pconst_grdPaymentInformation_CreationDate,
            pconst_grdPaymentInformation_ModificationDate);
        }

        protected void grdPaymentInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdPaymentInformation.EditItems.Count != 0) || (grdPaymentInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdPaymentInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPaymentInformation);
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.

        //Grid New Code
        protected void grdPaymentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPaymentInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
            }
        }

        protected void grdPaymentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPaymentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPaymentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                //(item[pconst_grdPaymentInformation_LateCommingDeduction].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPaymentInformation_LateCommingDeduction].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_AbsentDays].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_AbsentDays].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdPaymentInformation_VacationAllowenceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_AirTicketAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_ExtraEarning].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_ExtraDeduction].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_SeperationAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_EmployeeNetPayableAmount].Controls[0] as TextBox).ReadOnly = true;


                (item[pconst_grdPaymentInformation_VacationAllowenceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_AirTicketAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_ExtraEarning].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_ExtraDeduction].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_SeperationAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_EmployeeNetPayableAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;




                (item[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).BorderStyle = BorderStyle.None;



                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdPaymentInformation_PresentDays, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdPaymentInformation_AbsentDays, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdPaymentInformation_Salary, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdPaymentInformation_NetSalary, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).BorderStyle = BorderStyle.None;

                decimal varShiftOTAmount, varShoftOTAmount_Original, varShiftDeductionAmount, varShiftDeductionAmount_Oroginal;
                varShiftOTAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text));
                varShoftOTAmount_Original = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text));

                varShiftDeductionAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text));
                varShiftDeductionAmount_Oroginal = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text));

                int varEmployeeID, varModuleDetailID = 0;
                varEmployeeID = Convert.ToInt32((item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                varModuleDetailID = Convert.ToInt32((item[pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID].Controls[0] as RadNumericTextBox).Text);

                //Button btnDeduction = (Button)item[pconst_grdPaymentInformation_Deduction].FindControl("btnDeduction");
                //Button btnEarning = (Button)item[pconst_grdPaymentInformation_Earning].FindControl("btnEarning");
                Button btnShiftDeduction = (Button)item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("btnShiftDeduction");
                Button btnShiftOT = (Button)item[pconst_grdPaymentInformation_ShiftOT].FindControl("btnShiftOT");
                Button btnSaleCommision = (Button)item[pconst_grdPaymentInformation_SaleCommision].FindControl("btnSalesmanCommision");
                Button btnPenalty = (Button)item[pconst_grdPaymentInformation_Penalty].FindControl("btnSalesmanPenalty");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPaymentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdPaymentInformation_CostCenter].Controls[0] as LinkButton));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPaymentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox), (item[pconst_grdPaymentInformation_CostCenter].Controls[0] as LinkButton));
                }

                ViewState["RowIndex"] = grdPaymentInformation.Items.Count;

                if (varModuleDetailID != 0)
                {
                    (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPaymentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox), (item[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox));

                }
                if (varEmployeeID != 0)
                {
                    //btnEarning.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning) + "," + ViewState["RowIndex"] + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                    //btnDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction) + "," + ViewState["RowIndex"] + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                    btnShiftDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + varShiftDeductionAmount + ", " + varShiftDeductionAmount_Oroginal + ")");
                    btnShiftOT.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + varShiftOTAmount + ", " + varShoftOTAmount_Original + ")");
                    btnSaleCommision.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                    btnPenalty.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");

                    // btnDeduction.Enabled = true;
                    //btnEarning.Enabled = true;
                    btnShiftDeduction.Enabled = true;
                    btnShiftOT.Enabled = true;
                    btnSaleCommision.Enabled = true;
                    btnPenalty.Enabled = true;

                }
                else
                {
                    // btnDeduction.Enabled = false;
                    //btnEarning.Enabled = false;
                    btnShiftDeduction.Enabled = false;
                    btnShiftOT.Enabled = false;
                    btnSaleCommision.Enabled = false;
                    btnPenalty.Enabled = false;
                }

                //(item[pconst_grdPaymentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPaymentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdPaymentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdPaymentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdPaymentInformation,
          pconst_grdPaymentInformation_PresentDays,
          pconst_grdPaymentInformation_AbsentDays,
          pconst_grdPaymentInformation_Salary,
          pconst_grdPaymentInformation_NetSalary,
          pconst_grdPaymentInformation_NetPaymentReceipt,
            pconst_grdPaymentInformation_VacationAllowenceAmount,
            pconst_grdPaymentInformation_AirTicketAmount,
            pconst_grdPaymentInformation_ExtraEarning,
            pconst_grdPaymentInformation_ExtraDeduction,
            pconst_grdPaymentInformation_SeperationAmount,
            pconst_grdPaymentInformation_EmployeeNetPayableAmount,

          pconst_grdPaymentInformation_CreationDate,
          pconst_grdPaymentInformation_ModificationDate);

            }

            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = pconst_grdPaymentInformation_EmployeeCode + "," + pconst_grdPaymentInformation_Employee + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            //}
        }

        protected void grdPaymentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPaymentInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdPaymentInformation.Columns[pconst_grdPaymentInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPaymentInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPaymentInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdPaymentInformation.Columns[pconst_grdPaymentInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPaymentInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPaymentInformation.ID);

                }

            }

            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    throw;
                }
            }
        }


        //Grid New Code
        protected void grdPaymentInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //if (hdfOrganizationUnitID.Value == "")
            //{
            //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    e.Canceled = true;
            //    return;
            //}
            if (hdfYearID.Value == "")
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                e.Canceled = true;
                return;

            }
            if (hdfPeriodID.Value == "")
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    // BL_Common.Grid_Common_Function.Set_Serial_Number((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0], pconst_grdPaymentInformation_Edit, pconst_grdPaymentInformation_Delete, pconst_grdPaymentInformation_SerialNo);
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = null;
                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet_Original"] as DataSet).Copy();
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

                    //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    //{
                    //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //    e.Canceled = true;
                    //}
                    //else
                    //{
                    if (grdPaymentInformation.EditItems.Count != 0 || grdPaymentInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    //}
                    //}
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdPaymentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varNetPaymentReceipt = 0;

            if ((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdPaymentInformation_Delete]) == false)
                    {
                        varNetPaymentReceipt = varNetPaymentReceipt + Convert.ToDouble(row[pconst_grdPaymentInformation_NetPaymentReceipt]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdPaymentInformation_NetPaymentReceipt)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetPaymentReceipt.ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdPaymentInformation_Delete] = false;
                                DataSet_Row[pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdPaymentInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                GridEditableItem item = (GridEditableItem)e.Item;

                                DataSet_Row[pconst_grdPaymentInformation_Edit] = true;
                                DataSet_Row[pconst_grdPaymentInformation_EmployeeNetPayableAmount] = Convert.ToDecimal(DataSet_Row[pconst_grdPaymentInformation_NetSalary]) + Convert.ToDecimal(DataSet_Row[pconst_grdPaymentInformation_AdjustmentAmount]);
                                DataSet_Row[pconst_grdPaymentInformation_NetPaymentReceipt] = Convert.ToDecimal(DataSet_Row[pconst_grdPaymentInformation_NetSalary]) + Convert.ToDecimal(DataSet_Row[pconst_grdPaymentInformation_AdjustmentAmount]);
                                DataSet_Row[pconst_grdPaymentInformation_Earning] = ((item)[pconst_grdPaymentInformation_Earning].FindControl("lnkbtnEarning") as LinkButton).Text;
                                DataSet_Row[pconst_grdPaymentInformation_Deduction] = ((item)[pconst_grdPaymentInformation_Earning].FindControl("lnkbtnDeduction") as LinkButton).Text;


                                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            //  ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdPaymentInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdPaymentInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdPaymentInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdPaymentInformation.PageSize * grdPaymentInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdPaymentInformation_Delete].ToString()));
                    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdPaymentInformation_EmployeeID)
                {
                    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, varItemIndex, pconst_grdPaymentInformation_EmployeeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, varItemIndex, pconst_grdPaymentInformation_Employee, false);

                    }
                }
                //if (varColumnUniqueName == pconst_grdPaymentInformation_PresentDays)
                //{
                //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdPaymentInformation, varItemIndex, pconst_grdPaymentInformation_PresentDays, false);
                //}
                //if (varColumnUniqueName == pconst_grdPaymentInformation_AbsentDays)
                //{
                //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdPaymentInformation, varItemIndex, pconst_grdPaymentInformation_AbsentDays, false);
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPaymentInformation);
            }
        }
        #endregion

        #endregion

        #region Search_For_NumberingSystem
        //protected void Search_For_NumberingSystem()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

        //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //    {
        //        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //        Set_Numbering_System_ViewState();
        //    }
        //    else
        //    {
        //        txtNumberingSystem.Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }

        //}
        #endregion

        private void SetNetPaymentReceipt(GridItemEventArgs e1)
        {
            decimal varNetSalary, varSalaryAmount, varShiftOTAmount, varShiftDeductionAmount, varCommissionAmount, varPenaltyAmount;

            varSalaryAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text));
            varShiftOTAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text));
            varShiftDeductionAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text));
            varCommissionAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text));
            varPenaltyAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text));

            //varEarningAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text));
            //varDeductionAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text));

            varNetSalary = varSalaryAmount + varShiftOTAmount - varShiftDeductionAmount;
            //varNetPaymentReceiptAmount = varNetSalary + varEarningAmount - varDeductionAmount + varCommissionAmount - varPenaltyAmount;
            ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetSalary.ToString());
            //((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetPaymentReceiptAmount.ToString());
        }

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
                        //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        //if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        //{
                        //    Search_For_NumberingSystem();
                        //}
                        //else
                        //{
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        //}
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                txtProcessNumber.Text = ViewState["EmployeePaymentReceiptNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["EmployeePaymentReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["EmployeePaymentReceiptNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["EmployeePaymentReceiptNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["EmployeePaymentReceiptNo"];
                                }
                            }
                            ViewState["EmployeePaymentReceiptNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Employee"]) == true)
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                // All cases will be posted here............... leter......

                                if (e1 != null)
                                {
                                    Session["Earning_Amount"] = null;
                                    Session["Deduction_Amount"] = null;
                                    Session["Shift_OT_Amount"] = null;
                                    Session["Shift_Deduction_Amount"] = null;
                                    Session["Commission_Amount"] = null;
                                    Session["Penalty_Amount"] = null;
                                    string varItemIndex = Convert.ToString(ViewState["RowIndex"]);

                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }
                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }
                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }
                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }

                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }
                                    if (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] != null && (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Contains(varItemIndex) == true)
                                    {
                                        (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Remove(varItemIndex);
                                    }

                                    ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";

                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox), e);
                                    }
                                    else
                                    {
                                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox), e);
                                    }

                                }
                            }
                            else
                            {
                                if (e1 != null)
                                {
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text = ViewState["Employee"].ToString();
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox);
                                    }
                                    else
                                    {
                                        ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text = ViewState["Employee"].ToString();
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox);
                                    }
                                }

                            }

                            ViewState["ConfirmationPostBack_Employee"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdPaymentInformation.ID, false);

                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Year"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtYearcode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfPeriodID.Value = "";
                                txtPeriodcode.Text = "";
                                txtPeriod.Text = "";
                                Set_Grid_Value_From_DataSet(0, 0, true, 0);
                                txtYearcode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtYearcode.Text = ViewState["Yearcode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Year"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Period"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPeriodcode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true, 0);
                                txtPeriodcode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtPeriodcode.Text = ViewState["Periodcode"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Period"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        // need to set amount
                        if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Earning_Amount"] != null)
                            {
                                //((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Earning_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Deduction_Amount"] != null)
                            {
                                ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Deduction_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Shift_OT_Amount"] != null)
                            {
                                ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("txtShiftOT") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Shift_OT_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Shift_Deduction_Amount"] != null)
                            {
                                ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("txtShiftDeduction") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Shift_Deduction_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Commission_Amount"] != null)
                            {
                                ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Commission_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else if (Convert.ToByte(varSearchComponent[1]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                        {
                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                            if (Session["Penalty_Amount"] != null)
                            {
                                ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Session["Penalty_Amount"].ToString());
                                SetNetPaymentReceipt(e1);
                            }
                        }
                        else
                        {
                            Session["Earning_Amount"] = null;
                            Session["Deduction_Amount"] = null;
                            Session["Shift_OT_Amount"] = null;
                            Session["Shift_Deduction_Amount"] = null;
                            Session["Commission_Amount"] = null;
                            Session["Penalty_Amount"] = null;
                            //Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = null;
                            //Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = null;
                            //Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
                            //Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;
                        }
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdPaymentInformation.ID, false);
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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProcessNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtProcessNumber);
                                            //Added BY G
                                            varControlArrayList.Add(DtpProcessDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtProcessNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation:

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdPaymentInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdPaymentInformation_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdPaymentInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    //Set_Employee_Row((e1.Item as GridEditableItem));

                                                    if (((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeShiftCode].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdPaymentInformation, ((e1.Item as GridEditableItem)[grdPaymentInformation.Columns[pconst_grdPaymentInformation_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdPaymentInformation.Columns[pconst_grdPaymentInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdPaymentInformation_Row"] = null;
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(txtRefDocDate);
                                            varControlArrayList.Add(txtProcessNumber);

                                            //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtProcessNumber.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrgunitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrgunitID);
                                            varControlArrayList.Add(txtOrgunitCode);
                                            varControlArrayList.Add(txtOrgunit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrgunitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfOrganizationUnitID);
                                        //    varControlArrayList.Add(txtOrganizationUnitCode);
                                        //    varControlArrayList.Add(txtOrganizationUnit);
                                        //    varControlArrayList.Add(hdfOUCalendarStartingDate);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                        //    if (hdfOrganizationUnitID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                                        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        //        {
                                        //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                        //            Set_Numbering_System_ViewState();
                                        //        }
                                        //        else
                                        //        {
                                        //            txtNumberingSystem.Text = "";
                                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        //        }
                                        //    }
                                        //    else
                                        //    {
                                        //        if (cmbNumberingSystem.Items.Count != 0)
                                        //        {
                                        //            cmbNumberingSystem.Items.Clear();
                                        //            txtNumberingSystem.Text = "";
                                        //        }
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        //    }
                                        //}
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehouseCode);
                                            varControlArrayList.Add(txtWarehouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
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

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdPaymentInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];
                                                if (e1 != null)
                                                {
                                                    if (varSearchComponent[2].ToString() == pconst_grdPaymentInformation_EmployeeCode)
                                                    {
                                                        Button btnDeduction = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("btnDeduction");
                                                        //Button Earning_btn = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Earning].FindControl("btnEarning");
                                                        Button btnShiftDeduction = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("btnShiftDeduction");
                                                        Button btnShiftOT = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("btnShiftOT");
                                                        Button btnSalesmanCommision = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_SaleCommision].FindControl("btnSalesmanCommision");
                                                        Button btnSalesmanPenalty = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Penalty].FindControl("btnSalesmanPenalty");



                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        int varModuleDetailID = 0;//, varModuleReferenceID = 0;
                                                        if (((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            SetRelatedInformation(true, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text), (e1.Item as GridEditableItem));

                                                            decimal varShiftOTAmount, varShoftOTAmount_Original, varShiftDeductionAmount, varShiftDeductionAmount_Oroginal;
                                                            varShiftOTAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text));
                                                            varShoftOTAmount_Original = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text));

                                                            varShiftDeductionAmount = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text));
                                                            varShiftDeductionAmount_Oroginal = Convert.ToDecimal(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text));

                                                            btnShiftDeduction.Attributes.Remove("onclick");
                                                            btnShiftOT.Attributes.Remove("onclick");
                                                            btnDeduction = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Deduction].FindControl("btnDeduction");

                                                            //Earning_btn = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Earning].FindControl("btnEarning");

                                                            btnShiftDeduction = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftDeduction].FindControl("btnShiftDeduction");

                                                            btnShiftOT = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_ShiftOT].FindControl("btnShiftOT");

                                                            btnSalesmanCommision = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_SaleCommision].FindControl("btnSalesmanCommision");

                                                            btnSalesmanPenalty = (Button)(e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Penalty].FindControl("btnSalesmanPenalty");

                                                            //Earning_btn.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning) + "," + ViewState["RowIndex"] + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                                                            btnDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                                                            btnShiftDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + varShiftDeductionAmount + ", " + varShiftDeductionAmount_Oroginal + ")");
                                                            btnShiftOT.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + varShiftOTAmount + ", " + varShoftOTAmount_Original + ")");
                                                            btnSalesmanCommision.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                                                            btnSalesmanPenalty.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");

                                                            btnDeduction.Enabled = true;
                                                            //Earning_btn.Enabled = true;
                                                            btnShiftDeduction.Enabled = true;
                                                            btnShiftOT.Enabled = true;
                                                            btnSalesmanCommision.Enabled = true;
                                                            btnSalesmanPenalty.Enabled = true;

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                ViewState["Employee"] = ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text;
                                                            }
                                                            else
                                                            {
                                                                ViewState["Employee"] = ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text;
                                                            }
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnShiftOT);
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdPaymentInformation, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text);

                                                        }
                                                        else
                                                        {
                                                            btnDeduction.Enabled = false;
                                                            //Earning_btn.Enabled = false;
                                                            btnShiftDeduction.Enabled = false;
                                                            btnShiftOT.Enabled = false;
                                                            btnSalesmanCommision.Enabled = false;
                                                            btnSalesmanPenalty.Enabled = false;
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox));
                                                            }
                                                            SetRelatedInformation(false, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text), (e1.Item as GridEditableItem));

                                                        }
                                                    }
                                                }
                                                Session["grdPaymentInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPositionID);
                                            varControlArrayList.Add(txtPositionCode);
                                            varControlArrayList.Add(txtPosition);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (hdfPositionID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobID);
                                            varControlArrayList.Add(txtJobCode);
                                            varControlArrayList.Add(txtJob);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfJobID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartment);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfDepartmentID.Value != "")
                                            {
                                                hdfEmployeeID.Value = "";
                                                txtEmployeeCode.Text = "";
                                                txtEmployee.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                    {
                                        if (varSearchComponent[2].ToString() == txtYearcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfYearID);
                                            varControlArrayList.Add(txtYearcode);
                                            varControlArrayList.Add(txtYear);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfYearID.Value != "")
                                            {
                                                ViewState["Yearcode"] = txtYearcode.Text.Trim();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                                            }
                                            else
                                            {
                                                hdfPeriodID.Value = "";
                                                txtPeriodcode.Text = "";
                                                txtPeriod.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                            }
                                        }

                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPeriodcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPeriodID);
                                            varControlArrayList.Add(txtPeriodcode);
                                            varControlArrayList.Add(txtPeriod);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPeriodID.Value != "")
                                            {
                                                ViewState["Periodcode"] = txtPeriodcode.Text.Trim();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkIncludeCommision);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGradeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGradeID);
                                            varControlArrayList.Add(txtGradeCode);
                                            varControlArrayList.Add(txtGrade);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtGradeCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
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
                                            //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ViewState["ProcessEmployeePaymentReceiptID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ChkIncludeCommision.Checked = false;
                ChkIncludeSalary.Checked = false;
                txtProcessNumber.Text = "";
                DtpProcessDate.SelectedDate = null;
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblStatusSet.Text = "";
                //ViewState["StatusID"] = 0;
                dtpDueDate.SelectedDate = null;
                txtReferenceEntryNumber.Text = "";
                DtpEntryDate.SelectedDate = null;
                txtRemark.Text = "";
                dtpReversalDate.SelectedDate = null;
                txtReversalRemark.Text = null;
                lblReversalDate.Font.Bold = false;
                //rqfvReversalDate.Enabled = false;
                btnExport.Enabled = false;
                btnExport_Top.Enabled = false;
                btnSendSMS.Enabled = false;
                btnSendSMS_Top.Enabled = false;
                btnAccountEffect.Visible = false;
                btnAccountEffect_Top.Visible = false;
                //cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //txtNumberingSystem.Text = "";
                //cmbNumberingSystem.Enabled = true;
                //hdfYearID.Value = "";
                //txtYearcode.Text = "";
                //txtYear.Text = "";
                hdfPeriodID.Value = "";
                txtPeriodcode.Text = "";
                txtPeriod.Text = "";
                ViewState["RefDocSoftwaresubcomponentID"] = 0;
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfRefDocID.Value = "";
                txtRefDocNo.Text = "";
                txtRefDocDate.Text = "";
                cmbMonth.SelectedValue = "0";
                cmbCategory.SelectedValue = "0";
                txtAdjustmentAmount.Text = "";
                DtpProcessDate.Enabled = true;
                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                //Set_Calendar_Property(DtpProcessDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(DtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpReversalDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpDueDate, objLogin_Information.ServerDate);
                dtpInstrumentDate.SelectedDate = null;
                //**

                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtCashCode.Text = "";
                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                txtBankDate.SelectedDate = null;
                txtBankCode.Text = "";
                txtBank.Text = "";
                txtInstrumentNumber.Text = "";
                //**
                cmbMonth.Enabled = true;
                cmbPaymentRoute.Enabled = true;
                cmbPaymentMode.Enabled = true;
                cmbCategory.Enabled = true;
                btnGetDetail.Enabled = true;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";

                // cmbCalculationType.SelectedValue = "";

                //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                //{
                //    SetLoginOrganizationUnitDetail();
                //}
                //else
                //{
                //    hdfOrganizationUnitID.Value = "";
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationUnit.Text = "";
                //    hdfOUCalendarStartingDate.Value = "";
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationUnit.Enabled = true;

                //    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //    cmbNumberingSystem.Enabled = true;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    //cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //txtNumberingSystem.Text = "";

                }
                SetPaymentModeControls(false);
                ViewState["RowIndex"] = 0;
                txtAmount.Text = "";



                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                hdfGradeID.Value = "";
                txtGrade.Text = "";
                txtGradeCode.Text = "";
                hdfJobID.Value = "";
                txtJob.Text = "";
                txtJobCode.Text = "";
                hdfOrgunitID.Value = "";
                txtOrgunit.Text = "";
                txtOrgunitCode.Text = "";
                hdfPositionID.Value = "";
                txtPosition.Text = "";
                txtPositionCode.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PM_ACC_TEmployeePayment_DataAdapter"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] = null;
                Session["Earning_Amount"] = null;
                Session["Deduction_Amount"] = null;
                Session["Shift_OT_Amount"] = null;
                Session["Shift_Deduction_Amount"] = null;
                Session["Commission_Amount"] = null;
                Session["Penalty_Amount"] = null;
                ViewState["RecordToBeDeleted"] = false;

                Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = null;

                Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = null;

                Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] = null;
                Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();
                hdfSearchComponent.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;
                //Set_MultiLanguage_Attribute();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }

        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt + "," + 0 + ")");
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
                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    ViewState["Set_Edit_Delete_Column"] = true;
                    //    ajxmngr.Alert("Process Employee Payment / Receipt is available only for 'Company' Login");
                    //    lblMessage.Text = "Process Employee Payment / Receipt is available only for 'Company' Login";
                    //    btnGetDetail.Visible = false;
                    //    return;
                    //}


                    //bool varIsExists = BL_Common.Form_Common_Method.Check_HR_MSalaryPayableGL(objLogin_Information.LoginCompanyChartOfAccountID);
                    string varGLPayableCode = BL_Common.Form_Common_Method.Check_HR_MSalarySetupGL(objLogin_Information.LoginCompanyChartOfAccountID);
                    if (varGLPayableCode != "")
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        if (varGLPayableCode.Contains("Error..."))
                        {
                            ajxmngr.Alert(varGLPayableCode);
                            lblMessage.Text = varGLPayableCode;
                        }
                        else
                        {
                            ajxmngr.Alert("Salary Setup GL not found. Following codes are  : " + varGLPayableCode);
                            lblMessage.Text = "Salary Setup GL not found. Following codes are : " + varGLPayableCode;
                        }

                        btnGetDetail.Visible = false;
                        return;
                    }

                    string varCode = BL_Common.Form_Common_Method.Check_HR_MSalaryHeadMappedWithGL(objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LocalCurrencyID);
                    if (varCode != "")
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        if (varCode.Contains("Error..."))
                        {
                            ajxmngr.Alert(varCode);
                            lblMessage.Text = varCode;
                        }
                        else
                        {
                            ajxmngr.Alert("GL Code not mapped With Salary Head or Salary Head date range not valid. Salary Head Codes are : " + varCode);
                            lblMessage.Text = "GL Code not mapped With Salary Head or Salary Head date range not valid. Salary Head Codes are : " + varCode;
                        }

                        btnGetDetail.Visible = false;
                        return;
                    }
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTEmployeePaymentReceipt);

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();

                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["RowIndex"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["ProcessEmployeePaymentReceiptID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["ConfirmationPostBack"] = false;
                    //Set_MultiLanguage_Attribute();
                    ViewState["RefDocSoftwaresubcomponentID"] = 0;
                    cmbPaymentMode.SelectedValue = "2";
                    //cmbPaymentRoute.SelectedValue = "1";
                    txtBankCode.ReadOnly = false;
                    imgbtnBankCode.Enabled = true;
                    txtInstrumentNumber.ReadOnly = false;
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPaymentInformation, null);


                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvProcessNo.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtProcessNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    //Status_change();
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        //protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCode_TextChanged(sender, e);
        //}

        //protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtOrganizationUnitCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
        //    hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
        //    txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
        //    txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
        //    hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();


        //    if (My_DataRow["ID"].ToString() != "")
        //    {

        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

        //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //            Set_Numbering_System_ViewState();
        //            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        //        }
        //        else
        //        {
        //            txtNumberingSystem.Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //    }
        //    else
        //    {
        //        if (cmbNumberingSystem.Items.Count != 0)
        //        {
        //            cmbNumberingSystem.Items.Clear();
        //            txtNumberingSystem.Text = "";
        //        }
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //    }


        //    ViewState["ImageButtonClicked"] = false;

        //}

        #region Numbering_Type_Defined

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        //{
        //    if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    else
        //    {
        //        if (cmbNumberingSystem.Items.Count == 1 && cmbNumberingSystem.Items[0].Text == "")
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //}

        #endregion

        private void Set_Numbering_System_ViewState()
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ////txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            ////if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            ////{
            ////    // Set_Focus_To_Next_Control(cmbNumberingSystem);
            ////}
            //else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    lblProcessNumber.Font.Bold = true;
            //    rqfvProcessNo.Enabled = true;
            //}
            //else
            //{
            //    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
            //    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    lblProcessNumber.Font.Bold = false;
            //    rqfvProcessNo.Enabled = false;
            //}
            ////Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalculationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PM_Acc_PaymentReceipt, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid,1,0,0);
        }


        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varProcessEmployeePaymentReceiptID, out int varEmployeePaymentReceiptReferenceID, out string varTransactionnumberout)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varProcessEmployeePaymentReceiptID = 0;
            varEmployeePaymentReceiptReferenceID = 0;
            varTransactionnumberout = "";
            int varError_Number = 0;
            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[0].FindControl("lblCode") as Label).Text;
            //varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[0].FindControl("lblYear") as Label).Text;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Insert(0,
                    1,
                    0,
                    txtProcessNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                    txtReferenceEntryNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),
                    Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                    Convert.ToByte(cmbCalculationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculationType.SelectedValue),
                    Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                    Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))), txtRemark.Text.Trim(),
                    (bool)ViewState["AutomaticNumberingSystem"],
                    (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Copy()),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet),
                    (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet),
                    ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Copy()),
                    varFromAuthorized,
                    varSelectedMonth, varSelectedYear,
                    Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                    Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                    Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                    txtInstrumentNumber.Text.Trim(),
                    Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),

                    out varTransactionnumberout, out varProcessEmployeePaymentReceiptID, out varEmployeePaymentReceiptReferenceID
                      , Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue));


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;

                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["EmployeePaymentReceiptNo"] = varTransactionnumberout;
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                    }
                    else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                varError_Number = -1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[0].FindControl("lblCode") as Label).Text;
            //varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[0].FindControl("lblYear") as Label).Text;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {


                //varError_Number = objWS_MaterialManagement.MM_TOpeningStock_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["OpeningStockID"]), Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TOpeningStock].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtOpeningStockNo.Text.Trim(), Convert.ToDateTime(dtpOpeningStockDate.Text == "" ? objLogin_Information.NullDate : dtpOpeningStockDate.Text), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(DtpEntryDate.SelectedDate == "" ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (Session["MM_TOpeningStock_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock)] as DataSet).Copy()));
                varError_Number = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessEmployeePaymentReceiptID"]),
                           Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                           txtProcessNumber.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                           txtReferenceEntryNumber.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),
                           Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                           Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                           Convert.ToByte(cmbCalculationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculationType.SelectedValue),
                           Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                           Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpDueDate.SelectedDate.ToString()))), txtRemark.Text, "",
                           (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                           varSelectedMonth, varSelectedYear,
                           Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                           Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                           Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                           Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                           txtInstrumentNumber.Text.Trim(),
                           Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                           Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                           Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text.Trim())),
                           (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet),
                           ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Copy()),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet),
                           (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet),
                           ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet).Copy())
                            , Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue));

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

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                    }
                    else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                varError_Number = -1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
        //    objWS_Account = new WS_DentaSoft.WS_Account();
        //    DataSet Sql_MyDataSet = new DataSet();
        //    Sql_MyDataSet = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet);

        //    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
        //    {
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        if (Update_Into_DataSet() == true)
        //        {
        //            Set_Control_Value_From_DataSet();
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
        //        }
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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

        //    varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt_Reversal, 0, Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, "", Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] as DataSet)));

        //    if (varError_Number == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[Convert.ToByte(BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully)]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;

        //        if (Update_Into_DataSet())
        //        {
        //            Set_Operation_Button();
        //            Status_change();
        //        }
        //    }
        //    else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
        //    {
        //        ajxmngr.Alert(lblProcessNumber.Text + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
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

        //#endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtProcessNumber)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtProcessNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);
                }
                else if (DtpProcessDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (cmbCalculationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
                }
                else if (hdfYearID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }
                else if (hdfPeriodID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == DtpProcessDate)
            {
                if (DtpProcessDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                }
                //else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //}
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (cmbCalculationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
                }
                else if (hdfYearID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }
                else if (hdfPeriodID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            //else if (sender == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (DtpEntryDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
            //    }
            //    else if (cmbCalculationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
            //    }
            //    else if (hdfYearID.Value == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            //    }
            //    else if (hdfPeriodID.Value == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
            //    }
            //    else if (txtRemark.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //    }
            //}
            else if (sender == DtpEntryDate)
            {
                if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }
                else if (cmbCalculationType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalculationType);
                }
                else if (hdfYearID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }
                else if (hdfPeriodID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtPeriodcode)
            {
                if (txtPeriodcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == dtpDueDate)
            {
                if (dtpDueDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
                    //rqfvInstrumentNumber.Enabled = false;
                    //rqfvInstrumentDate.Enabled = false;
                    //rqfvCaseDetail.Enabled = true;
                    //rqfvBankDetail.Enabled = false;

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


                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        //rqfvInstrumentNumber.Enabled = false;
                        //rqfvInstrumentDate.Enabled = false;

                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;

                        txtInstrumentNumber.Text = "";
                        dtpInstrumentDate.SelectedDate = null;
                        txtInstrumentNumber.ReadOnly = true;
                        dtpInstrumentDate.Enabled = false;

                        //rqfvCaseDetail.Enabled = false;
                        //rqfvBankDetail.Enabled = true;

                        lblCashCode.Font.Bold = false;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";

                    }
                    else
                    {
                        //rqfvInstrumentNumber.Enabled = true;
                        //rqfvInstrumentDate.Enabled = true;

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
                        //rqfvCaseDetail.Enabled = false;
                        //rqfvBankDetail.Enabled = true;
                    }
                    //Set_MultiLanguage_Attribute(Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.InvoicePaymentReceipt_PaymentMode));
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }

                }
            }
            else
            {
                //rqfvInstrumentNumber.Enabled = false;
                //rqfvInstrumentDate.Enabled = false;
                //rqfvCaseDetail.Enabled = false;
                //rqfvBankDetail.Enabled = false;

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
                if (varSetFocus == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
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
                //cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }
        protected void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetPaymentModeControls(true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
        }
        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (grdInvoiceDetail.Items.Count > 0 && Convert.ToInt32(cmbInvoiceSubCategory.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RE_TContract))
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_Currency"] = true;
            //    return;
            //}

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
                //if (Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    txtExchangeRate.Text = "";
                //}
                //else
                //{
                //    txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInvoiceDate.SelectedDate.ToString()))), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID))));
                //}
                txtExchangeRate.ReadOnly = false;
            }
        }
        protected void imgbtnCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCashCode_TextChanged(sender, e);
        }
        protected void imgbtnBankCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCode_TextChanged(sender, e);
        }
        protected void txtBankCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                txtBankCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow,0, 0, txtBankCode.Text.Trim(), false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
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
        protected void txtCashCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert((Session["PM_ACC_TInvoicePayment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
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
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_TProcessEmployeePaymentReceipt.rpt"));
            if (objWS_Report.PM_ACC_TProcessEmployeePaymentReceipt(Session, this, myReportDocument, 0, Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varProcessEmployeePaymentReceiptID = 0;
                    int varEmployeePaymentReferenceID = 0;
                    string varTransactionNumber = "";



                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();

                        Sql_MyDataSet = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ActualTransfer"].ToString()) == true)
                        {
                            ajxmngr.Alert("Cannot update record as Process Salary Transfer is done");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            return;
                        }

                        varError_Number = Update_Record(true);
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    else
                    {
                        varError_Number = Insert_Record(true, out varProcessEmployeePaymentReceiptID, out varEmployeePaymentReferenceID, out varTransactionNumber);
                    }


                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    }

                    //switch (Convert.ToByte(cmbStatus.SelectedValue))
                    //{
                    //    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                    //        {
                    //            if ((bool)ViewState["ScreenInEditMode"] == true)
                    //            {
                    //                varError_Number = Update_Record(false);
                    //                if (varError_Number == 0)
                    //                {
                    //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    //                }
                    //                else
                    //                {
                    //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    //                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //                }
                    //            }
                    //            else
                    //            {
                    //                varError_Number = Insert_Record(false, out varProcessEmployeePaymentReceiptID, out varEmployeePaymentReferenceID, out varTransactionNumber);
                    //            }
                    //        }
                    //        break;
                    //    case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                    //        {
                    //            if ((bool)ViewState["ScreenInEditMode"] == true)
                    //            {
                    //                Update_Record(true);
                    //                if (varError_Number == 0)
                    //                {
                    //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    //                }
                    //                else
                    //                {
                    //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    //                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //                }
                    //            }
                    //        }
                    //        break;


                    //    case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                    //        {
                    //            Cancel_Record();
                    //        }
                    //        break;
                    //    case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                    //        {
                    //            Reverse_Record(sender);
                    //        }
                    //        break;
                    //}
                }

            }

        }

        //protected void cmbStatus_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    Set_Reversal_Information();
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
        //}

        //protected void Set_Reversal_Information()
        //{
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

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;
        //            int varProcessEmployeePaymentReceiptID = 0;
        //            int varEmployeePaymentReferenceID = 0;
        //            string varEmployeePaymentNumber = "";

        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        varError_Number = Insert_Record(true, out varProcessEmployeePaymentReceiptID, out varEmployeePaymentReferenceID, out varEmployeePaymentNumber);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + varEmployeePaymentNumber;
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[0].FindControl("lblCode") as Label).Text;
            varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[0].FindControl("lblYear") as Label).Text;
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                //*** Screen wise changes for parameter

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {        //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search(0, 0, 0, 0,
                            txtProcessNumber.Text,
                            objLogin_Information.NullDate,
                            "",
                            objLogin_Information.NullDate,
                            objLogin_Information.NullDate, 0, 0, 0, "", "", 0, 0, 0, 0, "", objLogin_Information.NullDate, 0, out Sql_MyDataSet, out SQL_MyDataAdapter,  objLogin_Information.LoginCompanyID);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search(0, 0,
                            0, 0,
                            txtProcessNumber.Text,
                            Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text,
                            Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()))),
                            Convert.ToDateTime(dtpReversalDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()))),
                            Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                            Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                            Convert.ToByte(cmbCalculationType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalculationType.SelectedValue),
                            txtRemark.Text, "",

                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),

                            out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.LoginCompanyID);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] = Sql_MyDataSet;
                    Session["PM_ACC_TEmployeePaymentReceipt_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    //Status_change();
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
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
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();
                //Status_change();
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                btnExport.Enabled = false;
                btnExport_Top.Enabled = false;
                btnSendSMS.Enabled = false;
                btnSendSMS_Top.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PM_ACC_TEmployeePaymentReceipt_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] = Sql_MyDataSet;

                        if (Convert.ToInt32(ViewState["DataSet_RowCounter"]) >= Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        //Status_change();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        //Status_change();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    //Status_change();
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPaymentInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {

                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow);
            hdfGradeID.Value = My_DataRow["ID"].ToString();
            txtGradeCode.Text = My_DataRow["Code"].ToString();
            txtGrade.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
        }

        protected void imgbtnGrade_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnProcessNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, txtProcessNumber.Text.Trim(), true, true, txtProcessNumber.ID, out My_DataRow, 0, 0, objLogin_Information.LoginReferenceID, 0, 0, txtProcessNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtProcessNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessNumber);

            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
        }

        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();

            if (hdfDepartmentID.Value != "")
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        #endregion

        protected void imgbtnJob_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }

        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfJobID.Value = My_DataRow["ID"].ToString();
            txtJobCode.Text = My_DataRow["Code"].ToString();
            txtJob.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
        }

        protected void imgbtnPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_TextChanged(sender, e);
        }

        protected void txtPositionCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow);

            hdfPositionID.Value = My_DataRow["ID"].ToString();
            txtPositionCode.Text = My_DataRow["Code"].ToString();
            txtPosition.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
        }

        //protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), false, true, txtEmployeeCode.ID, out My_DataRow);
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow);

        //    ViewState["ImageButtonClicked"] = false;

        //    hdfEmployeeID.Value = My_DataRow["ID"].ToString();
        //    txtEmployeeCode.Text = My_DataRow["Code"].ToString();
        //    txtEmployee.Text = My_DataRow["Description"].ToString();

        //    if (hdfEmployeeID.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        //    }
        //}
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                // 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            int varModuleDetailID = 0;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Button btnDeduction = (Button)varGridEditableItem[pconst_grdPaymentInformation_Deduction].FindControl("btnDeduction");
            //Button btnEarning = (Button)varGridEditableItem[pconst_grdPaymentInformation_Earning].FindControl("btnEarning");
            Button btnShiftDeduction = (Button)varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("btnShiftDeduction");
            Button btnShiftOT = (Button)varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("btnShiftOT");
            Button btnSaleCommision = (Button)varGridEditableItem[pconst_grdPaymentInformation_SaleCommision].FindControl("btnSalesmanCommision");
            Button btnPenalty = (Button)varGridEditableItem[pconst_grdPaymentInformation_Penalty].FindControl("btnSalesmanPenalty");

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // not required
            if (Convert.ToInt32((varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                // message need to change after confirmation...........
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Employee"] = true;
                return;
            }

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPaymentInformation_EmployeeCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPaymentInformation_EmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                ViewState["Employee"] = (sender as TextBox).Text;

                SetRelatedInformation(true, Convert.ToInt32((varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text), varGridEditableItem);

                decimal varShiftOTAmount, varShoftOTAmount_Original, varShiftDeductionAmount, varShiftDeductionAmount_Oroginal;
                varShiftOTAmount = Convert.ToDecimal((varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text));
                varShoftOTAmount_Original = Convert.ToDecimal((varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text));

                varShiftDeductionAmount = Convert.ToDecimal((varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text));
                varShiftDeductionAmount_Oroginal = Convert.ToDecimal((varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text));

                // btnEarning.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning) + "," + ViewState["RowIndex"] + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                btnDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                btnShiftDeduction.Attributes.Remove("onclick");
                btnShiftOT.Attributes.Remove("onclick");

                btnShiftDeduction.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + "," + varShiftDeductionAmount + ", " + varShiftDeductionAmount_Oroginal + ")");
                btnShiftOT.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ", " + varShiftOTAmount + ", " + varShoftOTAmount_Original + ")");

                btnSaleCommision.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");
                btnPenalty.Attributes.Add("onclick", "Open_EmployeeEarningWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty) + "," + ViewState["RowIndex"] + "," + 0 + "," + varModuleDetailID + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text + "," + Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value) + "," + Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value) + ",0,0)");

                btnDeduction.Enabled = true;
                //btnEarning.Enabled = true;
                btnShiftDeduction.Enabled = true;
                btnShiftOT.Enabled = true;
                btnSaleCommision.Enabled = true;
                btnPenalty.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnShiftOT);
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdPaymentInformation, (varGridEditableItem[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text);

            }
            else
            {
                btnDeduction.Enabled = false;
                //btnEarning.Enabled = false;
                btnShiftDeduction.Enabled = false;
                btnShiftOT.Enabled = false;
                btnSaleCommision.Enabled = false;
                btnPenalty.Enabled = false;
                SetRelatedInformation(false, Convert.ToInt32((varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text), varGridEditableItem);
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        private void SetRelatedInformation(bool varSetValue, int varEmployeeID, GridEditableItem varGridEditableItem)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[0].FindControl("lblCode") as Label).Text;
            varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[0].FindControl("lblYear") as Label).Text;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            returnVal = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_Detail_Information(0, objLogin_Information.LoginReferenceID, 0, varEmployeeID, Convert.ToBoolean(ChkIncludeCommision.Checked), Convert.ToBoolean(ChkIncludeSalary.Checked),
            Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value), Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))), Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
            varSelectedMonth == "" ? "0" : varSelectedMonth.Substring(1), varSelectedYear == "" ? "0" : varSelectedYear.Substring(1),
                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)),
            out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter,
            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue)
            , Convert.ToByte(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue)
            ,  objLogin_Information.LoginCompanyID);
            if (varSetValue == true)
            {
                if (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows.Count > 0)
                {
                    (varGridEditableItem[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_PresentDays].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_AbsentDays].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_AbsentDays].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Salary].ToString());

                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftOT].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftOT_Original].ToString());

                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftDeduction].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftDeduction_Original].ToString());

                    //(varGridEditableItem[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Earning].ToString());
                    //(varGridEditableItem[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Deduction].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_SaleCommision].ToString());
                    (varGridEditableItem[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Penalty].ToString());

                    (varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Salary]) +
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftOT]) -
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftDeduction])).ToString()).ToString();

                    (varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Salary]) +
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftOT]) -
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_ShiftDeduction]) +
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Earning]) -
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Deduction]) +
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_SaleCommision]) -
                                                                                                                                  Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet].Rows[0][pconst_grdPaymentInformation_Penalty])).ToString()).ToString();

                }
                else
                {
                    (varGridEditableItem[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_AbsentDays].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = "";


                }

            }
            else
            {
                (varGridEditableItem[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_AbsentDays].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text = "";

                (varGridEditableItem[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT_Original") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction_Original") as TextBox).Text = "";

                //(varGridEditableItem[pconst_grdPaymentInformation_Earning].FindControl("txtEarning") as TextBox).Text = "";
                //(varGridEditableItem[pconst_grdPaymentInformation_Deduction].FindControl("txtDeduction") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_NetSalary].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox).Text = "";

            }
        }

        protected void txtPeriodcode_TextChanged(object sender, EventArgs e)
        {

            if (hdfPeriodID.Value != "" && grdPaymentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Period"] = true;
                return;
            }


            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendarDetail, txtPeriodcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPeriodcode.ID, out My_DataRow, Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), txtPeriodcode.Text.Trim(), 0);
            hdfPeriodID.Value = My_DataRow["ID"].ToString();
            txtPeriodcode.Text = My_DataRow["Code"].ToString();
            txtPeriod.Text = My_DataRow["Description"].ToString();

            if (hdfPeriodID.Value != "")
            {
                ViewState["Periodcode"] = txtPeriodcode.Text.Trim();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnPeriod_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPeriodcode_TextChanged(sender, e);
        }

        protected void txtYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (hdfYearID.Value != "" && grdPaymentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Year"] = true;
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtYearcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtYearcode.Text.Trim(), BL_Common.Common.Enum_Auto_Common_CalendarType.Payroll, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Three);
            hdfYearID.Value = My_DataRow["ID"].ToString();
            txtYearcode.Text = My_DataRow["Code"].ToString();
            txtYear.Text = My_DataRow["Description"].ToString();
            ViewState["Old_YearID"] = My_DataRow["ID"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Yearcode"] = txtYearcode.Text.Trim();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPeriodcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                hdfPeriodID.Value = "";
                txtPeriodcode.Text = "";
                txtPeriod.Text = "";
            }
        }

        protected void imgbtnYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtYearcode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrgunitCode_TextChanged(sender, e);
        }

        protected void txtOrgunitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrgunitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrgunitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfOrgunitID.Value = My_DataRow["ID"].ToString();
            txtOrgunitCode.Text = My_DataRow["Code"].ToString();
            txtOrgunit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
            }
        }
        protected void lnkbtnEarning_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            int varEmployeeID = 0;
            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = varSelectedMonth + "," + (cmbMonth.Items[0].FindControl("lblCode") as Label).Text;
            //varSelectedYear = varSelectedYear + "," + (cmbMonth.Items[0].FindControl("lblYear") as Label).Text;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            varEmployeeID = Convert.ToInt32((item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            objWS_Account = new WS_DentaSoft.WS_Account();
            ds = objWS_Account.Show_Earning_Detail(Session, varEmployeeID, varSelectedMonth, varSelectedYear, 1);
            lblPaymentInformationDetail.Text = "Earning Information For" + " " + (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text;
            grdPaymentInformationDetail.DataSource = ds;
            grdPaymentInformationDetail.DataBind();
            tltpQueryDetails.Show();
        }


        protected void lnkbtnDeduction_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet DS = new DataSet();

            int varEmployeeID = 0;
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            varEmployeeID = Convert.ToInt32((item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            objWS_Account = new WS_DentaSoft.WS_Account();
            DS = objWS_Account.Show_Earning_Detail(Session, varEmployeeID, varSelectedMonth, varSelectedYear, 2);
            lblPaymentInformationDetail.Text = "Deducting Information For" + " " + (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text;
            grdPaymentInformationDetail.DataSource = DS;
            grdPaymentInformationDetail.DataBind();
            tltpQueryDetails.Show();
        }


        // cost center related code......

        protected void lnkbtnCostCenterDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varEmployeeID, varProcessEmployeePaymentReceiptDetailID;
            //byte varDebitCreditID, varCurrencyID;
            decimal varNetPaymentReceiptAmount, varSalaryAmount, varShiftOTAmount, varShiftDeductionAmount, varCommissionAmount, varPenaltyAmount, varEarning;
            varEmployeeID = Convert.ToInt32((item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            varProcessEmployeePaymentReceiptDetailID = Convert.ToInt32((item[pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_ProcessEmployeePaymentReceiptDetailID].Controls[0] as RadNumericTextBox).Text);
            varEarning = Convert.ToDecimal((item[pconst_grdPaymentInformation_Earning].FindControl("lnkbtnEarning") as LinkButton).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_Earning].FindControl("lnkbtnEarning") as LinkButton).Text));
            varSalaryAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_Salary].Controls[0] as TextBox).Text));
            varShiftOTAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftOT].FindControl("txtShiftOT") as TextBox).Text));
            varShiftDeductionAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_ShiftDeduction].FindControl("txtShiftDeduction") as TextBox).Text));
            varCommissionAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_SaleCommision].FindControl("txtSaleCommission") as TextBox).Text));
            varPenaltyAmount = Convert.ToDecimal((item[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdPaymentInformation_Penalty].FindControl("txtPenalty") as TextBox).Text));
            varNetPaymentReceiptAmount = varSalaryAmount + varShiftOTAmount + varShiftDeductionAmount + varCommissionAmount + varPenaltyAmount;
            if (varEmployeeID == 0)
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox));
                }
                return;
            }

            else if (varNetPaymentReceiptAmount != 0)
            {
                //ajxmngr.Alert((Session["FI_ACC_TContra_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdPaymentInformation_Amount].Controls[0] as RadNumericTextBox));
                //return;

                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(" + Convert.ToInt32(ViewState["RowIndex"]) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt) + "," + Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + varProcessEmployeePaymentReceiptDetailID + ",'" + Server.UrlEncode((item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).Text.Trim()).Replace("'", "\\'") + "','" + Math.Abs(varEarning) + "'," + 0 + ",false)", true);
            }
        }
        //>>>>>>.


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == DtpProcessDate.ID)
        //    {
        //        calProcessDate.VisibleDate = varDate;
        //        calProcessDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == DtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpReversalDate.ID)
        //    {
        //        calReversalDate.VisibleDate = varDate;
        //        calReversalDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpDueDate.ID)
        //    {
        //        calDueDate.VisibleDate = varDate;
        //        calDueDate.SelectedDate = varDate;
        //    }

        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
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

        //protected void calProcessDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceProcessDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calProcessDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DtpProcessDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(DtpEntryDate);
        //}
        //protected void calDueDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDueDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpDueDate);
        //}

        //protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpReversalDate);
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            //}
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt) + ",'" + ViewState["ProcessEmployeePaymentReceiptID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        protected void cmbRefDocType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Set_Atribute_For_Search_Component_And_Link_Window_ReferenceWise();
            hdfRefDocID.Value = "";
            txtRefDocNo.Text = "";
            hdfRefDocReferanceID.Value = "";
            txtRefDocDate.Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window_ReferenceWise()
        {
            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType.ToString())
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, txtRefDocNo, txtRefDocNo.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
            }
        }

        protected void imgRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (hdfOrganizationUnitID.Value == "")
            //{
            //    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //    return;
            //}

            DataRow My_DataRow = null;
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                 objLogin_Information.LoginCompanyID,
                 0,
                 0,
                 0,
                 txtRefDocNo.Text.Trim(),
                 0,
                 objLogin_Information.NullDate,
                 Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, txtRefDocNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNo.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID,
                 0,
                 0,
                 0,
                 0,
                 0,
                 objLogin_Information.NullDate,
                 txtRefDocNo.Text.Trim(),
                 Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));

            }

            hdfRefDocID.Value = My_DataRow["ID"].ToString();
            hdfRefDocReferanceID.Value = My_DataRow["ReferenceID"].ToString();
            txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();

            if (My_DataRow["TransactionDate"].ToString() != "")
            {
                txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
            }
            else
            {
                txtRefDocDate.Text = "";
            }
            if (My_DataRow["ID"].ToString() != "")
            {
                txtProcessNumber.Text = My_DataRow["ProcessNo"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);

            }

        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (cmbMonth.SelectedValue == "0" || cmbMonth.SelectedValue == "")
            {
                ajxmngr.Alert("Please Select Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            btnSearch_Click(null, null);


            if ((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string FolderPath = string.Empty;
                string Directory = string.Empty;


                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.PaySlip);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();                
                string varFolderPath = serverFolderPath.Tables[0].Rows[0]["FolderPath"].ToString();
                
                string varSelectedMonth = "", varSelectedYear = "";
                varSelectedMonth = cmbMonth.SelectedItem.Text;
                varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

                int varProcessEmployeePaymentReceiptID = Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[0]["ProcessEmployeePaymentReceiptID"].ToString());
                int varReferenceID = Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[0]["ReferenceID"].ToString());


                for (int i = 0; i < (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    int varEmployeeID = Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["EmployeeID"].ToString());
                    int varEmployeeCategoryID = Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["EmployeeCategoryID"].ToString());
                    if (varEmployeeID != 0)
                    {
                        bool varIsProfessional = Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["IsProfessional"].ToString());


                        ReportDocument myReportDocument = new ReportDocument();


                        //if (varIsProfessional == true)
                        //{
                        //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                        //}
                        //else
                        //{
                        //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                        //}

                        if (varEmployeeCategoryID == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                        }
                        else
                        {
                            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                        }

                        //string Path = "/CompanyLogo/Logo.png";
                        ////myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + Path)) + "\"";

                        string paySlipFileName = Convert.ToString((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["PaySlipFileName"]);
                        if (paySlipFileName != "")
                        {
                            string paySlipFilePath = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath)) + "\\PaySlipOULogo\\" + paySlipFileName + "\"";                           
                            myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = paySlipFilePath;
                        }
                        else
                        {
                            myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "";
                        }


                        try
                        {
                            ExporttoDisk_Bulk(0, Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["EmployeeID"].ToString()),
                                (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["EmployeeCode"].ToString(),
                               varSelectedMonth, serverPhysicalFilePath, myReportDocument, varSelectedYear, objLogin_Information.LoginUserID, varIsProfessional, varProcessEmployeePaymentReceiptID, varReferenceID, varFolderPath);
                        }
                        catch (Exception ex)
                        {

                            myReportDocument.Close();
                            myReportDocument.Dispose();
                            ajxmngr.Alert(ex.Message);
                            return;
                        }

                        myReportDocument.Close();
                        myReportDocument.Dispose();
                    }
                    else
                    {
                        ajxmngr.Alert("Employee ID not found");
                        return;
                    }
                }
                ajxmngr.Alert("Exported Successfully.");
            }
            else
            {
                ajxmngr.Alert("No record found");
            }
        }
        private void ExporttoDisk_Bulk(int varDepartmentID, int varEmployeeID, string varEmployeeCode, string varMonth, string serverPhysicalFilePath, ReportDocument myReportDocument, string varYear, int varLoginUserID, bool varIsProfessional, int varProcessEmployeePaymentReceiptID, int varReferenceID, string serverAzureFilePath)
        {
            int varError_Number = 0;
            string varErrorMsg = "";
            try
            {
                if (varEmployeeID != 0)
                {
                    string varPDFPassword = varEmployeeCode.Substring(varEmployeeCode.Length - 4, 4);
                    if (varPDFPassword.Length == 4)
                    {


                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        string FolderPath = string.Empty;
                        string Directory = string.Empty;
                        bool varHasRecords;

                        objWS_Report = new WS_DentaSoft.WS_Reports();

                        myReportDocument = objWS_Report.Employee_PaySlip_new_new(Session, this, myReportDocument,
                        varDepartmentID, varEmployeeID, true, cmbMonth.Text, varYear, Convert.ToInt32(cmbCategory.SelectedValue), out varHasRecords);

                        myReportDocument.Refresh();

                        if (varHasRecords == false)
                        {
                            varErrorMsg = "No Record Found";
                            throw new ApplicationException(varErrorMsg);

                        }
                        string varFormatEmployeeID = Convert.ToString(varEmployeeID).PadLeft(6, 'X');

                        FolderPath = serverPhysicalFilePath + varYear + "/" + varMonth + "/" + varFormatEmployeeID.ToUpper() + "_" + varMonth.ToUpper() + "_" + varYear.ToUpper() + ".PDF";
                        Directory = serverPhysicalFilePath + varYear + "/" + varMonth;
                        string AzurePath = serverAzureFilePath + "/" + varYear + "/" + varMonth;

                        string varServerFolderPath = string.Empty;
                        string varServerDirectory = string.Empty;

                        varServerFolderPath = FolderPath;
                        varServerDirectory = Directory;

                        string varPassword = Guid.NewGuid().ToString();
                        varPassword = varPassword + "_" +  Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);


                        if (File.Exists(varServerFolderPath))
                            File.Delete(varServerFolderPath);

                        if (!System.IO.Directory.Exists(varServerDirectory))
                        {
                            System.IO.Directory.CreateDirectory(varServerDirectory);
                        }
                        myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                        if (File.Exists(varServerFolderPath))
                        {

                            new BL_Common.Form_Common_Method().SetPassword_PDF(varServerFolderPath, varPDFPassword);
                            objWS_Account = new WS_DentaSoft.WS_Account();
                            varError_Number = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Export(varProcessEmployeePaymentReceiptID, varReferenceID, varEmployeeID, varServerFolderPath, varPassword, varLoginUserID, "", 0);

                        }

                        // Azure Start 
                        new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.PaySlip, varServerFolderPath, AzurePath, varServerDirectory);
                        //Azure End
                    }
                    else
                    {
                        varErrorMsg = "4 digit Employee Code  not found to Set password.";
                        throw new System.ApplicationException(varErrorMsg);
                    }


                }
                else
                {
                    varErrorMsg = "Employee ID not found.";
                    throw new System.ApplicationException(varErrorMsg);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }


        //private void Status_change()
        //{
        //    if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
        //    {
        //        btnExport.Enabled = true;
        //        btnExport_Top.Enabled = true;
        //        btnSendSMS.Enabled = true;
        //        btnSendSMS_Top.Enabled = true;

        //    }
        //    else
        //    {
        //        btnExport.Enabled = false;
        //        btnExport_Top.Enabled = false;
        //        btnSendSMS.Enabled = false;
        //        btnSendSMS_Top.Enabled = false;
        //    }
        //}
        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//07-05-2018 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, txtProcessNumber.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];

                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 2)).ToString();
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

        protected void DtpProcessDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Check for Lock setup

            if (DtpProcessDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt), Convert.ToInt32(objLogin_Information.LoginUserID), DtpProcessDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                DtpProcessDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                }
            }
        }

        protected void btnSendSMS_Click(object sender, EventArgs e)
        {
            SendSMS();
        }


        private void SendSMS()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt;

            string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID);
            if (!String.IsNullOrEmpty(SMSMessageTemplate))
            {
                btnSearch_Click(null, null);

                if ((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    int count = (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Select("FilePath is null or VirtualPath is null").Count();

                    if (count > 0)
                    {
                        ajxmngr.Alert("PDF File has not been exported. Please click on Export button.");
                        return;
                    }

                    for (int i = 0; i < (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        try
                        {
                            int varEmployeeID = Convert.ToInt32((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0].Rows[i]["EmployeeID"].ToString());

                            string monthName = cmbMonth.SelectedItem.Text;
                            string yearname = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", monthName + "/" + yearname);

                            BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                            objSMSTransactionDTO.TransactionNumber = Convert.ToString(txtProcessNumber.Text);
                            objSMSTransactionDTO.CustomerID = varEmployeeID;
                            objSMSTransactionDTO.OrganisationUnitID = 0;
                            objSMSTransactionDTO.SituationDescription = "Employee Pay Slip";
                            objSMSTransactionDTO.ScheduledOn = Convert.ToDateTime(DtpProcessDate.SelectedDate);
                            objSMSTransactionDTO.SMSTypeID = 1;
                            objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                            objSMSTransactionDTO.SentStatus = false;
                            objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                            objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                            objSMSTransactionDTO.BranchID = 0;
                            objSMSTransactionDTO.JobEntryNo = "";
                            objSMSTransactionDTO.DoctorID = 0;
                            objSMSTransactionDTO.IsManualSMS = false;
                            objSMSTransactionDTO.IsManualEmail = false;
                            BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                    }
                    ajxmngr.Alert("SMS and Email sent successfully");
                }
                else
                {
                    ajxmngr.Alert("No Record found");
                }
            }
            else
            {
                ajxmngr.Alert("SMS template not found");
            }


        }
        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message + " ->" + ex.Source + "->" + ex.StackTrace + "->" + ex.InnerException);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();

            Sql_MyDataSet = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            string varErrormessage = "";

            if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ActualTransfer"].ToString()) == true)
            {
                ajxmngr.Alert("Cannot delete record as Process Salary Transfer is done");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                return;
            }

            varErrormessage = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Reverse_delete(Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"]), out varErrormessage);
            if (varErrormessage != "")
            {
                ajxmngr.Alert(varErrormessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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



                try
                {


                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count;
                    int varProcessEmployeePaymentReceiptID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ProcessEmployeePaymentReceiptID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Delete(varProcessEmployeePaymentReceiptID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] = Sql_MyDataSet;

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
    }
}
