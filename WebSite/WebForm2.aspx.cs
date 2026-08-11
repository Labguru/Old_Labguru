using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace DentaSoft
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (objLogin_Information == null)
                {
                    Session.Abandon();
                    //Response.Redirect("~/Index.aspx", false);
                    ScriptManager.RegisterStartupScript(this, GetType(), "RedirectToLogin", "ClearHistoryAndRedirectToLogin();", true);
                }
                else
                {
                    if (objLogin_Information != null && objLogin_Information.LoginCustomerID != 0)
                    {
                        imgbtnCustomer.Visible = false;
                        imgbtnCollectNewJob.Visible = false;
                        imgbtnDispatchJobForProcessing.Visible = false;
                        imgbtnJobProcess.Visible = false;
                        imgbtnJobDelivery.Visible = false;
                        imgbtnInvoice.Visible = false;
                        imgbtnJobInquiry.Visible = false;
                        imgbtnOUPerformanceAnalysis.Visible = false;
                        imgbtnSalesAnalysis.Visible = false;
                        imgbtnJobEntry.Visible = false;
                        imgbtnCustomerAnalysis.Visible = false;
                        imgbtnMonthlySalesAnalysis.Visible = false;
                        imgbtnLabTechnician.Visible = false;

                    }
                    else
                    {
                        imgbtnCustomerInquiry.Visible = false;
                        lnkJobInquiry.Visible = false;
                        imgbtnFeedbback.Visible = false;
                        lnkFeedback.Visible = false;
                        imgbtnDownload.Visible = false;
                        lnkDownload.Visible = false;
                        imgbtnPreferences.Visible = false;
                        lnkPreference.Visible = false;
                        imgbtnQuality.Visible = false;
                        lnkQuality.Visible = false;
                        imgbtnCustomerInvoice.Visible = false;
                        lnkInvoice.Visible = false;
                        imgbtnCustomerStatement.Visible = false;
                        lnkCustomerStatement.Visible = false;
                        imgbtnRedoJobs.Visible = false;
                        lnkRedoJobs.Visible = false;
                        imgbtnChangePassword.Visible = false;
                        lnkChangePassword.Visible = false;
                        objWS_Admin = new WS_DentaSoft.WS_Admin();
                        DataSet dt = objWS_Admin.Get_Labguru_Updates_Detail(objLogin_Information.LoginUserID, objLogin_Information.LoginRoleID, Session.SessionID);
                        if (dt.Tables[0].Rows.Count > 0)
                        {
                            lblReleaseDetail.Content = dt.Tables[0].Rows[0]["Updates"].ToString();
                            tltpUpdates.Show();
                        }
                    }
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }
        protected void btnCustomer_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_MCustomer.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
        }
        protected void btnCollectNewJob_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_TReceivingRowJob.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob);
        }
        protected void btnDispatchJobForProcessing_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_TJobIssueForProcessing.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing);
        }
        protected void btnJobProcess_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_TJobProcess.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess);
        }
        protected void btnJobEntry_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Production/pg_pp_TJobEntry.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
        }
        protected void btnJobDelivery_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_MJobDelivery.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery);
        }
        protected void btnInvoice_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_TCustomerInvoice.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);
        }
        protected void btnInquiry_Click(object sender, EventArgs e)
        {
            //Response.Redirect("ProductionPlanning/pg_pp_TJobInquiry.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
        }
        protected void btnOUPerformanceAnalysis_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Reports/pg_rpt_pp_OrganizationUnitPerformanceAnalysis.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis);
        }
        protected void btnSalesAnalysis_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Reports/pg_rpt_pp_SalesAnalysisRegister.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_SalesAnalysisRegister);
        }
        protected void btnCustomerAnalysis_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Reports/pg_rpt_pp_CustomerAnalysis.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerAnalysis);
        }
        protected void btnMonthlySalesAnalysis_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Reports/pg_rpt_pp_MonthlySalesAnalysis.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_MonthlySalesAnalysis);
        }
        protected void btnLabTechnician_Click(object sender, EventArgs e)
        {
            //Response.Redirect("Reports/pg_rpt_pp_LabTechnicianPerformance.aspx");
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_LabTechnicianPerformence);
        }

        protected void btnCustomerInquiry_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs);
        }
        protected void btnFeedbback_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister_Portal);
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownload);
        }

        protected void btnQuality_Click(object sender, EventArgs e)
        {
            //ajxmngr.Alert("Work in Progress");
            // return;
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CasesCommunicationDashboard);
        }

        protected void btnCustomerInvoice_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister);
        }

        protected void btnCustomerStatement_Click(object sender, EventArgs e)
        {
            ajxmngr.Alert("Work in Progress");
            return;
            //  BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement);
        }
        protected void btnRedoJobs_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_RedoJobRegister_Portal);
        }

        protected void Changepassword_Click(object sender, EventArgs e)
        {
            Page page = System.Web.HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "global_key", "Show_Pages('Admin/pg_Admin_ChangePassword.aspx');", true);
        }

        protected void btnOK_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            objWS_Admin.update_Labguru_Release_Flag(objLogin_Information.LoginUserID, objLogin_Information.LoginRoleID, Session.SessionID);
            objWS_Admin = null;
        }

        protected void btnPreference_Click(object sender, EventArgs e)
        {
            //string varUrl = "Portal/Preferences.aspx";
            //Page page = System.Web.HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "global_key", "Show_Pages('" + varUrl + "');", true);
            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobPreference);

        }
    }
}
