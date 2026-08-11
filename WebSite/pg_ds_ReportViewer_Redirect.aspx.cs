using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Text;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace DentaSoft
{
    public partial class pg_ds_ReportViewer_Redirect : System.Web.UI.Page
    {
        private ReportDocument _objReportDocument;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {                

                if (Convert.ToString(Request["SSC"]) != null && Convert.ToString(Request["SSC"]) != "")
                {
                    short varSoftwareSubComponentID = 0;
                    string varURL = "", varTransactionNumber;
                    varTransactionNumber = Convert.ToString(Request["TransactionNumber"]);

                    BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information_SSC(Session, Convert.ToString(Request["SSC"]), ref varSoftwareSubComponentID, ref varURL, ref varTransactionNumber);
                    
                    if (varURL == "")
                    {
                        // ajxmngr.Alert("No rights to view page!");    
                    }
                    else
                    {
                        varURL = varURL.Replace("ProductionPlanning1/pg_pp_TCustomerInvoice_Archive.aspx", "ProductionPlanning/pg_pp_TCustomerInvoice.aspx");
                        Page page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "OpenPage('" + varURL + "','" + Convert.ToString(varTransactionNumber) + "');", true);
                    }
                }

            }
        }


        protected void crViewer_DataBinding(object sender, EventArgs e)
        {
            if (Session["Report"] != null)
            {
                crViewer.ReportSource = (Session["Report"] as ReportDocument);
                if (Convert.ToBoolean(Session["LinkReport"] == null ? false : Session["LinkReport"]) == true)
                {
                    crViewer.ShowNthPage(Convert.ToInt32(Session["PageRecord"]));
                    crViewer.RefreshReport();
                    Session["LinkReport"] = false;
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }
        protected void crViewer_Navigate(object source, CrystalDecisions.Web.NavigateEventArgs e)
        {
            if (Convert.ToBoolean(Session["LinkReport"]) == false)
            {
                Session["PageRecord"] = e.NewPageNumber;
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

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (Session["Report"] != null)
            {
                _objReportDocument = (Session["Report"] as ReportDocument);
                crViewer.ReportSource = _objReportDocument;
                //_objReportDocument.ExportToHttpResponse
                //(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Response, true, "pdfReport");

                Stream PdfStream = _objReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                StreamPdf(PdfStream);
            }

            //if (Session["Report"] != null)
            //{
            //    _objReportDocument.Close();
            //    _objReportDocument.Dispose();
            //}

            //here i have use [ CrystalDecisions.Shared.ExportFormatType.WordForWindows ] to Export in Word

            // _objReportDocument = (Session["Report"] as ReportDocument);
            // PrintDocument printDoc = new PrintDocument();
            // //printDoc = _objReportDocument as PrintDocument;
            // PageSettings pgSettings = new PageSettings();
            // PrinterSettings printerSettings = new PrinterSettings();
            // PrintDialog printDialog = new PrintDialog();
            // printDialog.PrinterSettings = printerSettings;
            // printDialog.AllowPrintToFile = false;
            // printDialog.AllowSomePages = true;
            // printDialog.UseEXDialog = true;
            // printDialog.Document = printDoc;
            //// DialogResult result = printDialog.ShowDialog();

            // if (printDialog.ShowDialog() == DialogResult.OK)
            // {
            //     _objReportDocument.PrintOptions.PrinterName = printerSettings.PrinterName;
            //     _objReportDocument.PrintToPrinter(printerSettings.Copies, false, 0, 0);
            //     //printDoc.DefaultPageSettings = printDialog.PrinterSettings.DefaultPageSettings;
            //    // printDoc.Print();
            // }
            // else {
            //     return;
            // }
        }

        protected string GetAutoPrintJs()
        {
            var script = new StringBuilder();
            script.Append("var pp = getPrintParams();");
            script.Append("pp.interactive= pp.constants.interactionLevel.full;");
            script.Append("print(pp);"); return script.ToString();
        }

        protected void StreamPdf(Stream pdfSource)
        {
            var outputStream = new MemoryStream();
            var pdfReader = new PdfReader(pdfSource);
            var pdfStamper = new PdfStamper(pdfReader, outputStream);

            //Add the auto-print javascript
            var writer = pdfStamper.Writer;
            //This action leads directly to printer dialogue
            PdfAction jAction = PdfAction.JavaScript("this.print(true);\r", writer);
            writer.AddJavaScript(jAction);

            //writer.AddJavaScript(GetAutoPrintJs());
            pdfStamper.Close();
            var content = outputStream.ToArray();
            outputStream.Close();
            //Response.ContentType = "application/pdf";
            var base64EncodedPDF = System.Convert.ToBase64String(content);
           // ScriptManager.RegisterStartupScript(this, this.GetType(), "Print", "window.open('data:application/pdf;base64, " + base64EncodedPDF + "', '', 'height=650,width=840');", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "PrintMe", "PrintMe('" + base64EncodedPDF + "');", true);

            //Response.BinaryWrite(content);
            //Response.End();
            outputStream.Close();
            outputStream.Dispose();
            pdfReader.Close();
        }

    }
}
