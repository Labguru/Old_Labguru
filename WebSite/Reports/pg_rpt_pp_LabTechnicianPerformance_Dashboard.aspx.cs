using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Globalization;
using System.Collections;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_LabTechnicianPerformance_Dashboard : System.Web.UI.Page
    {
        const string pconst_DeptID_New = "DeptID_New";
        const string pconst_Dept_New = "Dept_New";
        const string pconst_LOCID = "LOCID";
        const string pconst_LOC = "LOC";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    Fill_Combo();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    HttpCookie DeptID_New = Request.Cookies[pconst_DeptID_New];
                    HttpCookie Dept = Request.Cookies[pconst_Dept_New];

                    HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                    HttpCookie LOC = Request.Cookies[pconst_LOC];

                    cmbDepartment.SelectedValue = (DeptID_New == null ? "" : DeptID_New[pconst_DeptID_New].ToString());
                    cmbLocation.SelectedValue = (LOCID == null ? "" : LOCID[pconst_LOCID].ToString());
                    lblDept.Visible = false;
                    if (cmbDepartment.SelectedValue != "0")
                    {
                        lblDept.Text = (Dept == null ? "" : Dept[pconst_Dept_New].ToString());
                        SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
                    }
                    //if (objLogin_Information.LoginUserID != 1 && cmbDepartment.SelectedValue == "0")
                    //{
                    //    ajxmngr.Alert("Please ask Admin to for Setting Prefered Department");
                    //    cmbDepartment.Visible = false;
                    //    btnAddToCookies.Visible = false;
                    //    lblDept.Visible = true;
                    //    lblEmployee.Visible = false;
                    //    txtEmployeeCode.Visible = false;
                    //    imgbtnEmployee.Visible = false;
                    //    lblLocation.Visible = false;
                    //    cmbLocation.Visible = false;
                    //    trFirstRow.Visible = false;
                    //    return;
                    //}
                    if (objLogin_Information.LoginUserID != 1)
                    {
                        //cmbDepartment.Visible = false;
                        btnAddToCookies.Visible = false;
                        //lblDept.Visible = true;
                        //lblEmployee.Visible = false;
                        //txtEmployeeCode.Visible = false;
                        //imgbtnEmployee.Visible = false;
                        //lblLocation.Visible = false;
                        //cmbLocation.Visible = false;
                        
                        //trFirstRow.Visible = false;
                        
                    }

                    lblScreenInformation.Text = "LAB TECHNICIAN PERFORMANCE DASHBOARD FOR DEPARTMENT - " + lblDept.Text.ToUpper() + "AND LOCATION - " + (Convert.ToString(LOC[pconst_LOC]).ToUpper() == "" ? "NA" : LOC[pconst_LOC].ToString().ToUpper());
                    grdLabTechnician.Height = 600;
                    grdLabTechnician.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }
        protected void btnAddToCookies_Click(object sender, EventArgs e)
        {
            HttpCookie DeptID_New = new HttpCookie(pconst_DeptID_New);
            DeptID_New[pconst_DeptID_New] = cmbDepartment.SelectedValue.Trim();
            DeptID_New.Expires = DateTime.MaxValue;
            Response.Cookies.Add(DeptID_New);

            HttpCookie Dept = new HttpCookie(pconst_Dept_New);
            Dept[pconst_Dept_New] = cmbDepartment.SelectedItem.Text.Trim();
            Dept.Expires = DateTime.MaxValue;
            Response.Cookies.Add(Dept);

            HttpCookie LOCID = new HttpCookie(pconst_LOCID);
            LOCID[pconst_LOCID] = cmbLocation.SelectedValue;
            LOCID.Expires = DateTime.MaxValue;
            Response.Cookies.Add(LOCID);

            HttpCookie LOC = new HttpCookie(pconst_LOC);
            LOC[pconst_LOC] = cmbLocation.SelectedItem.Text.Trim();
            LOC.Expires = DateTime.MaxValue;
            Response.Cookies.Add(LOC);
        }

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        protected void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }
            else
            {
                grdLabTechnician.DataSource = null;
                grdLabTechnician.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }
        }
        protected void cmbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
        }

        private void SearchDetails(int DepartmentID)
         {
           try
            {
                lblMin.Text = "4";
                lblSec.Text = "59";
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.RPT_PP_LabTechnician_Live_Count(DepartmentID, 0, "", "", "", System.DateTime.Now.Date, System.DateTime.Now.Date, System.DateTime.Now.Date,
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToInt32(cmbLocation.SelectedValue),
                   0,Session.SessionID);

                ViewState["grdLabTechnician"] = ds;
                grdLabTechnician.DataSource = ds;
                grdLabTechnician.DataBind();

                if (ds != null && ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Data found for selected Department");
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Search Fail " + ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }
        }

        protected void grdLabTechnician_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLabTechnician.DataSource = (ViewState["grdLabTechnician"] as DataSet).Tables[0];
            }
        }

        protected void grdLabTechnician_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridHeaderItem)
            {
                GridHeaderItem item = (GridHeaderItem)e.Item;
                Session["item"] = item;
                DataRow[] p1 = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Select("Process_1 <>''");
                DataRow[] p2 = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Select("Process_2 <>''");
                DataRow[] p3 = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Select("Process_3 <>''");
                DataRow[] p4 = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Select("Process_4 <>''");
                if (p1.Length > 0)
                {
                    (item["P1"].FindControl("lblP1") as Label).Text = p1[0]["Process_1"].ToString();
                }
                else
                {
                    if ((ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows.Count > 0)
                    (item["P1"].FindControl("lblP1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows[0]["ProcessName"].ToString();
                }

                if (p2.Length > 0)
                {
                    (item["P2"].FindControl("lblP2") as Label).Text = p2[0]["Process_2"].ToString();
                }
                else
                {
                    if ((ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows.Count > 1)
                    (item["P2"].FindControl("lblP2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows[1]["ProcessName"].ToString();
                }

                if (p3.Length > 0)
                {
                    (item["P3"].FindControl("lblP3") as Label).Text = p3[0]["Process_3"].ToString();
                }
                else
                {
                    if ((ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows.Count > 2)
                    (item["P3"].FindControl("lblP3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows[2]["ProcessName"].ToString();
                }

                if (p4.Length > 0)
                {
                    (item["P4"].FindControl("lblP4") as Label).Text = p4[0]["Process_4"].ToString();
                }
                else
                {
                    if ((ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows.Count > 3)
                    (item["P4"].FindControl("lblP4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[2].Rows[3]["ProcessName"].ToString();
                }

                // P1
                (item["ATT"].FindControl("lblAttCMon_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCTue_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCWed_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCThu_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCFir_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSat_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSun_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["ATT"].FindControl("lblAttCSun_1") as Label).Font.Bold = true;


                // P1
                (item["P1"].FindControl("lblCMon_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P1"].FindControl("lblCTue_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P1"].FindControl("lblCWed_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P1"].FindControl("lblCThu_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P1"].FindControl("lblCFir_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P1"].FindControl("lblCSat_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P1"].FindControl("lblCSun_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P1"].FindControl("lblCSun_1") as Label).Font.Bold = true;

                (item["P1"].FindControl("lblCMon_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCTue_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCWed_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCThu_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCFir_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCSat_1") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P1"].FindControl("lblCSun_1") as Label).ForeColor = System.Drawing.Color.Red;

                // P2
                (item["P2"].FindControl("lblCMon_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P2"].FindControl("lblCTue_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P2"].FindControl("lblCWed_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P2"].FindControl("lblCThu_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P2"].FindControl("lblCFir_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P2"].FindControl("lblCSat_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P2"].FindControl("lblCSun_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P2"].FindControl("lblCSun_2") as Label).Font.Bold = true;

                (item["P2"].FindControl("lblCMon_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCTue_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCWed_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCThu_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCFir_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCSat_2") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P2"].FindControl("lblCSun_2") as Label).ForeColor = System.Drawing.Color.Red;

                // P3
                (item["P3"].FindControl("lblCMon_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P3"].FindControl("lblCTue_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P3"].FindControl("lblCWed_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P3"].FindControl("lblCThu_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P3"].FindControl("lblCFir_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P3"].FindControl("lblCSat_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P3"].FindControl("lblCSun_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P3"].FindControl("lblCSun_3") as Label).Font.Bold = true;

                (item["P3"].FindControl("lblCMon_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCTue_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCWed_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCThu_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCFir_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCSat_3") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P3"].FindControl("lblCSun_3") as Label).ForeColor = System.Drawing.Color.Red;

                // P4
                (item["P4"].FindControl("lblCMon_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Name"].ToString();
                (item["P4"].FindControl("lblCTue_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Name"].ToString();
                (item["P4"].FindControl("lblCWed_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Name"].ToString();
                (item["P4"].FindControl("lblCThu_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Name"].ToString();
                (item["P4"].FindControl("lblCFir_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Name"].ToString();
                (item["P4"].FindControl("lblCSat_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Name"].ToString();
                (item["P4"].FindControl("lblCSun_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Name"].ToString();
                (item["P4"].FindControl("lblCSun_4") as Label).Font.Bold = true;

                (item["P4"].FindControl("lblCMon_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCTue_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCWed_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCThu_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCFir_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCSat_4") as Label).ForeColor = System.Drawing.Color.Blue;
                (item["P4"].FindControl("lblCSun_4") as Label).ForeColor = System.Drawing.Color.Red;
            }

            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                // p1
                (item["P1"].FindControl("lblMon_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P1"].FindControl("lblTue_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P1"].FindControl("lblWed_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P1"].FindControl("lblThu_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P1"].FindControl("lblFri_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P1"].FindControl("lblSat_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P1"].FindControl("lblSun_1") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P1"].FindControl("lblMon_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][2].ToString();
                (item["P1"].FindControl("lblTue_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][3].ToString();
                (item["P1"].FindControl("lblWed_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][4].ToString();
                (item["P1"].FindControl("lblThu_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][5].ToString();
                (item["P1"].FindControl("lblFri_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][6].ToString();
                (item["P1"].FindControl("lblSat_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][7].ToString();
                (item["P1"].FindControl("lblSun_1") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][8].ToString();

                //p2
                (item["P2"].FindControl("lblMon_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P2"].FindControl("lblTue_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P2"].FindControl("lblWed_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P2"].FindControl("lblThu_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P2"].FindControl("lblFri_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P2"].FindControl("lblSat_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P2"].FindControl("lblSun_2") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P2"].FindControl("lblMon_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][11].ToString();
                (item["P2"].FindControl("lblTue_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][12].ToString();
                (item["P2"].FindControl("lblWed_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][13].ToString();
                (item["P2"].FindControl("lblThu_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][14].ToString();
                (item["P2"].FindControl("lblFri_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][15].ToString();
                (item["P2"].FindControl("lblSat_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][16].ToString();
                (item["P2"].FindControl("lblSun_2") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][17].ToString();

                //p3
                (item["P3"].FindControl("lblMon_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P3"].FindControl("lblTue_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P3"].FindControl("lblWed_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P3"].FindControl("lblThu_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P3"].FindControl("lblFri_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P3"].FindControl("lblSat_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P3"].FindControl("lblSun_3") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P3"].FindControl("lblMon_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][20].ToString();
                (item["P3"].FindControl("lblTue_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][21].ToString();
                (item["P3"].FindControl("lblWed_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][22].ToString();
                (item["P3"].FindControl("lblThu_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][23].ToString();
                (item["P3"].FindControl("lblFri_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][24].ToString();
                (item["P3"].FindControl("lblSat_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][25].ToString();
                (item["P3"].FindControl("lblSun_3") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][26].ToString();

                //p4
                (item["P4"].FindControl("lblMon_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[0]["Day_Num"].ToString();
                (item["P4"].FindControl("lblTue_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[1]["Day_Num"].ToString();
                (item["P4"].FindControl("lblWed_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[2]["Day_Num"].ToString();
                (item["P4"].FindControl("lblThu_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[3]["Day_Num"].ToString();
                (item["P4"].FindControl("lblFri_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[4]["Day_Num"].ToString();
                (item["P4"].FindControl("lblSat_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[5]["Day_Num"].ToString();
                (item["P4"].FindControl("lblSun_4") as LinkButton).ToolTip = (ViewState["grdLabTechnician"] as DataSet).Tables[1].Rows[6]["Day_Num"].ToString();

                (item["P4"].FindControl("lblMon_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][29].ToString();
                (item["P4"].FindControl("lblTue_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][30].ToString();
                (item["P4"].FindControl("lblWed_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][31].ToString();
                (item["P4"].FindControl("lblThu_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][32].ToString();
                (item["P4"].FindControl("lblFri_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][33].ToString();
                (item["P4"].FindControl("lblSat_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][34].ToString();
                (item["P4"].FindControl("lblSun_4") as LinkButton).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Rows[item.ItemIndex][35].ToString();

            }

            if (e.Item is GridFooterItem)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                GridFooterItem item = (GridFooterItem)e.Item;
                if (objLogin_Information.LoginUserID == 1)
                {
                    // P1
                    (item["P1"].FindControl("lblTMon_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Mon_1)", "").ToString();
                    (item["P1"].FindControl("lblTTue_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Tue_1)", "").ToString();
                    (item["P1"].FindControl("lblTWed_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Wed_1)", "").ToString();
                    (item["P1"].FindControl("lblTThu_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Thu_1)", "").ToString();
                    (item["P1"].FindControl("lblTFir_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Fri_1)", "").ToString();
                    (item["P1"].FindControl("lblTSat_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sat_1)", "").ToString();
                    (item["P1"].FindControl("lblTSun_1") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sun_1)", "").ToString();

                    (item["P1"].FindControl("lblTMon_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTTue_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTWed_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTThu_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTFir_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTSat_1") as Label).Font.Bold = true;
                    (item["P1"].FindControl("lblTSun_1") as Label).Font.Bold = true;

                    (item["P1"].FindControl("lblTMon_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTTue_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTWed_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTThu_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTFir_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTSat_1") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P1"].FindControl("lblTSun_1") as Label).ForeColor = System.Drawing.Color.Red;


                    // P2
                    (item["P2"].FindControl("lblTMon_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Mon_2)", "").ToString();
                    (item["P2"].FindControl("lblTTue_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Tue_2)", "").ToString();
                    (item["P2"].FindControl("lblTWed_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Wed_2)", "").ToString();
                    (item["P2"].FindControl("lblTThu_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Thu_2)", "").ToString();
                    (item["P2"].FindControl("lblTFir_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Fri_2)", "").ToString();
                    (item["P2"].FindControl("lblTSat_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sat_2)", "").ToString();
                    (item["P2"].FindControl("lblTSun_2") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sun_2)", "").ToString();

                    (item["P2"].FindControl("lblTMon_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTTue_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTWed_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTThu_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTFir_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTSat_2") as Label).Font.Bold = true;
                    (item["P2"].FindControl("lblTSun_2") as Label).Font.Bold = true;

                    (item["P2"].FindControl("lblTMon_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTTue_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTWed_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTThu_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTFir_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTSat_2") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P2"].FindControl("lblTSun_2") as Label).ForeColor = System.Drawing.Color.Red;

                    // P3
                    (item["P3"].FindControl("lblTMon_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Mon_3)", "").ToString();
                    (item["P3"].FindControl("lblTTue_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Tue_3)", "").ToString();
                    (item["P3"].FindControl("lblTWed_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Wed_3)", "").ToString();
                    (item["P3"].FindControl("lblTThu_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Thu_3)", "").ToString();
                    (item["P3"].FindControl("lblTFir_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Fri_3)", "").ToString();
                    (item["P3"].FindControl("lblTSat_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sat_3)", "").ToString();
                    (item["P3"].FindControl("lblTSun_3") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sun_3)", "").ToString();

                    (item["P3"].FindControl("lblTMon_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTTue_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTWed_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTThu_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTFir_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTSat_3") as Label).Font.Bold = true;
                    (item["P3"].FindControl("lblTSun_3") as Label).Font.Bold = true;

                    (item["P3"].FindControl("lblTMon_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTTue_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTWed_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTThu_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTFir_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTSat_3") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P3"].FindControl("lblTSun_3") as Label).ForeColor = System.Drawing.Color.Red;

                    // P4
                    (item["P4"].FindControl("lblTMon_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Mon_4)", "").ToString();
                    (item["P4"].FindControl("lblTTue_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Tue_4)", "").ToString();
                    (item["P4"].FindControl("lblTWed_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Wed_4)", "").ToString();
                    (item["P4"].FindControl("lblTThu_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Thu_4)", "").ToString();
                    (item["P4"].FindControl("lblTFir_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Fri_4)", "").ToString();
                    (item["P4"].FindControl("lblTSat_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sat_4)", "").ToString();
                    (item["P4"].FindControl("lblTSun_4") as Label).Text = (ViewState["grdLabTechnician"] as DataSet).Tables[0].Compute("Sum(Sun_4)", "").ToString();

                    (item["P4"].FindControl("lblTMon_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTTue_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTWed_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTThu_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTFir_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTSat_4") as Label).Font.Bold = true;
                    (item["P4"].FindControl("lblTSun_4") as Label).Font.Bold = true;

                    (item["P4"].FindControl("lblTMon_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTTue_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTWed_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTThu_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTFir_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTSat_4") as Label).ForeColor = System.Drawing.Color.Blue;
                    (item["P4"].FindControl("lblTSun_4") as Label).ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    item.Visible = false;
                }
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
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

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdLabTechnician.ExportSettings.ExportOnlyData = true;
            grdLabTechnician.ExportSettings.IgnorePaging = true;
            grdLabTechnician.ExportSettings.OpenInNewWindow = true;
            grdLabTechnician.DataSource = (ViewState["grdLabTechnician"] as DataTable);
            grdLabTechnician.DataBind();
            grdLabTechnician.MasterTableView.ExportToPdf();

        }

        protected void lblAll_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            GridHeaderItem itemH = null;
            if (Session["item"] != null)
            {
                itemH = (Session["item"] as GridHeaderItem);
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (imgbtnview.Text != "0")
            {
                string varEmplyee = (item["Employee"].FindControl("lblCode") as Label).Text.Trim();
                string varProcess = "";
                if (imgbtnview.ID.ToString().Substring(7, 1) == "1")
                {
                    varProcess = (itemH["P1"].FindControl("lblP1") as Label).Text.Trim();

                }
                else if (imgbtnview.ID.ToString().Substring(7, 1) == "2")
                {
                    varProcess = (itemH["P2"].FindControl("lblP2") as Label).Text.Trim();
                }
                else if (imgbtnview.ID.ToString().Substring(7, 1) == "3")
                {
                    varProcess = (itemH["P3"].FindControl("lblP3") as Label).Text.Trim();
                }
                else if (imgbtnview.ID.ToString().Substring(7, 1) == "4")
                {
                    varProcess = (itemH["P4"].FindControl("lblP4") as Label).Text.Trim();
                }

                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport_IP('" + cmbDepartment.SelectedValue + "','" + varProcess + "','" + imgbtnview.ToolTip + "','" + varEmplyee + "'," + Convert.ToInt32(cmbLocation.SelectedValue) + ");", true);
    
               ds = objWS_ProductionPlanning.RPT_PP_LabTechnician_Live_Count(Convert.ToInt32(cmbDepartment.SelectedValue), 0, varProcess, imgbtnview.ToolTip, varEmplyee, objLogin_Information.ServerDate, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToInt32(cmbLocation.SelectedValue), 1,"1");
               // grdUnitsDetail.DataSource = ds;
               // grdUnitsDetail.DataBind();
               // tltpUnitsDetails.Show();

            }
            else
            {

                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }

        }
        protected void lnkbtnAtt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ajxmngr.Alert("Work in Progress");
            return;
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (Convert.ToInt32(cmbDepartment.SelectedValue) == 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                  BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                  objLogin_Information.OrganizationLanguageID,
                  objLogin_Information.LoginLanguageID,
                  "",
                  txtEmployeeCode.Text.Trim(),
                  Convert.ToInt32(cmbDepartment.SelectedValue),
                  true);

            }
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLabTechnician);
            }
            SearchDetails(Convert.ToInt32(cmbDepartment.SelectedValue));

        }

    }
}
