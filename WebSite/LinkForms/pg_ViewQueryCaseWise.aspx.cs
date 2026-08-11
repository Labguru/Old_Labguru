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
    public partial class pg_ViewQueryCaseWise : System.Web.UI.Page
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_QueryOtherInstructions, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["DepartmentID"] = Request.QueryString["DepartmentID"];
                    ViewState["FromDate"] = Request.QueryString["FromDate"];
                    ViewState["ToDate"] = Request.QueryString["ToDate"];
                    ViewState["QueryInfo"] = Request.QueryString["QueryInfo"];
                    ViewState["SituationID"] = Request.QueryString["SituationID"];
                    ViewState["Code"] = Request.QueryString["Code"];
                    txtOffice.Text = Convert.ToString(ViewState["Code"].ToString() == "" ? "" : ViewState["Code"]);
                    txtQueries.Text = Convert.ToString(ViewState["QueryInfo"].ToString() == "" ? "" : ViewState["QueryInfo"]);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewQueryOtherInstructions_Report(Convert.ToDateTime(ViewState["FromDate"]), Convert.ToDateTime(ViewState["ToDate"]), Convert.ToInt32(ViewState["DepartmentID"]), Convert.ToString(ViewState["QueryInfo"]), Convert.ToInt32(ViewState["SituationID"]), Convert.ToString(ViewState["Code"]));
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

        protected void ViewQueryOtherInstructions_Report(DateTime varFromdate, DateTime varToDate, int varDepartment, string QueryInfo, int varSituationID, string varCode)
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewQueryOtherInstructions_Report(objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, varSituationID, QueryInfo, varFromdate, varToDate, varDepartment, varCode);

            ViewState["PP_QueryOtherInstructions_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_QueryOtherInstructions_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            grdQueryOtherInstructions.DataSource = SQL_MyDataSet_Detail_Information;
            grdQueryOtherInstructions.DataBind();

        }
        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_QueryOtherInstructions_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Query Cases Wise";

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

        protected void lnkbtnTransactionnumber_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ViewQueryCaseWise('" + imgbtnview.Text + "');", true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQueryOtherInstructions);
            }
        }
    }
}