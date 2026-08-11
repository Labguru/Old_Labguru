using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;

namespace DentaSoft.Dashboard
{
    public partial class pg_QueryOtherInstructions : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TCustomerEntry = 0;
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["varQueryInfo"] = "";
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_QueryOtherInstructions, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    // if (objLogin_Information.LoginOrganizationUnitID != 0)
                    ViewQueryOtherInstructions_Report(Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue));
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void ViewQueryOtherInstructions_Report(DateTime varFromdate, DateTime varToDate, int varDepartment)
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewQueryOtherInstructions_Report(objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, 0, "", varFromdate, varToDate, varDepartment, "");

            //lblRecordCount.Visible = true;
            //lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;


            ViewState["PP_QueryOtherInstructions_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_QueryOtherInstructions_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            grdQueryOtherInstructions.DataSource = SQL_MyDataSet_Detail_Information;
            grdQueryOtherInstructions.DataBind();

        }

        protected void lnkbtnCount_Click(object sender, EventArgs e)
        {
            ViewState["varQueryInfo"] = "";
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varQueryInfo = "";
            varQueryInfo = (item["Queries"]).Text.ToString();
            ViewState["varQueryInfo"] = varQueryInfo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewQueryOtherInstructions_Report(objLogin_Information.LoginRoleTypeID,
               objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, 1,
               varQueryInfo, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), "");

            ViewState["PP_QueryDetails_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_QueryDetails_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            lblQuery.Text = varQueryInfo;

            grdQueryDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdQueryDetails.DataBind();
            tltpQueryDetails.Show();

        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ViewQueryOtherInstructions_Report(Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue));
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbDepartment.SelectedValue = "0";
            dtpFromDate.SelectedDate = System.DateTime.Now.AddDays(-30);
            dtpToDate.SelectedDate = System.DateTime.Now;
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_QueryOtherInstructions_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Query Other Instructions";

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

        protected void gridBtnExcel_Click1(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_QueryDetails_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Query Details";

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

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void lnkbtnViewCaseWise_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varDepartment = Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue);
                DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate);
                DateTime varTodate = Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate);
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                string varQueryInfo, varcode = "";
                int varSituationID = 2;
                varQueryInfo = (item["Queries"]).Text.ToString();
                HiddenField Count = (HiddenField)item.FindControl("Count");
                if (varFromDate == objLogin_Information.NullDate && varTodate == objLogin_Information.NullDate)
                {
                    ajxmngr.Alert("Please Select Date Range.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                    return;
                }
                if (Count.Value != "0")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_pg_ViewQueryCaseWise('" + varDepartment + "','" + varFromDate + "','" + varTodate + "','" + varQueryInfo + "','" + varSituationID + "','" + varcode + "');", true);
                }
                else
                {
                    ajxmngr.Alert("Nothing to Display");
                }
            }
            catch (Exception ee)
            {
                ajxmngr.Alert(ee.Message);
            }
            finally
            {
                objWSProductionPlanning = null;
            }
        }

        protected void lnkbtnTooltipCount_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varDepartment = Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue);
            DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate);
            DateTime varTodate = Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varQueryInfo = ViewState["varQueryInfo"].ToString() == "" ? "0" : ViewState["varQueryInfo"].ToString(), varcode = "";
            int varSituationID = 3;
            varcode = (item["Code"]).Text.ToString();
            HiddenField Count = (HiddenField)item.FindControl("Count");
            if (varFromDate == objLogin_Information.NullDate && varTodate == objLogin_Information.NullDate)
            {
                ajxmngr.Alert("Please Select Date Range.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if (Count.Value != "0")
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_pg_ViewQueryCaseWise('" + varDepartment + "','" + varFromDate + "','" + varTodate + "','" + varQueryInfo + "','" + varSituationID + "','" + varcode + "');", true);
            }
            else
            {
                ajxmngr.Alert("Nothing to Display");
            }
        }        
    }
}