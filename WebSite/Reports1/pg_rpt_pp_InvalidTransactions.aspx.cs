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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports1
{
    public partial class pg_rpt_pp_InvalidTransactions : System.Web.UI.Page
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
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Invalid_Transactions, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                     Session["pg_rpt_pp_InvalidTransactions_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddDays(-6);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    ViewInvalidTransactions_Report();
                    ViewState["InvalidTransactions_Edit_Row"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                cmbTransactionsType.SelectedValue = "0";

                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                grdInvalidTransactions.DataSource = null;
                grdInvalidTransactions.DataBind();

                lblRecordCount.Text = "No of Record(s) : " + 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        }

        protected void grdInvalidTransactions_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdInvalidTransactions.Rebind();
            ViewState["InvalidTransactions_Edit_Row"] = true;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            ViewInvalidTransactions_Report();
        }

        protected void ViewInvalidTransactions_Report()
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewInvalidTransactions_Report(
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID,
                "", 0, 0,
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                Convert.ToInt32(cmbTransactionsType.SelectedValue == "" ? "0" : cmbTransactionsType.SelectedValue));

            DataView view = new DataView(SQL_MyDataSet_Detail_Information.Tables[0]);

            ViewState["InvalidTransactionsReport_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["InvalidTransactionsReport_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
            ViewState["InvalidTransactions_Edit_Row"] = true;
            grdInvalidTransactions.DataSource = SQL_MyDataSet_Detail_Information;
            grdInvalidTransactions.VirtualItemCount = (ViewState["InvalidTransactionsReport_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerEntry].Rows.Count;
            grdInvalidTransactions.Rebind();
        }

        protected void lnkbtnImpNoDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            byte varSituationID = 0;
            if (Convert.ToInt32(cmbTransactionsType.SelectedValue) == 1)
                varSituationID = 3;
            else if (Convert.ToInt32(cmbTransactionsType.SelectedValue) == 2)
                varSituationID = 4;

            string varImpNo = "";
            int varImpNoID = 0;
            int varImpNoRefID = 0;

            varImpNo = (item["ImpNo"]).Text.ToString();
            varImpNoID = Convert.ToInt32((item["ImpNoID"].Controls[0] as TextBox).Text);
            varImpNoRefID = Convert.ToInt32((item["ImpNoRefID"].Controls[0] as TextBox).Text);

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewInvalidTransactions_Report(
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginRoleTypeID,
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID,
                varImpNo, varImpNoID, varImpNoRefID,
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                varSituationID);

            ViewState["InvalidTransactionsReportDetails_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["InvalidTransactionsReportDetails_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            InvalidTransactionsDetails.DataSource = SQL_MyDataSet_Detail_Information;
            InvalidTransactionsDetails.DataBind();
            tltpInvalidTransactionsDetails.Show();
        }

        protected void grdInvalidTransactions_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvalidTransactions.DataSource = (ViewState["InvalidTransactionsReport_DataSet"] as DataSet);
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            (ViewState["InvalidTransactionsReport_DataSet"] as DataSet).Tables[0].Columns.Remove("ImpNoID");
            (ViewState["InvalidTransactionsReport_DataSet"] as DataSet).Tables[0].Columns.Remove("ImpNoRefID");
            dt = (ViewState["InvalidTransactionsReport_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "Invalid Transactions Report";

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

        protected void cmbTransactionsType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            grdInvalidTransactions.DataSource = null;
            grdInvalidTransactions.DataBind();

            lblRecordCount.Text = "No of Record(s) : " + 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
        }

        protected void grdInvalidTransactions_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["InvalidTransactions_Edit_Row"] == true)
            {
                for (int i = 0; i < grdInvalidTransactions.Items.Count; i++)
                {
                    grdInvalidTransactions.Items[i].Edit = true;
                }
                grdInvalidTransactions.Rebind();
                ViewState["InvalidTransactions_Edit_Row"] = false;
            }
        }

        protected void grdInvalidTransactions_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (Convert.ToInt32(cmbTransactionsType.SelectedValue) == 0)
                {
                    (item["ImpNo"].FindControl("ImpNo") as LinkButton).ForeColor = System.Drawing.Color.Black;
                    (item["ImpNo"].FindControl("ImpNo") as LinkButton).Enabled = false;
                }
                
            }
        }

        protected void grdInvalidTransactions_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
                try
                {
                    if (Convert.ToBoolean((Session["pg_rpt_pp_InvalidTransactions_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvalidTransactions);
                }
            {
                
            }
            
        }

        protected void InvalidTransactionsDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
                try
                {
                    if (Convert.ToBoolean((Session["pg_rpt_pp_InvalidTransactions_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, InvalidTransactionsDetails);
                }
            {

            }
            
        }
    }
}