using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TProcessEmployeeEarning : System.Web.UI.Page
    {
        #region Variable Declaration

        //TimeSpan varTimeIn = new TimeSpan();
        //TimeSpan varTimeOut = new TimeSpan();
        //TimeSpan varTimeIn_Actual = new TimeSpan();
        //TimeSpan varTimeOut_Actual = new TimeSpan();
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        const string pconst_grdEarningInformation_Select = "Select";
        const string pconst_grdEarningInformation_ProcessEmployeePaymentReceiptDetailDetaillID = "ProcessEmployeePaymentReceiptDetailDetaillID";
        const string pconst_grdEarningInformation_ProcessEmployeePaymentReceiptDetailID = "ProcessEmployeePaymentReceiptDetailID";
        const string pconst_grdEarningInformation_OtherPaymentDeductionID = "OtherPaymentDeductionID";
        const string pconst_grdEarningInformation_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdEarningInformation_RefDocID = "RefDocID";
        const string pconst_grdEarningInformation_RefDocDate = "RefDocDate";
        const string pconst_grdEarningInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdEarningInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdEarningInformation_CurrencyID = "CurrencyID";
        const string pconst_grdEarningInformation_Currency = "Currency";
        const string pconst_grdEarningInformation_RefDocAmount = "RefDocAmount";
        const string pconst_grdEarningInformation_DueAmount = "DueAmount";
        const string pconst_grdEarningInformation_Amount = "Amount";
        const string pconst_grdEarningInformation_PaidAmount = "PaidAmount";
        const string pconst_grdEarningInformation_Createdby = "Createdby";
        const string pconst_grdEarningInformation_CreationDate = "CreationDate";
        const string pconst_grdEarningInformation_ModifyBy = "ModifyBy";
        const string pconst_grdEarningInformation_ModificationDate = "ModificationDate";
        const string pconst_grdEarningInformation_FromDate = "FromDate";
        const string pconst_grdEarningInformation_ToDate = "ToDate";
        const string pconst_grdEarningInformation_DeductionTime_Biometrics = "DeductionTime_Biometrics";
        const string pconst_grdEarningInformation_OverTime_Biometrics = "OverTime_Biometrics";

        const int pconst_grdEarningInformation_ColIndex_Select = 0;
        const int pconst_grdEarningInformation_ColIndex_EmployeeDeductionDetailID = 1;
        const int pconst_grdEarningInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdEarningInformation_ColIndex_EmployeeID = 3;
        const int pconst_grdEarningInformation_ColIndex_Date = 4;
        const int pconst_grdEarningInformation_ColIndex_DocumentNo = 5;
        const int pconst_grdEarningInformation_ColIndex_EarningAccountID = 6;
        const int pconst_grdEarningInformation_ColIndex_EarningAccountCode = 7;
        const int pconst_grdEarningInformation_ColIndex_EarningAccount = 8;
        const int pconst_grdEarningInformation_ColIndex_DueAmount = 9;
        const int pconst_grdEarningInformation_ColIndex_DocumentAmount = 10;
        const int pconst_grdEarningInformation_ColIndex_PaymentAmount = 11;
        const int pconst_grdEarningInformation_ColIndex_TotalPaidAmount = 12;
        const int pconst_grdEarningInformation_ColIndex_Createdby = 13;
        const int pconst_grdEarningInformation_ColIndex_CreationDate = 14;
        const int pconst_grdEarningInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdEarningInformation_ColIndex_ModificationDate = 16;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_Account = new WS_DentaSoft.WS_Account();

                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentEarning, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTProcessEmployeeEarning);
                //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentEarning, hlnkHelp);

                DataSet SQL_MyDataSet_DetailInformation = new DataSet();

                //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentEarning, hlnkHelp);
                ViewState["RowIndex"] = Request["RowIndex"];
                ViewState["OrganizationUnitID"] = Request["OrganizationUnitID"];
                ViewState["ProcessEmployeePaymentReceiptDetailID"] = Request["ModuleDetailID"];
                ViewState["ReferenceID"] = Request["ReferenceID"];
                ViewState["EmployeeID"] = Request["EmployeeID"];
                ViewState["CalenderID"] = Request["CalenderID"];
                ViewState["CalenderPeriodID"] = Request["CalenderPeriodID"];
                ViewState["OtherPaymentDeductionID"] = Request["OtherPaymentDeductionID"];
                hdfEarningDeductionID.Value = ViewState["OtherPaymentDeductionID"].ToString();

                if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdEarningInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdEarningInformation.DataBind();
                    pnlEarningInformation.Visible = true;
                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdDeductionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdDeductionInformation.DataBind();
                    pnlDeductionInformation.Visible = true;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdShiftOTInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdShiftOTInformation.DataBind();
                    pnlShiftOTInformation.Visible = true;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdShiftOTInformation_Biometrics.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdShiftOTInformation_Biometrics.DataBind();

                    txtOriginalOTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Request["OriginalAmount"].ToString());
                    txtOTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Request["Amount"].ToString());
                    txtOTAdjustedAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOriginalOTAmount.Text)) - Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOTAmount.Text))).ToString());
                    pnlShiftOTInformation_Biometrics.Visible = true;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdShiftDeductionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdShiftDeductionInformation.DataBind();
                    pnlShiftDeductionInformation.Visible = true;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdShiftDeductionInformation_Biometrics.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdShiftDeductionInformation_Biometrics.DataBind();
                    txtOriginalDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Request["OriginalAmount"].ToString());
                    txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Request["Amount"].ToString());

                    txtDeductionAdjustedAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOriginalDeductionAmount.Text)) - Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAmount.Text))).ToString());
                    pnlShiftDeductionInformation_Biometrics.Visible = true;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdCommissionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdCommissionInformation.DataBind();
                    pnlCommissionInformation.Visible = true;
                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                {
                    if (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] == null)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = Request["RowIndex"];
                        Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] = SQL_MyDataSet_DetailInformation;
                    }
                    else if ((Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_DetailInformation = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Search_RelatedDetail_Information(Convert.ToInt32(ViewState["OrganizationUnitID"]), 0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToByte(ViewState["OtherPaymentDeductionID"]), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeAttendance_Biometrics), Convert.ToInt32(ViewState["CalenderID"]), Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["CalenderPeriodID"]));
                        SQL_MyDataSet_DetailInformation.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables.Add(SQL_MyDataSet_DetailInformation.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    grdPenaltyInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdPenaltyInformation.DataBind();
                    pnlPenaltyInformation.Visible = true;
                }


                //Set_Operation_Button();
                ViewState["Set_Edit_Row"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
        }
        //<<<<<< Earning Related............
        protected void grdEarningInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEarningInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdEarningInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdEarningInformation.Items.Count; i++)
                {
                    grdEarningInformation.Items[i].Edit = true;
                }
                grdEarningInformation.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdEarningInformation,
                  pconst_grdEarningInformation_RefDocDate,
                  pconst_grdEarningInformation_RefDocAmount,
                  pconst_grdEarningInformation_DueAmount,
                  pconst_grdEarningInformation_PaidAmount,
                  pconst_grdEarningInformation_Amount,
                  pconst_grdEarningInformation_CreationDate,
                  pconst_grdEarningInformation_ModificationDate);
        }

        protected void grdEarningInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdEarningInformation, pconst_grdEarningInformation_Amount);
            }
        }
        protected void grdEarningInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEarningInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEarningInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdEarningInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdEarningInformation_PaidAmount].Controls[0] as TextBox).ReadOnly = true;

                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_PaidAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                // (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdEarningInformation,
                //  pconst_grdEarningInformation_RefDocDate,
                //  pconst_grdEarningInformation_RefDocAmount,
                //  pconst_grdEarningInformation_DueAmount,
                //  pconst_grdEarningInformation_PaidAmount,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);
            }
        }

        protected void grdEarningInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdEarningInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEarningInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEarningInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }

        //<<<< Deduction relateed
        protected void grdDeductionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDeductionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdDeductionInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdDeductionInformation.Items.Count; i++)
                {
                    grdDeductionInformation.Items[i].Edit = true;
                }
                grdDeductionInformation.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDeductionInformation,
                 pconst_grdEarningInformation_RefDocDate,
                 pconst_grdEarningInformation_RefDocAmount,
                 pconst_grdEarningInformation_DueAmount,
                 pconst_grdEarningInformation_PaidAmount,
                 pconst_grdEarningInformation_Amount,
                 pconst_grdEarningInformation_CreationDate,
                 pconst_grdEarningInformation_ModificationDate);
        }
        protected void grdDeductionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDeductionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDeductionInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdEarningInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_RefDocAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEarningInformation_PaidAmount].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_RefDocAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_PaidAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDeductionInformation,
                //  pconst_grdEarningInformation_RefDocDate,
                //  pconst_grdEarningInformation_RefDocAmount,
                //  pconst_grdEarningInformation_DueAmount,
                //  pconst_grdEarningInformation_PaidAmount,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);

            }
        }
        protected void grdDeductionInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdDeductionInformation, pconst_grdEarningInformation_Amount);
            }
        }
        protected void grdDeductionInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdDeductionInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }

        //>>>>>>>>>>>>>>>>>>>

        //<<<< grdShiftOTInformation relateed
        protected void grdShiftOTInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShiftOTInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdShiftOTInformation_PreRender(object source, EventArgs e)
        {
            try
            {
                if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
                {
                    for (int i = 0; i < grdShiftOTInformation.Items.Count; i++)
                    {
                        grdShiftOTInformation.Items[i].Edit = true;
                    }
                    grdShiftOTInformation.Rebind();
                    ViewState["Set_Edit_Row"] = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void grdShiftOTInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftOTInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShiftOTInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

            }
        }

        protected void grdShiftOTInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdShiftOTInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdShiftOTInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdShiftOTInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }

        //>>>>>>>>>>>>>>>>>>>

        //<<<< grdShiftDeductionInformation relateed
        protected void grdShiftDeductionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShiftDeductionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdShiftDeductionInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdShiftDeductionInformation.Items.Count; i++)
                {
                    grdShiftDeductionInformation.Items[i].Edit = true;
                }
                grdShiftDeductionInformation.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }
        }

        protected void grdShiftDeductionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftDeductionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShiftDeductionInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

            }
        }

        protected void grdShiftDeductionInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdShiftDeductionInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }
        //>>>>>>>>>>>>>>>>>>>

        //<<<< Commission relateed
        protected void grdCommissionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommissionInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdCommissionInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCommissionInformation.Items.Count; i++)
                {
                    grdCommissionInformation.Items[i].Edit = true;
                }
                grdCommissionInformation.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdCommissionInformation,
                 pconst_grdEarningInformation_FromDate,
                 pconst_grdEarningInformation_ToDate,
                 pconst_grdEarningInformation_DueAmount,
                 pconst_grdEarningInformation_Amount,
                 pconst_grdEarningInformation_CreationDate,
                 pconst_grdEarningInformation_ModificationDate);
        }

        protected void grdCommissionInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdCommissionInformation, pconst_grdEarningInformation_Amount);
            }
        }

        protected void grdCommissionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommissionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommissionInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdEarningInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;



                if ((item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text != "")
                {
                    (item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text).ToShortDateString();
                }


                //if ((item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdCommissionInformation,
                //  pconst_grdEarningInformation_FromDate,
                //  pconst_grdEarningInformation_ToDate,
                //  pconst_grdEarningInformation_DueAmount,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);

            }
        }

        protected void grdCommissionInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdCommissionInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCommissionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCommissionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }

        //>>>>>>>>>>>>>>>>>>>



        //<<<< penalty relateed
        protected void grdPenaltyInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPenaltyInformation.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdPenaltyInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdPenaltyInformation.Items.Count; i++)
                {
                    grdPenaltyInformation.Items[i].Edit = true;
                }
                grdPenaltyInformation.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdPenaltyInformation,
                  pconst_grdEarningInformation_FromDate,
                  pconst_grdEarningInformation_ToDate,
                  pconst_grdEarningInformation_DueAmount,
                  pconst_grdEarningInformation_Amount,
                  pconst_grdEarningInformation_CreationDate,
                  pconst_grdEarningInformation_ModificationDate);
        }
        protected void grdPenaltyInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPenaltyInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPenaltyInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                // (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DueAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_FromDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}


                //if ((item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_ToDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdPenaltyInformation,
                //  pconst_grdEarningInformation_FromDate,
                //  pconst_grdEarningInformation_ToDate,
                //  pconst_grdEarningInformation_DueAmount,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);
            }
        }
        protected void grdPenaltyInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdPenaltyInformation, pconst_grdEarningInformation_Amount);
            }
        }

        protected void grdPenaltyInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdPenaltyInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdPenaltyInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdPenaltyInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }

        //>>>>>>>>>>>>>>>>>>>






        //<<<< grdShiftOTInformation_Biometrics relateed
        protected void grdShiftOTInformation_Biometrics_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShiftOTInformation_Biometrics.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdShiftOTInformation_Biometrics_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdShiftOTInformation_Biometrics.Items.Count; i++)
                {
                    grdShiftOTInformation_Biometrics.Items[i].Edit = true;
                }
                grdShiftOTInformation_Biometrics.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdShiftOTInformation_Biometrics,
                  pconst_grdEarningInformation_RefDocDate,
                  pconst_grdEarningInformation_OverTime_Biometrics,
                  pconst_grdEarningInformation_Amount,
                  pconst_grdEarningInformation_CreationDate,
                  pconst_grdEarningInformation_ModificationDate);
        }

        protected void grdShiftOTInformation_Biometrics_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftOTInformation_Biometrics, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShiftOTInformation_Biometrics, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_OverTime_Biometrics].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEarningInformation_Amount].Controls[0] as TextBox).ReadOnly = true;

                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_OverTime_Biometrics].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdShiftOTInformation_Biometrics,
                //  pconst_grdEarningInformation_RefDocDate,
                //  pconst_grdEarningInformation_OverTime_Biometrics,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);

            }
        }
        protected void grdShiftOTInformation_Biometrics_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdShiftOTInformation_Biometrics, pconst_grdEarningInformation_Amount);
            }
        }


        protected void grdShiftOTInformation_Biometrics_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdShiftOTInformation_Biometrics_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdShiftOTInformation_Biometrics.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdShiftOTInformation_Biometrics.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }
        //>>>>>>>>>>>>>>>>>>>


        //<<<< grdShiftDeductionInformation_Biometrics relateed
        protected void grdShiftDeductionInformation_Biometrics_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdShiftDeductionInformation_Biometrics.DataSource = (Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdShiftDeductionInformation_Biometrics_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdShiftDeductionInformation_Biometrics.Items.Count; i++)
                {
                    grdShiftDeductionInformation_Biometrics.Items[i].Edit = true;
                }
                grdShiftDeductionInformation_Biometrics.Rebind();
                ViewState["Set_Edit_Row"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdShiftDeductionInformation_Biometrics,
                  pconst_grdEarningInformation_RefDocDate,
                  pconst_grdEarningInformation_DeductionTime_Biometrics,
                  pconst_grdEarningInformation_Amount,
                  pconst_grdEarningInformation_CreationDate,
                  pconst_grdEarningInformation_ModificationDate);
        }

        protected void grdShiftDeductionInformation_Biometrics_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftDeductionInformation_Biometrics, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShiftDeductionInformation_Biometrics, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DeductionTime_Biometrics].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEarningInformation_Amount].Controls[0] as TextBox).ReadOnly = true;

                // (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEarningInformation_DeductionTime_Biometrics].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEarningInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // (item[pconst_grdEarningInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdEarningInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdEarningInformation_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdShiftDeductionInformation_Biometrics,
                //  pconst_grdEarningInformation_RefDocDate,
                //  pconst_grdEarningInformation_DeductionTime_Biometrics,
                //  pconst_grdEarningInformation_Amount,
                //  pconst_grdEarningInformation_CreationDate,
                //  pconst_grdEarningInformation_ModificationDate);
            }
        }

        protected void grdShiftDeductionInformation_Biometrics_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdShiftDeductionInformation_Biometrics, pconst_grdEarningInformation_Amount);
            }
        }

        protected void grdShiftDeductionInformation_Biometrics_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdShiftDeductionInformation_Biometrics_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation_Biometrics.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        }
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation_Biometrics.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    }
                }

            }

        }
        //>>>>>>>>>>>>>>>>>>>





        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            decimal varTotalAmount = 0;
            try
            {
                if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"];

                    for (int i = 0; i < grdEarningInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdEarningInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdEarningInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdEarningInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdEarningInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdEarningInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdEarningInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Earning_Amount"] = varTotalAmount;
                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"];

                    for (int i = 0; i < grdDeductionInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdDeductionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdDeductionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Deduction_Amount"] = varTotalAmount;
                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"];

                    for (int i = 0; i < grdShiftOTInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdShiftOTInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Shift_OT_Amount"] = varTotalAmount;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"];

                    for (int i = 0; i < grdShiftDeductionInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdShiftDeductionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Shift_Deduction_Amount"] = varTotalAmount;
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"];

                    for (int i = 0; i < grdCommissionInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdCommissionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdCommissionInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdCommissionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCommissionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdCommissionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCommissionInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Commission_Amount"] = varTotalAmount;
                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"];

                    for (int i = 0; i < grdPenaltyInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                        if ((grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                            varTotalAmount = varTotalAmount + Convert.ToDecimal((grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdPenaltyInformation.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text));
                        }
                    }
                    Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Penalty_Amount"] = varTotalAmount;
                }

                // new grid related

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                {
                    //SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"];

                    //for (int i = 0; i < grdShiftOTInformation_Biometrics.Items.Count; i++)
                    //{
                    //    SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    //    if ((grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    //    {
                    //        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text;
                    //        varTotalAmount = varTotalAmount + Convert.ToDecimal((grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdShiftOTInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                    //    }
                    //}
                    //Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    //  Session["Shift_OT_Amount"] = varTotalAmount;
                    Session["Shift_OT_Amount"] = txtOTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOTAmount.Text.Trim();
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                {
                    //SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"];

                    //for (int i = 0; i < grdShiftDeductionInformation_Biometrics.Items.Count; i++)
                    //{
                    //    SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select] = (grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    //    if ((grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked == true)
                    //    {
                    //        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount] = (grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text;
                    //        varTotalAmount = varTotalAmount + Convert.ToDecimal((grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdShiftDeductionInformation_Biometrics.Items[i][pconst_grdEarningInformation_Amount].Controls[0] as TextBox).Text);
                    //    }
                    //}
                    Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["Shift_Deduction_Amount"] = txtDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDeductionAmount.Text.Trim();
                }


                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                Session["Earning_Amount"] = null;
                Session["Deduction_Amount"] = null;
                Session["Shift_OT_Amount"] = null;
                Session["Shift_Deduction_Amount"] = null;
                Session["Commission_Amount"] = null;
                Session["Penalty_Amount"] = null;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "SendAndClose();", true);
                }
            }
        }
        protected void btnClose_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                //$$ Check Grid For Sufficient Row

                if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Earning_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEarningInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEarningInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEarningInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Deduction_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEarningInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShiftOTInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftOTInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdShiftOTInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }
                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShiftDeductionInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }


                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Commission_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty))
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Penalty_Information_Dataset"];

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEarningInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                        {
                            //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                            //{
                            //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                            {
                                ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics))
                {
                    //SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_OT_Bio_Metrics_Information_Dataset"];

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShiftOTInformation_Biometrics);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //}

                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    //{
                    //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                    //    {
                    //        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                    //        //{
                    //        //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //        //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftOTInformation, i, pconst_grdEarningInformation_Amount, false);
                    //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        //}
                    //        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                    //        {
                    //            ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftOTInformation, i, pconst_grdEarningInformation_Amount, false);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    }
                    //}

                }

                else if (Convert.ToByte(ViewState["OtherPaymentDeductionID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                {
                    //SQL_MyDataSet_Detail_Information = (DataSet)Session["PM_ACC_TEmployeePaymentReceipt_Shift_Deduction_Bio_Metrics_Information_Dataset"];

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()], pconst_grdEarningInformation_Select) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShiftDeductionInformation_Biometrics);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //}

                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count; i++)
                    //{
                    //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Select]) == true)
                    //    {
                    //        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) == 0)
                    //        //{
                    //        //    ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //        //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftDeductionInformation, i, pconst_grdEarningInformation_Amount, false);
                    //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        //}
                    //        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_Amount]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[i][pconst_grdEarningInformation_DueAmount]))
                    //        {
                    //            ajxmngr.Alert((Session["PM_ACC_TProcessEmployeeEarning_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdShiftDeductionInformation_Biometrics, i, pconst_grdEarningInformation_Amount, false);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    }
                    //}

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
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void txtOTAdjustedAmount_TextChanged(object sender, EventArgs e)
        {
            setOTDueAmount();

        }
        protected void txtDeductionAdjustedAmount_TextChanged(object sender, EventArgs e)
        {
            setDeductionDueAmount();
        }

        private void setOTDueAmount()
        {
            if (txtOTAdjustedAmount.Text != "")
            {
                txtOTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtOriginalOTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOriginalOTAmount.Text)) - Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOTAdjustedAmount.Text.Trim()))).ToString());
            }
        }
        private void setDeductionDueAmount()
        {
            if (txtDeductionAdjustedAmount.Text != "")
            {
                txtDeductionAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Convert.ToDecimal(txtOriginalDeductionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtOriginalDeductionAmount.Text)) - Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDeductionAdjustedAmount.Text.Trim()))).ToString());
            }
        }

        #endregion
    }
}
