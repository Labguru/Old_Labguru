using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports1
{
    public partial class pg_fi_acc_TJV_Voucher_Report : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Finance objWS_Finance;
        #endregion       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJV_Voucher_Report, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["FI_ACC_TJV_Voucher_Report"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                    ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                    grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    grdFinanceReport.DataBind();
                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-1).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now;
                    int Other = (int)BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGeneralLedgerAccount, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginCompanyChartOfAccountID, Other, 0, 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmdTransactionType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGeneralLedgerAccount);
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
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                            }
                        }


                    }
                    break;
            }
        }

        protected void grdFinanceReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFinanceReport.DataSource = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0];
            }
        }

        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (dtpStartingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }

                if (dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                    return;
                }
                else if (dtpStartingDate.SelectedDate > dtpEndingDate.SelectedDate)
                {
                    ajxmngr.Alert("From Date cannot be greater than To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return ;
                }
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                DataSet ds = new DataSet();
                ds = objWS_Finance.JV_Voucher_Report(Convert.ToInt32(cmbGeneralLedgerAccount.SelectedValue == "" ? "0" : cmbGeneralLedgerAccount.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate), Convert.ToInt32(cmdTransactionType.SelectedValue == "" ? "0" : cmdTransactionType.SelectedValue));
                ViewState["DepartmentDetail_Edit_Row"] = true;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                grdFinanceReport.DataSource = ds;
                grdFinanceReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdFinanceReport.CurrentPageIndex = 0;
                ViewState["FinanceTransactionReport"] = ds;
                grdFinanceReport.Rebind();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        #endregion

        #region Clear_Page_Control
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        private void Clear_Page_Control()
        {
            try
            {
                grdFinanceReport.DataSource = null;
                grdFinanceReport.DataBind();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                grdFinanceReport.DataBind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion         

        protected void grdFinanceReport_PreRender(object source, EventArgs e)
        {
            
        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }

        protected void grdFinanceReport_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFinanceReport, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFinanceReport, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }
        }


        protected void grdFinanceReport_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["FI_ACC_TJV_Voucher_Report"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);

                }

            }
        }
        protected void lnkbtnTransactionNumber_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varImpressionNo = "";
            varImpressionNo = item["JournalVoucherNo"].Text;
            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            HiddenField varTransactionNumber = (HiddenField)item.FindControl("JournalVoucherNo");
            if (varTransactionNumber.Value != "")
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_HSN_Page('" + varTransactionNumber.Value + "')", true);

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            //if ((ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Contains("edit"))
            //{
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("edit");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("delete");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("NumberingsystemDetailID");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("PayableledgerID");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("CurrencyID");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("AccrualAmount");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("BalanceAmount");
            //    (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("IsReverse");
            //}
            dt = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Copy();

            string FileName = "JV Provision Report";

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

        
    }
}