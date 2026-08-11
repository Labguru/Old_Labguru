using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using System.Net; 
using BarcodeLib.Barcode;

namespace DentaSoft.Reports
{
    public partial class pg_pp_PrintJobEntry : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    // view Job Card..
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds = new DataSet();
                    ds = objWS_ProductionPlanning.Get_Other_Information(
                    Convert.ToInt32(Request.QueryString["JobEntryID"]),
                    Convert.ToInt32(Request.QueryString["ReferenceID"]),
                    Request.QueryString["EntryNo"].ToString(),
                    Convert.ToString(Request.QueryString["Source"]),
                    Convert.ToInt32(Request.QueryString["StepID"]));
                    txtPrintContents.Content = "Nothing to display";
                    ViewState["DS"] = ds;

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtPrintContents.Content = ds.Tables[0].Rows[0]["Contents"].ToString();
                        System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                        byte[] imageBytes = (byte[])ds.Tables[0].Rows[0]["Barcode"];
                        using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                        {
                            format = System.Drawing.Imaging.ImageFormat.Png;
                            System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                            img.Save(Context.Server.MapPath(Context.Request.ApplicationPath + "/Impresssion_Barcode/") + ds.Tables[0].Rows[0]["JobEntryNo"].ToString() + ".png", format);
                        }
                        txtPrintContents.Style.Add("overflow", "auto");

                        if (ds.Tables[0].Columns.Contains("SecondPage"))
                        {
                            txtPrintContents.Content = txtPrintContents.Content + ds.Tables[0].Rows[0]["SecondPage"].ToString();
                        }
                        txtPrintContents.EditModes = Telerik.Web.UI.EditModes.Preview;
                        // view RX 

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
                        objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                        byte[] imgSearch;
                        DataSet SQL_ReportDataSet = new DataSet();
                        // string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode_withImpressionNo(Convert.ToString(ds.Tables[0].Rows[0]["JobEntryNo"].ToString()));

                        SQL_ReportDataSet = objWS_TicketManagement.Show_PP_JobEntry_RX(Session, Page, Convert.ToString(ds.Tables[0].Rows[0]["JobEntryNo"].ToString()), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, "");

                        if (SQL_ReportDataSet != null && SQL_ReportDataSet.Tables.Count > 0 && SQL_ReportDataSet.Tables[0].Rows.Count > 0)
                        {
                            //imgSearch = (SQL_ReportDataSet.Tables[0].Rows[0]["ScanImage"] as byte[]);
                          
                            imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath(SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString());
                            if (imgSearch is byte[])
                            {
                                imgRx.Src = SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString();
                                aRx.HRef = SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString();
                                rbiScanDocument.DataValue = imgSearch;
                                rbiScanDocument.DataBind();
                            }
                            else
                            {
                                rbiScanDocument.DataValue = null;
                                rbiScanDocument.DataBind();
                            }

                            if (imgSearch == null)
                            {
                                img.Visible = true;
                                rbiScanDocument.Visible = false;
                            }
                        }
                        else
                        {
                            img.Visible = true;
                            aRx.Visible = false;
                            rbiScanDocument.Visible = false;
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }

            }
        }
        //private byte[] GetBytesFromImage(string Path, string AzurePath)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    if (Path.Contains(AzurePath))
        //    {
        //        using (var webClient = new WebClient())
        //        {
        //            photo = webClient.DownloadData(Path);
        //        }
        //    }
        //    else
        //    {
        //        FileInfo myfile = new FileInfo(Path);
        //        if (myfile.Exists)
        //        {
        //            photo = File.ReadAllBytes(Path);
        //            return photo;
        //        }
        //    }
        //    return photo;
        //}

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void btnPrintBarcode_Click(object sender, EventArgs e)
        {
            //ReportDocument myReportDocument = new ReportDocument();
            //myReportDocument.Load(Server.MapPath("rpt_pp_PrintBarCode.rpt"));
            //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //objWS_ProductionPlanning.Show_RPT_PP_JobCardBarcode(Session, this, myReportDocument,
            //(ViewState["DS"] as DataSet));

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            Page page = this;
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                DataTable dataTable = new DataTable();

                dataTable.Columns.Add("TransactionNo_Star", typeof(string));
                dataTable.Columns.Add("Barcode", typeof(byte[]));

                DataRow workRow = dataTable.NewRow();

                workRow["TransactionNo_Star"] = Request.QueryString["EntryNo"].ToString();
                workRow["Barcode"] = null;


                dataTable.Rows.Add(workRow);

                SQL_MyDataSet_Detail_Information.Tables.Add(dataTable);

                int varError_Number = 0;
                if (varError_Number == 0)
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("rpt_pp_RePrintBarCode.rpt"));

                    //LinearCrystal barcode = new LinearCrystal();
                    ////Barcode settings
                    //barcode.Type = BarcodeType.CODE128;
                    BarcodeLib.Barcode.Linear barcode = new BarcodeLib.Barcode.Linear();
                    barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE128;
                    barcode.BarHeight = 70; //50 pixel
                    barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                    barcode.TextFont = new System.Drawing.Font("Arial", 15);
                    // barcode.bo = Color.Blue;


                    //barcode. = "Free 3 of 9 Regular";

                    foreach (DataRow dr in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        barcode.Data = (string)dr["TransactionNo_Star"];
                        byte[] imageData = barcode.drawBarcodeAsBytes();
                        dr["Barcode"] = imageData;
                    }
                    //////////////////////////                    

                    myReportDocument.SetDataSource(SQL_MyDataSet_Detail_Information.Tables[0]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);


                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer1", "Open_Report_Viewer1(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression + ");", true);
                    // CreatePNRFile();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
            }
        }
    }
}
