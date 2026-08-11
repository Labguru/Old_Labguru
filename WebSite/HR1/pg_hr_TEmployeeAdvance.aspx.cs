using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using System.Globalization;

namespace DentaSoft.HR
{
    public partial class pg_hr_TEmployeeAdvance : System.Web.UI.Page
    {
        #region Varible_Declaration
        int pvarDataSet_RowCounter;
        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdEmployeeAdvance_Edit = "Edit";
        const string pconst_grdEmployeeAdvance_Delete = "Delete";
        const string pconst_grdEmployeeAdvance_AdvancedetailID = "AdvancedetailID";
        const string pconst_grdEmployeeAdvance_ReferenceID = "ReferenceID";
        const string pconst_grdEmployeeAdvance_RequestDate = "RequestDate#";
        const string pconst_grdEmployeeAdvance_IssueDate = "IssuingDate#";
        const string pconst_grdEmployeeAdvance_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeAdvance_EmployeeCode = "EmployeeCode#";
        const string pconst_grdEmployeeAdvance_Employee = "Employee";
        const string pconst_grdEmployeeAdvance_RequestAmount = "RequestAmount#";
        const string pconst_grdEmployeeAdvance_AdvanceAmount = "AdvanceAmount#";
        const string pconst_grdEmployeeAdvance_DeductingAmt = "DeductingAmt#";
        const string pconst_grdEmployeeAdvance_SalaryHeadID = "SalaryHead";
        const string pconst_grdEmployeeAdvance_SalaryHeadCode = "SalaryHeadCode#";
        const string pconst_grdEmployeeAdvance_BalanceAmt = "BalanceAmt";
        const string pconst_grdEmployeeAdvance_Reason = "Reason";
        const string pconst_grdEmployeeAdvance_AdvanceRequest = "AdvanceRequest";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";
        const string pconst_grdEmployeeAdvance_IsAdvanceProcessed = "IsAdvanceProcessed";
        const string pconst_grdEmployeeAdvance_AdvanceID = "AdvanceID";

        const byte pconstDataSet_Table_hr_TEmployeeAdvance = 0;
        const byte pconstDataSet_Table_PM_ACC_TEmployeePayment = 0;

        const int pconst_grdEmployeeAdvance_ColIndex_Update = 0;
        const int pconst_grdEmployeeAdvance_ColIndex_Delete = 1;
        const int pconst_grdEmployeeAdvance_ColIndex_AdvancedetailID = 2;
        const int pconst_grdEmployeeAdvance_ColIndex_ReferenceID = 3;
        const int pconst_grdEmployeeAdvance_ColIndex_RequestDate = 4;
        const int pconst_grdEmployeeAdvance_ColIndex_IssueDate = 5;
        const int pconst_grdEmployeeAdvance_ColIndex_EmployeeID = 6;
        const int pconst_grdEmployeeAdvance_ColIndex_EmployeeCode = 7;
        const int pconst_grdEmployeeAdvance_ColIndex_Employee = 8;
        const int pconst_grdEmployeeAdvance_ColIndex_RequestAmount = 9;
        const int pconst_grdEmployeeAdvance_ColIndex_AdvanceAmount = 10;
        const int pconst_grdEmployeeAdvance_ColIndex_DeductingAmt = 11;
        const int pconst_grdEmployeeAdvance_ColIndex_SalaryHeadId = 12;
        const int pconst_grdEmployeeAdvance_ColIndex_SalaryHeadCode = 13;
        const int pconst_grdEmployeeAdvance_ColIndex_BalanceAmt = 14;
        const int pconst_grdEmployeeAdvance_ColIndex_Reason = 15;
        const int pconst_grdEmployeeAdvance_ColIndex_AdvanceRequest = 16;
        const int pconst_grdEmployeeAdvance_ColIndex_CreatedByID = 17;
        const int pconst_grdEmployeeAdvance_ColIndex_CreationDate = 18;
        const int pconst_grdEmployeeAdvance_ColIndex_ModifyByID = 19;
        const int pconst_grdEmployeeAdvance_ColIndex_ModificationDate = 20;
        const int pconst_grdEmployeeAdvance_ColIndex_IsAdvanceProcessed = 21;
        const int pconst_grdEmployeeAdvance_ColIndex_AdvanceID = 22;
        WS_DentaSoft.WS_Account objWS_Account;
        #endregion

