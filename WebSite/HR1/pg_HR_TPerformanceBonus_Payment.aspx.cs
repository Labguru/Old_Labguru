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
    public partial class pg_HR_TPerformanceBonus_Payment : System.Web.UI.Page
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
        const string pconst_grdPaymentInformation_PerformanceBonusPaymentDetailID = "PerformanceBonusPaymentDetailID";
        const string pconst_grdPaymentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdPaymentInformation_PerformanceBonusPaymentID = "PerformanceBonusPaymentID";
        const string pconst_grdPaymentInformation_ViewDetail = "ViewDetail";
        const string pconst_grdPaymentInformation_EmployeeID = "EmployeeID";
        const string pconst_grdPaymentInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdPaymentInformation_Employee = "Employee";
        const string pconst_grdPaymentInformation_TotalAmountPaid = "TotalAmountPaid";
        const string pconst_grdPaymentInformation_PBAmount_PercentWise = "PBAmount_PercentWise";
        const string pconst_grdPaymentInformation_PBAmount_HR = "PBAmount_HR";
        const string pconst_grdPaymentInformation_CreationDate = "CreationDate";
        const string pconst_grdPaymentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdPaymentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdPaymentInformation_DebitCreditID = "DebitCreditID";

        const int pconst_grdPaymentInformation_ColIndex_Edit = 0;
        const int pconst_grdPaymentInformation_ColIndex_Delete = 1;
        const int pconst_grdPaymentInformation_ColIndex_PerformanceBonusPaymentDetailID = 2;
        const int pconst_grdPaymentInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdPaymentInformation_ColIndex_PerformanceBonusPaymentID = 4;
        const int pconst_grdPaymentInformation_ColIndex_ViewDetail = 5;
        const int pconst_grdPaymentInformation_ColIndex_EmployeeID = 6;
        const int pconst_grdPaymentInformation_ColIndex_EmployeeCode = 7;
        const int pconst_grdPaymentInformation_ColIndex_Employee = 8;
        const int pconst_grdPaymentInformation_ColIndex_PresentDays = 9;
        const int pconst_grdPaymentInformation_ColIndex_AbsentDays = 10;
        const int pconst_grdPaymentInformation_ColIndex_Salary = 11;
        const int pconst_grdPaymentInformation_ColIndex_Createdby = 12;
        const int pconst_grdPaymentInformation_ColIndex_CreationDate = 13;
        const int pconst_grdPaymentInformation_ColIndex_ModifyBy = 14;
        const int pconst_grdPaymentInformation_ColIndex_ModificationDate = 15;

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
                if (DtpFromDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpFromDate);
                    ajxmngr.Alert("Please select From Date");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (DtpToDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpToDate);
                    ajxmngr.Alert("Please select To Date");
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


                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment), Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SoftwareSubComponent_Functions.SupplierAdvance_ReversalRemark)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] = SQL_MyDataSet_MultiLanguage_Information;

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPaymentInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0], pconst_grdPaymentInformation_EmployeeCode, pconst_grdPaymentInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPaymentInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdPaymentInformation, (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdPaymentInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPaymentInformation_ColIndex_EmployeeID) == false)
                //{
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                // need to confirm
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                    {
                        varNetPaymentReceipt = varNetPaymentReceipt + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_TotalAmountPaid]);
                    }
                }
                txtAmount.Text = (varNetPaymentReceipt).ToString();
                //    //if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                //    //{
                //    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                //                   Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                //                   Convert.ToDateTime(DtpProcessDate.SelectedDate),
                //                   Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Professional_Fees_Receivable), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //    {
                //        ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                //        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    //}

                //    //if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Director))
                //    //{
                //    //    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                //    //                   Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                //    //                   Convert.ToDateTime(DtpProcessDate.SelectedDate),
                //    //                   Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Directors_Remuneration_Receivable), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                //    //    {
                //    //        ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                //    //        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode);
                //    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    //    }
                //    //}
                //}
                 


                //<<<<<<  CHECKING FOR DETAILED DATA............... VERY IMPORTANT --------NEED TO HANDLE WITH SO MUCH CARE

                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                // need to confirm
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];


                //>>>>>>>>>>>>>. 
                //$$ Date Validations & Amount Validations***
                // if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
                //{


                //    objWS_Account = new WS_DentaSoft.WS_Account();
                //    int varReturnValue = 0;
                //    varReturnValue = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations(0, Convert.ToInt32(ViewState["ReferenceID"]));

                //    switch (varReturnValue)
                //    {
                //        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                //                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //    }

                //    // checking related to employee..........
                //    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                //    int varEmployeeID = 0;
                //    objWS_Common = new WS_DentaSoft.WS_Common();
                //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                //        {

                //            varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]);
                //            varReturnValue = objWS_Common.Saving_Validation_For_Employee(varEmployeeID, Convert.ToInt32(objLogin_Information.LoginCompanyID), 0, 0, 0, 0, 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                //            switch (varReturnValue)
                //            {
                //                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                //                    {
                //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                //                        if (objLogin_Information.MultiLanguageSupported == true)
                //                        {
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                        else
                //                        {
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    }
                //            }
                //        }
                //    }

                //    // << detail validation ...............
                //    objWS_Account = new WS_DentaSoft.WS_Account();
                //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Delete]) == false)
                //        {
                //            varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_EmployeeID.Remove(pconst_grdPaymentInformation_EmployeeID.Length - 1)]);
                //            decimal varSalary = 0; //Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPaymentInformation_Salary]);

                //            varReturnValue = 0;
                //            varReturnValue = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Detail(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginCompanyID, 0, varEmployeeID, varSalary,
                //             (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet),
                //             (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet),
                //             (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet),
                //             (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet));
                //            if (varReturnValue != 0)
                //            {
                //                switch (varReturnValue)
                //                {
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                //                            if (objLogin_Information.MultiLanguageSupported == true)
                //                            {
                //                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                //                            }
                //                            else
                //                            {
                //                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                //                            }

                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //                            if (objLogin_Information.MultiLanguageSupported == true)
                //                            {
                //                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_EmployeeCode, true);
                //                            }
                //                            else
                //                            {
                //                                BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Employee, true);
                //                            }
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour:
                //                        {
                //                            ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                //                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdPaymentInformation, i, pconst_grdPaymentInformation_Edit, false);
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }

                //                        //>>
                //                }
                //            }
                //        }
                //    }


                //}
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
        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvProcessNo.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvProcessDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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





            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;


            Set_Value_To_DateTime_Controls();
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
            DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion



        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, txtProcessNumber, txtProcessNumber.ID, imgbtnProcessNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode, txtCashCode.ID, imgbtnCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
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
                ViewState["PerformanceBonusPaymentID"] = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PerformanceBonusPaymentID"].ToString();
                ViewState["ReferenceID"] = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                Set_Numbering_System_ViewState();
                txtProcessNumber.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                DtpProcessDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                lblStatusSet.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                txtReferenceEntryNumber.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                DtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                dtpOperationalDate_Top.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"].ToString();
                dtpOperationalDate.Value = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"].ToString();


                cmbMonth.SelectedIndex = cmbMonth.FindItemIndexByText((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Month"].ToString());
                cmbMonth.Enabled = false;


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
                cmbMonth.Enabled = false;
                btnGetDetail.Enabled = false;
                cmbPaymentRoute.Enabled = false;
                cmbPaymentMode.Enabled = false;

                DtpFromDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["FromDate"]);
                DtpFromDate.Enabled = false;
                DtpToDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ToDate"]);
                DtpToDate.Enabled = false;
                txtRemark.Text = (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //if ((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"].ToString() != "")
                //{
                //    if (Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == objLogin_Information.NullDate)
                //    {
                //        dtpReversalDate.SelectedDate = null;
                //    }
                //    else
                //    {
                //        //dtpReversalDate.SelectedDate = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                //        dtpReversalDate.SelectedDate = Convert.ToDateTime((Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]);

                //    }
                //} 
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
                    DtpEntryDate.Enabled = false;
                }
                else
                {
                    DtpEntryDate.Enabled = true;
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

                ViewState["Set_Edit_Delete_Column"] = true;
                //Set_Reversal_Information();

                SetPaymentModeControls(false);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();


                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["PM_ACC_TEmployeePaymentReceipt_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"].ToString());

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
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] = null;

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


                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentReceiptRouteID"] = cmbPaymentRoute.SelectedValue;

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["FromDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpFromDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ToDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpToDate.SelectedDate.ToString()));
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



                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();


                //if (dtpReversalDate.SelectedDate == null)
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpReversalDate.SelectedDate.ToString()));
                //}

                //Set_Reversal_Information();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAmount.Text.Trim());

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

        private void Set_Grid_Value_From_DataSet(int varPerformanceBonusPaymentID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varPerformanceBonusPaymentID, varReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPerformanceBonusPaymentID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = cmbMonth.SelectedItem.Text;
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            DateTime varFromDate = Convert.ToDateTime(DtpFromDate.SelectedDate);
            DateTime varToDate = Convert.ToDateTime(DtpToDate.SelectedDate);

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
                    returnVal = objWS_Account.PerformanceBonus_Payment_Search_Detail_Information(0, varReferenceID, varPerformanceBonusPaymentID,
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    varSituationID, varSelectedMonth, varSelectedYear,
                    Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter,
                   varFromDate, varToDate, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

                    Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdPaymentInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"];
                    grdPaymentInformation.DataBind();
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


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            if (DtpProcessDate.SelectedDate == null)
            {
                ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                return;
            }
            if (cmbMonth.SelectedValue == "0")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                ajxmngr.Alert("Please Select Month");
                return;
            }

            if (DtpFromDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpFromDate);
                ajxmngr.Alert("Please Select From Date");
                return;
            }
            if (DtpToDate.SelectedDate == null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpToDate);
                ajxmngr.Alert("Please Select To Date");
                return;
            }
            if (cmbPaymentMode.SelectedValue == "0")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                ajxmngr.Alert("Please Select Payment Mode");
                return;
            }


            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            ViewState["FromDate"] = DtpFromDate.SelectedDate;
            ViewState["ToDate"] = DtpToDate.SelectedDate;
        }

        #region  Grid EmployeePayment

        protected void grdPaymentInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPaymentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPaymentInformation, (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePaymentReceiptDetail_DataSet], pconst_grdPaymentInformation_Edit, pconst_grdPaymentInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, null, grdPaymentInformation,


            pconst_grdPaymentInformation_PBAmount_PercentWise,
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

                (item[pconst_grdPaymentInformation_TotalAmountPaid].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_TotalAmountPaid].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_PBAmount_PercentWise].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_PBAmount_PercentWise].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_PBAmount_HR].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_PBAmount_HR].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;



                int varEmployeeID, varModuleDetailID = 0;
                varEmployeeID = Convert.ToInt32((item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                varModuleDetailID = Convert.ToInt32((item[pconst_grdPaymentInformation_PerformanceBonusPaymentDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPaymentInformation_PerformanceBonusPaymentDetailID].Controls[0] as RadNumericTextBox).Text);

                //Button btnDeduction = (Button)item[pconst_grdPaymentInformation_Deduction].FindControl("btnDeduction");
                //Button btnEarning = (Button)item[pconst_grdPaymentInformation_Earning].FindControl("btnEarning");




                ViewState["RowIndex"] = grdPaymentInformation.Items.Count;

                if (varModuleDetailID != 0)
                {
                    (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPaymentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPaymentInformation_PresentDays].Controls[0] as TextBox), (item[pconst_grdPaymentInformation_NetPaymentReceipt].Controls[0] as TextBox));

                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdPaymentInformation,

          pconst_grdPaymentInformation_TotalAmountPaid,
          pconst_grdPaymentInformation_PBAmount_PercentWise,

          pconst_grdPaymentInformation_CreationDate,
          pconst_grdPaymentInformation_ModificationDate);

            }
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
                        //varNetPaymentReceipt = varNetPaymentReceipt + Convert.ToDouble(row[pconst_grdPaymentInformation_NetPaymentReceipt]);
                    }
                }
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
                                DataSet_Row[pconst_grdPaymentInformation_PerformanceBonusPaymentDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdPaymentInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                GridEditableItem item = (GridEditableItem)e.Item;

                                DataSet_Row[pconst_grdPaymentInformation_Edit] = true;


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

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment), (Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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

                                    string varItemIndex = Convert.ToString(ViewState["RowIndex"]);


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

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment:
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


                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPaymentInformation_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";


                                                    }
                                                }
                                                Session["grdPaymentInformation_Row"] = null;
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

                ViewState["PerformanceBonusPaymentID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;


                txtProcessNumber.Text = "";
                DtpProcessDate.SelectedDate = null;
                lblStatusSet.Text = "";
                DtpEntryDate.Enabled = true;
                txtReferenceEntryNumber.Text = "";
                DtpEntryDate.SelectedDate = null;
                txtRemark.Text = "";
                cmbMonth.SelectedValue = "0";
                DtpFromDate.SelectedDate = null;
                DtpToDate.SelectedDate = null;

                txtCashDescription.Text = "";
                hdfCashID.Value = "";
                lbltext.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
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
                DtpFromDate.Enabled = true;
                DtpToDate.Enabled = true;

                btnGetDetail.Enabled = true;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";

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



                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ActivateRelatedButtons();
                hdfSearchComponent.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }

        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment + "," + 0 + ")");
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
                    bool varIsExists = BL_Common.Form_Common_Method.Check_HR_MSalaryPayableGL(objLogin_Information.LoginCompanyChartOfAccountID);
                    if (varIsExists == false)
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        ajxmngr.Alert("Salary Payable GL not found");
                        lblMessage.Text = "Salary Payable GL not found";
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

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
                    ViewState["PerformanceBonusPaymentID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    ViewState["ConfirmationPostBack"] = false;
                    cmbPaymentMode.SelectedValue = "2";
                    //cmbPaymentRoute.SelectedValue = "1";
                    txtBankCode.ReadOnly = false;
                    imgbtnBankCode.Enabled = true;
                    txtInstrumentNumber.ReadOnly = false;
                    ActivateRelatedButtons();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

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

        }

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment), objLogin_Information.LoginLanguageID, true);


            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }


        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varPerformanceBonusPaymentID, out int varEmployeePaymentReceiptReferenceID, out string varTransactionnumberout)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varPerformanceBonusPaymentID = 0;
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
                varError_Number = objWS_Account.PerformanceBonus_Payment_Insert(0, 1, 0,
                    txtProcessNumber.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                    txtReferenceEntryNumber.Text, 
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),

                    Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                    txtRemark.Text.Trim(),
                    (bool)ViewState["AutomaticNumberingSystem"],
                    (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] as DataSet).Copy()),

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
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpFromDate.SelectedDate.ToString())),
                    Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpToDate.SelectedDate.ToString())),
                    out varTransactionnumberout, out varPerformanceBonusPaymentID, out varEmployeePaymentReceiptReferenceID
                      );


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
                varError_Number = objWS_Account.PerformanceBonus_Payment_Update(
                    Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PerformanceBonusPaymentID"]),
                           Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                           txtProcessNumber.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                           txtReferenceEntryNumber.Text,
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),
                           Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                          txtRemark.Text,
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
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpFromDate.SelectedDate.ToString())),
                           Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpToDate.SelectedDate.ToString())),
                           (Session["PM_ACC_TEmployeePaymentReceiptDetail_DataSet"] as DataSet),
                           ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment)] as DataSet).Copy())

                            );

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
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion 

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
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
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
                else if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
                }


                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == DtpEntryDate)
            {
                if (DtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpEntryDate);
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

                    }
                    if (varSetFocus == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }

                }
            }
            else
            {
                lblInstrumentNumber.Font.Bold = false;
                lblInstrumentDate.Font.Bold = false;
                lblCashCode.Font.Bold = false;
                lblBank.Font.Bold = false;
                txtInstrumentNumber.Text = "";
                dtpInstrumentDate.SelectedDate = null;
                txtAmount.Text = "";
                txtInstrumentNumber.ReadOnly = true;
                dtpInstrumentDate.Enabled = false;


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


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varPerformanceBonusPaymentID = 0;
                    int varEmployeePaymentReferenceID = 0;
                    string varTransactionNumber = "";



                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();

                        Sql_MyDataSet = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];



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
                        varError_Number = Insert_Record(true, out varPerformanceBonusPaymentID, out varEmployeePaymentReferenceID, out varTransactionNumber);
                    }


                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    }

                }

            }

        }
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
                    SearchResult = objWS_Account.PerformanceBonus_Payment_Search(0, 0, 0, 0,
                            txtProcessNumber.Text,
                            objLogin_Information.NullDate,
                            "",
                            objLogin_Information.NullDate,
                            objLogin_Information.NullDate, 0, 0, 0, "", "", 0, 0, 0, 0, "", objLogin_Information.NullDate, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.PerformanceBonus_Payment_Search(0, 0,
                            0, 0,
                            txtProcessNumber.Text,
                            Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()))),
                            txtReferenceEntryNumber.Text,
                            Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()))),
                            objLogin_Information.NullDate,
                            0,
                            0,
                            0,
                            txtRemark.Text, "",

                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                            Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            txtInstrumentNumber.Text.Trim(),
                            Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                            Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),

                            out Sql_MyDataSet, out SQL_MyDataAdapter);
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



        protected void imgbtnProcessNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, txtProcessNumber.Text.Trim(), true, true, txtProcessNumber.ID, out My_DataRow, 0, 0, objLogin_Information.LoginReferenceID, 0, 0, txtProcessNumber.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.One);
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
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,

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


            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }
        protected void lnkbtnViewDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varEmployeeID;
            byte varSituationID = 2;
            int varPerformanceBonusPaymentID, varReferenceID;

            varEmployeeID = Convert.ToInt32(item["EmployeeID"].Text == "&nbsp;" ? "0" : item["EmployeeID"].Text);
            try
            {
                if (varEmployeeID != 0)
                {
                    string varSelectedMonth = "", varSelectedYear = "";
                    varSelectedMonth = cmbMonth.SelectedItem.Text;
                    varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
                    varPerformanceBonusPaymentID = Convert.ToInt32(item["PerformanceBonusPaymentID"].Text == "&nbsp;" ? "0" : item["PerformanceBonusPaymentID"].Text);
                    varReferenceID = Convert.ToInt32(item["ReferenceID"].Text == "&nbsp;" ? "0" : item["ReferenceID"].Text);
                    string varcode = Convert.ToString(item["EmployeeCode"].Text == "&nbsp;" ? "0" : item["EmployeeCode"].Text);
                    string varEmployee = Convert.ToString(item["Employee"].Text == "&nbsp;" ? "0" : item["Employee"].Text);

                    DateTime varFromDate;
                    DateTime varToDate;
                    varFromDate = Convert.ToDateTime(ViewState["FromDate"]);
                    varToDate = Convert.ToDateTime(ViewState["ToDate"]);
                    //+varToDate.ToShortDateString("dd-MM-yyyy")
                    lbltext.Text = ("Performance Bonus Detail For " + varEmployee +" From " + varFromDate.ToString("dd-MM-yyyy") +" To "  +varToDate.ToString("dd-MM-yyyy") );

                    objWS_Account = new WS_DentaSoft.WS_Account();

                   

                    DataSet SQL_MyDataSet_DetailInformation = new DataSet();
                    SQL_MyDataSet_DetailInformation = objWS_Account.Tooltipdetaildata(0, varPerformanceBonusPaymentID, varReferenceID,
                    Convert.ToInt32(varEmployeeID),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    varSituationID, varSelectedMonth, varSelectedYear, varFromDate, varToDate);

                    grdAccountEffect.DataSource = SQL_MyDataSet_DetailInformation;
                    grdAccountEffect.DataBind();
                    tltpAccountEffect.Visible = true;
                    tltpAccountEffect.Show();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);


                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        //>>>>>>.


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment) + ",'" + ViewState["PerformanceBonusPaymentID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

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

        //rupesh
        protected void DtpFromDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            DateTime dt = Convert.ToDateTime(DtpFromDate.SelectedDate);
            string FromDatemonth = dt.ToString("MMM");
            

            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            DateTime varFromDate = Convert.ToDateTime(DtpFromDate.SelectedDate);
          

             if (varFromDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varFromDate.Date.Year != Convert.ToInt32(varSelectedYear))
            {
                ajxmngr.Alert("Please select  Month ");
                DtpFromDate.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            if (varFromDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varFromDate.Date.Year != Convert.ToInt32(varSelectedYear))
            {
                ajxmngr.Alert("Please select From Date of Selected Month ");
                DtpFromDate.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpFromDate);
                return;
            }


        }

        protected void DtpToDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            DateTime dt = Convert.ToDateTime(DtpToDate.SelectedDate);
            string ToDateMonth = dt.ToString("MMM");
           

            string varSelectedMonth = "", varSelectedYear = "";
            varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;

            DateTime varToDate = Convert.ToDateTime(DtpToDate.SelectedDate);

            if (cmbMonth.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select  Month ");
                DtpToDate.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            if (varToDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varToDate.Date.Year != Convert.ToInt32(varSelectedYear))
            {
                ajxmngr.Alert("Please select To Date of Selected Month ");
                DtpToDate.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpToDate);
                return;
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

            if (DtpProcessDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment), Convert.ToInt32(objLogin_Information.LoginUserID), DtpProcessDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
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


            //varErrormessage = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_SavingValidations_Reverse_delete(Convert.ToInt32(ViewState["PerformanceBonusPaymentID"]), Convert.ToInt32(ViewState["ReferenceID"]), out varErrormessage);
            //if (varErrormessage != "")
            //{
            //    ajxmngr.Alert(varErrormessage);
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
            //    return;
            //}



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
                    int varPerformanceBonusPaymentID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PerformanceBonusPaymentID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.PerformanceBonus_Payment_Delete(varPerformanceBonusPaymentID, varDeletedReferenceID);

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

        protected void btnDownloadFinalSummary_Click(object sender, EventArgs e)
        {
            try
            {

               
                if (DtpProcessDate.SelectedDate == null)
                {
                    ajxmngr.Alert((Session["PM_ACC_TEmployeePaymentReceipt_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                    return;
                }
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

                DateTime varFromDate = Convert.ToDateTime(DtpFromDate.SelectedDate);
                DateTime varToDate = Convert.ToDateTime(DtpToDate.SelectedDate);


                int varEmployeeID = 0;
                byte varSituationID = 2;
                string varSelectedMonth = "", varSelectedYear = "";
                varSelectedMonth = cmbMonth.SelectedItem.Text;
                varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
                DataSet SQL_MyDataSet_DetailInformation = new DataSet();
                objWS_Account = new WS_DentaSoft.WS_Account();
                SQL_MyDataSet_DetailInformation = objWS_Account.Tooltipdetaildata(0, 0, 0,
                Convert.ToInt32(varEmployeeID),
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                varSituationID, varSelectedMonth, varSelectedYear, varFromDate, varToDate);
                ViewState["SQL_MyDataSet_DetailInformation"] = SQL_MyDataSet_DetailInformation;
                export();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownloadFinalSummary);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownloadFinalSummary);
            }
        }

        private void export()
        {

            DataTable dt = new DataTable();
            dt = (ViewState["SQL_MyDataSet_DetailInformation"] as DataSet).Tables[0].Copy();

            string FileName = "Final Summary";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();

        }

    }
}
