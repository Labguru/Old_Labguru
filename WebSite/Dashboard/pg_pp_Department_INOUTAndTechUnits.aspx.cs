using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Department_INOUTAndTechUnits : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";
        const string pconst_ProcessID = "ProcessID";
        const string pconst_ProcessCode = "ProcessCode";
        const string pconst_Process = "Process";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lnkSU.Click += lnkSU_Click;
                lnkM.Click += lnkM_Click;
                lnkT.Click += lnkT_Click;
                lnkW.Click += lnkW_Click;
                lnkTH.Click += lnkTH_Click;
                lnkF.Click += lnkF_Click;
                lnkS.Click += lnkS_Click;
                lnkTotal.Click += lnkTotal_Click;
                lnkbtnIN.Click += lnkbtnIN_Click;
                lnkbtnOUT.Click += lnkbtnOUT_Click;
                lnk8.Click += Lnk8_Click;
                lnkRush1.Click += LnkRush1_Click;
                lnkRush2.Click += LnkRush2_Click;

                lnkbtn1Hr.Click += Lnkbtn1Hr_Click;
                lnkbtn2Hr.Click += Lnkbtn2Hr_Click;
                lnkbtn3Hr.Click += Lnkbtn3Hr_Click;
                lnkbtn4Hr.Click += Lnkbtn4Hr_Click;
                lnkbtn5Hr.Click += Lnkbtn5Hr_Click;
                lnkbtn6Hr.Click += Lnkbtn6Hr_Click;
                lnkbtn1Unit.Click += Lnkbtn1Unit_Click;
                lnkbtn2Unit.Click += Lnkbtn2Unit_Click;
                lnkbtn4Unit.Click += Lnkbtn4Unit_Click;
                lnkbtnDueToday.Click += LnkbtnDueToday_Click;
                lnkbtnDueTomorrow.Click += LnkbtnDueTomorrow_Click;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblastWeek, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_LastWeek, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    ViewState["Filter"] = cmblastWeek.SelectedValue;
                    ViewState["SetReadOnlyColumn"] = true;
                    ViewState["SetReadOnlyColumn_DB"] = true;
                    ViewState["SetReadOnlyColumn_DB_INOUT"] = true;
                    ViewState["oldImpressionNo_Confirmation"] = false;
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
                        //pnlMain.Visible = false;
                        ajxmngr.Alert("Alert : Please ask Admin to set Process Location for this system!");
                        lblMessage.Text = "Alert : Please ask Admin to set Process Location for this system!";
                        return;
                    }
                    else
                    {
                        lblScreenInformation.Text = "DEPARTMENT IN/OUT MOVEMENT && TECHNICIAN UNITS";

                    }
                    //if (objLogin_Information.LoginUserID != 1)**other than admin User Disable Location**
                    //{
                    //    cmblocation.Enabled = false;
                    //}

                    Fill_Combo();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    HttpCookie Is_Dept_Fixed = Request.Cookies[pconst_Is_Dept_Fixed];
                    bool ChkIsDeptFix;
                    ChkIsDeptFix = (Is_Dept_Fixed == null ? false : Convert.ToBoolean(Is_Dept_Fixed[pconst_Is_Dept_Fixed]));

                    HttpCookie DeptID = Request.Cookies[pconst_DeptID];
                    cmbDepartment.SelectedValue = (DeptID == null ? "" : DeptID[pconst_DeptID].ToString());

                    HttpCookie ProcessID = Request.Cookies[pconst_ProcessID];
                    hdfProcessID.Value = (ProcessID == null ? "" : ProcessID[pconst_ProcessID].ToString());

                    HttpCookie ProcessCode = Request.Cookies[pconst_ProcessCode];
                    txtProcessCode.Text = (ProcessCode == null ? "" : ProcessCode[pconst_ProcessCode].ToString());

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                    }


                    if (ChkIsDeptFix == true)
                    {
                        cmbDepartment.Enabled = false;
                    }

                    if (cmbDepartment.SelectedValue == "0" || hdfProcessID.Value == "" || cmblocation.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Alert : Please ask Admin to set default values in system configuration!");
                        lblMessage.Text = "Alert : Please ask Admin to set default values in system configuration!";
                        return;
                    }
                  
                    RefreshGrid(0, 1);
                    SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);

                    Table2.Style.Add("display", "block");
                    Table3.Style.Add("display", "none");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode, txtProcessCode.ID, imgbtnProcessCode.ID, "", 0, "");
                    if (objLogin_Information.LoginUserID != 1)
                    {
                        cmblocation.Enabled = false;
                        cmblastWeek.Enabled = false;
                        cmbDepartment.Enabled = false;
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }
            }
        }

        private void LnkRush2_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 6); ///situation 6 for 2 day rush
        }

        private void LnkRush1_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 5);///situation 5 for 1 day rush
        }

        private void Lnk8_Click(object sender, EventArgs e)
        {
            RefreshGrid(8, 1);
        }

        void lnkSU_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkSU.TabIndex, 1);
        }

        void lnkTotal_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 1);
        }

        void lnkS_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkS.TabIndex, 1);
        }

        void lnkF_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkF.TabIndex, 1);
        }

        void lnkTH_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkTH.TabIndex, 1);
        }

        void lnkW_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkW.TabIndex, 1);
        }

        void lnkT_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkT.TabIndex, 1);
        }

        void lnkM_Click(object sender, EventArgs e)
        {
            RefreshGrid(lnkM.TabIndex, 1);
        }

        private void lnkbtnIN_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 2);
        }

        private void lnkbtnOUT_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 3);
        }



        private void RefreshGrid(int day, byte varSituationID)
        {

            try
            {
                Table2.Style.Add("display", "block");
                Table3.Style.Add("display", "none");
                lblMessage.Text = "";
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



                TimeSpan varTimeIn = new TimeSpan();
                DateTime varTimeFrom, varTimeTo;
                TimeSpan varTimeOut = new TimeSpan();

                if (ViewState["FromTime"] != null)
                {
                    varTimeIn = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                    varTimeOut = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                }

                varTimeFrom = objLogin_Information.NullDate;
                varTimeFrom = varTimeFrom.AddMinutes(varTimeIn.TotalMinutes);
                varTimeTo = objLogin_Information.NullDate;
                varTimeTo = varTimeTo.AddMinutes(varTimeOut.TotalMinutes + 30);

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                       1, Convert.ToInt32(cmbDepartment.SelectedValue), "", 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue),
                       day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),0);


                DataView view = new DataView(SQL_MyDataSet_Detail_Information.Tables[0]);
                DataTable distinctValues = view.ToTable(true, "TransactionNumber");

                // lblCount.Text = "No. of Record(s) : " + distinctValues.Rows.Count;
                if (day == 0)
                    lnkTotal.Text = distinctValues.Rows.Count.ToString();

                if (SQL_MyDataSet_Detail_Information != null)
                {
                    string varTransactioNumber = "";
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        varTransactioNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransactionNumber"].ToString();
                        if (varTransactioNumber != "")
                        {
                            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("TransactionNumber = '" + varTransactioNumber + "'");
                            if (dr.Length > 1)
                            {
                                for (int j = 1; j < dr.Length; j++)
                                {
                                    dr[j]["TransactionNumber"] = "";
                                }
                            }
                        }
                    }
                }

                ViewState["SetReadOnlyColumn_DB"] = true;
                ViewState["PP_TDepartment_INOUT1"] = SQL_MyDataSet_Detail_Information;
                grdDeptInOutDashboard.DataSource = SQL_MyDataSet_Detail_Information;
                grdDeptInOutDashboard.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdDeptInOutDashboard.Rebind();

                grdInOutDashboardCases_1.DataSource = SQL_MyDataSet_Detail_Information.Tables[3];
                grdInOutDashboardCases_1.DataBind();
                grdInOutDashboardCases_2.DataSource = SQL_MyDataSet_Detail_Information.Tables[3];
                grdInOutDashboardCases_2.DataBind();


                grdInOutDashboardCases_3.DataSource = SQL_MyDataSet_Detail_Information.Tables[4];
                grdInOutDashboardCases_3.DataBind();
                grdInOutDashboardCases_4.DataSource = SQL_MyDataSet_Detail_Information.Tables[4];
                grdInOutDashboardCases_4.DataBind();

                lnkM.Text = "0";
                lnkT.Text = "0";
                lnkW.Text = "0";
                lnkTH.Text = "0";
                lnkF.Text = "0";
                lnkS.Text = "0";
                lnkSU.Text = "0";

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count > 0)
                {
                    lnkM.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["CDay"].ToString();
                    lnkT.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[1]["CDay"].ToString();
                    lnkW.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[2]["CDay"].ToString();
                    lnkTH.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[3]["CDay"].ToString();
                    lnkF.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[4]["CDay"].ToString();
                    lnkS.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[5]["CDay"].ToString();
                    lnkSU.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[6]["CDay"].ToString();

                    lnkM.TabIndex = 7;
                    lnkT.TabIndex = 6;
                    lnkW.TabIndex = 5;
                    lnkTH.TabIndex = 4;
                    lnkF.TabIndex = 3;
                    lnkS.TabIndex = 2;
                    lnkSU.TabIndex = 1;

                    Day1.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["Day"].ToString();
                    Day2.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[1]["Day"].ToString();
                    Day3.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[2]["Day"].ToString();
                    Day4.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[3]["Day"].ToString();
                    Day5.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[4]["Day"].ToString();
                    Day6.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[5]["Day"].ToString();
                    Day7.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[6]["Day"].ToString();

                }

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[5].Rows.Count > 0)
                {
                    lnkbtn1Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["1"].ToString();
                    lnkbtn2Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["2"].ToString();
                    lnkbtn3Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["3"].ToString();
                    lnkbtn4Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["4"].ToString();
                    lnkbtn5Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["5"].ToString();
                }

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[9].Rows.Count > 0)
                {
                    lnkbtn6Hr.Text = SQL_MyDataSet_Detail_Information.Tables[9].Rows[0]["Count"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[6].Rows.Count > 0)
                {
                    lnkbtn1Unit.Text = SQL_MyDataSet_Detail_Information.Tables[6].Rows[0]["Count"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[7].Rows.Count > 0)
                {
                    lnkbtn2Unit.Text = SQL_MyDataSet_Detail_Information.Tables[7].Rows[0]["Count"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[8].Rows.Count > 0)
                {
                    lnkbtn4Unit.Text = SQL_MyDataSet_Detail_Information.Tables[8].Rows[0]["Count"].ToString();
                }

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[10].Rows.Count > 0)
                {
                    lnkbtnDueToday.Text = SQL_MyDataSet_Detail_Information.Tables[10].Rows[0]["Count"].ToString();
                }

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[11].Rows.Count > 0)
                {
                    lnkbtnDueTomorrow.Text = SQL_MyDataSet_Detail_Information.Tables[11].Rows[0]["Count"].ToString();
                }
                RefreshColor();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        [System.Web.Services.WebMethod]
        public static string RefreshGridAjax(string departmentID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);

            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                   1, Convert.ToInt32(departmentID), "", 1, 1,
                    objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, "",0);

            String daresult = null;


            daresult = DataSetToJSON(SQL_MyDataSet_Detail_Information);
            return daresult;

        }

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        public static string DataSetToJSON(DataSet ds)
        {

            Dictionary<string, object> dict = new Dictionary<string, object>();
            foreach (DataTable dt in ds.Tables)
            {
                object[] arr = new object[dt.Rows.Count + 1];

                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    arr[i] = dt.Rows[i].ItemArray;
                }

                dict.Add(dt.TableName, arr);
            }

            JavaScriptSerializer json = new JavaScriptSerializer();
            return json.Serialize(dict);
        }
        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnRefreshUnits_Click(object sender, EventArgs e)
        {
            if (hdfProcessID.Value != "" && hdfProcessID.Value != "0")
            {
                SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
            }
            else
            {
                ajxmngr.Alert("Please Provide Process");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
            }
        }
        protected void btnRefreshDeptDets_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 1);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {                                  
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
                                                    //Neha
                                                    SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                                                    //Neha
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        protected void grdDeptInOutDashboard_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["SetReadOnlyColumn_DB"] = true;
            grdDeptInOutDashboard.Rebind();
        }
        protected void grdDeptInOutDashboard_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDeptInOutDashboard.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet);
            }
        }

        protected void grdDeptInOutDashboard_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //  RefreshGrid();
        }

        protected void grdDeptInOutDashboard_PreRender(object sender, EventArgs e)
        {
            try
            {
                if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
                {
                    for (int i = 0; i < grdDeptInOutDashboard.Items.Count; i++)
                    {
                        if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "1")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[6]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "2")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[5]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "3")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[4]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "4")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[3]["Color"].ToString());
                        }

                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "5")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[2]["Color"].ToString());

                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "6")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[1]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "7")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[0]["Color"].ToString());
                        }
                        else if (Convert.ToInt32(grdDeptInOutDashboard.Items[i]["CDay"].Text) > 7)
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[7]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "-1")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[8]["Color"].ToString());
                        }
                        else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "-2")
                        {
                            grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[9]["Color"].ToString());
                        }
                        (grdDeptInOutDashboard.Items[i]["PStatus"].Controls[1] as LinkButton).ForeColor = System.Drawing.Color.Black;

                        if (grdDeptInOutDashboard.Items[i].BackColor == System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[5]["Color"].ToString()))
                        {
                            for (int j = 0; j < grdDeptInOutDashboard.Items[i].Cells.Count; j++)
                            {
                                grdDeptInOutDashboard.Items[i].Cells[j].ForeColor = System.Drawing.Color.White;
                            }
                            (grdDeptInOutDashboard.Items[i]["PStatus"].Controls[1] as LinkButton).ForeColor = System.Drawing.Color.White;
                        }
                    }
                    ViewState["SetReadOnlyColumn_DB"] = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        protected void cmbDepartment_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            lblMessage.Text = "";
            // RefreshGrid(0, 1);
            txtProcessCode.Text = "";
            hdfProcessID.Value = "";
        }

        private void RefreshColor()
        {
            try
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                if ((ViewState["PP_TDepartment_INOUT1"] as DataSet) != null && (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor1", "SetColor('7','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[0]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor2", "SetColor('6','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[1]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor3", "SetColor('5','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[2]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor4", "SetColor('4','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[3]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor5", "SetColor('3','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[4]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor6", "SetColor('2','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[5]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor7", "SetColor('1','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[6]["Color"].ToString() + "');", true);

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor0", "SetColor('8','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[7]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor-1", "SetColor('9','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[8]["Color"].ToString() + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor-2", "SetColor('10','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[9]["Color"].ToString() + "');", true);


                    lnkbtnIN.Text = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["IN"].ToString();
                    lnkbtnOUT.Text = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["OUT"].ToString();
                    lnkRush1.Text = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Rush1"].ToString();
                    lnkRush2.Text = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Rush2"].ToString();
                    lnk8.Text = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["SevenPlus"].ToString();

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }       
        protected void lnkbtnProgress_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField JobEntryID = (HiddenField)item.FindControl("JobEntryID");
            HiddenField ReferenceID = (HiddenField)item.FindControl("ReferenceID");
            HiddenField TransactionNumber = (HiddenField)item.FindControl("TransactionNumber");
            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1_pro", "Open_JobProgressDetail(" + JobEntryID.Value + ", " + ReferenceID.Value + ",3036 ,'" + TransactionNumber.Value + "');", true);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeptInOutDashboard);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
          //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmblastWeek, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_LastWeek, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            ViewState["Filter"] = cmblastWeek.SelectedValue;
            //   cmbDepartment_SelectedIndexChanged(null, null);
            //  SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Refresh", "Refresh();", true);
        }

        protected void lnkbtnCases_IN_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ViewState["FromTime"] = (sender as LinkButton).ToolTip;
            lblTime.Text = "IN Details for time slot : " + (sender as LinkButton).ToolTip;
            ViewState["Filter"] = cmblastWeek.SelectedValue;
            RefreshGrid_INOUT(0, 2);
            tltpINOUTDetails.Show();

        }
        protected void lnkbtnCases_OUT_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ViewState["FromTime"] = (sender as LinkButton).ToolTip;
            ViewState["Filter"] = cmblastWeek.SelectedValue;
            lblTime.Text = "OUT Details for time slot : " + (sender as LinkButton).ToolTip;
            RefreshGrid_INOUT(0, 3);
            tltpINOUTDetails.Show();
        }

        protected void grdInOutDashboardCases_1_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInOutDashboardCases_1.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[3];
            }
        }

        protected void grdInOutDashboardCases_1_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varHour = 0, varMin = 0;
                string varHM = "";
                varHour = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Hour;
                varMin = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Minute;
                varHM = varMin < 30 ? varHour + ":" + "00" : varHour + ":" + "30";
                for (int i = 0; i < grdInOutDashboardCases_1.Items.Count; i++)
                {
                    grdInOutDashboardCases_1.Items[i].Edit = true;
                    if (System.DateTime.Now.Hour <= 11)
                    {
                        grdInOutDashboardCases_1.Items[i].Cells[GetColumnIndexByUniqueNameUnits(grdInOutDashboardCases_1, varHM) + 2].BackColor = System.Drawing.Color.GreenYellow;
                    }
                }

                // grdInOutDashboardCases_1.Rebind();
                //ViewState["SetReadOnlyColumn_DB"] = false;
            }
        }

        private int GetColumnIndexByUniqueNameUnits(RadGrid grid, string uniquename)
        {
            try
            {
                foreach (GridColumn Gcol in grid.Columns)
                {
                    if (Gcol.UniqueName.ToLower().Trim() == uniquename.ToLower().Trim())
                    {
                        return grid.Columns.IndexOf(Gcol);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return -1;
        }

        protected void grdInOutDashboardCases_2_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInOutDashboardCases_2.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[3];
            }
        }

        protected void grdInOutDashboardCases_2_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varHour = 0, varMin = 0;
                string varHM = "";
                varHour = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Hour;
                varMin = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Minute;
                varHM = varMin < 30 ? varHour + ":" + "00" : varHour + ":" + "30";

                for (int i = 0; i < grdInOutDashboardCases_2.Items.Count; i++)
                {
                    grdInOutDashboardCases_2.Items[i].Edit = true;
                    if (System.DateTime.Now.Hour > 11)
                    {
                        grdInOutDashboardCases_2.Items[i].Cells[GetColumnIndexByUniqueNameUnits(grdInOutDashboardCases_2, varHM) + 2].BackColor = System.Drawing.Color.GreenYellow;
                    }
                }
                //  grdInOutDashboardCases_2.Rebind();
                //   ViewState["SetReadOnlyColumn_DB"] = false;
            }
        }

        protected void grdInOutDashboardCases_3_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInOutDashboardCases_3.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[4];
            }
        }

        protected void grdInOutDashboardCases_3_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varHour = 0, varMin = 0;
                string varHM = "";
                varHour = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Hour;
                varMin = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Minute;
                varHM = varMin < 30 ? varHour + ":" + "00" : varHour + ":" + "30";
                for (int i = 0; i < grdInOutDashboardCases_3.Items.Count; i++)
                {
                    grdInOutDashboardCases_3.Items[i].Edit = true;
                    if (System.DateTime.Now.Hour <= 11)
                    {
                        grdInOutDashboardCases_3.Items[i].Cells[GetColumnIndexByUniqueNameUnits(grdInOutDashboardCases_3, varHM) + 2].BackColor = System.Drawing.Color.GreenYellow;
                    }
                }
                // grdInOutDashboardCases_3.Rebind();
                // ViewState["SetReadOnlyColumn_DB"] = false;
            }
        }

        protected void grdInOutDashboardCases_4_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInOutDashboardCases_4.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[4];
            }
        }

        protected void grdInOutDashboardCases_4_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varHour = 0, varMin = 0;
                string varHM = "";
                varHour = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Hour;
                varMin = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate().Minute;
                varHM = varMin < 30 ? varHour + ":" + "00" : varHour + ":" + "30";
                for (int i = 0; i < grdInOutDashboardCases_4.Items.Count; i++)
                {
                    grdInOutDashboardCases_4.Items[i].Edit = true;
                    if (System.DateTime.Now.Hour > 11)
                    {
                        grdInOutDashboardCases_4.Items[i].Cells[GetColumnIndexByUniqueNameUnits(grdInOutDashboardCases_4, varHM) + 2].BackColor = System.Drawing.Color.GreenYellow;
                    }
                }
                //grdInOutDashboardCases_4.Rebind();
                //  ViewState["SetReadOnlyColumn_DB"] = false;
            }
        }


        protected void grdINOUTDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["SetReadOnlyColumn_DB"] = true;
            grdINOUTDetails.Rebind();
        }

        protected void grdINOUTDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdINOUTDetails.DataSource = (ViewState["PP_TDepartment_INOUT1"] as DataSet);
            }
        }

        protected void grdINOUTDetails_PreRender(object sender, EventArgs e)
        {
            try
            {
                if ((bool)ViewState["SetReadOnlyColumn_DB_INOUT"] == true)
                {
                    for (int i = 0; i < grdINOUTDetails.Items.Count; i++)
                    {
                        if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "1")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[6]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "2")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[5]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "3")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[4]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "4")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[3]["Color"].ToString());
                        }

                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "5")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[2]["Color"].ToString());

                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "6")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[1]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "7")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[0]["Color"].ToString());
                        }
                        else if (Convert.ToInt32(grdINOUTDetails.Items[i]["CDay"].Text) > 7)
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[7]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "-1")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[8]["Color"].ToString());
                        }
                        else if (grdINOUTDetails.Items[i]["CDay"].Text.ToString() == "-2")
                        {
                            grdINOUTDetails.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[9]["Color"].ToString());
                        }
                        (grdINOUTDetails.Items[i]["PStatus"].Controls[1] as LinkButton).ForeColor = System.Drawing.Color.Black;

                        if (grdINOUTDetails.Items[i].BackColor == System.Drawing.ColorTranslator.FromHtml((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[1].Rows[5]["Color"].ToString()))
                        {
                            for (int j = 0; j < grdINOUTDetails.Items[i].Cells.Count; j++)
                            {
                                grdINOUTDetails.Items[i].Cells[j].ForeColor = System.Drawing.Color.White;
                            }
                            (grdINOUTDetails.Items[i]["PStatus"].Controls[1] as LinkButton).ForeColor = System.Drawing.Color.White;
                        }
                    }
                    ViewState["SetReadOnlyColumn_DB_INOUT"] = false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        private void RefreshGrid_INOUT(int day, byte varSituationID)
        {
            lblMessage.Text = "";
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                TimeSpan varTimeIn = new TimeSpan();
                DateTime varTimeFrom, varTimeTo;
                TimeSpan varTimeOut = new TimeSpan();
                if (ViewState["FromTime"] != null)
                {
                    varTimeIn = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                    varTimeOut = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                }

                varTimeFrom = objLogin_Information.NullDate;
                varTimeFrom = varTimeFrom.AddMinutes(varTimeIn.TotalMinutes);
                varTimeTo = objLogin_Information.NullDate;
                varTimeTo = varTimeTo.AddMinutes(varTimeOut.TotalMinutes + 30);

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                       1, Convert.ToInt32(cmbDepartment.SelectedValue), "", 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue), day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),0);


                if (SQL_MyDataSet_Detail_Information != null)
                {
                    string varTransactioNumber = "";
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        varTransactioNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransactionNumber"].ToString();
                        if (varTransactioNumber != "")
                        {
                            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("TransactionNumber = '" + varTransactioNumber + "'");
                            if (dr.Length > 1)
                            {
                                for (int j = 1; j < dr.Length; j++)
                                {
                                    dr[j]["TransactionNumber"] = "";
                                }
                            }
                        }
                    }
                }

                ViewState["SetReadOnlyColumn_DB_INOUT"] = true;
                ViewState["PP_TDepartment_INOUT1"] = SQL_MyDataSet_Detail_Information;
                grdINOUTDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdINOUTDetails.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdINOUTDetails.Rebind();
                RefreshColor();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdINOUTDetails);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }


        private void Lnkbtn4Unit_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "4";
            lblTime.Text = "4 Unit Cases";
            RefreshGrid_INOUT(0, 7); /// cases with 4 units
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn2Unit_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "2";
            lblTime.Text = "2 Unit Cases";
            RefreshGrid_INOUT(0, 7); /// cases with 2 nd 3 units
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn1Unit_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "1";
            lblTime.Text = "1 Unit Cases";
            RefreshGrid_INOUT(0, 7); /// cases with 1 units
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn6Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "6";
            lblTime.Text = "More than 6 Unit Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 6 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn5Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "5";
            lblTime.Text = "5 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 5 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn4Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "4";
            lblTime.Text = "4 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 4 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn3Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "3";
            lblTime.Text = "3 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 3 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn2Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "2";
            lblTime.Text = "2 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 2 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn1Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "1";
            lblTime.Text = "1 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 1 hr
            tltpINOUTDetails.Show();
        }
        private void LnkbtnDueTomorrow_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //ViewState["Filter"] = "Today";
            ViewState["Filter"] = objLogin_Information.ServerDate.Date.AddDays(1).Day;
            lblTime.Text = "Due Today";
            RefreshGrid_INOUT(0, 9); /// due today
            tltpINOUTDetails.Show();
        }

        private void LnkbtnDueToday_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //  ViewState["Filter"] = "Tomorrow";
            ViewState["Filter"] = objLogin_Information.ServerDate.Date.AddDays(1).Day;
            lblTime.Text = "Due Tomorrow";
            RefreshGrid_INOUT(0, 9); /// due today 
            tltpINOUTDetails.Show();
        }

        protected void cmblastWeek_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewState["Filter"] = cmblastWeek.SelectedValue;
           // RefreshGrid_OnlyINOUT(0, 10); /// due today
        }

        private void RefreshGrid_OnlyINOUT(int day, byte varSituationID)
        {
            try
            {
                lblMessage.Text = "";
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



                TimeSpan varTimeIn = new TimeSpan();
                DateTime varTimeFrom, varTimeTo;
                TimeSpan varTimeOut = new TimeSpan();

                if (ViewState["FromTime"] != null)
                {
                    varTimeIn = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                    varTimeOut = Convert.ToDateTime(ViewState["FromTime"]).TimeOfDay;
                }
                varTimeFrom = objLogin_Information.NullDate;
                varTimeFrom = varTimeFrom.AddMinutes(varTimeIn.TotalMinutes);
                varTimeTo = objLogin_Information.NullDate;
                varTimeTo = varTimeTo.AddMinutes(varTimeOut.TotalMinutes + 30);

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                       1, Convert.ToInt32(cmbDepartment.SelectedValue), "", 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue), day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),0);

                ViewState["SetReadOnlyColumn_DB"] = true;
                ViewState["PP_TDepartment_INOUT1"] = SQL_MyDataSet_Detail_Information;

                grdInOutDashboardCases_1.DataSource = SQL_MyDataSet_Detail_Information.Tables[3];
                grdInOutDashboardCases_1.DataBind();
                grdInOutDashboardCases_2.DataSource = SQL_MyDataSet_Detail_Information.Tables[3];
                grdInOutDashboardCases_2.DataBind();

                grdInOutDashboardCases_3.DataSource = SQL_MyDataSet_Detail_Information.Tables[4];
                grdInOutDashboardCases_3.DataBind();
                grdInOutDashboardCases_4.DataSource = SQL_MyDataSet_Detail_Information.Tables[4];
                grdInOutDashboardCases_4.DataBind();

                RefreshColor();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        protected void cmblocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
           // cmbDepartment_SelectedIndexChanged(null, null);
        }

        protected void grdProcessDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                if ((grdProcessDetails.EditItems.Count != 0) || (grdProcessDetails.MasterTableView.IsItemInserted == true))
                {
                    e.Canceled = true;
                    return;
                }
                if (e.Item.IsInEditMode == false)
                {
                    const string pconst_LOCID = "LocationID";
                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    int varLocationID = 0;
                    if (LOCID != null)
                    {
                        varLocationID = Convert.ToInt32(cmblocation.SelectedValue);// Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                    }
                    int varIndex = Convert.ToInt32(HiddenField1.Value == "" ? "0" : HiddenField1.Value);
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport_IP('" + cmbDepartment.SelectedValue + "','" + txtProcessCode.Text + "','" + cmblastWeek.SelectedValue + "','" + grdProcessDetails.Items[varIndex]["Employee"].Text + "'," + Convert.ToInt32(varLocationID) + ");", true);
                }
            }
        }

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            lblMessage.Text = ""; 
            try
            {
                if (Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue) != 0)
                {
                    DataRow My_DataRow;

                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProcessCode.Text.Trim(), Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue), true);
                    ViewState["ImageButtonClicked"] = false;
                    hdfProcessID.Value = My_DataRow["ID"].ToString();
                    txtProcessCode.Text = My_DataRow["Description"].ToString();

                    if (hdfProcessID.Value != "")
                    {
                        //Neha
                        SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                        //Neha
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                    }
                }
                else
                {
                    lblMessage.Text = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session_BarCode"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }


        protected void imgbtnProcessCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessCode_TextChanged(sender, e);
        }


        private void SearchDetails(int DepartmentID)
        {
            Table3.Style.Add("display", "block");
            Table2.Style.Add("display", "none");
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            lblMessage.Text = "";

            int varLocationID = 0;
            varLocationID = Convert.ToInt32(cmblocation.SelectedValue);

            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                int varProcessID = 0;
                DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue);
                varProcessID = Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value);

                ds = objWS_ProductionPlanning.RPT_PP_LabTechnician_Live_Count_SingleProcessNew1(
                     DepartmentID, varProcessID, txtProcessCode.Text, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate,
                     Convert.ToInt32("" == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ""), varLocationID,
                     Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                     0, "ok", varProcessID, cmblastWeek.SelectedValue,0,0);

                grdProcessDetails.DataSource = ds.Tables[0];
                grdProcessDetails.DataBind();
                ViewState["DataSource"] = ds;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Search Fail " + ex.Message;
            }
            finally
            {
                //objWS_ProductionPlanning.Dispose();
            }
        }

    }
}