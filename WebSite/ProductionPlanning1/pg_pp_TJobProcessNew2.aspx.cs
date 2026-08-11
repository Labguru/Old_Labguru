using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics;
using System.Web.Services;
using System.Collections.Generic;
using System.Reflection;
//using System.Data;


namespace DentaSoft
{
    public partial class pg_pp_TJobProcessNew2 : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #region Varibles_Declaration
        //int count = 0;
        const string pconst_grdJobProcessInformation_RowID = "RowID";
        const string pconst_grdJobProcessInformation_Edit = "Edit";
        const string pconst_grdJobProcessInformation_Delete = "Delete";
        const string pconst_grdJobProcessInformation_JobProcessDetailID = "JobProcessDetailID";
        const string pconst_grdJobProcessInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJobProcessInformation_JobProcessID = "JobProcessID";
        const string pconst_grdJobProcessInformation_JobEntryID = "JobEntryID";
        const string pconst_grdJobProcessInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobProcessInformation_JobEntryNo = "JobEntryNo";
        const string pconst_grdJobProcessInformation_ProductID = "ProductID";
        const string pconst_grdJobProcessInformation_ProductCode = "ProductCode";
        const string pconst_grdJobProcessInformation_Product = "Product";
        const string pconst_grdJobProcessInformation_JobDesignID = "JobDesignID";
        const string pconst_grdJobProcessInformation_JobDesignCode = "JobDesignCode";
        const string pconst_grdJobProcessInformation_JobDesign = "JobDesign";
        const string pconst_grdJobProcessInformation_EmployeeID = "EmployeeID";
        const string pconst_grdJobProcessInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdJobProcessInformation_Employee = "Employee";
        const string pconst_grdJobProcessInformation_Unit = "Units";
        const string pconst_grdJobProcessInformation_IsLast = "IsLast";
        const string pconst_grdJobProcessInformation_GivenTime = "GivenTime";
        const string pconst_grdJobProcessInformation_ReciveTime = "ReciveTime";
        const string pconst_grdJobProcessInformation_Rework1GivenTime = "Rework1GivenTime";
        const string pconst_grdJobProcessInformation_Rework1ReciveTime = "Rework1ReciveTime";
        const string pconst_grdJobProcessInformation_Rework2GivenTime = "Rework2GivenTime";
        const string pconst_grdJobProcessInformation_Rework2ReciveTime = "Rework2ReciveTime";
        const string pconst_grdJobProcessInformation_Rework3GivenTime = "Rework3GivenTime";
        const string pconst_grdJobProcessInformation_Rework3ReciveTime = "Rework3ReciveTime";
        const string pconst_grdJobProcessInformation_Rework4GivenTime = "Rework4GivenTime";
        const string pconst_grdJobProcessInformation_Rework4ReciveTime = "Rework4ReciveTime";
        const string pconst_grdJobProcessInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdJobProcessInformation_ProcessPlanCode = "ProcessPlanCode";
        const string pconst_grdJobProcessInformation_ProcessPlan = "ProcessPlan";
        const string pconst_grdJobProcessInformation_IssuedReceievedTypeID = "IssuedReceivedTypeID";
        const string pconst_grdJobProcessInformation_ProcessTimeID = "ProcessTimeID";
        const string pconst_grdJobProcessInformation_RequiredDesignWise = "RequiredDesignWise";
        const string pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID = "LastProcessDoneByEmployeeID";
        const string pconst_grdJobProcessInformation_IsRecordToBeSaved = "IsRecordToBeSaved";
        const string pconst_grdJobProcessInformation_Comments = "Comments";
        const string pconst_grdJobProcessInformation_Comments1 = "Comments1";
        const string pconst_grdJobProcessInformation_Createdby = "Createdby";
        const string pconst_grdJobProcessInformation_CreationDate = "CreationDate";
        const string pconst_grdJobProcessInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJobProcessInformation_ModificationDate = "ModificationDate";

        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";

        const string pconst_Is_Process_Fixed = "Is_Process_Fixed";
        const string pconst_ProcessID = "ProcessID";
        const string pconst_ProcessCode = "ProcessCode";
        const string pconst_Process = "Process";

        const string pconst_AutomaticProcessSecs = "AutomaticProcessSecs";
        #endregion

        public void Page_Load(object sender, System.EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                bool FromDirectPage = false;
                if (!String.IsNullOrEmpty(Request.QueryString["DirectPage"]))
                {
                    FromDirectPage = true;
                }
                try
                {
                    HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
                    bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));
                    if (DoNotAllowKeyBoard == true)
                    {
                        txtEmpCode.Attributes.Add("onkeypress", "return false");
                        txtEmpCode.Attributes.Remove("onkeydown");
                    }
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    if (!FromDirectPage)
                    {
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    }