        protected void grdEmployeeAdvance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdEmployeeAdvance.DataSource = (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (ViewState["hr_TEmployeeAdvance_DataSet"] != null)
                {

                    lblRecordCount.Text = "";
                    txtVoucherNumber.Text = "";
                    DtpProcessDate.SelectedDate = null;
                    txtReferenceEntryNumber.Text = "";
                    DtpEntryDate.SelectedDate = null;
                    txtRemark.Text = "";
                    txtRecord.Text = "";
                    lblRecord.Text = "";
                    txtVoucherNumber.ReadOnly = false;
                    imgbtnProcessNumber.Enabled = true;
                    ViewState["ScreenInEditMode"] = false;
                    Session["HR_Process_Attendance_DataAdapter"] = null;
                    //cmbPaymentRoute.SelectedValue = "1";
                    //cmbPaymentMode.SelectedValue = "2";
                    //ViewState["cmbPaymentRoute"] = "1";
                    //ViewState["cmbPaymentMode"] = "2";
                    DtpEntryDate.Enabled = true;
                    cmbPaymentRoute.SelectedValue = "0";
                    cmbPaymentMode.SelectedValue = "0";
                    //ViewState["cmbPaymentRoute"] = "1";
                    //ViewState["cmbPaymentMode"] = "2";
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnAccountEffect.Visible = false;
                    txtCashCode.Text = "";
                    txtCashDescription.Text = "";
                    hdfCashID.Value = "";
                    txtBank.Text = "";
                    txtBankCode.Text = "";
                    hdfBankID.Value = "";
                    txtAmount.Text = "";
                    hdfCashID.Value = "";
                    lblMessage.Text = "";
                    txtInstrumentNumber.Text = "";
                    dtpInstrumentDate.SelectedDate = null;
                    dtpBankDate.SelectedDate = null;
                    ViewState["ScreenInEditMode"] = false;
                    lnkbtnViewErrorDetails.Visible = false;
                    (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                    grdEmployeeAdvance.Rebind();

                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode, txtCashCode.ID, imgbtnCashCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBankCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, txtVoucherNumber, txtVoucherNumber.ID, imgbtnProcessNumber.ID, "", 0, "");
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeAdvance);
                    ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdEmployeeAdvance.DataSource = SQL_MyDataSet_Detail_Information;
                    grdEmployeeAdvance.DataBind();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvVoucherNumber.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);
                    }
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    cmbPaymentMode.SelectedValue = "2";
                    ViewState["cmbPaymentMode"] = "2";
                    ViewState["cmbPaymentRoute"] = "1";
                    Set_Value_To_DateTime_Controls();
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtVoucherNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    lnkbtnViewErrorDetails.Visible = false;
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
        }

        private void SetPaymentModeControls(bool varSetFocus)
        {
            if (cmbPaymentMode.SelectedValue != "" && cmbPaymentMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
                {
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                    }
                }
                else
                {
                    if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                    {
                        lblInstrumentNumber.Font.Bold = false;
                        lblInstrumentDate.Font.Bold = false;
                        txtInstrumentNumber.Text = "";
                        dtpInstrumentDate.SelectedDate = null;
                        txtInstrumentNumber.ReadOnly = true;
                        dtpInstrumentDate.Enabled = false;
                        lblCashCode.Font.Bold = false;
                        txtCashCode.ReadOnly = true;
                        imgbtnCashCode.Enabled = false;
                        txtCashCode.Text = "";
                        txtCashDescription.Text = "";
                        hdfCashID.Value = "";

                    }
                    else
                    {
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                }
            }
        }
        protected void cmbPaymentRouteheader_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BankInfoCommonErrorMsg() == true)
            {
                cmbPaymentRoute.SelectedValue = Convert.ToString(ViewState["cmbPaymentRoute"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                return;
            }
            else
            {
                ViewState["cmbPaymentRoute"] = cmbPaymentRoute.SelectedValue;
            }

            cmbPaymentMode.Items.Clear();
            dtpInstrumentDate.SelectedDate = null;
            paymentMode();
            SetPaymentModeControls(true);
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
            if (BankInfoCommonErrorMsg() == true)
            {
                cmbPaymentMode.SelectedValue = Convert.ToString(ViewState["cmbPaymentMode"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                return;
            }
            else
            {
                ViewState["cmbPaymentMode"] = cmbPaymentMode.SelectedValue;
            }

            SetPaymentModeControls(true);
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, dtpInstrumentDate.ID, dtpInstrumentDate.ID, true);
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
            if (BankInfoCommonErrorMsg() == true)
            {
                txtBankCode.Text = Convert.ToString(ViewState["txtBankCode"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                return;
            }
            else
            {
                ViewState["txtBankCode"] = txtBankCode.Text;
            }

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);
            hdfBankID.Value = My_DataRow["ID"].ToString();
            txtBankCode.Text = My_DataRow["Code"].ToString();
            txtBank.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                if (Convert.ToByte(cmbPaymentMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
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
            if (BankInfoCommonErrorMsg() == true)
            {
                txtCashCode.Text = Convert.ToString(ViewState["txtCashCode"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                return;
            }
            else
            {
                ViewState["txtCashCode"] = txtCashCode.Text;
            }

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCashCode.ID, out My_DataRow,
            0, txtCashCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

            hdfCashID.Value = My_DataRow["ID"].ToString();
            txtCashCode.Text = My_DataRow["Code"].ToString();
            txtCashDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeDetail(int varEmployeeID, DateTime varFromDate, DateTime varToDate, int varAuthorize, decimal varMaxAmount, decimal varMinAmount, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_EmployeeDetail(varEmployeeID, varFromDate, varToDate, varAuthorize, varMaxAmount, varMinAmount);

                    ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["hr_TEmployeeAdvance_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(6);

            dt = (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "EmployeeAdvance";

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

        protected void lnkbtnviewDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";
            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varImpressionNo = item["ImpressionNo"].Text;
            varJobEntryReferenceID = Convert.ToInt32(item["ReferenceID"].Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varImpressionNo + "')", true);
        }

        protected void lnkbtnviewJobDetail_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["ImpressionNo"].Text;

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "')", true);
        }

        protected void grdEmployeeAdvance_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdEmployeeAdvance_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalaryHeadCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);// ""


                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAdvanceAmount_TextChanged);
                //RadNumericTextBox txtBox = (RadNumericTextBox)((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0]);
                //txtBox.Enabled = true;
                //txtBox.Attributes.Add("onChange", "oncheckedChaned();");
            }

            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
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

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (DataSet_Row[pconst_grdEmployeeAdvance_AdvancedetailID].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdEmployeeAdvance_IsAdvanceProcessed] = "False";
                        //DataSet_Row[pconst_grdEmployeeAdvance_StatusID] = "0";
                    }
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                                {
                                    DataSet_Row[pconst_grdEmployeeAdvance_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows.Add(DataSet_Row);
                                }

                                ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                                {
                                    DataSet_Row[pconst_grdEmployeeAdvance_Edit] = true;
                                }
                                ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeAdvance.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete].ToString()));
                        ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }
            }
            catch
            {
                e.Canceled = true;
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
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_RequestDate)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_RequestDate);
                    ajxmngr.Alert("Please provide Request Date");//                    
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_EmployeeCode)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_EmployeeCode);
                    ajxmngr.Alert("Please provide Employee Code.");
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_IssueDate)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_IssueDate);
                    ajxmngr.Alert("Please provide Issue Date.");
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_RequestAmount)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_RequestAmount);
                    ajxmngr.Alert("Please provide Request Amount.");
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_AdvanceAmount)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_AdvanceAmount);
                    ajxmngr.Alert("Please provide Advance Amount.");
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_DeductingAmt)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_DeductingAmt);
                    ajxmngr.Alert("Please provide Deducting Amount");// 
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_SalaryHeadCode)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_SalaryHeadCode);
                    ajxmngr.Alert("Please provide Salary Head.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void grdEmployeeAdvance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeAdvance, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeAdvance);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEmployeeAdvance_BalanceAmt].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_BalanceAmt].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                int varAdvanceID = Convert.ToInt32((item[pconst_grdEmployeeAdvance_AdvancedetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_AdvancedetailID].Controls[0] as RadNumericTextBox).Text);

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeAdvance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeAdvance_RequestDate].Controls[0] as RadDatePicker), (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                if ((item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }


                if (Convert.ToBoolean((item[pconst_grdEmployeeAdvance_IsAdvanceProcessed].Controls[0] as TextBox).Text.ToString()) == true)
                // || Convert.ToInt32((item[pconst_grdEmployeeAdvance_StatusID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdEmployeeAdvance_StatusID].Controls[0] as RadNumericTextBox).Text.ToString()) == 2
                {
                    (item[pconst_grdEmployeeAdvance_RequestDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_RequestAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox).ReadOnly = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox));
                }


                if (Convert.ToBoolean((item[pconst_grdEmployeeAdvance_IsAdvanceProcessed].Controls[0] as TextBox).Text.ToString()) == true
                    //||Convert.ToInt32((item[pconst_grdEmployeeAdvance_StatusID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdEmployeeAdvance_StatusID].Controls[0] as RadNumericTextBox).Text.ToString()) == 2
                    && Convert.ToDecimal((item[pconst_grdEmployeeAdvance_BalanceAmt].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    (item[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
            }
        }

        protected void grdEmployeeAdvance_ItemCommand(object source, GridCommandEventArgs e)
        {

            if ((e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((Convert.ToBoolean(grdEmployeeAdvance.Items[e.Item.ItemIndex][pconst_grdEmployeeAdvance_IsAdvanceProcessed].Text) == true && (grdEmployeeAdvance.Items[e.Item.ItemIndex][pconst_grdEmployeeAdvance_IsAdvanceProcessed].Text != pconst_grdBlankSpace)
                         && (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Delete Not Allowed.");
                    return;
                }
            }

            hdfSoftwareSubComponentID.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdEmployeeAdvance.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdEmployeeAdvance.EditItems.Count != 0) || (grdEmployeeAdvance.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdEmployeeAdvance.Rebind();
                    }
                }
            }
        }

        protected void grdEmployeeAdvance_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeAdvance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeAdvance, (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_TEmployeeAdvance], pconst_grdEmployeeAdvance_Edit, pconst_grdEmployeeAdvance_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }


        protected void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_EmployeeCode.ToString()), out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                                                                            // 1, 0, 0
                );

            (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {
                //Start...               
                //int varEmpID = Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                //DateTime varIssueDate = Convert.ToDateTime((varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate);
                //bool varIsExist;
                //WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                //if ((varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                //{
                //    (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker));
                //    ajxmngr.Alert("Please provide IssueDate");
                //}
                //else
                {
                    //string ErrorMsg = "";
                    //varIsExist = new BL_Common.Form_Common_Method().IsBalanceAmountExist(varEmpID, varIssueDate, 1, out ErrorMsg);
                    //if (ErrorMsg == "")
                    //{
                    //    if (varIsExist == true)
                    //    {
                    //        string varEmpCode = (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text;
                    //        (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    //        (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                    //        (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                    //        ajxmngr.Alert("Cannot be issued advance amount until previous advance amount get cleared for '" + varEmpCode + "'");
                    //    }
                    //    else
                    //    {
                            int varSalaryHeadId;
                            string varSalaryHeadCode;
                            bool varIsTransactionExist;

                            BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);
                            if (varIsTransactionExist == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Advance' form.");
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                                (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_RequestAmount].Controls[0] as RadNumericTextBox));
                            }

                            //if (varIsTransactionExist == true)
                            //{
                            //    decimal varEligibilityAdvAmt = objWS_HR.Get_EligibilityAdvanceAmount(varEmpID, varIssueDate);
                            //    (varGridEditableItem[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varEligibilityAdvAmt);
                            //}
                    //    }
                    //}
                    //else
                    //{
                    //(varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    //(varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                    //    ajxmngr.Alert(ErrorMsg);
                    //}



                }
                //End... 
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeAdvance.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox);
                                                        //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeBankName].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_RequestAmount].Controls[0] as RadNumericTextBox));

                                                            //Start...               
                                                            //int varEmpID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                                                            //DateTime varIssueDate = Convert.ToDateTime(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate);
                                                            //bool varIsExist;
                                                            //WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                                                            //if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                                                            //{
                                                            //    ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                                                            //    ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                                                            //    ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                                                            //    //((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeBankName].Controls[0] as TextBox).Text = "";
                                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker));
                                                            //    ajxmngr.Alert("Please provide IssueDate");
                                                            //}
                                                            //else
                                                            //{
                                                            //    string ErrorMsg = "";
                                                            //    varIsExist = new BL_Common.Form_Common_Method().IsBalanceAmountExist(varEmpID, varIssueDate, 1, out ErrorMsg);
                                                            //    if (ErrorMsg == "")
                                                            //    {
                                                            //        if (varIsExist == true)
                                                            //        {
                                                            //            string varEmpCode = ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text;
                                                            //            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                                                            //            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                                                            //            ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                                                            //            //((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeBankName].Controls[0] as TextBox).Text = "";
                                                            //            //ajxmngr.Alert("Cannot be issued advance amount more than once in a monthly for '" + varEmpCode + "'");                       
                                                            //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                                            //            ajxmngr.Alert("Cannot be issued advance amount until previous advance amount get cleared for '" + varEmpCode + "'");
                                                            //        }
                                                            //        else
                                                            //        {
                                                                            int varSalaryHeadId;
                                                                            string varSalaryHeadCode;
                                                                            bool varIsTransactionExist;

                                                                            BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);
                                                                            if (varIsTransactionExist == false)
                                                                            {
                                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                                                                ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Advance' form.");
                                                                            }
                                                                            else
                                                                            {
                                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_RequestAmount].Controls[0] as RadNumericTextBox));
                                                                            }

                                                            //            //    if (varIsTransactionExist == true)
                                                            //            //    {
                                                            //            //        decimal varEligibilityAdvAmt = objWS_HR.Get_EligibilityAdvanceAmount(varEmpID, varIssueDate);
                                                            //            //        ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varEligibilityAdvAmt);
                                                            //            //    }
                                                            //        }
                                                            //    }
                                                            //    else
                                                            //    {
                                                            //        ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                                                            //        ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                                                            //        ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                                            //        ajxmngr.Alert(ErrorMsg);

                                                            //    }

                                                            //}
                                                        }
                                                    }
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtVoucherNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtVoucherNumber);
                                                varControlArrayList.Add(DtpProcessDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (txtVoucherNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(null, null);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                                                }
                                            }
                                        }
                                        break;
                                    //Start... 
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_SalaryHeadCode.Replace("#", ""))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }
                                        //End... 
                                        Session["grdEmployeeAdvance_Row"] = null;
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_EmployeeCode.Remove(pconst_grdEmployeeAdvance_EmployeeCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox), e);
                }

                else if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_SalaryHeadCode.Remove(pconst_grdEmployeeAdvance_SalaryHeadCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                {
                    txtgrdSalaryHeadCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox), e);
                }
                txtAdvanceAmount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox), e);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string varTransactionNumber = "";
            int varProcessAttendanceID, varProcessAttendanceReferenceID = 0;

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["hr_TEmployeeAdvance_header"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varID = objWS_HR.Hr_TEmployeeAdvance_Update_Information((int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["AdvanceID"],
                                 (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"], objLogin_Information.LoginUserID,
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                                txtReferenceEntryNumber.Text,
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),
                                txtRemark.Text.Trim(),
                                Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                                Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),

                                Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                                txtInstrumentNumber.Text.Trim(), Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                                Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),

                                (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet), Convert.ToString(((DataSet)ViewState["hr_TEmployeeAdvance_DataSet"]).DataSetName),
                                Convert.ToString(((DataSet)ViewState["hr_TEmployeeAdvance_DataSet"]).Tables[0].TableName));


                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varID == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varID == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                        else
                        {
                            varID = objWS_HR.Hr_TEmployeeAdvance_Save_Information(objLogin_Information.LoginUserID, txtVoucherNumber.Text,
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                                txtReferenceEntryNumber.Text,
                                Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpEntryDate.SelectedDate.ToString())),
                                txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"],
                                Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                                Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                                Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                                Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                txtInstrumentNumber.Text.Trim(), Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))), Convert.ToDecimal(txtAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text.Trim())),
                                (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet), Convert.ToString(((DataSet)ViewState["hr_TEmployeeAdvance_DataSet"]).DataSetName),
                                Convert.ToString(((DataSet)ViewState["hr_TEmployeeAdvance_DataSet"]).Tables[0].TableName), out varTransactionNumber, out varProcessAttendanceID, out varProcessAttendanceReferenceID);

                            if (varID == 0)
                            {
                                btnClear_Click(null, null);
                                ajxmngr.Alert("Record Save successfully.");
                                lblMessage.Text = ("Record inserted successfully with code : " + varTransactionNumber);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);

                            }
                            else
                            {
                                if (varID == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                            }
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
            decimal varNetPaymentReceipt = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_Delete]) == false)
                    {
                        varNetPaymentReceipt = varNetPaymentReceipt + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"]);
                    }
                }
                txtAmount.Text = (varNetPaymentReceipt).ToString();
                if (cmbPaymentRoute.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentRoute);
                    ajxmngr.Alert("Please Select Payment Route");

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentMode.SelectedValue == "0")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPaymentMode);
                    ajxmngr.Alert("Please Select Payment Mode");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentRoute.SelectedValue == "2" && txtCashCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCashCode);
                    ajxmngr.Alert("Please Provide Cash Detail");

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentRoute.SelectedValue == "1" && txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    ajxmngr.Alert("Please Provide Bank Detail");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque)) || cmbPaymentMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque)))
                {
                    if (txtBankCode.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);

                        ajxmngr.Alert("Please Provide Bank Detail");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (txtInstrumentNumber.Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);

                        ajxmngr.Alert("Please Provide Instrument Number");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (dtpInstrumentDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);

                        ajxmngr.Alert("Please Provide Instrument Date");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (cmbPaymentMode.SelectedValue == "3" && txtInstrumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);

                    ajxmngr.Alert("Please Provide Instrument Number");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbPaymentMode.SelectedValue == "3" && dtpInstrumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);

                    ajxmngr.Alert("Please Provide Instrument Date");
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((grdEmployeeAdvance.EditItems.Count != 0) || (grdEmployeeAdvance.MasterTableView.IsItemInserted == true))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_TEmployeeAdvance], pconst_grdEmployeeAdvance_AdvancedetailID, pconst_grdEmployeeAdvance_Delete, false) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdEmployeeAdvance, (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdEmployeeAdvance_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeAdvance_ColIndex_RequestDate, pconst_grdEmployeeAdvance_ColIndex_IssueDate, pconst_grdEmployeeAdvance_ColIndex_EmployeeID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                decimal varAllColGrdAmount = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_Delete]) == false)
                    {
                        varAllColGrdAmount = varAllColGrdAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"]);
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_Delete]) == false)
                    {

                        //if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDate"])) > (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingDate"])))
                        //{
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        //    ajxmngr.Alert("Request Date cannot be greater than Issue Date.");
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                        //byte varCheckAmount = objWS_HR.Check_AdvanceAmount(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"]));
                        //if (varCheckAmount == 1)
                        //{
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_AdvanceAmount, true);
                        //    ajxmngr.Alert("Gross Salary not provided for Employee Code : " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"]));
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //if (varCheckAmount == 2)
                        //{
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_AdvanceAmount, true);
                        //    ajxmngr.Alert("Advance Amount Cannot be greater than Gross Salary for Employee Code : " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"]));
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}


                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAdvanceProcessed"]) == true && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmt"]) != 0)
                        //{
                        //    if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"])) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmt"])))
                        //    {
                        //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_DeductingAmt, true);
                        //        ajxmngr.Alert("Deducting Amount cannot be greater than Balance Amount.");
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                        //else
                        //{
                        //    if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"])) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"])))
                        //    {
                        //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_DeductingAmt, true);
                        //        ajxmngr.Alert("Deducting Amount cannot be greater than Advance Amount.");
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString())), objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                                    Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingDate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingDate"].ToString())),
                                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                    0
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_EmployeeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        //Start...               
                        int varEmpID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString());
                        DateTime varIssueDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingDate"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingDate"].ToString());

                        //WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                        //decimal varEligibilityAdvAmt = objWS_HR.Get_EligibilityAdvanceAmount(varEmpID, varIssueDate);
                       // Convert.ToString(varEligibilityAdvAmt);
                        //End... 

                        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"].ToString())) > varEligibilityAdvAmt)
                        //{
                        //    ajxmngr.Alert("Transfer Amount cannot be greater than :" + varEligibilityAdvAmt.ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_AdvanceAmount);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        DateTime varLastProcessedDate;
                        string varErrorMsg = "";

                        varLastProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(varEmpID, out varErrorMsg);

                        //if (varErrorMsg == "")
                        //{
                        //    if ((Convert.ToInt32(varIssueDate.Month) < Convert.ToInt32(varLastProcessedDate.Month)) && (Convert.ToInt32(varIssueDate.Year) < Convert.ToInt32(varLastProcessedDate.Year)))
                        //    {
                        //        ajxmngr.Alert("Issue Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                        //        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_IssueDate);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                        //else
                        //{
                        //    ajxmngr.Alert(varErrorMsg);
                        //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_IssueDate);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}


                        objWS_Account = new WS_DentaSoft.WS_Account();

                        int varReturnValue = 0;

                        objWS_Account = new WS_DentaSoft.WS_Account();
                        varReturnValue = objWS_Account.hr_TEmployeeAdvance_Loan_SavingValidations(
                            Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),

                            //Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_BankID]),
                            //Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_CashID]),
                            Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                            Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                            objLogin_Information.LoginOrganizationUnitID, 0,
                            //Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()),
                            objLogin_Information.LoginCompanyID,
                            //Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString()),
                            objLogin_Information.LoginReferenceID,
                            Convert.ToByte(objLogin_Information.LocalCurrencyID),
                            Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, DtpProcessDate.SelectedDate.ToString())),
                          0
);
                        //Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString() == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString()))));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                {

                                    ajxmngr.Alert("System Will Not Allow To Save As Bank/Cash Account Is Not Defined Or It Is Not Available In Login Company");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }


                //int varReturnValue1 = 0;
                //varReturnValue1 = objWS_Account.Hr_TEmployeeAdvanceSavingValidations_Reverse(Convert.ToInt32(ViewState["AdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]));
                //if (varReturnValue1 != 0)
                //{
                //    ajxmngr.Alert("System Will Not Allow To Update/Delete Record As Reference Found For Ref Doc");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void txtgrdSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), true, true, pconst_grdEmployeeAdvance_SalaryHeadCode, out My_DataRow);

            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox));
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
            }

        }

        protected void lbl_ViewDocument_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAdvanceID;
            string varEmpCode, varEmpDesc;
            varAdvanceID = Convert.ToInt32((item[pconst_grdEmployeeAdvance_AdvancedetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_AdvancedetailID].Controls[0] as RadNumericTextBox).Text);
            if (varAdvanceID == 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                ajxmngr.Alert("Please save record first.");
                return;
            }
            varEmpCode = Convert.ToString((item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text);
            varEmpDesc = Convert.ToString((item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text);

            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);

            Page page = HttpContext.Current.CurrentHandler as Page;
            //"Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')"
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_PP_TDocuments(" + Convert.ToInt32(varAdvanceID) + " ,'" + varEmpCode.Trim().Replace("'", "\\'") + "','" + varEmpDesc.Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString("pg_hr_TEmployeeAdvance") + "','" + Convert.ToString(Guid.NewGuid()) + "')", true);

        }

        protected void lnkbtnDeductionDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int employeeID = 0;

            employeeID = Convert.ToInt32((item[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            DateTime dtIssueDate = new DateTime();
            dtIssueDate = Convert.ToDateTime((item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate);


            DataSet SearchResult = new DataSet();

            lblDetails.Text = "Deduction Details  From " + dtIssueDate.ToString("MMM") + "," + dtIssueDate.Year + " for " + (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text + " - Advance Amount: " + Convert.ToString(Math.Round(Convert.ToDecimal((item[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text), 2));
            objWS_HR.View_EmployeeAdvance_DeductionDetails(
                    employeeID,
                    dtIssueDate,
                    out SearchResult);

            grdDeductionDetails.DataSource = SearchResult.Tables[0];
            grdDeductionDetails.DataBind();
            tltDeductionDetails.Show();
        }

        private bool BankInfoCommonErrorMsg()
        {
            bool varIsrowEdit = false;
            if ((grdEmployeeAdvance.EditItems.Count != 0) || (grdEmployeeAdvance.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert("Cannot be Change when Row in edit mode.");
                varIsrowEdit = true;
            }

            return varIsrowEdit;
        }

        protected void txtInstrumentNumber_TextChanged(object sender, EventArgs e)
        {

            if (BankInfoCommonErrorMsg() == true)
            {
                txtInstrumentNumber.Text = Convert.ToString(ViewState["txtInstrumentNumber"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInstrumentNumber);
                return;
            }
            else
            {
                ViewState["txtInstrumentNumber"] = txtInstrumentNumber.Text;
            }
        }

        protected void dtpInstrumentDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {

            if (BankInfoCommonErrorMsg() == true)
            {
                dtpInstrumentDate.SelectedDate = Convert.ToDateTime(ViewState["dtpInstrumentDate"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInstrumentDate);
                return;
            }
            else
            {
                ViewState["dtpInstrumentDate"] = dtpInstrumentDate.SelectedDate;
            }
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //varID = objWS_HR.Hr_TEmployeeAdvance_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet), true);
                        //if (varID == 0)
                        //{
                        //    Set_Grid_Value_From_DataSet_EmployeeAdvance(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        //   Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true);
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        //    ajxmngr.Alert("Record Saved Successfully");
                        //}
                        //else
                        //{
                        //    ajxmngr.Alert("Failed !");
                        //}
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }
        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }
        #endregion

        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["hr_TEmployeeAdvance_header"] == null ? null : (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }

        }
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion
        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        #region Set_Control_Value_From_DataSet
        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["AdvanceID"] = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["AdvanceID"].ToString();
                ViewState["ReferenceID"] = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                txtVoucherNumber.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                DtpProcessDate.SelectedDate = Convert.ToDateTime((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                txtReferenceEntryNumber.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                DtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemark.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbPaymentRoute.SelectedValue = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentRoute"].ToString();
                cmbPaymentMode.SelectedValue = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentTypeID"].ToString();
                hdfBankID.Value = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                txtBankCode.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                txtBank.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                hdfCashID.Value = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                txtCashCode.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                txtCashDescription.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();

                dtpOperationalDate.Value = Convert.ToDateTime((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();

                txtInstrumentNumber.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"].ToString();
                //cmbPaymentRouteheader_SelectedIndexChanged(null, null);

                if ((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"].ToString() == "")
                {
                    dtpInstrumentDate.SelectedDate = null;
                }
                else
                {
                    dtpInstrumentDate.SelectedDate = Convert.ToDateTime((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"]);
                }
                txtAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"].ToString());
                if ((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"].ToString() == "")
                {
                    dtpBankDate.SelectedDate = null;
                }
                else
                {
                    dtpBankDate.SelectedDate = Convert.ToDateTime((ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"]);
                }
                if (dtpBankDate.SelectedDate != null)
                {
                    DtpProcessDate.Enabled = false;
                }
                else
                {
                    DtpProcessDate.Enabled = true;
                }
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                txtVoucherNumber.ReadOnly = true;
                imgbtnProcessNumber.Enabled = false;
                ViewState["RecordToBeDeleted"] = false;
                btnAccountEffect.Visible = true;

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["hr_TEmployeeAdvance_header"] as DataSet).Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt)] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varProcessEmployeePaymentReceiptID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varProcessEmployeePaymentReceiptID, varReferenceID, varFromPageLoad, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);

                    grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    grdEmployeeAdvance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        # region Update_Into_DataSet
        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["hr_TEmployeeAdvance_header"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                // *** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtVoucherNumber.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpProcessDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, DtpEntryDate.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["Amount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAmount.Text.Trim());
                if (dtpInstrumentDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()));
                }
                if (dtpBankDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpBankDate.SelectedDate.ToString()));
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtBankCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtBank.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtCashCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtCashDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentTypeID"] = Convert.ToByte(cmbPaymentMode.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["InstrumentNumber"] = txtInstrumentNumber.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentRoute"] = cmbPaymentRoute.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["PaymentTypeID"] = cmbPaymentMode.SelectedValue;

                Sql_MyDataSet.AcceptChanges();
                ViewState["hr_TEmployeeAdvance_header"] = Sql_MyDataSet;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int VarAdvanceID, int varReferenceID, bool varFromPageLoad, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeAdvance);
                    ViewState["hr_TEmployeeAdvance_DataSet"] = Sql_MyDataSet.Copy();
                    ViewState["Hr_TProcess_Attendance_DataSet_Original"] = Sql_MyDataSet.Copy();
                }

                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    returnVal = objWS_HR.Search_TEmployeeAdvance(VarAdvanceID, varReferenceID, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["hr_TEmployeeAdvance_DataSet"] = Sql_MyDataSet;
                    grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    grdEmployeeAdvance.DataBind();
                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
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
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
            string varReturnValue = "";
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAdvanceProcessed"]) == true)
                {
                    ajxmngr.Alert("Delete Not Allowed.");
                    return;
                }
            }
            WS_DentaSoft.WS_Account objWS_Account;
            objWS_Account = new WS_DentaSoft.WS_Account();
            varReturnValue = objWS_Account.Hr_TEmployeeAdvanceSavingValidations_Reverse(Convert.ToInt32(ViewState["AdvanceID"]), Convert.ToInt32(ViewState["ReferenceID"]));
            if (varReturnValue != "")
            {
                ajxmngr.Alert(varReturnValue);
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
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["hr_TEmployeeAdvance_header"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count;
                    int varDeletedProcessAttendanceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["AdvanceID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.Delete_TEmployeeAdvance(varDeletedProcessAttendanceID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["hr_TEmployeeAdvance_header"] = Sql_MyDataSet;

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
                catch (Exception)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }

            }
        }
        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;

            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }

            return varReturnVal;
        }

        #endregion
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Header = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.Search_TEmployeeAdvance_Header(txtVoucherNumber.Text, "", objLogin_Information.NullDate, objLogin_Information.NullDate,
                                    0, 0, 0, 0,
                                    "", objLogin_Information.NullDate,
                                    out Sql_MyDataSet_Header, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;

                }

                else
                {
                    SearchResult = objWS_HR.Search_TEmployeeAdvance_Header(txtVoucherNumber.Text, txtReferenceEntryNumber.Text, Convert.ToDateTime(DtpProcessDate.SelectedDate == null ? objLogin_Information.NullDate : DtpProcessDate.SelectedDate), Convert.ToDateTime(DtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : DtpEntryDate.SelectedDate),
                               Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),

                               Convert.ToByte(cmbPaymentRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentRoute.SelectedValue),
                               Convert.ToByte(cmbPaymentMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentMode.SelectedValue),
                               txtInstrumentNumber.Text.Trim(), Convert.ToDateTime(dtpInstrumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpInstrumentDate.SelectedDate.ToString()))),
                               out Sql_MyDataSet_Header, out SQL_MyDataAdapter);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["hr_TEmployeeAdvance_header"] = Sql_MyDataSet_Header;
                    Session["Hr_TProcess_Attendance_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    

                    lblMessage.Text = Sql_MyDataSet_Header.Tables[pconstDataSet_Table_PM_ACC_TEmployeePayment].Rows.Count.ToString() + " " + "Record(s) found.";

                }

                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        protected void imgbtnProcessNumber_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, txtVoucherNumber.Text.Trim(), true, true, txtVoucherNumber.ID, out My_DataRow, 0, 0, objLogin_Information.LoginReferenceID, 0, 0, txtVoucherNumber.Text.Trim(), 0, 0, 0, 0, "", objLogin_Information.NullDate);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtVoucherNumber.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(null, null);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVoucherNumber);

            }
            ViewState["ImageButtonClicked"] = false;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Hr_TProcess_Attendance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[0].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["hr_TEmployeeAdvance_header"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[0].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        //cmbPaymentRoute.SelectedValue = "1";
                        //cmbPaymentMode.SelectedValue = "2";
                        //ViewState["cmbPaymentRoute"] = "1";
                        //ViewState["cmbPaymentMode"] = "2";

                        ViewState["cmbPaymentRoute"] = cmbPaymentRoute.SelectedValue;
                        ViewState["cmbPaymentMode"] = cmbPaymentMode.SelectedValue;
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    DtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    DtpProcessDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    cmbPaymentRoute.SelectedValue = "1";
                    cmbPaymentMode.SelectedValue = "2";
                    ViewState["cmbPaymentRoute"] = "1";
                    ViewState["cmbPaymentMode"] = "2";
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
                SQL_MyDataAdapter = null;
            }
        }


        protected void btnAdvanceRequest_Click(object sender, EventArgs e)
        {
            try
            {

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();
                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_EmployeeAdvance_Portal(0);
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {
                    grdAdvanceRequestMobileApp.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAdvanceRequestMobileApp.DataBind();
                    tltpAdvanceRequest.Visible = true;
                    tltpAdvanceRequest.Show();
                }
                else
                {
                    ajxmngr.Alert("Nothing to Display");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_HR = null;
            }
        }


        protected void lnkbtnAdvanceRequest_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                int varEmployeeID = Convert.ToInt32((item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_EmployeeID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_EmployeeID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                if (varEmployeeID == 0)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                    return;
                }
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();
                SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_EmployeeAdvance_Portal(varEmployeeID);
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {
                    grdAddressInformation.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAddressInformation.DataBind();
                    tltpDataOffice.Visible = true;
                    tltpDataOffice.Show();
                }
                else
                {
                    ajxmngr.Alert("Nothing to Display");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_HR = null;
            }
        }


        protected void txtAdvanceAmount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                (varGridEditableItem[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).Text;
            }

            if ((varGridEditableItem[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox));
            }
        }

        //Start...Srinivas
        protected void btnAttached_Click(object sender, EventArgs e)
        {

            objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "EmployeeAdvanceDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "EmployeeAdvanceDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_HR.HR_TEmployeeAdvance_Import_Information(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                  Convert.ToInt32(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance),
                                  objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginCompanyID,
                                  objLogin_Information.LoginUserID

                               );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["hr_TEmployeeAdvance_DataSet"] = ds_result;
                            ViewState["hr_TEmployeeAdvance_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                            //BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                            grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                            grdEmployeeAdvance.DataBind();

                            ViewState["HR_TEmployeeAdvance_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            //grdEmployeeAdvance.MasterTableView.GetColumn("Edit").Display = false;
                            //GridItem cmdItem = grdEmployeeAdvance.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                            //cmdItem.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["hr_TEmployeeAdvance_DataSet"] = ds_result;
                            ViewState["hr_TEmployeeAdvance_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                            // BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeAdvance_Edit, pconst_grdEmployeeAdvance_Delete, pconst_grdEmployeeAdvance_SerialNo);
                            grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                            grdEmployeeAdvance.DataBind();

                            ViewState["HR_TEmployeeAdvance_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["hr_TEmployeeAdvance_DataSet"] = ds_result;
                        ViewState["hr_TEmployeeAdvance_DataSet_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                        // BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeAdvance_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                        grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                        grdEmployeeAdvance.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["HR_TEmployeeAdvance_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["HR_TEmployeeAdvance_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }


                    }

                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
            //  objWS_MaterialManagement.Dispose();
            //objWS_Admin.Dispose();
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["HR_TEmployeeAdvance_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }


        protected void btnAccountEffect_Click(object sender, EventArgs e)//07-05-2018 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, txtVoucherNumber.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                //grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];

                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1, costCenterCredit, costCenterDebit;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 0)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 0)).ToString();
                ////if (table1.Rows.Count != 0)
                ////{
                ////    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                ////    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                ////    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                ////    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                ////}
                grdAccountEffect.DataBind();
                //grdCostCenterEffect.DataBind();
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

            if (DtpProcessDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup), Convert.ToInt32(objLogin_Information.LoginUserID), DtpProcessDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                //btnSave_Top.Enabled = false;
                DtpProcessDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = true;//Convert.ToBoolean((Session["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                                           //btnSave_Top.Enabled = Convert.ToBoolean((Session["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((Session["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, DtpProcessDate);
                }
            }
        }
    }
}