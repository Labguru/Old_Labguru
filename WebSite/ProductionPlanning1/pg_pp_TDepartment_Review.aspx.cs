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
    public partial class pg_pp_TDepartment_Review : System.Web.UI.Page
    {
        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            lnkSU.Click += lnkSU_Click;
            lnkM.Click += lnkM_Click;
            lnkT.Click += lnkT_Click;
            lnkW.Click += lnkW_Click;
            lnkTH.Click += lnkTH_Click;
            lnkF.Click += lnkF_Click;
            lnkS.Click += lnkS_Click;
            lnkTotal.Click += lnkTotal_Click;

            if (!Page.IsPostBack)
            {
                ViewState["SetReadOnlyColumn"] = true;
                ViewState["SetReadOnlyColumn_DB"] = true;
                const string pconst_LOC = "LOC";
                HttpCookie LOC = Request.Cookies[pconst_LOC];
                string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                {
                    //pnlMain.Visible = false;
                    ajxmngr.Alert("Alert : Please ask Admin to set Process Location for this system!");
                    lblMessage.Text = "Alert : Please ask Admin to set Process Location for this system!";
                    return;

                }
                else
                {
                    lblScreenInformation.Text = "DEPARTMENT IN/OUT MOVEMENT REVIEW FOR LOCATION " + varLocation;

                }

                Fill_Combo();

                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                HttpCookie Is_Dept_Fixed = Request.Cookies[pconst_Is_Dept_Fixed];
                bool ChkIsDeptFix;
                ChkIsDeptFix = (Is_Dept_Fixed == null ? false : Convert.ToBoolean(Is_Dept_Fixed[pconst_Is_Dept_Fixed]));

                HttpCookie DeptID = Request.Cookies[pconst_DeptID];
                cmbDepartment.SelectedValue = (DeptID == null ? "" : DeptID[pconst_DeptID].ToString());

                if (ChkIsDeptFix == true)
                {
                    cmbDepartment.Enabled = false;
                }
                dtpFromDate.SelectedDate = objLogin_Information.ServerDate;
                dtpToDate.SelectedDate = objLogin_Information.ServerDate;
                RefreshGrid(0);
            }
        }

        void lnkTotal_Click(object sender, EventArgs e)
        {
            RefreshGrid(0);
        }

        void lnkS_Click(object sender, EventArgs e)
        {
            RefreshGrid(6);
        }

        void lnkF_Click(object sender, EventArgs e)
        {
            RefreshGrid(5);
        }

        void lnkTH_Click(object sender, EventArgs e)
        {
            RefreshGrid(4);
        }

        void lnkW_Click(object sender, EventArgs e)
        {
            RefreshGrid(3);
        }

        void lnkT_Click(object sender, EventArgs e)
        {
            RefreshGrid(2);
        }

        void lnkM_Click(object sender, EventArgs e)
        {
            RefreshGrid(1);
        }

        private void lnkSU_Click(object sender, EventArgs e)
        {
            RefreshGrid(7);
        }

        private void RefreshGrid(int day)
        {
            lblMessage.Text = "";
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }

            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                   Convert.ToByte(cmbType.SelectedValue), Convert.ToInt32(cmbDepartment.SelectedValue), "", 0, 4,
                   Convert.ToDateTime(dtpFromDate.SelectedDate).Date,
                   Convert.ToDateTime(dtpToDate.SelectedDate).Date, varLocationID, day, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.NullDate,objLogin_Information.NullDate,"",0);


            DataView view = new DataView(SQL_MyDataSet_Detail_Information.Tables[0]);
            DataTable distinctValues = view.ToTable(true, "TransactionNumber");

            if (day == 0)
                // dvTotal.InnerHtml = distinctValues.Rows.Count.ToString();
                lnkTotal.Text = distinctValues.Rows.Count.ToString();
            if (SQL_MyDataSet_Detail_Information != null)
            {
                string varTransactioNumber = "";
                for (int i = 1; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varTransactioNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransactionNumber"].ToString();
                    if (varTransactioNumber == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i - 1]["TransactionNumber"].ToString())
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransactionNumber"] = "";
                    }
                }

            }



            ViewState["SetReadOnlyColumn_DB"] = true;
            ViewState["PP_TDepartment_INOUT1"] = SQL_MyDataSet_Detail_Information;
            grdDeptInOutDashboard.DataSource = SQL_MyDataSet_Detail_Information;
            grdDeptInOutDashboard.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
            grdDeptInOutDashboard.Rebind();
            lnkM.Text = "0";
            lnkT.Text = "0";
            lnkW.Text = "0";
            lnkTH.Text = "0";
            lnkF.Text = "0";
            lnkS.Text = "0";
            lnkSU.Text = "0";
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "1")
                        //M.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkM.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "2")
                        //T.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkT.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "3")
                        //W.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkW.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "4")
                        //TH.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkTH.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "5")
                        //F.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkF.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "6")
                        //S.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkS.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["CDay"].ToString() == "7")
                        //SU.InnerHtml = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();
                        lnkSU.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Count"].ToString();

                }
            }
            RefreshColor();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        }

        [System.Web.Services.WebMethod]
        public static string RefreshGridAjax(string departmentID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (HttpContext.Current.Session["Login_Information"] as BL_Common.Login_Information);

            const string pconst_LOCID = "LocationID";
            HttpCookie LOCID = HttpContext.Current.Request.Cookies[pconst_LOCID];
            int varLocationID = 0;
            if (LOCID != null)
            {
                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
            }

            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().View_DepartmentInOut_Report(
                   1, Convert.ToInt32(departmentID), "", 1, 1,
                    objLogin_Information.NullDate, objLogin_Information.NullDate, varLocationID, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.NullDate,objLogin_Information.NullDate,"",0);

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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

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
            if ((bool)ViewState["SetReadOnlyColumn_DB"] == true)
            {
                for (int i = 0; i < grdDeptInOutDashboard.Items.Count; i++)
                {
                    if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "1")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Monday"].Text);
                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "2")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Tuesday"].Text);
                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "3")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Wednesday"].Text);
                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "4")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Thursday"].Text);
                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "5")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Friday"].Text);

                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "6")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Saturday"].Text);
                    }
                    else if (grdDeptInOutDashboard.Items[i]["CDay"].Text.ToString() == "7")
                    {
                        grdDeptInOutDashboard.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Sunday"].Text);
                    }
                    (grdDeptInOutDashboard.Items[i]["PStatus"].Controls[1] as LinkButton).ForeColor = System.Drawing.Color.Black;

                    if (grdDeptInOutDashboard.Items[i].BackColor == System.Drawing.ColorTranslator.FromHtml(grdDeptInOutDashboard.Items[i]["Friday"].Text))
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

        protected void cmbDepartment_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            lblMessage.Text = "";
            RefreshGrid(0);
            RefreshGrid(0);
        }

        private void RefreshColor()
        {
            if ((ViewState["PP_TDepartment_INOUT1"] as DataSet) != null && (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor1", "SetColor('M','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Monday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor2", "SetColor('T','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Tuesday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor3", "SetColor('W','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Wednesday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor4", "SetColor('TH','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Thursday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor5", "SetColor('F','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Friday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor6", "SetColor('S','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Saturday"].ToString() + "');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SetColor7", "SetColor('SU','" + (ViewState["PP_TDepartment_INOUT1"] as DataSet).Tables[2].Rows[0]["Sunday"].ToString() + "');", true);
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            RefreshColor();
            lblMessage.Text = "";

            try
            {
                RefreshGrid(0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            }

            catch  
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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


    }
}