                    //Setting session in this page - Vikash
                    else
                    {
                        DataSet dsNoLogin = validate_user_process_NoLogin();
                        if (dsNoLogin != null && dsNoLogin.Tables.Count > 0 && dsNoLogin.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(dsNoLogin.Tables[0].Rows[0]["LoginReferenceID"]) > 0)
                            {
                                objLogin_Information.AmendmentIsCompulsory = false;
                                objLogin_Information.ChangePrice = true;
                                objLogin_Information.CompanyEmailAddress = "";
                                objLogin_Information.CompanyEmailPassword = "";
                                objLogin_Information.CompanyFinYearEndingDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["CompanyFYEndingDate"]);//endOfMonth;
                                objLogin_Information.CompanyFinYearStartingDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["CompanyFYStartingDate"]);//startOfMonth;
                                objLogin_Information.CompanyFirstPhaseFrom = 0;
                                objLogin_Information.CompanyFirstPhaseTo = 0;
                                //objLogin_Information.ComputerName = "SQL";
                                objLogin_Information.DefaultZoomPercentage = 0;
                                objLogin_Information.EmailIDForQualityFeedBack = null;
                                objLogin_Information.FeedbackEmailContent = "";
                                objLogin_Information.FinancialYearClose = false;
                                objLogin_Information.IsParentCustomer = false;
                                objLogin_Information.LaxmiDentalEmailID = "";
                                objLogin_Information.LocalCurrencyID = 59;
                                objLogin_Information.LoginApplicationID = 1;
                                objLogin_Information.LoginBranch = null;
                                objLogin_Information.LoginBranchCode = null;
                                objLogin_Information.LoginBranchID = 0;
                                objLogin_Information.LoginCompany = "Laxmi Dental Exports Pvt. Ltd.";
                                objLogin_Information.LoginCompanyChartOfAccount = "Laxmi Chart Of Account - India";
                                objLogin_Information.LoginCompanyChartOfAccountCode = "LAXMI COA-India";
                                objLogin_Information.LoginCompanyChartOfAccountID = 2;
                                objLogin_Information.LoginCompanyCode = "Laxmi Dental -";
                                objLogin_Information.LoginCompanyControllingArea = null;
                                objLogin_Information.LoginCompanyControllingAreaCode = null;
                                objLogin_Information.LoginCompanyControllingAreaID = 0;
                                objLogin_Information.LoginCompanyCountryID = 0;
                                objLogin_Information.LoginCompanyFinYearReferenceID = 0;
                                objLogin_Information.LoginCompanyID = Convert.ToInt32(dsNoLogin.Tables[0].Rows[0]["LoginCompanyID"]);
                                //objLogin_Information.LoginCompanyLogo = "";
                                objLogin_Information.LoginCompanyNatureID = 0;
                                objLogin_Information.LoginCustomer = "";
                                objLogin_Information.LoginCustomerCode = "";
                                objLogin_Information.LoginCustomerID = 0;
                                objLogin_Information.LoginDistributedOrganizationID = 0;
                                objLogin_Information.LoginDoctor = null;
                                objLogin_Information.LoginDoctorCode = null;
                                objLogin_Information.LoginDoctorID = 0;
                                objLogin_Information.LoginFinancialYear = "Financial Year 2016-2017";//Change every year
                                objLogin_Information.LoginFinancialYearCode = null;
                                objLogin_Information.LoginFinancialYearID = Convert.ToInt32(dsNoLogin.Tables[0].Rows[0]["LoginCalendarID"]);
                                objLogin_Information.LoginFinYearEndingDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["LoginFYEndingDate"]);
                                objLogin_Information.LoginFinYearStartingDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["LoginFYStartingDate"]);
                                objLogin_Information.LoginLanguageID = 1;
                                objLogin_Information.LoginOrganization = "Laxmi Dental Organization";
                                objLogin_Information.LoginOrganizationID = 0;
                                objLogin_Information.LoginOrganizationUnit = "";
                                objLogin_Information.LoginOrganizationUnitCode = "";
                                objLogin_Information.LoginOrganizationUnitID = 0;
                                objLogin_Information.LoginOUCalenderStartingDate = DateTime.MinValue;
                                objLogin_Information.LoginOULegacyCode = "";
                                objLogin_Information.LoginPayrollCalendar = null;
                                objLogin_Information.LoginPayrollCalendarCode = null;
                                objLogin_Information.LoginPayrollCalendarID = 0;
                                objLogin_Information.LoginPreferenceFeedBackID = 0;
                                objLogin_Information.LoginPurchaseOrganizationID = 0;
                                objLogin_Information.LoginReferenceID = Convert.ToInt32(dsNoLogin.Tables[0].Rows[0]["LoginReferenceID"]);
                                objLogin_Information.LoginRoleID = Convert.ToInt32(dsNoLogin.Tables[0].Rows[0]["LoginRoleID"]);
                                objLogin_Information.LoginRoleTypeID = Convert.ToByte(dsNoLogin.Tables[0].Rows[0]["LoginRoleTypeID"]);
                                objLogin_Information.LoginSalesOrganization = null;
                                objLogin_Information.LoginSalesOrganizationCode = null;
                                objLogin_Information.LoginSalesOrganizationID = 0;
                                objLogin_Information.LoginShowPendingJobInDuration = Convert.ToInt16(dsNoLogin.Tables[0].Rows[0]["ShowPendingJobInDuration"]);
                                objLogin_Information.LoginTypeID = 0;
                                objLogin_Information.LoginUser = "Process";
                                objLogin_Information.LoginUserID = Convert.ToInt16(dsNoLogin.Tables[0].Rows[0]["LoginUserID"]);
                                objLogin_Information.LoginUserRole = "";
                                objLogin_Information.LoginWarehouseID = 0;
                                objLogin_Information.MultiLanguageSupported = false;
                                objLogin_Information.NatureOfBusinessID = 1;
                                objLogin_Information.OrganizationLanguageID = 1;
                                objLogin_Information.ServerDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["ServerDate"]); ; ;
                                objLogin_Information.NullDate = Convert.ToDateTime(dsNoLogin.Tables[0].Rows[0]["NullDate"]); ; ; ;
                                Session["Login_Information"] = objLogin_Information;

                                BL_Common.Common clsCommon = new BL_Common.Common();
                                Session[BL_Common.Common.Const_Application_Initial_Information] = clsCommon.Select_Application_Initial_Information(Convert.ToByte(objLogin_Information.LoginLanguageID));
                                clsCommon = null;
                            }
                            else
                            {
                                ajxmngr.Alert("No Mapping found for user.");
                                return;
                            }
                        }
                        else
                        {
                            ajxmngr.Alert("Invalid User Credentials.");
                            return;
                        }

                        //session ends here

                    }

                    const string pconst_LOC = "LOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;
                    int fontsize = 15;
                    Label1.Font.Size = fontsize;
                    lblDept.Font.Size = fontsize;
                    txtDepartmentCode.Font.Size = fontsize;
                    lblProcess.Font.Size = fontsize;
                    txtProcessCode.Font.Size = fontsize;
                    lblFirst.Font.Size = fontsize;
                    txtEmpCode.Font.Size = fontsize;
                    txtEmployeeIN.Font.Size = fontsize;
                    lblSecond.Font.Size = fontsize;
                    txtImpressionNo.Font.Size = fontsize;
                    lblConfirmEmployee.Font.Size = fontsize;
                    txtConfirmEmpCode.Font.Size = fontsize;
                    txtAuthEmployeeCode.Font.Size = fontsize;
                    lblAuthBy.Font.Size = fontsize;
                    btnClear.Font.Size = fontsize;
                    //imgbtnDepartmentCode.Attributes.Add("width", "20");
                    lblConfirmEmployee.Visible = false;
                    txtConfirmEmpCode.Visible = false;
                    lblAuthBy.Visible = false;
                    txtAuthEmployeeCode.Visible = false;
                    btnClear.Visible = false;
                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                    }

                    if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                    {
                        pnlMain.Visible = false;
                        ajxmngr.Alert("Please ask Admin to set Process Location for this system!");
                        return;

                    }
                    else
                    {
                        lblScreenInformation.Text = "JOB PROCESS FOR LOCATION : " + varLocation.ToUpper();

                    }
                    if (objLogin_Information.LoginUserID != 1)
                    {
                    }
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] = SQL_MyScreenInitialInformation_DataSet;

                    hdfOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {

                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                            Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                        }
                        else
                        {
                            return;
                        }
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    ViewState["PP_TJobProcess_Detail_BarCode"] = SQL_MyDataSet_Detail_Information;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Get_Cookies();
                    ViewState["IssueReceive_AtOnce"] = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode, txtProcessCode.ID, imgbtnProcessCode.ID, "", 0, "");
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion
        public void tmrImressionVisible_Tick(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }
        protected void btnClear_click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }

        private void Clear_Page_Control()
        {
            hdfEmployeeIN.Value = "";
            txtEmployeeIN.Text = "";
            lblAuthBy.Visible = false;
            txtAuthEmployeeCode.Visible = false;
            hdfLastEmployeeID.Value = "0";
            lblMessage.Text = "";
            txtEmpCode.Text = "";
            txtImpressionNo.Text = "";
            pnlMain2.Visible = false;
            txtConfirmEmpCode.Visible = false;
            lblConfirmEmployee.Visible = false;
            lblAuthBy.Visible = false;
            txtAuthEmployeeCode.Visible = false;
            btnClear.Visible = false;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            hdfOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
            txtConfirmEmp.Text = "";
            txtConfirmEmpCode.Text = "";
            hdfConfirmEmployeeID.Value = "";
            (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet).Tables[0].Rows.Clear();
            (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet).AcceptChanges();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
            ViewState["Sql_MyDataSet_Skipp"] = null;
            imgLogo.Visible = false;
            HttpCookie AutomaticProcessSecs = Request.Cookies[pconst_AutomaticProcessSecs];
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "readonly", "makeReadOnly(false);", true);
        }

        protected void txtEmployeeIN_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);//Convert.ToInt32(cmblocation.SelectedValue);
            //if (LOCID != null)
            //{
            //    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            //}

            lblMessage.Text = "";
            imgLogo.Visible = false;
            HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
            bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));
            string ErrorMSg = "";
            if (DoNotAllowKeyBoard == false)
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch, txtEmployeeIN.Text.Trim(), true, false, txtEmpCode.ID, out My_DataRow,
                  BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                  1,
                  1,
                  "",
                  txtEmployeeIN.Text.Trim(),
                  Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                  true);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfEmployeeIN.Value = My_DataRow["ID"].ToString();
                    txtEmployeeIN.Text = My_DataRow["Code"].ToString();

                    new BL_Common.Form_Common_Method().PP_Validate_EmployeeINDetails(
                        Convert.ToInt32(hdfEmployeeIN.Value == "" ? "0" : hdfEmployeeIN.Value),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfProcessID.Value == "" ? "0" : hdfProcessID.Value),
                        varLocationID,
                        objLogin_Information.LoginUserID, 0, out ErrorMSg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
                else
                {
                    hdfEmployeeIN.Value = "";
                    txtEmployeeIN.Text = "";
                    lblMessage.Text = "No record found.";
                    lblMessage.Font.Size = 15;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeIN);
                }
            }
            else
            {
                txtEmployeeIN.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeIN);
            }
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;
            HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
            bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));

            if (DoNotAllowKeyBoard == false)
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch, txtEmpCode.Text.Trim(), true, false, txtEmpCode.ID, out My_DataRow,
                  BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                  1,
                  1,
                  "",
                  txtEmpCode.Text.Trim(),
                  Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                  true);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                    txtEmpCode.Text = My_DataRow["Code"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    hdfEmployeeID.Value = "";
                    txtEmpCode.Text = "";
                    lblMessage.Text = "No record found.";
                    lblMessage.Font.Size = 15;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
                }
            }
            else
            {
                txtEmpCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
            }
        }

        protected void txtImpressionNo_textChanged(object sender, EventArgs e)
        {

            lblMessage.Text = "";
            imgLogo.Visible = false;
            if (txtImpressionNo.Text != "")
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet Sql_MyDataSet_Skipp_P1 = new DataSet();
                DataSet Sql_MyDataSet_Validate = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                bool varProcessIlligeble = true;
                try
                {

                    if (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) != 0)
                    {
                        if (Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) != 0)
                        {
                            DataRow My_DataRow;
                            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionNo.Text.Trim(), true, false, txtImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginUserID,
                                objLogin_Information.LoginReferenceID, txtImpressionNo.Text.Trim(), "", 0, 0, 0, 0);

                            if (My_DataRow["Transactionnumber"].ToString() != "")
                            {
                                ViewState["IssueReceive_AtOnce"] = (My_DataRow["IssueReceive_AtOnce"]);
                                hdfOUID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"]);
                                varProcessIlligeble = BL_Common.Form_Common_Method.JobProcess_Validate(
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess),
                                txtImpressionNo.Text.Trim(),
                                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                               Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0);

                                if (varProcessIlligeble == false)
                                {
                                    hdfOUID.Value = "";
                                    txtImpressionNo.Text = "";
                                    lblMessage.Text = "This case is not eligible for this process";
                                    lblMessage.Font.Size = 15;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    return;
                                }


                                Sql_MyDataSet_Validate = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                txtImpressionNo.Text.Trim(), 0, objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 2,
                                objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                objLogin_Information.LoginUserID);

                                if (Sql_MyDataSet_Validate != null && Sql_MyDataSet_Validate.Tables.Count > 1 && Sql_MyDataSet_Validate.Tables[0].Rows.Count > 0)
                                {
                                    txtImpressionNo.Text = "";
                                    hdfOUID.Value = "";
                                    lblMessage.Text = Sql_MyDataSet_Validate.Tables[0].Rows[0][0].ToString();
                                    lblMessage.Font.Size = 15;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    return;
                                }

                                for (int i = 0; i < Sql_MyDataSet_Validate.Tables[0].Rows.Count; i++)
                                {

                                    Sql_MyDataSet_Skipp_P1 = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                    txtImpressionNo.Text.Trim(), 0, objLogin_Information.LoginReferenceID,
                                     Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                    Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                                    Convert.ToInt32(Sql_MyDataSet_Validate.Tables[0].Rows[i]["ProductID"]), "", 0, 0,
                                     objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                    objLogin_Information.LoginUserID);

                                    ViewState["Sql_MyDataSet_Skipp"] = Sql_MyDataSet_Skipp_P1;

                                    if (Sql_MyDataSet_Skipp_P1 != null && Sql_MyDataSet_Skipp_P1.Tables[0].Rows.Count > 1)
                                    {
                                        ViewState["Sql_MyDataSet_Skipp"] = Sql_MyDataSet_Skipp_P1;
                                        break;
                                    }
                                }
                                if (ViewState["Sql_MyDataSet_Skipp"] != null && (ViewState["Sql_MyDataSet_Skipp"] as DataSet).Tables[0].Rows.Count > 1)
                                {
                                    imgLogo.Visible = false;
                                    grdSkipped.Visible = true;
                                    grdJobProcessInformation.Visible = false;
                                    pnlMain2.Visible = true;
                                    txtConfirmEmpCode.Visible = true;
                                    lblConfirmEmployee.Visible = true;
                                    lblAuthBy.Visible = true;
                                    txtAuthEmployeeCode.Visible = true;
                                    btnClear.Visible = true;
                                    DataSet tmpDisplaySkip = new DataSet();
                                    DataTable tmpDtDisplaySkip = Sql_MyDataSet_Skipp_P1.Tables[0].Clone();
                                    tmpDtDisplaySkip.Clear();
                                    foreach (DataRow drow in Sql_MyDataSet_Skipp_P1.Tables[0].Rows)
                                    {
                                        if (Convert.ToInt32(drow["ProcessID"]) != Convert.ToInt32(hdfProcessID.Value))
                                        {
                                            tmpDtDisplaySkip.ImportRow(drow);
                                        }
                                    }

                                    tmpDisplaySkip.Tables.Add(tmpDtDisplaySkip);
                                    grdSkipped.DataSource = tmpDisplaySkip;// Sql_MyDataSet_Skipp_P1;
                                    ViewState["Sql_MyDataSet_Skipp"] = Sql_MyDataSet_Skipp_P1;
                                    grdSkipped.DataBind();
                                    lblAuthBy.Visible = false;
                                    txtAuthEmployeeCode.Visible = false;
                                    HttpCookie AutomaticProcessSecs = Request.Cookies[pconst_AutomaticProcessSecs];
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                                }
                                else
                                {
                                    OldProcess();
                                }

                            }
                            else
                            {
                                hdfOUID.Value = "";
                                txtImpressionNo.Text = "";
                                lblMessage.Text = "Case is not in system.";
                                lblMessage.Font.Size = 15;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            }
                        }
                        else
                        {
                            txtImpressionNo.Text = "";
                            lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                            lblMessage.Font.Size = 15;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                        }

                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                        lblMessage.Font.Size = 15;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

                    }
                }
                catch (Exception ex)
                {
                    txtImpressionNo.Text = "";
                    lblMessage.Text = ex.Message;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
            else
            {
                txtImpressionNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }
        private void OldProcess()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(
            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginUserID,
                objLogin_Information.LoginReferenceID,
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                0, 0, 0, 0, 0, txtImpressionNo.Text, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdJobProcessInformation.Visible = true;
                grdSkipped.Visible = false;
                pnlMain2.Visible = true;
                txtConfirmEmpCode.Visible = true;
                lblConfirmEmployee.Visible = true;
                lblAuthBy.Visible = true;
                txtAuthEmployeeCode.Visible = true;
                btnClear.Visible = true;
                imgLogo.Visible = false;
                grdJobProcessInformation.DataSource = Sql_MyDataSet;
                grdJobProcessInformation.DataBind();

                string nextStep = grdJobProcessInformation.Items[0]["NextStep"].Text;
                if (nextStep.Contains("Job Received From Process (Redo") && Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["LastProcessDoneByEmployeeID"]) != Convert.ToInt32(hdfEmployeeID.Value))
                {
                    hdfLastEmployeeID.Value = Sql_MyDataSet.Tables[0].Rows[0]["LastProcessDoneByEmployeeID"].ToString();
                    Require_Authorisation(true);//Authorisation Check
                }

                else
                {
                    hdfLastEmployeeID.Value = "0";
                    Require_Authorisation(false);
                }
                ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "readonly", "makeReadOnly(true);", true);
            }
            else
            {
                txtImpressionNo.Text = "";
                grdJobProcessInformation.Visible = false;

                imgLogo.Visible = false;
                lblMessage.Text = "Previous process is not Complete or it require doctor confirmation or case is discarded or case is delivered.";
                lblMessage.Font.Size = 15;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "readonly", "makeReadOnly(false);", true);
                objWS_ProductionPlanning.Dispose();
            }
        }

        protected void UpdateIntoDetailedDataSet_Org(bool varDoneBySystem, int varSystemID)
        {
            DataSet Sql_MyDataSet_JobProccess = new DataSet();
            Sql_MyDataSet_JobProccess = (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet);

            for (int i = 0; i < Sql_MyDataSet_JobProccess.Tables[0].Rows.Count; i++)
            {

                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Edit] = false;
                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime].ToString() != "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete] = true;
                }
                else
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete] = false;
                }
                if (varDoneBySystem == true)
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeID] = varSystemID.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeCode] = "";
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Employee] = "";
                }
                else
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeID] = hdfEmployeeID.Value.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeCode] = txtEmpCode.Text.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Employee] = "".ToString();
                }

                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["IsLast"].ToString() == "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_IsLast] = false;
                }


                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["RequiredDesignWise"].ToString() == "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_RequiredDesignWise] = false;
                }

                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_IsRecordToBeSaved] = true;


                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryNo].ToString() != "")
                {
                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["GivenTime"].ToString() == "")
                    {
                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 0)
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = DBNull.Value;
                        }
                    }
                    else
                    {
                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["GivenTime"]);
                    }
                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"].ToString() == "")
                    {
                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 1)
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = DBNull.Value;
                        }
                    }
                    else
                    {
                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"]);
                        if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1GivenTime"].ToString() == "")
                        {
                            if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 2)
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = DBNull.Value;
                            }
                        }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1GivenTime"]);
                            if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1ReciveTime"].ToString() == "")
                            {
                                if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 3)
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                }
                                else
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = DBNull.Value;
                                }
                            }
                            else
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1ReciveTime"]);
                                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2GivenTime"].ToString() == "")
                                {
                                    if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 4)
                                    {
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    }
                                    else
                                    {
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = DBNull.Value;
                                    }
                                }
                                else
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2GivenTime"]);
                                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2ReciveTime"].ToString() == "")
                                    {
                                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 5)
                                        {
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        }
                                        else
                                        {
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = DBNull.Value;
                                        }
                                    }
                                    else
                                    {
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2ReciveTime"]);
                                        if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3GivenTime"].ToString() == "")
                                        {
                                            if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 6)
                                            {
                                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                            }
                                            else
                                            {
                                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = DBNull.Value;
                                            }
                                        }
                                        else
                                        {
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3GivenTime"]);
                                            if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3ReciveTime"].ToString() == "")
                                            {
                                                if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 7)
                                                {
                                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                }
                                                else
                                                {
                                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = DBNull.Value;
                                                }
                                            }
                                            else
                                            {
                                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3ReciveTime"]);
                                                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4GivenTime"].ToString() == "")
                                                {
                                                    if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 8)
                                                    {
                                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                    }
                                                    else
                                                    {
                                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = DBNull.Value;
                                                    }
                                                }
                                                else
                                                {
                                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4GivenTime"]);
                                                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4ReciveTime"].ToString() == "")
                                                    {
                                                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 9)
                                                        {
                                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                        }
                                                        else
                                                        {
                                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = DBNull.Value;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4ReciveTime"]);
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }

                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Comments] = Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Comments"].ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Comments1] = Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Comments1"].ToString();

                }
                ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet_JobProccess;

            }
        }

        protected void UpdateIntoDetailedDataSet(bool varDoneBySystem, int varSystemID)
        {
            DataSet Sql_MyDataSet_JobProccess = new DataSet();
            Sql_MyDataSet_JobProccess = (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet);

            for (int i = 0; i < Sql_MyDataSet_JobProccess.Tables[0].Rows.Count; i++)
            {

                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Edit] = false;
                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime].ToString() != "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete] = true;
                }
                else
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete] = false;
                }
                if (varDoneBySystem == true)
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeID] = varSystemID.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeCode] = "";
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Employee] = "";
                }
                else
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeID] = hdfEmployeeID.Value.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_EmployeeCode] = txtEmpCode.Text.ToString();
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Employee] = "".ToString();
                }

                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["IsLast"].ToString() == "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_IsLast] = false;
                }


                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["RequiredDesignWise"].ToString() == "")
                {
                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_RequiredDesignWise] = false;
                }

                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_IsRecordToBeSaved] = true;


                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryNo].ToString() != "")
                {
                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["GivenTime"].ToString() == "" && Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"].ToString() == "")
                    {
                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 0)
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = DBNull.Value;
                        }
                    }
                    //else
                    //{
                    //    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["GivenTime"]);
                    //}
                    //if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"].ToString() == "")
                    //{
                    //    if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 1)
                    //    {
                    //        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                    //    }
                    //    else
                    //    {
                    //        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = DBNull.Value;
                    //    }
                    //}
                    else
                    {
                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"]);
                        if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1GivenTime"].ToString() == "" && Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1ReciveTime"].ToString() == "")
                        {
                            if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 2)
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = DBNull.Value;
                            }
                        }
                        //else
                        //{
                        //    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1GivenTime"]);
                        //    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1ReciveTime"].ToString() == "")
                        //    {
                        //        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 3)
                        //        {
                        //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        //        }
                        //        else
                        //        {
                        //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = DBNull.Value;
                        //        }
                        //    }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework1ReciveTime"]);
                            if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2GivenTime"].ToString() == "")
                            {
                                if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 4)
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                }
                                else
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = DBNull.Value;
                                }
                            }
                            //else
                            //{
                            //    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2GivenTime"]);
                            //    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2ReciveTime"].ToString() == "")
                            //    {
                            //        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 5)
                            //        {
                            //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            //        }
                            //        else
                            //        {
                            //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = DBNull.Value;
                            //        }
                            //    }
                            else
                            {
                                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework2ReciveTime"]);
                                if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3GivenTime"].ToString() == "" && Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3ReciveTime"].ToString() == "")
                                {
                                    if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 6)
                                    {
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    }
                                    else
                                    {
                                        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = DBNull.Value;
                                    }
                                }
                                //else
                                //{
                                //    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3GivenTime"]);
                                //    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3ReciveTime"].ToString() == "")
                                //    {
                                //        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 7)
                                //        {
                                //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                //        }
                                //        else
                                //        {
                                //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = DBNull.Value;
                                //        }
                                //    }
                                else
                                {
                                    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework3ReciveTime"]);
                                    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4GivenTime"].ToString() == "" && Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4ReciveTime"].ToString() == "")
                                    {
                                        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 8)
                                        {
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        }
                                        else
                                        {
                                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = DBNull.Value;
                                        }
                                    }
                                    //else
                                    //{
                                    //    Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4GivenTime"]);
                                    //    if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4ReciveTime"].ToString() == "")
                                    //    {
                                    //        if (Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 9)
                                    //        {
                                    //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    //        }
                                    //        else
                                    //        {
                                    //            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = DBNull.Value;
                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Rework4ReciveTime"]);
                                    //    }
                                    //}
                                }
                            }

                        }
                        //}
                        //}
                    }
                }

                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Comments] = Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Comments"].ToString();
                Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_Comments1] = Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["Comments1"].ToString();

            }
            ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet_JobProccess;

        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataSet Sql_MyDataSet = (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet);

                if (Sql_MyDataSet != null)
                {
                    int varJobEntryID, varJobEntryreferenceID;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobProcessID]) == 0 && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete]) == false)
                        {
                            varJobEntryID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryReferenceID]);
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                            varJobEntryID, varJobEntryreferenceID, 1) == true)
                            {
                                lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                                lblMessage.Font.Size = 15;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (Convert.ToBoolean(ViewState["IssueReceive_AtOnce"]) == true)
                UpdateIntoDetailedDataSet(false, 0);
            else
                UpdateIntoDetailedDataSet_Org(false, 0);
            string varJobProcessTransactionNumber;
            int varJobProcessID;
            int varJobProcessReferenceID;

            int varError_Number = 0;
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), true);

                string varJobProcessOldTransactionNumber = "";
                int varOldJobProcessID, varOldJobProcessReferenceID;


                varJobProcessOldTransactionNumber = BL_Common.Form_Common_Method.Get_TransactionNumber(Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                               Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                               BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date,
                               objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                               out varOldJobProcessID, out varOldJobProcessReferenceID);

                try
                {
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;
                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                    }

                    varError_Number = objWS_ProductionPlanning.PP_TJobProcess_Insert_BarCode(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue),
                        "", BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date, "",
                        BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date,
                         Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                        string.Empty, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,
                        varJobProcessOldTransactionNumber, varOldJobProcessID, varOldJobProcessReferenceID,
                        true, varLocationID, (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet), out varJobProcessTransactionNumber, out varJobProcessID, out varJobProcessReferenceID);

                    if (varError_Number == 0)
                    {
                        if (hdnAuthEmployeeID.Value != "" && hdnAuthEmployeeID.Value != "0")
                        {
                            string nextStep = grdJobProcessInformation.Items[0]["NextStep"].Text;
                            int varRedoTypeID = 0;
                            if (nextStep == "Job Issued For Process (Redo 1)")
                            {
                                varRedoTypeID = 1;
                            }
                            else if (nextStep == "Job Issued For Process (Redo 2)")
                            {
                                varRedoTypeID = 2;
                            }
                            else if (nextStep == "Job Issued For Process (Redo 3)")
                            {
                                varRedoTypeID = 3;
                            }
                            else
                            {
                                varRedoTypeID = 4;
                            }
                            new BL_Common.Form_Common_Method().Save_RedoProcess_Authorisation(txtImpressionNo.Text.Trim(), 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                                Convert.ToInt32(hdfProcessID.Value == "" ? "0" : hdfProcessID.Value),
                               varLocationID, varRedoTypeID,
                                Convert.ToInt32(hdnAuthEmployeeID.Value == "" ? "0" : hdnAuthEmployeeID.Value));

                            txtAuthEmployeeCode.Text = "";

                            hdnAuthEmployeeID.Value = "";
                        }

                        Clear_Page_Control();
                        lblMessage.Text = "Success";
                        lblMessage.Font.Size = 15;
                        imgLogo.Visible = true;
                        imgLogo.ImageUrl = "~/Image/ThumsUp.jpg";

                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch (Exception ex)
                {
                    imgLogo.Visible = true;
                    imgLogo.ImageUrl = "~/Image/ThumsDown.jpg";
                    lblMessage.Text = "Failed.. Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }


        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            lblMessage.Text = "";
            imgLogo.Visible = false;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Description"].ToString();
            hdfProcessID.Value = "";
            txtProcessCode.Text = "";
            txtProcessCode.Enabled = true;
            imgbtnProcessCode.Enabled = true;

            if (hdfDepartmentID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        #endregion

        #region txtProcessCode_TextChanged

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            lblMessage.Text = "";
            imgLogo.Visible = false;
            try
            {
                if (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) != 0)
                {
                    DataRow My_DataRow;

                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProcessCode.Text.Trim(), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), true);
                    ViewState["ImageButtonClicked"] = false;
                    hdfProcessID.Value = My_DataRow["ID"].ToString();
                    txtProcessCode.Text = My_DataRow["Description"].ToString();

                    if (hdfProcessID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                    }
                }
                else
                {
                    lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }


        protected void imgbtnProcessCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessCode_TextChanged(sender, e);
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            try
            {
                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDepartmentID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDepartmentCode);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfDepartmentID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProcessCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProcessID);
                                                varControlArrayList.Add(txtProcessCode);
                                                varControlArrayList.Add(null);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfProcessID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }


        private void Get_Cookies()
        {
            try
            {

                HttpCookie Is_Dept_Fixed = Request.Cookies[pconst_Is_Dept_Fixed];
                bool ChkIsDeptFix;
                ChkIsDeptFix = (Is_Dept_Fixed == null ? false : Convert.ToBoolean(Is_Dept_Fixed[pconst_Is_Dept_Fixed]));

                HttpCookie DeptID = Request.Cookies[pconst_DeptID];
                hdfDepartmentID.Value = (DeptID == null ? "" : DeptID[pconst_DeptID].ToString());

                HttpCookie DeptCode = Request.Cookies[pconst_DeptCode];
                txtDepartmentCode.Text = (DeptCode == null ? "" : DeptCode[pconst_DeptCode].ToString());

                bool ChkIsProcessFix;
                HttpCookie Is_Process_Fixed = Request.Cookies[pconst_Is_Process_Fixed];
                ChkIsProcessFix = (Is_Process_Fixed == null ? false : Convert.ToBoolean(Is_Process_Fixed[pconst_Is_Process_Fixed]));

                HttpCookie ProcessID = Request.Cookies[pconst_ProcessID];
                hdfProcessID.Value = (ProcessID == null ? "" : ProcessID[pconst_ProcessID].ToString());

                HttpCookie ProcessCode = Request.Cookies[pconst_ProcessCode];
                txtProcessCode.Text = (DeptCode == null ? "" : ProcessCode[pconst_ProcessCode].ToString());

                HttpCookie AutomaticProcessSecs = Request.Cookies[pconst_AutomaticProcessSecs];

                HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
                bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));

                if (DoNotAllowKeyBoard == true)
                {
                    txtEmpCode.Attributes.Add("onkeydown", "return false;");
                }
                if (ChkIsDeptFix == true)
                {
                    txtDepartmentCode.Enabled = false;
                    imgbtnDepartmentCode.Enabled = false;
                }
                if (ChkIsProcessFix == true)
                {
                    txtProcessCode.Enabled = false;
                    imgbtnProcessCode.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdJobProcessInformation_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int IssuedReceievedTypeID = Convert.ToInt32((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as TextBox));
                if (IssuedReceievedTypeID == 1)
                {
                    item.Cells[5].BackColor = Color.Blue;
                }
                else
                {
                    item.Cells[5].BackColor = Color.Green;
                }
            }
        }

        protected void grdJobProcessInformation_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdJobProcessInformation.Items.Count; i++)
            {
                int IssuedReceievedTypeID = Convert.ToInt32(grdJobProcessInformation.Items[i]["NextStep_Num"].Text);
                if (IssuedReceievedTypeID == 0)
                {
                    grdJobProcessInformation.Items[i]["NextStep"].BackColor = Color.Red;
                }
                else if (IssuedReceievedTypeID == 1)
                {
                    if (Convert.ToBoolean(ViewState["IssueReceive_AtOnce"]) == true)
                    {
                        grdJobProcessInformation.Items[i]["NextStep"].BackColor = Color.Green;
                    }
                    else
                    {
                        grdJobProcessInformation.Items[i]["NextStep"].BackColor = Color.Blue;
                    }
                }
                else
                {
                    grdJobProcessInformation.Items[i]["NextStep"].BackColor = Color.Green;
                }
            }

        }

        protected void grdJobProcessInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

        }

        protected void txtConfirmEmployeeCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }
            lblMessage.Text = "";
            imgLogo.Visible = false;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch, txtConfirmEmpCode.Text.Trim(), true, false, txtConfirmEmpCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                1,
                1,
                "",
                txtConfirmEmpCode.Text.Trim(),
                Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                true);
            hdfConfirmEmployeeID.Value = My_DataRow["ID"].ToString();
            txtConfirmEmpCode.Text = My_DataRow["Code"].ToString();
            txtConfirmEmp.Text = (My_DataRow["Description"].ToString());

            if (hdfConfirmEmployeeID.Value != "" && hdfConfirmEmployeeID.Value != hdfEmployeeID.Value)
            {
                lblMessage.Text = "Provided Employee and Confirm Employee does not Match.";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
            }

            else if (hdfConfirmEmployeeID.Value == hdfEmployeeID.Value)
            {
                string ErrorMSg = "";
                new BL_Common.Form_Common_Method().PP_Validate_EmployeeINDetails(
                    Convert.ToInt32(hdfConfirmEmployeeID.Value == "" ? "0" : hdfConfirmEmployeeID.Value),
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                    Convert.ToInt32(hdfProcessID.Value == "" ? "0" : hdfProcessID.Value),
                    varLocationID,
                    objLogin_Information.LoginUserID, 1, out ErrorMSg);

                if (ErrorMSg != "")
                {
                    txtConfirmEmpCode.Text = "";
                    //lblMessage.Text = "Employee IN Not Done";
                    lblMessage.Text = ErrorMSg;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeIN);
                    return;
                }
                if (ViewState["Sql_MyDataSet_Skipp"] != null && (ViewState["Sql_MyDataSet_Skipp"] as DataSet).Tables[0].Rows.Count > 1)
                {
                    SkippLastProcess();
                }
                else
                {
                    btnSave_Click(sender, e);
                }
            }
            else
            {
                lblMessage.Text = "No record found.";
                lblMessage.Font.Size = 15;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
            }
            // }
        }





        # region skipp previous process..
        private void SkippLastProcess()
        {
            imgLogo.Visible = false;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet_Skipp = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Productwise = new DataSet();
            bool varDoneBySystem = true;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            if (ViewState["Sql_MyDataSet_Skipp"] != null)
            {
                Sql_MyDataSet_Productwise = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                  txtImpressionNo.Text.Trim(), 0, objLogin_Information.LoginReferenceID,
                                  Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                  Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 1,
                                   objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                    objLogin_Information.LoginUserID);

                for (int i = 0; i < Sql_MyDataSet_Productwise.Tables[0].Rows.Count; i++)
                {
                    Sql_MyDataSet_Skipp = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                 txtImpressionNo.Text.Trim(),
                                 Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["JobEntryID"]),
                                 Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ReferenceID"]),
                                 Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                 Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                                 Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ProductID"]), "", 0, 0,
                                  objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                    objLogin_Information.LoginUserID);

                    for (int j = 0; j < Sql_MyDataSet_Skipp.Tables[0].Rows.Count; j++)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(
                                              BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                                  Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginUserID,
                                                  objLogin_Information.LoginReferenceID,
                                                  Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["DepartmentID"]),
                                                  Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]),
                                                  Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["JobEntryID"]),
                                                  Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ReferenceID"]),
                                                  Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ProductID"]), 0,
                                                  0, txtImpressionNo.Text, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                        if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet;
                            if (Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"].ToString() == hdfProcessID.Value.ToString())
                            {

                                varDoneBySystem = false;
                            }
                            SaveDetails(varDoneBySystem,
                                Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["EmployeeID"]),
                                Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["DepartmentID"]),
                                Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"])
                                );  // if issued only..

                            //if (Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["IssuedReceivedTypeID"]) == 3 && Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]) != Convert.ToInt32(hdfProcessID.Value)) // no action taken
                            //{
                            //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            //    SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(
                            //                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                            //                    Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginUserID,
                            //                    objLogin_Information.LoginReferenceID,
                            //                    Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["DepartmentID"]),
                            //                    Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]),
                            //                    Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["JobEntryID"]),
                            //                      Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ReferenceID"]),
                            //                      Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ProductID"]), 0, 0, txtImpressionNo.Text, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                            //    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            //    {
                            //        ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet;
                            //        if (Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"].ToString() == hdfProcessID.Value.ToString())
                            //        {

                            //            varDoneBySystem = false;
                            //        }
                            //        SaveDetails(varDoneBySystem,
                            //            Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["EmployeeID"]),
                            //            Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["DepartmentID"]),
                            //            Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]));
                            //    }
                            //}
                        }
                    }
                }
                Clear_Page_Control();
                imgLogo.Visible = true;
                imgLogo.ImageUrl = "~/Image/ThumsUp.jpg";
                lblMessage.Text = "Success";
            }
            else
            {
                imgLogo.Visible = true;
                imgLogo.ImageUrl = "~/Image/ThumsDown.jpg";
                lblMessage.Text = "Failed";
            }
        }

        protected void SaveDetails(bool varDoneBySystem, int varSystemID, int varDepartmentID, int varProcessID)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (Convert.ToBoolean(ViewState["IssueReceive_AtOnce"]) == true)
                UpdateIntoDetailedDataSet(varDoneBySystem, varSystemID);
            else
                UpdateIntoDetailedDataSet_Org(varDoneBySystem, varSystemID);
            string varJobProcessTransactionNumber;
            int varJobProcessID;
            int varJobProcessReferenceID;

            int varError_Number = 0;
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), true);

                string varJobProcessOldTransactionNumber = "";
                int varOldJobProcessID, varOldJobProcessReferenceID;

                varJobProcessOldTransactionNumber = BL_Common.Form_Common_Method.Get_TransactionNumber(
                    varDepartmentID,
                               varProcessID,
                               BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date,
                               objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                               out varOldJobProcessID, out varOldJobProcessReferenceID);
                try
                {
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = Convert.ToInt32(LOCID == null ? "0" : LOCID[pconst_LOCID]);
                    varError_Number = objWS_ProductionPlanning.PP_TJobProcess_Insert_BarCode(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue),
                        "", BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date, "",
                        BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date,
                        varDepartmentID, varProcessID,
                        string.Empty, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,
                        varJobProcessOldTransactionNumber, varOldJobProcessID, varOldJobProcessReferenceID,
                        true, varLocationID, (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet), out varJobProcessTransactionNumber, out varJobProcessID, out varJobProcessReferenceID);

                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                    }

                }
                catch (Exception ex)
                {

                    lblMessage.Text = ex.Message;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }

            }
        }

        #endregion

        //Authorisation Check
        public void Require_Authorisation(bool IsRequireAuth)
        {
            //pnlAuthEmployee.Visible = IsRequireAuth;
            lblAuthBy.Visible = IsRequireAuth;
            txtAuthEmployeeCode.Visible = IsRequireAuth;
            if (IsRequireAuth)
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
        }

        protected void txtAuthEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;

            DataSet DS = new DataSet();
            string varMessage = "";
            DS = new BL_Common.Form_Common_Method().SearchRedoProcessAuthorizer(txtAuthEmployeeCode.Text.Trim(),
                Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                  Convert.ToInt32(hdfLastEmployeeID.Value == "" ? "0" : hdfLastEmployeeID.Value),
                  0,
                out varMessage);

            if (varMessage != "")
            {
                txtAuthEmployeeCode.Text = "";
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                return;
            }
            else
            {
                if (DS == null && DS.Tables[0].Rows.Count == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                    return;
                }
                txtAuthEmployeeCode.Text = DS.Tables[0].Rows[0]["Code"].ToString();
                //txtAuthEmployee.Text = DS.Tables[0].Rows[0]["Employee"].ToString();
                hdnAuthEmployeeID.Value = DS.Tables[0].Rows[0]["EmployeeID"].ToString();

                Require_Authorisation(false);//Auth panel visibility false
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "timer", "countdown_init();", true);
            }
        }

        [WebMethod]
        public static List<DepartmentDTO1> DepartmentQuickSearch(string Description)
        {
            List<DepartmentDTO1> departmentList = new List<DepartmentDTO1>();
            JobProcessParamsDTO1 JobProcessParamsDTO1 = new JobProcessParamsDTO1();
            JobProcessParamsDTO1.SoftwareSubComponentID = 3001;
            JobProcessParamsDTO1.Code = "";
            JobProcessParamsDTO1.OrganizationLanguageID = 1;
            JobProcessParamsDTO1.LoginLanguageID = 1;
            JobProcessParamsDTO1.ForQuickSearch = true;
            JobProcessParamsDTO1.Description = Description;
            JobProcessParamsDTO1.Remarks = "";

            departmentList = select_Department(JobProcessParamsDTO1);

            return departmentList;
        }

        [WebMethod]
        public static List<ProcessDTO1> ProcessQuickSearch(string Description, int DepartmentID)
        {
            List<ProcessDTO1> processList = new List<ProcessDTO1>();
            JobProcessParamsDTO1 JobProcessParamsDTO1 = new JobProcessParamsDTO1();
            JobProcessParamsDTO1.SoftwareSubComponentID = 3001;
            JobProcessParamsDTO1.OrganizationLanguageID = 1;
            JobProcessParamsDTO1.LoginLanguageID = 1;
            JobProcessParamsDTO1.Code = "";
            JobProcessParamsDTO1.Description = Description;
            JobProcessParamsDTO1.DepartmentID = DepartmentID;
            JobProcessParamsDTO1.ForQuickSearch = true;

            processList = select_Process(JobProcessParamsDTO1);

            return processList;
        }

        public static List<DepartmentDTO1> select_Department(JobProcessParamsDTO1 JobProcessParamsDTO1)
        {
            List<DepartmentDTO1> deptList = new List<DepartmentDTO1>();
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 300;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MDepartment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", JobProcessParamsDTO1.SoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", JobProcessParamsDTO1.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", JobProcessParamsDTO1.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", JobProcessParamsDTO1.Code);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", JobProcessParamsDTO1.Description);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", JobProcessParamsDTO1.Remarks);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", JobProcessParamsDTO1.ForQuickSearch);

                SQL_MyDataAdapter.Fill(returnDataSet);
                DataTable dtTable = returnDataSet.Tables[0];
                deptList = BL_Common.Helper.DataTableToList<DepartmentDTO1>(dtTable);
            }
            catch
            {
                return null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return deptList;
        }


        public static List<ProcessDTO1> select_Process(JobProcessParamsDTO1 JobProcessParamsDTO1)
        {
            List<ProcessDTO1> processList = new List<ProcessDTO1>();
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 300;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProcess";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", JobProcessParamsDTO1.SoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", JobProcessParamsDTO1.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", JobProcessParamsDTO1.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", JobProcessParamsDTO1.Code);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", JobProcessParamsDTO1.Description);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", JobProcessParamsDTO1.DepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", JobProcessParamsDTO1.ForQuickSearch);

                SQL_MyDataAdapter.Fill(returnDataSet);
                DataTable dtTable = returnDataSet.Tables[0];
                processList = BL_Common.Helper.DataTableToList<ProcessDTO1>(dtTable);
            }
            catch
            {
                return null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return processList;
        }

        public DataSet validate_user_process_NoLogin()
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_validate_user_process_NoLogin";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                SQL_MyDataAdapter = null;
            }
            return (returnDataSet);
        }
    }



    [Serializable]
    public class JobProcessParamsDTO2
    {

        public int SoftwareSubComponentID { get; set; }

        public int OrganizationLanguageID { get; set; }

        public int LoginLanguageID { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public int DepartmentID { get; set; }

        public bool ForQuickSearch { get; set; }

        public string Remarks { get; set; }

        public int OldEmpID { get; set; }

        public string JobEntryNo { get; set; }

        public int LoginReferenceID { get; set; }

        public int ProcessID { get; set; }

        public int LoginOrganizationUnitID { get; set; }

        public int LoginRoleTypeID { get; set; }

    }

    [Serializable]

    public class DepartmentDTO2
    {
        public int DepartmentID { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }
    }

    public class ProcessDTO2
    {
        public int ProcessID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentCode { get; set; }
        public string Department { get; set; }

    }
}
