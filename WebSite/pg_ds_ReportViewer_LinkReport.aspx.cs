using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;

namespace DentaSoft
{
    public partial class pg_ds_ReportViewer_LinkReport : System.Web.UI.Page
    {
        private ReportDocument _objReportDocument;
        //private ReportDocument _objReportDocument;
        //protected void Page_Unload(object sender, EventArgs e)
        //{
        //    if (Session["Report"] != null)
        //    {
        //        _objReportDocument = (Session["Report"] as ReportDocument);
        //        _objReportDocument.Close();
        //        _objReportDocument.Dispose();
        //    }
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                //if (Convert.ToInt16(Request["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_MonthlySalesAnalysis_Customer)
                //{
                //    ReportDocument myReportDocument = new ReportDocument();
                //    myReportDocument.Load(Server.MapPath("Reports/rpt_pp_MonthlySalesAnalysis_Customer.rpt"));

                //    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //    objWS_ProductionPlanning.Show_RPT_PP_MonthlySalesAnalysis_Customer(Session, this, myReportDocument, objLogin_Information.LoginReferenceID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginLanguageID, Convert.ToInt32(Request["CustomerID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["CustomerID"]), Convert.ToDateTime(Request["StartDate"]));
                //}
                //if (Convert.ToInt16(Request["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ImpressionImage)
                //{
                //    ReportDocument myReportDocument = new ReportDocument();
                //    myReportDocument.Load(Server.MapPath("Reports/rpt_pp_ImpressionImage.rpt"));

                //    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //    objWS_ProductionPlanning.Show_RPT_PP_Impression_Image(Session, this, myReportDocument, Request["ImpressionNumber"] == null ? "" : Request["ImpressionNumber"].ToString(), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID);
                //}

                //crViewer.HasExportButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Export);
                //crViewer.HasPrintButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Print);
                if (Session["Report_LinkReport"] == null)
                {
                    crViewer.ReportSource = (ReportDocument)Session["Report"];
                }
                else
                {
                    crViewer.ReportSource = (ReportDocument)Session["Report_LinkReport"];
                   // Session["Report_LinkReport"] = null;
                }
                crViewer.Focus();
            }
        }

        protected void crViewer_DataBinding(object sender, EventArgs e)
        {
            //crViewer.ReportSource = (Session["Report_LinkReport"] as ReportDocument);
            if (Session["Report_LinkReport"] == null)
            {
                crViewer.ReportSource = (ReportDocument)Session["Report"];
            }
            else
            {
                crViewer.ReportSource = (ReportDocument)Session["Report_LinkReport"];
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            
            if (Session["Report_LinkReport"] != null)
            {
                _objReportDocument = (Session["Report_LinkReport"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
            }
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Closeit();", true);
        }

    }
}
