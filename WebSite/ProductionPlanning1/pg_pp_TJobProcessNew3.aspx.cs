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
    public partial class pg_pp_TJobProcessNew3 : System.Web.UI.Page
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
                    bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));
                    if (DoNotAllowKeyBoard == true)
                    {
                        txtEmpCode.Attributes.Add("onkeypress", "return false");
                        txtEmpCode.Attributes.Remove("onkeydown");
                    }

                    const string pconst_LOC = "LOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;

                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                        cmblocation.SelectedValue = varLocationID.ToString();
                    }

                    if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                    {
                        pnlMain.Visible = false;
                        ajxmngr.Alert("Please ask Admin to set Process Location for this system!");
                        return;
                    }
                    else
                    {
                        lblScreenInformation.Text = "JOB PROCESS FOR LOCATION";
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

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Get_Cookies();
                    ViewState["IssueReceive_AtOnce"] = false;
                    ViewState["AutoProcessOut"] = false;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    ViewState["JobEntry_Cart"] = SQL_MyDataSet_Detail_Information;
                    grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                    grdJobProcessInformation.DataBind();

                    SQL_MyDataSet_Detail_Information1 = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSkipped);
                    ViewState["Skip_Multiple"] = SQL_MyDataSet_Detail_Information1;
                    grdSkipped.DataSource = (ViewState["Skip_Multiple"] as DataSet);
                    grdSkipped.DataBind();

                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmProcess);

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

        protected void txtEmpCode_KeyDown(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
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

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;
            HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
            bool DoNotAllowKeyBoard = (KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]));

            if (Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue) == 0)
            {
                hdfEmployeeID.Value = "";
                txtEmpCode.Text = "";
                lblMessage.Text = "Please Select location .";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmblocation);
                return;
            }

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
                    // emp IN done bydefault by system-----------

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string ErrorMSg = "";
                    //const string pconst_LOCID = "LocationID";
                    //HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    //int varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);//Convert.ToInt32(cmblocation.SelectedValue);
                    int varLocationID = Convert.ToInt32(cmblocation.SelectedValue);

                    new BL_Common.Form_Common_Method().PP_Validate_EmployeeINDetails(
                       Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value),
                       Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
                       Convert.ToInt32(hdfProcessID.Value == "" ? "0" : hdfProcessID.Value),
                       varLocationID,
                       objLogin_Information.LoginUserID, 0, out ErrorMSg);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    hdfEmployeeID.Value = "";
                    txtEmpCode.Text = "";
                    lblMessage.Text = "No record found.";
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

                if (Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue) == 0)
                {
                    txtImpressionNo.Text = "";
                    lblMessage.Text = "Please Select location .";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmblocation);
                    return;
                }

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet Sql_MyDataSet_Skipp_P1 = new DataSet();
                DataSet Sql_MyDataSet_Validate = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                bool varProcessIlligeble = true;
                hdfOUID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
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
                                ViewState["AutoProcessOut"] = (My_DataRow["AutoProcessOut"]);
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    return;
                                }


                                ///For Auto process Out  .. Previous | Current | Next
                                ///

                                if (Convert.ToBoolean(ViewState["AutoProcessOut"]) == true)
                                {
                                    DataSet ds_AutoProcess = new DataSet();

                                    ds_AutoProcess = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                    txtImpressionNo.Text.Trim(), 0, objLogin_Information.LoginReferenceID,
                                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                    Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 3,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                    objLogin_Information.LoginUserID);

                                    for (int i = 0; i < ds_AutoProcess.Tables[0].Rows.Count; i++)
                                    {

                                        new BL_Common.Form_Common_Method().Auto_ProcessOut(

                                          Convert.ToString(ds_AutoProcess.Tables[0].Rows[i]["JobEntryNo"]),
                                          Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[i]["JobEntryID"]),
                                          Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[i]["JobEntryReferenceID"]),
                                          Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[i]["ProductID"]),
                                          Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[i]["JobDesignID"]),
                                          Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), true);
                                    }
                                }

                                // /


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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    return;
                                }

                                // OldProcess(); changed on 17-01-2019 , allow skip process on this page too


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
                                    for (int i = 0; i < Sql_MyDataSet_Skipp_P1.Tables[0].Rows.Count; i++)//Vivek 30.01.2019
                                    {
                                        if (Convert.ToBoolean(Sql_MyDataSet_Skipp_P1.Tables[0].Rows[i]["IsMandatory"].ToString()) == true &&
                                            Convert.ToInt32(Sql_MyDataSet_Skipp_P1.Tables[0].Rows[i]["ProcessID"].ToString()) != Convert.ToInt32(hdfProcessID.Value))
                                        {
                                            ajxmngr.Alert("Process " + Convert.ToString(Sql_MyDataSet_Skipp_P1.Tables[0].Rows[i]["Process"]) + " is mandatory to Process .it can't be skipped.");
                                            txtImpressionNo.Text = "";
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            return;
                                        }
                                        //string varErrorMsg = "";

                                        //varErrorMsg = objWS_ProductionPlanning.Check_PP_MDepartment_IsMandatory(Convert.ToInt32(Sql_MyDataSet_Skipp_P1.Tables[0].Rows[i]["DepartmentID"]),
                                        //   Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value));

                                        //if (varErrorMsg != "" && Convert.ToInt32(Sql_MyDataSet_Skipp_P1.Tables[0].Rows[i]["DepartmentID"].ToString()) != Convert.ToInt32(hdfDepartmentID.Value))
                                        //{
                                        //    ajxmngr.Alert(varErrorMsg);
                                        //    txtImpressionNo.Text = "";                                             
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                        //    return;
                                        //}
                                    }

                                    (ViewState["Skip_Multiple"] as DataSet).Tables[0].Merge(tmpDisplaySkip.Tables[0]);
                                    grdSkipped.DataSource = (ViewState["Skip_Multiple"] as DataSet);
                                    grdSkipped.DataBind();
                                    OldProcess(true);
                                }
                                else
                                {
                                    OldProcess(false);
                                }

                            }
                            else
                            {
                                hdfOUID.Value = "";
                                txtImpressionNo.Text = "";
                                lblMessage.Text = "Case is not in system.";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            }
                        }
                        else
                        {
                            txtImpressionNo.Text = "";
                            lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                        }

                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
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
            //}
        }

        private void OldProcess(bool varFromSkip)
        {

            if (varFromSkip == false)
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
                    if (ViewState["JobEntry_Cart"] != null)
                    {
                        string ErrMsg = ValidationErrorMessage(Sql_MyDataSet);
                        if (ErrMsg != "")
                        {
                            txtImpressionNo.Text = "";
                            ajxmngr.Alert(ErrMsg);
                            lblMessage.Text = ErrMsg;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }

                        DataRow[] drExisting = (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "'");
                        if (drExisting.Length > 0)
                        {
                            txtImpressionNo.Text = "";
                            ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                            lblMessage.Text = "Alert : Provided Impression no. already exists.";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }

                        (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Merge(Sql_MyDataSet.Tables[0]);
                        grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                        grdJobProcessInformation.DataBind();
                    }
                    else
                    {
                        string ErrMsg = ValidationErrorMessage(Sql_MyDataSet);
                        if (ErrMsg != "")
                        {
                            txtImpressionNo.Text = "";
                            ajxmngr.Alert(ErrMsg);
                            lblMessage.Text = ErrMsg;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }

                        ViewState["JobEntry_Cart"] = Sql_MyDataSet;
                        grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                        grdJobProcessInformation.DataBind();
                    }
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    txtImpressionNo.Text = "";
                    imgLogo.Visible = false;
                    lblMessage.Text = "Previous process is not Complete or it require doctor confirmation or case is discarded or case is delivered.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    objWS_ProductionPlanning.Dispose();
                }
            }
            else
            {

                DataRow[] drExisting = (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "'");

                if (drExisting.Length > 0)
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                    lblMessage.Text = "Alert : Provided Impression no. already exists.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }

                DataRow dr = null;
                dr = (ViewState["JobEntry_Cart"] as DataSet).Tables[0].NewRow();
                dr["JobEntryNo"] = txtImpressionNo.Text.Trim();
                dr["Units"] = "0";
                dr["NextStep"] = "Skip";
                dr["NextStep_Num"] = "0";
                dr["Product"] = "Let me check";
                dr["Edit"] = false;
                dr["Delete"] = false;

                try
                {

                    (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Rows.Add(dr);
                    grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                    grdJobProcessInformation.Rebind();
                }
                catch (Exception ex)
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }

                txtImpressionNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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
                        if (Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime].ToString() == "" && Convert.ToByte(Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ProcessTimeID]) == 1)
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"]);
                        }
                        // earlier -- Sql_MyDataSet_JobProccess.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime] = Convert.ToDateTime(Sql_MyDataSet_JobProccess.Tables[0].Rows[i]["ReciveTime"]);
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
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                //DataSet Sql_MyDataSet = (ViewState["PP_TJobProcess_Detail_BarCode"] as DataSet);


                //if (Sql_MyDataSet != null)
                //{
                //    int varJobEntryID, varJobEntryreferenceID;
                //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobProcessID]) == 0 && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete]) == false)
                //        {
                //            varJobEntryID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryID]);
                //            varJobEntryreferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_JobEntryReferenceID]);
                //            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                //            varJobEntryID, varJobEntryreferenceID, 1) == true)
                //            {
                //                lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString();
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}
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
            //  Log("btnSave_Click started on " + System.DateTime.Now, w);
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
                    //const string pconst_LOCID = "LocationID";
                    //HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    //int varLocationID = 0;
                    //if (LOCID != null)
                    //{
                    //    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                    //}
                    int varLocationID = Convert.ToInt32(cmblocation.SelectedValue);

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
                        btnCancel_Click(null, null);
                        lblMessage.Text = "Success";
                        imgLogo.Visible = true;
                        imgLogo.ImageUrl = "~/Image/ThumsUp.jpg";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
                    }
                }
                catch (Exception ex)
                {
                    imgLogo.Visible = true;
                    imgLogo.ImageUrl = "~/Image/ThumsDown.jpg";
                    lblMessage.Text = "Failed.. Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCancel);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
            // Log("btnSave_Click Ended on " + System.DateTime.Now, w);
            // }
            //  file.Close();
        }

        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            lblMessage.Text = "";
            imgLogo.Visible = false;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartmentType,
                txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow, (byte)BL_Common.Common.Enum_DepartmentTypeID.Production);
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
            if (ViewState["JobEntry_Cart"] != null)
            {
                (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Rows.Clear();
                grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                grdJobProcessInformation.DataBind();
            }
            if (ViewState["Skip_Multiple"] != null)
            {
                (ViewState["Skip_Multiple"] as DataSet).Tables[0].Rows.Clear();
                grdSkipped.DataSource = (ViewState["Skip_Multiple"] as DataSet);
                grdSkipped.DataBind();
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

                if (ViewState["JobEntry_Cart"] != null)
                {
                    (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Rows.Clear();
                    grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                    grdJobProcessInformation.DataBind();
                }
                if (ViewState["Skip_Multiple"] != null)
                {
                    (ViewState["Skip_Multiple"] as DataSet).Tables[0].Rows.Clear();
                    grdSkipped.DataSource = (ViewState["Skip_Multiple"] as DataSet);
                    grdSkipped.DataBind();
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartmentType:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDepartmentID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDepartmentCode);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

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



        protected void txtConfirmEmployeeCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue) == 0)
            {
                hdfConfirmEmployeeID.Value = "";
                txtConfirmEmpCode.Text = "";
                lblMessage.Text = "Please Select location .";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                return;
            }
            //const string pconst_LOCID = "LocationID";
            //HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            //if (LOCID != null)
            //{
            //    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            //}
            varLocationID = Convert.ToInt32(cmblocation.SelectedValue);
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
            if (hdfConfirmEmployeeID.Value != "")
            {
                if (hdfConfirmEmployeeID.Value != "" && hdfConfirmEmployeeID.Value != hdfEmployeeID.Value)
                {
                    txtConfirmEmpCode.Text = "";
                    lblMessage.Text = "Provided Employee and Confirm Employee does not Match.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                }
                else
                {
                    try
                    {
                        DataTable dt;
                        string[] arr = new string[3];
                        arr[0] = "JobEntryNo";
                        arr[1] = "NextStep";
                        arr[2] = "Delete";

                        dt = (ViewState["JobEntry_Cart"] as DataSet).Tables[0].DefaultView.ToTable(true, arr);

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(dt.Rows[i]["Delete"]) == false)
                            {
                                string varJobEntryNo = Convert.ToString(dt.Rows[i]["JobEntryNo"]);

                                if (Convert.ToString(dt.Rows[i]["NextStep"]) == "Skip")
                                {
                                    SkippLastProcess(varJobEntryNo);
                                }
                                else
                                {
                                    Normal_Process(varJobEntryNo, false, Convert.ToInt32(hdfConfirmEmployeeID.Value == "" ? "0" : hdfConfirmEmployeeID.Value));



                                    ///For Auto process Out   .. last processs | MTBT process
                                    ///

                                    if (Convert.ToBoolean(ViewState["AutoProcessOut"]) == true)
                                    {
                                        DataSet ds_AutoProcess = new DataSet();

                                        ds_AutoProcess = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                        varJobEntryNo.Trim(), 0, objLogin_Information.LoginReferenceID,
                                        Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                        Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 3,
                                        objLogin_Information.LoginRoleTypeID,
                                        Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                        objLogin_Information.LoginUserID);

                                        for (int j = 0; j < ds_AutoProcess.Tables[0].Rows.Count; j++)
                                        {

                                            new BL_Common.Form_Common_Method().Auto_ProcessOut(

                                              Convert.ToString(ds_AutoProcess.Tables[0].Rows[j]["JobEntryNo"]),
                                              Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[j]["JobEntryID"]),
                                              Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[j]["JobEntryReferenceID"]),
                                              Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[j]["ProductID"]),
                                              Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[j]["JobDesignID"]),
                                              Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), false);
                                        }
                                    }

                                    // /

                                }
                            }
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);

                        btnCancel_Click(null, null);
                        lblMessage.Text = "Success";
                        imgLogo.Visible = true;
                        imgLogo.ImageUrl = "~/Image/ThumsUp.jpg";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);

                    }

                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
                    }
                }
            }
            else
            {
                lblMessage.Text = "No record found.";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConfirmEmpCode);
            }
            // }
        }

        #region skipp previous process..
        private void SkippLastProcess(string varJobEntryNo)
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

            Sql_MyDataSet_Productwise = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                              varJobEntryNo, 0, objLogin_Information.LoginReferenceID,
                              Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                              Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 1,
                               objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                objLogin_Information.LoginUserID);

            for (int i = 0; i < Sql_MyDataSet_Productwise.Tables[0].Rows.Count; i++)
            {
                varDoneBySystem = true;
                Sql_MyDataSet_Skipp = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                             varJobEntryNo,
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
                                              0, varJobEntryNo, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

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


                        

                        if (Convert.ToBoolean(ViewState["IssueReceive_AtOnce"]) == false && Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["IssuedReceivedTypeID"]) == 3 && Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]) != Convert.ToInt32(hdfProcessID.Value)) // no action taken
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
                                              Convert.ToInt32(Sql_MyDataSet_Productwise.Tables[0].Rows[i]["ProductID"]), 0, 0, varJobEntryNo, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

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
                                    Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]));
                            }
                        }

                        else if (Convert.ToBoolean(ViewState["IssueReceive_AtOnce"]) == false && Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["IssuedReceivedTypeID"]) == 3 && Convert.ToInt32(Sql_MyDataSet_Skipp.Tables[0].Rows[j]["ProcessID"]) == Convert.ToInt32(hdfProcessID.Value) && Convert.ToBoolean(ViewState["AutoProcessOut"]) == true) // no action taken
                        {
                            ///For Auto process Out   .. last processs | MTBT process
                            ///

                            if (Convert.ToBoolean(ViewState["AutoProcessOut"]) == true)
                            {
                                DataSet ds_AutoProcess = new DataSet();

                                ds_AutoProcess = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                                varJobEntryNo.Trim(), 0, objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 3,
                                objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOUID.Value == "" ? "0" : hdfOUID.Value),
                                objLogin_Information.LoginUserID);

                                for (int z = 0; z < ds_AutoProcess.Tables[0].Rows.Count; z++)
                                {

                                    new BL_Common.Form_Common_Method().Auto_ProcessOut(

                                      Convert.ToString(ds_AutoProcess.Tables[0].Rows[z]["JobEntryNo"]),
                                      Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[z]["JobEntryID"]),
                                      Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[z]["JobEntryReferenceID"]),
                                      Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[z]["ProductID"]),
                                      Convert.ToInt32(ds_AutoProcess.Tables[0].Rows[z]["JobDesignID"]),
                                      Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), false);
                                }
                            }

                            // /
                        }
                    }
                }
            }

        }

        protected void SaveDetails(bool varDoneBySystem, int varSystemID, int varDepartmentID, int varProcessID)
        {
            lblMessage.Text = "";
            imgLogo.Visible = false;

            if (Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue) == 0)
            {
                lblMessage.Text = "Please Select location .";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmblocation);
                return;
            }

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
                    //const string pconst_LOCID = "LocationID";
                    //HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    //int varLocationID = Convert.ToInt32(LOCID == null ? "0" : LOCID[pconst_LOCID]);


                    int varLocationID = Convert.ToInt32(cmblocation.SelectedValue);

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

        private void Normal_Process(string varJobEntryNo, bool varDoneBySystem, int varSystemID)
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
                0, 0, 0, 0, 0, varJobEntryNo, "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["PP_TJobProcess_Detail_BarCode"] = Sql_MyDataSet;
                SaveDetails(varDoneBySystem, varSystemID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value));
            }
        }
        #endregion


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
        protected void grdJobProcessInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = (ViewState["JobEntry_Cart"] as DataSet);
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                ViewState["JobEntry_Cart"] = SQL_MyDataSet_Detail_Information;
                //  ViewState["SetReadOnlyColumn"] = true;
                grdJobProcessInformation.Rebind();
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

                BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobProcessInformation, (ViewState["JobEntry_Cart"] as DataSet).Tables[0], "Edit", "Delete", i);

            }



        }

        protected void grdJobProcessInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtEmpCode.Text = "";
            hdfEmployeeID.Value = "";
            txtImpressionNo.Text = "";
            txtConfirmEmp.Text = "";
            txtConfirmEmpCode.Text = "";
            hdfConfirmEmployeeID.Value = "";
            lblMessage.Text = "";
            imgLogo.Visible = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmpCode);
            if (ViewState["JobEntry_Cart"] != null)
            {
                (ViewState["JobEntry_Cart"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["JobEntry_Cart"] as DataSet).AcceptChanges();
                grdJobProcessInformation.DataSource = (ViewState["JobEntry_Cart"] as DataSet);
                grdJobProcessInformation.DataBind();
            }
            if (ViewState["Skip_Multiple"] != null)
            {
                (ViewState["Skip_Multiple"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["Skip_Multiple"] as DataSet).AcceptChanges();
                grdSkipped.DataSource = (ViewState["Skip_Multiple"] as DataSet);
                grdSkipped.DataBind();
            }

        }

        public string ValidationErrorMessage(DataSet dataset)
        {
            if (dataset.Tables[0].Rows.Count > 0)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DateTime JobEntryDate = Convert.ToDateTime(dataset.Tables[0].Rows[0]["JobEntryDate"].ToString() == "" ? objLogin_Information.NullDate : dataset.Tables[0].Rows[0]["JobEntryDate"]);
                int LocationID = Convert.ToInt32(dataset.Tables[0].Rows[0]["LocationID"].ToString() == "" ? "0" : dataset.Tables[0].Rows[0]["LocationID"].ToString());

                string ErrMsg = "";

                //if (LocationID != 0 && LocationID != Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue))
                //{
                //    string lastLocation = dataset.Tables[0].Rows[0]["Location"].ToString();
                //    ErrMsg = "This IMP. NO. has been last processed at Location: " + lastLocation + " , so the current location should be the same.";
                //}
              //  else 
                if (objLogin_Information.LoginFinYearEndingDate < JobEntryDate) // ||  //JobEntryDate < objLogin_Information.LoginFinYearStartingDate
                {
                    ErrMsg = "Your login financial year is not proper to process this job, kindly logout and login in current financial year.";
                }
                return ErrMsg;
            }
            else
            {
                return "";
            }
        }

        protected void grdSkipped_PreRender(object sender, EventArgs e)
        {

        }

        protected void grdSkipped_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        protected void grdSkipped_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {

        }


    }


}
