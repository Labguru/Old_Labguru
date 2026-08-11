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
    public partial class pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblastWeek, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_LastWeek, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    ViewState["Department"] = Request["Department"];
                    ViewState["SelectedDay"] = Request["Day"];
                    ViewState["Process"] = Request["Process"];
                    ViewState["Employee"] = Request["Employee"];
                    ViewState["LocationID"] = Request["Location"];
                    SearchInfo(Convert.ToString(ViewState["SelectedDay"]),"All");
                    cmblastWeek.SelectedValue = Convert.ToString(ViewState["SelectedDay"]);
                    lblScreenInformation.Text = Convert.ToString(ViewState["Employee"]).ToUpper() + "'S PERFORMANCE ON " + ViewState["SelectedDay"];

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            SearchInfo(cmblastWeek.SelectedValue, cmbJobType.SelectedItem.Text);
        }

        private void SearchInfo(string varSelectedDay,string varJobType)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();          
            ds = objWS_ProductionPlanning.RPT_PP_LabTechnician_Live_Count_SingleProcess(
            Convert.ToInt32(ViewState["Department"]), Convert.ToString(ViewState["Process"]), varSelectedDay, Convert.ToString(ViewState["Employee"]),
            Convert.ToInt32(ViewState["LocationID"]), 0, varJobType, chkShowHPR.Checked);
            ViewState["TryID"] = ds;

            if (chkShowHPR.Checked)
            {
                tr1.Visible = false;
                tr2.Visible = true;
                grdHR.DataSource = ds;
                grdHR.DataBind();             
            }
            else
            {
                tr1.Visible = true;
                tr2.Visible = false;
                grdLabTechnician.DataSource = ds;
                grdLabTechnician.DataBind();               
            }
        }
        protected void grdLabTechnician_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {
            DataSet SortedDataSet = BL_Common.Helper.TableSortView((ViewState["TryID"] as DataSet), e.SortExpression, e.NewSortOrder);
            e.Item.OwnerTableView.DataSource = SortedDataSet;
            e.Item.OwnerTableView.Rebind();

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void cmblastWeek_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            lblScreenInformation.Text = Convert.ToString(ViewState["Employee"]).ToUpper() + "'S PERFORMANCE ON " + cmblastWeek.SelectedValue;
        }
    }
}
