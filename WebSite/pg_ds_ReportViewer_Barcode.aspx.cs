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
    public partial class pg_ds_ReportViewer_Barcode : System.Web.UI.Page
    {
        private ReportDocument _objReportDocument;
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();




                if (Request["SSCID"] == null)
                {
                    Session["PageRecord1"] = null;

                    crViewer.HasExportButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Export);
                    crViewer.HasPrintButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Print);
                    crViewer.ReportSource = (ReportDocument)Session["Report"];
                    crViewer.Focus();
                  
                }
                
            }
        }
        protected void crViewer_DataBinding(object sender, EventArgs e)
        {
            crViewer.ReportSource = (Session["Report"] as ReportDocument);
            if (Convert.ToBoolean(Session["LinkReport"] == null ? false : Session["LinkReport"]) == true)
            {
                crViewer.ShowNthPage(Convert.ToInt32(Session["PageRecord1"]));
                crViewer.RefreshReport();
                Session["LinkReport"] = false;
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }
        protected void crViewer_Navigate(object source, CrystalDecisions.Web.NavigateEventArgs e)
        {
            if (Convert.ToBoolean(Session["LinkReport"]) == false)
            {
                Session["PageRecord1"] = e.NewPageNumber;
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            if (Session["Report"] != null)
            {
                _objReportDocument = (Session["Report"] as ReportDocument);
                _objReportDocument.Close();
                _objReportDocument.Dispose();
            }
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
