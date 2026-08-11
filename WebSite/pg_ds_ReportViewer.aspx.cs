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
    public partial class pg_ds_ReportViewer : System.Web.UI.Page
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
                // btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                if (Request["SSCID"] == null && Request["SSC"] == null)
                {
                    Session["PageRecord"] = null;

                    crViewer.HasExportButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Export);
                    crViewer.HasPrintButton = BL_Common.Common_Report.Check_For_Security(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.LoginUserID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Print);
                    crViewer.ReportSource = (ReportDocument)Session["Report"];
                    crViewer.Focus();

                    ReportDocument myReportDocument = (ReportDocument)Session["Report"];

                }

                if (Convert.ToInt16(Request["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ImpressionImage)
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("Reports/rpt_pp_ImpressionImage.rpt"));

                    string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode_withImpressionNo(Request["ImpressionNumber"] == null ? "" : Request["ImpressionNumber"].ToString());
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    objWS_ProductionPlanning.Show_RPT_PP_Impression_Image(Session, this, myReportDocument, Request["ImpressionNumber"] == null ? "" : Request["ImpressionNumber"].ToString(), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, varDBCode);
                    Session["LinkReport"] = true;
                }
                if (Convert.ToInt16(Request["SSCID"]) == 1234) // for opening comments information of cases from statement report.
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("Reports/rpt_PP_JobEntry_Comments.rpt"));

                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    objWS_ProductionPlanning.PP_TComments_Search_Detail_Information_Print(Session, this, myReportDocument, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, 00, 0, 0, 0, Request["ImpressionNumber"] == null ? "" : Request["ImpressionNumber"].ToString());
                    Session["LinkReport"] = true;
                }
                if (Convert.ToInt16(Request["SSCID"]) == 3046) // for opening comments information of cases from statement report.
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
                    }
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToString(Request["InvoiceNo"]).Trim(),
                    objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate, 0,false);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varCustomerInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["CustomerInvoiceID"]);
                        int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["ReferenceID"]);
                        int varCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["CustomerID"]);
                        DateTime varInvoiceDate = Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[0]["Transactiondate"]);
                        int varCustomerBranchID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["CustomerBranchID"]);

                        objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_Link(Session, this, myReportDocument,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), objLogin_Information.LoginUserID,
                        varReferenceID, varCustomerInvoiceID, varCustomerBranchID,
                        objLogin_Information.LoginCompanyID,
                        0,
                        "", "", (null as DataSet), 6,
                        Convert.ToDateTime(varInvoiceDate), varCustomerID, Convert.ToString(Request["InvoiceNo"]).Trim());
                        Session["LinkReport"] = true;
                    }
                }


                if (Convert.ToInt16(Request["SSCID"]) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_MonthlySalesAnalysis_Customer)
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("Reports/rpt_pp_MonthlySalesAnalysis_Customer.rpt"));

                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    objWS_ProductionPlanning.Show_RPT_PP_MonthlySalesAnalysis_Customer(Session, this, myReportDocument, objLogin_Information.LoginReferenceID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginLanguageID, Convert.ToInt32(Request["CustomerID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["CustomerID"]), Convert.ToDateTime(Request["StartDate"]));
                }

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
                        varURL = varURL.Replace("Production/pg_pp_TCustomerInvoice_Archive.aspx", "Production/pg_pp_TCustomerInvoice.aspx");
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
