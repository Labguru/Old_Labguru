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
    public partial class pg_pp_TDepartment_INOUT1 : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";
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
                btnTotal.Click += btnTotal_Click;
                lnkTotal.Click += lnkTotal_Click;
                lnkbtnIN.Click += lnkbtnIN_Click;
                lnkbtnOUT.Click += lnkbtnOUT_Click;
                lnk8.Click += Lnk8_Click;
                lnkRush1.Click += LnkRush1_Click;
                lnkRush2.Click += LnkRush2_Click;

                lnkbtn2Hr.Click += Lnkbtn2Hr_Click;
                lnkbtn4Hr.Click += Lnkbtn4Hr_Click;
                lnkbtn6Hr.Click += Lnkbtn6Hr_Click;
                lnkbtn9Hr.Click += Lnkbtn9Hr_Click;
                lnkbtn12Hr.Click += Lnkbtn12Hr_Click;
                lnkbtn15Hr.Click += Lnkbtn15Hr_Click;
                lnkbtn1Unit.Click += Lnkbtn1Unit_Click;
                lnkbtn2Unit.Click += Lnkbtn2Unit_Click;
                lnkbtn4Unit.Click += Lnkbtn4Unit_Click;
                lnkbtnDueToday.Click += LnkbtnDueToday_Click;
                lnkbtnDueTomorrow.Click += LnkbtnDueTomorrow_Click;
                lnkbtnIdle.Click += lnkbtnIdle_Click;
                lnkbtnInProcess.Click += lnkbtnInProcess_Click;
                lnkbtnMultipleProduct.Click += lnkbtnMultipleProduct_Click;
                lnkbtnDueYesterday.Click += lnkbtnDueYesterday_Click;

                lnkbtnTotalPoint.Click += lnkbtnTotalPoint_Click;
                lnkbtnTotalUnit.Click += lnkbtnTotalUnit_Click;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_SDConfig, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobEntry_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblastWeek, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_LastWeek, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    // BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    ViewState["Filter"] = cmblastWeek.SelectedValue;
                    ViewState["SetReadOnlyColumn"] = true;
                    ViewState["SetReadOnlyColumn_DB"] = true;
                    ViewState["SetReadOnlyColumn_DB_INOUT"] = true;
                    ViewState["oldImpressionNo_Confirmation"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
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
                        lblScreenInformation.Text = "DEPT. IN/OUT MOVEMENT FOR LOC. :";
                        lblJobEntryLocation.Text = "ENTRY LOCATION :";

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

                    RefreshGrid(0, 1);
                    //ProcessIdleTime(0);

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDept);
                    ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                    grdDept.DataSource = (DataSet)ViewState["grdDept"];
                    grdDept.Rebind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTDepartmentINOUT);

                    //  BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTDepartmentINOUT , 3146, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
            }
        }

        private void LnkRush2_Click(object sender, EventArgs e)
        {
            lblTime.Text = "2 Day Rush Cases";
            RefreshGrid(lnkRush1.TabIndex, 6); ///situation 6 for 2 day rush
            tltpINOUTDetails.Show();
        }

        private void LnkRush1_Click(object sender, EventArgs e)
        {
            lblTime.Text = "1 Day Rush Cases";
            RefreshGrid(lnkRush1.TabIndex, 5);///situation 5 for 1 day rush
            tltpINOUTDetails.Show();
        }

        private void Lnk8_Click(object sender, EventArgs e)
        {
            lblTime.Text = "7+ Cases";
            RefreshGrid(8, 1);
            tltpINOUTDetails.Show();
        }

        void lnkSU_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkSU.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkTotal_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 1);
            lblTime.Text = "Total Cases";
            tltpINOUTDetails.Show();
        }
        void btnTotal_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 1);
            lblTime.Text = "Total Cases";
        }

        void lnkS_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkS.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkF_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkF.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkTH_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkTH.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkW_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkW.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkT_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkT.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        void lnkM_Click(object sender, EventArgs e)
        {

            RefreshGrid(lnkM.TabIndex, 1);
            SetLableText();
            tltpINOUTDetails.Show();
        }

        private void lnkbtnIN_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 2);
        }

        private void lnkbtnOUT_Click(object sender, EventArgs e)
        {
            RefreshGrid(0, 3);

        }
        private void SetLableText()
        {
            if ((ViewState["PP_TDepartment_INOUT1"] as DataSet) != null && (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[0].Rows.Count > 0)
            {
                DateTime Days = Convert.ToDateTime((ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[0].Rows[0]["Transactiondate"].ToString());
                lblTime.Text = Days.DayOfWeek.ToString() + " Cases";
            }
            else
            {
                lblTime.Text = "";
            }
        }
        private void RefreshGrid(int day, byte varSituationID)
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
                       Convert.ToByte(cmbType.SelectedValue), Convert.ToInt32(cmbDepartment.SelectedValue), txtImpressionNo.Text, 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue),
                       day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),
                       Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue)
                       );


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

                grdINOUTDetails.DataSource = SQL_MyDataSet_Detail_Information;
                grdINOUTDetails.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdINOUTDetails.Rebind();

                lnkM.Text = "0";
                lnkT.Text = "0";
                lnkW.Text = "0";
                lnkTH.Text = "0";
                lnkF.Text = "0";
                lnkS.Text = "0";
                lnkSU.Text = "0";
                lnkRush1.TabIndex = 55;
                lnkRush2.TabIndex = 56;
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
                    lnkbtn2Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["1"].ToString();
                    lnkbtn4Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["2"].ToString();
                    lnkbtn6Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["3"].ToString();
                    lnkbtn9Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["4"].ToString();
                    lnkbtn12Hr.Text = SQL_MyDataSet_Detail_Information.Tables[5].Rows[0]["5"].ToString();
                }

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[9].Rows.Count > 0)
                {
                    lnkbtn15Hr.Text = SQL_MyDataSet_Detail_Information.Tables[9].Rows[0]["Count"].ToString();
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
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[12].Rows.Count > 0)
                {
                    lnkbtnMultipleProduct.Text = SQL_MyDataSet_Detail_Information.Tables[12].Rows[0]["Count"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[13].Rows.Count > 0)
                {
                    lnkbtnDueYesterday.Text = SQL_MyDataSet_Detail_Information.Tables[13].Rows[0]["Count"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[14].Rows.Count > 0)
                {
                    lnkbtnIdle.Text = SQL_MyDataSet_Detail_Information.Tables[14].Rows[0]["Idle"].ToString();
                    lnkbtnInProcess.Text = SQL_MyDataSet_Detail_Information.Tables[14].Rows[0]["InProcess"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[15].Rows.Count > 0)
                {
                    lblEmployeeCount.Text = SQL_MyDataSet_Detail_Information.Tables[15].Rows[0]["EmployeeCount"].ToString();
                }
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[16].Rows.Count > 0)
                {
                    lnkbtnTotalPoint.Text = SQL_MyDataSet_Detail_Information.Tables[16].Rows[0]["AllPoints"].ToString();
                    lnkbtnTotalUnit.Text = SQL_MyDataSet_Detail_Information.Tables[16].Rows[0]["AllUnits"].ToString();
                }
                RefreshColor();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_SDConfig, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_DepartmentTypeID.Production);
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

        protected void txtImpressionNo1_TextChanged(object sender, EventArgs e)
        {

            lblMessage.Text = "";
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string varMessage = "";

                const string pconst_LOCID = "LocationID";
                HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                int varLocationID = 0;
                if (LOCID != null)
                {
                    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                }

                if (cmbType.SelectedValue != "")
                {
                    if (cmbDepartment.SelectedValue != "0")
                    {
                        if (txtImpressionNo.Text != "")
                        {
                            new BL_Common.Form_Common_Method().Validate_TDepartment_INOUT(
                                 Convert.ToByte(cmbType.SelectedValue),
                                 Convert.ToInt32(cmbDepartment.SelectedValue),
                                 txtImpressionNo.Text,
                                 objLogin_Information.LoginUserID,
                                 out varMessage, varLocationID, 0, 0, true, objLogin_Information.LoginOrganizationUnitID);

                            if (varMessage != "")
                            {
                                ajxmngr.Alert(varMessage);
                                lblMessage.Text = varMessage;
                                txtImpressionNo.Text = "";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            }
                            else
                            {
                                // cmbType.SelectedValue = "";
                                // cmbDepartment.SelectedValue = "";
                                txtImpressionNo.Text = "";
                                ajxmngr.Alert("Alert : Department IN Successfull.");
                                lblMessage.Text = "Alert : Department IN Successfull.";
                                RefreshGrid(0, 1);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                            }
                        }
                        else
                        {
                            ajxmngr.Alert("Alert : Please provide Impression No.");
                            lblMessage.Text = "Alert : Please provide Impression No.";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                        }
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        ajxmngr.Alert("Alert : Please provide Department.");
                        lblMessage.Text = "Alert : Please provide Department.";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    }
                }
                else
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Alert : Please provide Movement Type.");
                    lblMessage.Text = "Alert : Please provide Movement Type.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert("Alert : Please provide Movement Type." + ex.Message);
                lblMessage.Text = "Alert : Please provide Movement Type.";
            }
        }



        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBackSave"]) == true)
                            {
                                (ViewState["grdDept"] as DataSet).Tables[0].Rows.Clear();
                                (ViewState["grdDept"] as DataSet).AcceptChanges();
                                grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                                grdDept.Rebind();
                                RefreshGrid(0, 1);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                            }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        protected void cmbDepartment_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            lblMessage.Text = "";
            hdfDoneBYID.Value = "";
            hdfGivenByID.Value = "";
            txtDoneBy.Text = "";
            txtGivenBy.Text = "";
            if (grdDept.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm("Scanned Impression No Details will be clear..Do u still want to proceeed?", btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBackSave"] = true;
            }
            RefreshGrid(0, 1);
            // ProcessIdleTime(0);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        protected void btnRedoCorrection_Click(object sender, EventArgs e)
        {
            RefreshColor();
            lblMessage.Text = "";
            if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm("" + varMessage + "", btnRedoCorrection.ID, hdfSoftwareSubComponentID.ID);
                ViewState["oldImpressionNo_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
            {
                ViewState["oldImpressionNo_Confirmation"] = false;

                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                GirdFor_redoAnd_correction();
            }
            hdfSoftwareSubComponentID.Value = "";
        }
        string varMessage = "";
        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            RefreshColor();
            lblMessage.Text = "";
            try
            {

                if (grdDept.Items.Count == 15)
                {
                    ajxmngr.Alert("Alert : Max 15 Impression Nos are allowed at a time");
                    lblMessage.Text = "Alert : Max 15 Impression Nos are allowed at a time";
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                const string pconst_LOCID = "LocationID";
                HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                int varLocationID = 0;
                if (LOCID != null)
                {
                    varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                }
                varMessage = "";
                if (cmbType.SelectedValue != "")
                {
                    if (cmbDepartment.SelectedValue != "0")
                    {
                        if (txtImpressionNo.Text != "")
                        {
                            new BL_Common.Form_Common_Method().Validate_TDepartment_INOUT(
                                 Convert.ToByte(cmbType.SelectedValue),
                                 Convert.ToInt32(cmbDepartment.SelectedValue),
                                 txtImpressionNo.Text,
                                 objLogin_Information.LoginUserID,
                                 out varMessage, varLocationID, 0, 0, true, objLogin_Information.LoginOrganizationUnitID);

                            if (varMessage == "This is a Redo case." || varMessage == "This is a Correction case.")
                            {
                                btnRedoCorrection_Click(null, null);
                                return;
                            }

                            if (varMessage != "" && Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) != true)
                            {
                                ajxmngr.Alert(varMessage);
                                lblMessage.Text = varMessage;
                                txtImpressionNo.Text = "";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                            }
                            else
                            {
                                //if (varMessage == "Redo Job Process." || varMessage == "Correction Job Process.")
                                //{
                                //    ajxmngr.Alert(varMessage);
                                //}

                                DataRow[] drExisting = (ViewState["grdDept"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and Delete = False");
                                if (drExisting.Length > 0)
                                {
                                    txtImpressionNo.Text = "";
                                    ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                                    lblMessage.Text = "Alert : Provided Impression no. already exists.";
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                    return;
                                }

                                DataRow dr = (ViewState["grdDept"] as DataSet).Tables[0].NewRow();

                                dr["Count"] = grdDept.Items.Count + 1;
                                dr["Edit"] = true;
                                dr["Delete"] = false;
                                dr["TypeID"] = Convert.ToByte(cmbType.SelectedValue);
                                dr["DepartmentID"] = Convert.ToInt32(cmbDepartment.SelectedValue);
                                dr["JobEntryNo"] = txtImpressionNo.Text.Trim().ToUpper();
                                dr["UserID"] = objLogin_Information.LoginUserID;
                                dr["LocationID"] = varLocationID;


                                ViewState["SetReadOnlyColumn"] = true;
                                (ViewState["grdDept"] as DataSet).Tables[0].Rows.Add(dr);
                                grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                                grdDept.DataBind();
                                txtImpressionNo.Text = "";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            }

                        }
                        else
                        {
                            ajxmngr.Alert("Alert : Please provide Impression No.");
                            lblMessage.Text = "Alert : Please provide Impression No.";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                        }
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        ajxmngr.Alert("Alert : Please provide Department.");
                        lblMessage.Text = "Alert : Please provide Department.";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    }
                }
                else
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Alert : Please provide Movement Type.");
                    lblMessage.Text = "Alert : Please provide Department.";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }

            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert(ex.Message);
                lblMessage.Text = ex.Message;
            }

        }


        protected void GirdFor_redoAnd_correction()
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
            DataRow[] drExisting = (ViewState["grdDept"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and Delete = False");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Alert : Provided Impression no. already exists.");
                lblMessage.Text = "Alert : Provided Impression no. already exists.";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            DataRow dr = (ViewState["grdDept"] as DataSet).Tables[0].NewRow();
            dr["Count"] = grdDept.Items.Count + 1;
            dr["Edit"] = true;
            dr["Delete"] = false;
            dr["TypeID"] = Convert.ToByte(cmbType.SelectedValue);
            dr["DepartmentID"] = Convert.ToInt32(cmbDepartment.SelectedValue);
            dr["JobEntryNo"] = txtImpressionNo.Text.Trim().ToUpper();
            dr["UserID"] = objLogin_Information.LoginUserID;
            dr["LocationID"] = varLocationID;
            ViewState["SetReadOnlyColumn"] = true;
            (ViewState["grdDept"] as DataSet).Tables[0].Rows.Add(dr);
            grdDept.DataSource = (ViewState["grdDept"] as DataSet);
            grdDept.DataBind();
            txtImpressionNo.Text = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
        }

        protected void grdDept_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdDept.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDept, (ViewState["grdDept"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }

        }

        protected void grdDept_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDept.DataSource = (DataSet)ViewState["grdDept"];
            }
        }

        protected void grdDept_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = (ViewState["grdDept"] as DataSet);
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                ViewState["SetReadOnlyColumn"] = true;
                grdDept.Rebind();
            }
        }

        protected void txtDoneBy_TextChanged(object sender, EventArgs e)
        {
            try
            {
                RefreshColor();
                lblMessage.Text = "";
                if (cmbType.SelectedValue == "0")
                {
                    txtDoneBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoneBy);
                    ajxmngr.Alert("Alert : Please Select Movement Type");
                    lblMessage.Text = "Alert : Please Select Movement Type";
                    return;
                }
                if (cmbDepartment.SelectedValue == "0")
                {
                    txtDoneBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    ajxmngr.Alert("Alert : Please Select Department");
                    lblMessage.Text = "Alert : Please Select Department";
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDoneBy.Text.Trim(), true, false, txtDoneBy.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.Fifteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfDoneBYID.Value = My_DataRow["ID"].ToString();
                    txtDoneBy.Text = My_DataRow["Code"].ToString() + " - " + My_DataRow["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                }
                else
                {
                    hdfDoneBYID.Value = "";
                    txtDoneBy.Text = "";
                    ajxmngr.Alert("Alert : Invalid Employee");
                    lblMessage.Text = "Alert : Invalid Employee";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoneBy);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

        }
        protected void txtGivenBy_TextChanged(object sender, EventArgs e)
        {
            try
            {
                RefreshColor();
                lblMessage.Text = "";
                if (cmbType.SelectedValue == "0")
                {
                    txtGivenBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                    lblMessage.Text = "Alert : Please Select Movement Type";
                    ajxmngr.Alert("Alert : Please Select Movement Type");

                    return;
                }
                if (cmbDepartment.SelectedValue == "0")
                {
                    txtGivenBy.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    ajxmngr.Alert("Alert : Please Select Department");
                    lblMessage.Text = "Alert : Please Select Department";
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtGivenBy.Text.Trim(), true, false, txtGivenBy.ID, out My_DataRow,
           (byte)BL_Common.Common.Enum_SituationID.Fifteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfGivenByID.Value = My_DataRow["ID"].ToString();
                    txtGivenBy.Text = My_DataRow["Code"].ToString() + " - " + My_DataRow["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    hdfGivenByID.Value = "";
                    txtGivenBy.Text = "";
                    ajxmngr.Alert("Alert : Invalid Employee");
                    lblMessage.Text = "Alert : Invalid Employee";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            //System.Threading.Thread.Sleep(5000);

            RefreshColor();
            lblMessage.Text = "";

            if (cmbType.SelectedValue == "0")
            {
                txtGivenBy.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                ajxmngr.Alert("Alert : Please Select Movement Type");
                lblMessage.Text = "Alert : Please Select Movement Type";
                return;
            }
            else if (cmbDepartment.SelectedValue == "0")
            {
                txtGivenBy.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                ajxmngr.Alert("Alert : Please Select Department");
                lblMessage.Text = "Alert : Please Select Department";
                return;
            }
            else if ((ViewState["grdDept"] as DataSet) != null && (ViewState["grdDept"] as DataSet).Tables[0].Rows.Count == 0)
            {

                ajxmngr.Alert("Alert : Nothing to Save");
                lblMessage.Text = "Alert : Nothing to Save";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            else if (Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value) == 0)
            {

                ajxmngr.Alert("Alert : Please Scan Done by Employee's Barcode");
                lblMessage.Text = "Alert : Please Scan Done by Employee's Barcode";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoneBy);
                return;
            }
            else if (Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value) == 0)
            {

                ajxmngr.Alert("Alert : Please Scan Given by Employee's Barcode");
                lblMessage.Text = "Alert : Please Scan Given by Employee's Barcode";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                return;
            }
            else if (Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value) == Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value))
            {

                ajxmngr.Alert("Alert : Done by Employee & Given by Employee Cannot be Same");
                lblMessage.Text = "Alert : Done by Employee & Given by Employee Cannot be Same";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGivenBy);
                return;
            }

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }
                string varOut = "";
                for (int i = 0; i < (ViewState["grdDept"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                    {
                        new BL_Common.Form_Common_Method().Validate_TDepartment_INOUT(
                                                Convert.ToByte((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["TypeID"]),
                                                Convert.ToInt32((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["DepartmentID"]),
                                                Convert.ToString((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["JobEntryNo"]),
                                                objLogin_Information.LoginUserID,
                                                out varOut, Convert.ToInt32((ViewState["grdDept"] as DataSet).Tables[0].Rows[i]["LocationID"]),
                                                Convert.ToInt32(hdfDoneBYID.Value == "" ? "0" : hdfDoneBYID.Value),
                                                Convert.ToInt32(hdfGivenByID.Value == "" ? "0" : hdfGivenByID.Value),
                                                false, objLogin_Information.LoginOrganizationUnitID);
                    }
                }

                txtImpressionNo.Text = "";
                hdfDoneBYID.Value = "";
                hdfGivenByID.Value = "";
                txtDoneBy.Text = "";
                txtGivenBy.Text = "";
                ajxmngr.Alert("Alert : Department IN Successfull.");
                lblMessage.Text = "Alert : Department IN Successfull.";

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDept);
                ViewState["grdDept"] = SQL_MyDataSet_Detail_Information;
                grdDept.DataSource = (ViewState["grdDept"] as DataSet);
                grdDept.Rebind();
                RefreshGrid(0, 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

            }

            catch (Exception ex)
            {
                txtImpressionNo.Text = ex.Message;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeptInOutDashboard);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmblastWeek, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_LastWeek, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            ViewState["Filter"] = cmblastWeek.SelectedValue;
            cmbDepartment_SelectedIndexChanged(null, null);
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
                ajxmngr.Alert(ex.Message);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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
                       Convert.ToByte(cmbType.SelectedValue), Convert.ToInt32(cmbDepartment.SelectedValue), txtImpressionNo.Text, 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue), day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),
                       Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue)
                       );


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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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

        private void Lnkbtn15Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "15";
            lblTime.Text = "Equal and More than 15 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 15 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn12Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "12";
            lblTime.Text = "12 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 12 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn9Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "9";
            lblTime.Text = "9 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 9 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn6Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "6";
            lblTime.Text = "6 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 6 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn4Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "4";
            lblTime.Text = "4 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 4 hr
            tltpINOUTDetails.Show();
        }

        private void Lnkbtn2Hr_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "2";
            lblTime.Text = "2 Hr Cases";
            RefreshGrid_INOUT(0, 8); /// cases with 2 hr
            tltpINOUTDetails.Show();
        }
        private void LnkbtnDueTomorrow_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //ViewState["Filter"] = "Today";
            ViewState["Filter"] = objLogin_Information.ServerDate.Date.AddDays(1).Day;
            lblTime.Text = "Due Tomorrow";
            RefreshGrid_INOUT(0, 9); /// due today
            tltpINOUTDetails.Show();
        }

        private void LnkbtnDueToday_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //  ViewState["Filter"] = "Tomorrow";
            ViewState["Filter"] = objLogin_Information.ServerDate.Date.Day;
            lblTime.Text = "Due Today";
            RefreshGrid_INOUT(0, 9); /// due today 
            tltpINOUTDetails.Show();
        }
        private void lnkbtnMultipleProduct_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "";
            lblTime.Text = "Multiple Product";
            RefreshGrid_INOUT(0, 12); /// Multiple Product
            tltpINOUTDetails.Show();
        }
        private void lnkbtnDueYesterday_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ViewState["Filter"] = objLogin_Information.ServerDate.Date.AddDays(-1).Day;
            lblTime.Text = "Due Yesterday";
            RefreshGrid_INOUT(0, 9); /// Due Yesterday 
            tltpINOUTDetails.Show();
        }

        protected void cmblastWeek_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewState["Filter"] = cmblastWeek.SelectedValue;
            RefreshGrid_OnlyINOUT(0, 10); /// due today
            //ProcessIdleTime(0);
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
                       Convert.ToByte(cmbType.SelectedValue), Convert.ToInt32(cmbDepartment.SelectedValue), txtImpressionNo.Text, 0, varSituationID,
                       objLogin_Information.ServerDate.Date,
                       objLogin_Information.ServerDate.Date, Convert.ToInt32(cmblocation.SelectedValue), day, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), varTimeFrom, varTimeTo, Convert.ToString(ViewState["Filter"]),
                Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue));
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        protected void cmblocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbDepartment_SelectedIndexChanged(null, null);
        }

        protected void grdDepartmentIdleTime_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepartmentIdleTime.DataSource = (ViewState["DepartmentIdleTime"] as DataTable);
            }
        }

        protected void grdDepartmentIdleTime_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                int varIndex = 0;
                varIndex = Convert.ToInt32(e.CommandArgument);
                int varDepartment, varlocation; int SituationID = 1, varOrganizationUnitID = 0;
                string varIdleTime, varFilter;
                varDepartment = Convert.ToInt32(cmbDepartment.SelectedValue);
                varlocation = Convert.ToInt32(cmblocation.SelectedValue);
                varFilter = Convert.ToString(ViewState["Filter"]);
                varIdleTime = grdDepartmentIdleTime.Items[varIndex]["Idle Time"].Text.ToString();
                varOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue);
                if (varIdleTime != "Total")
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_Department_INOUT1_IdelTime(" + varDepartment + "," + varlocation + ",'" + varFilter + "','" + varIdleTime + "','" + SituationID + "','" + varOrganizationUnitID + "');", true);
                }
            }
        }

        protected void grdDepartmentIdleTime_PreRender(object sender, EventArgs e)
        {
            //if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            //{

            //for (int i = 0; i < grdDepartmentIdleTime.Items.Count; i++)
            //{
            //    if (grdDepartmentIdleTime.Items[i]["Stage"].Text.ToString() == "Total")
            //    {
            //        grdDepartmentIdleTime.Items[i].ForeColor = System.Drawing.Color.Black;
            //        grdDepartmentIdleTime.Items[i].Font.Bold = true;
            //    }
            //}
        }
        private void lnkbtnIdle_Click(object sender, EventArgs e)
        {

            lblTime.Text = "IDLE CASES";
            RefreshGrid_INOUT(0, 10); /// idle circle
            tltpINOUTDetails.Show();
        }
        private void lnkbtnInProcess_Click(object sender, EventArgs e)
        {
            ViewState["Filter"] = "4";
            lblTime.Text = "INPROCESS CASES";
            RefreshGrid_INOUT(0, 11); /// in process circle
            tltpINOUTDetails.Show();
        }

        private void lnkbtnTotalPoint_Click(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report_PandU(
                          Convert.ToInt32(cmbDepartment.SelectedValue), 1, objLogin_Information.ServerDate.Date,
                          Convert.ToInt32(cmblocation.SelectedValue), Convert.ToInt32(cmbOrganizationUnit.SelectedValue), 0);
                grdall.DataSource = SQL_MyDataSet_Detail_Information;
                grdall.DataBind();
                ViewState["Dataset_AllPoints"] = SQL_MyDataSet_Detail_Information;

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    tltpALL.Visible = true;
                    lblHeader.Text = "Department :" + cmbDepartment.Text + " Points Detail";
                    tltpALL.Show();
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetDetails);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAssociatedInfo);
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Department");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }
        private void lnkbtnTotalUnit_Click(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report_PandU(
                          Convert.ToInt32(cmbDepartment.SelectedValue), 2, objLogin_Information.ServerDate.Date,
                          Convert.ToInt32(cmblocation.SelectedValue), Convert.ToInt32(cmbOrganizationUnit.SelectedValue), 0);

                grdall.DataSource = SQL_MyDataSet_Detail_Information;
                grdall.DataBind();
                ViewState["Dataset_AllPoints"] = SQL_MyDataSet_Detail_Information;

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    tltpALL.Visible = true;
                    lblHeader.Text = "Department :" + cmbDepartment.Text + " Units Detail";
                    tltpALL.Show();
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Department");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }
        private void ProcessIdleTime(byte varSituationID)
        {
            if (Convert.ToInt32(cmbDepartment.SelectedValue) != 0)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Select_DepartmentInOut_IdleTime(
                           Convert.ToInt32(cmbDepartment.SelectedValue),
                            Convert.ToInt32(cmblocation.SelectedValue),
                         Convert.ToString(ViewState["Filter"]),
                         varSituationID, "", 0, Convert.ToInt32(cmbOrganizationUnit.SelectedValue));
                if (SQL_MyDataSet_Detail_Information != null)
                {

                    //ViewState["DepartmentIdleTime"] = SQL_MyDataSet_Detail_Information.Tables[0];
                    //grdDepartmentIdleTime.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                    //grdDepartmentIdleTime.Rebind();

                    //ViewState["ProcessIdleTime"] = SQL_MyDataSet_Detail_Information.Tables[1];
                    //grdpProcessIdleTime.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];
                    //grdpProcessIdleTime.Rebind();

                    lnkbtnIdle.Text = SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["Idle"].ToString();
                    lnkbtnInProcess.Text = SQL_MyDataSet_Detail_Information.Tables[2].Rows[0]["InProcess"].ToString();

                }
            }
            else
            {
                ViewState["DepartmentIdleTime"] = null;
                grdDepartmentIdleTime.DataSource = null;
                grdDepartmentIdleTime.Rebind();
            }
        }

        protected void grdpProcessIdleTime_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {

        }

        protected void grdpProcessIdleTime_PreRender(object sender, EventArgs e)
        {

        }

        protected void grdpProcessIdleTime_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                int varIndex = 0;
                varIndex = Convert.ToInt32(e.CommandArgument);
                int varDepartment, varlocation; int SituationID = 2, varOrganizationUnitID = 0;
                string varIdleTime, varFilter;
                varDepartment = Convert.ToInt32(cmbDepartment.SelectedValue);
                varlocation = Convert.ToInt32(cmblocation.SelectedValue);
                varFilter = Convert.ToString(ViewState["Filter"]);
                varIdleTime = grdpProcessIdleTime.Items[varIndex]["Process"].Text.ToString();
                varOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue);
                if (varIdleTime != "Total")
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_Department_INOUT1_IdelTime(" + varDepartment + "," + varlocation + ",'" + varFilter + "','" + varIdleTime + "','" + SituationID + "','" + varOrganizationUnitID + "');", true);
                }
            }
        }

        protected void grdINOUTDetails_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            GridDataItem item = e.Cell.Parent as GridDataItem;
            if (e.FormattedColumn.UniqueName == "PStatus")
            {
                item.FindControl("lnkbtnProgress").Visible = false;
                item.FindControl("lblProgress").Visible = true;
            }
        }
        //Below code has been added by rupesh on 09-07-2019 to restrict Export to Excel based on User access..
        protected void grdpProcessIdleTime_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdpProcessIdleTime);

                }

            }

        }

        protected void grdDeptInOutDashboard_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDeptInOutDashboard);

                }

            }

        }

        protected void grdINOUTDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdINOUTDetails);

                }

            }
        }

        protected void grdall_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PP_TJobEntry_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdall);

                }

            }
        }

        protected void grdall_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if ( 
                e.Column.UniqueName == "Abartment Point(calculated)"
                || e.Column.UniqueName == "Pontic Point(calculated)"
                || e.Column.UniqueName == "Interior Point(calculated)" 
                )
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:n}";
                bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }
            if (
                 e.Column.UniqueName == "Selected Teeth"
                )
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Count;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:N}";
                bndcol.DataFormatString = "{0:N}";
                bndcol.FooterStyle.Font.Bold = true;
            }
            if (
                 e.Column.UniqueName == "Units"
                )
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:N}";
                bndcol.DataFormatString = "{0:N}";
                bndcol.FooterStyle.Font.Bold = true;
            }


        }

        protected void cmbJobEntryLocation_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid(0, 1);
        }
    }

}