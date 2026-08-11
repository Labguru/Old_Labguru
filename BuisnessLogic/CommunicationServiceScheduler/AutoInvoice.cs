using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage.Auth;
using System.IO;
using System.Runtime.Remoting.Contexts;
using System.Web.SessionState;

namespace CommunicationServiceScheduler
{
    public partial class AutoInvoice : Form
    {
        int OUID = 7;
        DateTime frmDate = DateTime.Now;
        DateTime todate = DateTime.Now;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;   
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        string CustomerDetails;
        DataSet ds_InvoiceDetails;

        public AutoInvoice()
        {
            InitializeComponent();
            this.Load += new EventHandler(AutoInvoice_Load);
        }
        private void AutoInvoice_Load(object sender, EventArgs e)
        {
            this.Hide();
            //string vaOUNameLogo = "Illusion Dental Laboratory";
            //string logo = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\OULogo\" + (vaOUNameLogo).ToUpper() + ".JPG";

            ExportToDisk();



            Application.Exit();
        }
        public void Log(string logMessage, TextWriter txtWriter)
        {
            try
            {
                txtWriter.Write("\r\nLog Entry : ");
                txtWriter.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(),
                    DateTime.Now.ToLongDateString());
                txtWriter.WriteLine("  :{0}", logMessage);
                txtWriter.WriteLine("-------------------------------");
            }
            catch (Exception ex)
            {
            }
        }

        private void ExportToDisk()
        {
            try
            {
                //string m_exePath = "D:";
                string m_exePath = "F:";
                string filename2 = "";
                string filename3 = "";
                filename2 = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice_New.rpt";
                //filename3 = "F:Schedular" + @"\rpt_pp_CustomerInvoice_New.rpt";

                string logMessage = "Start the Code";

                using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                {
                    Log(logMessage, w);
                }

                //

                DateTime dt = new BL_Common.Form_Common_Method().GSTEffectiveDate_CustomerInvoice();
                var gstDate = dt.ToString("yyyy-MM-dd");
                DateTime dt2 = new BL_Common.Form_Common_Method().Bizdent_New_CustomerInvoice_EffectiveDate();
                var BizdentRptDate = dt2.ToString("yyyy-MM-dd");

                string[] varGSTEffectiveDate = Convert.ToString(gstDate).Split('-').ToArray();
                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));
                //var TransactionDate = Convert.ToDateTime(DateTime.UtcNow);

                string[] varBizdentTaxInvoiceffectiveDate = Convert.ToString(BizdentRptDate).Split('-').ToArray();
                DateTime newBizdentRPTDate = new DateTime(Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[0]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[1]), Convert.ToInt32(varBizdentTaxInvoiceffectiveDate[2]));

                //string logMessage = "End the Code for Date Validation" + filename2 + filename3;

                //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                //{
                //    Log(logMessage, w);
                //}


                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                DateTime Date1 = DateTime.UtcNow;
                var sampleDate = Date1.ToString("yyyy-MM-dd");
                string[] varGSTEffectiveDate1 = Convert.ToString(sampleDate).Split('-').ToArray();
                DateTime TransactionDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate1[0]), Convert.ToInt32(varGSTEffectiveDate1[1]), Convert.ToInt32(varGSTEffectiveDate1[2]));
                

                SearchResult = objWS_ProductionPlanning.PP_TCustomerInvoice_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, 1, 1, 1, Convert.ToInt32(7), Convert.ToInt32(1), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), 946,
                        Convert.ToInt32(2481), "", TransactionDate, "",
                        TransactionDate, Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType),
                        Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType),
                        59,
                        TransactionDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter,
                        TransactionDate, TransactionDate, 0,false);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //ViewState["PP_TCustomerInvoice_DataSet"] = Sql_MyDataSet;
                    //Session["PP_TCustomerInvoice_DataAdapter"] = SQL_MyDataAdapter;

                }
                int CountData = Sql_MyDataSet.Tables[0].Rows.Count;
                logMessage = "";
                logMessage = "Get Count of Invoices to Export " + CountData;

                using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                {
                    Log(logMessage, w);
                }
                string CompanyName = Convert.ToString(ConfigurationManager.AppSettings["CompanyName"]);
                ReportDocument myReportDocument = new ReportDocument();
                string filename;
                if (newGSTEffectDate > TransactionDate)
                {
                    if (CompanyName == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                    {
                        //myReportDocument.Load(Microsoft.SqlServer.Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                        filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice_Bizdent.rpt";
                        myReportDocument.Load(filename);
                    }
                    
                    else
                    {
                        
                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                        filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice.rpt";

                        //logMessage = "";
                        //logMessage = "CompanyName:" + CompanyName + "-" + filename;

                        //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        //{
                        //    Log(logMessage, w);
                        //}

                        myReportDocument.Load(filename);
                    }

                }
                else
                {
                    if (CompanyName == "Bizdent" && newBizdentRPTDate <= TransactionDate)
                    {
                        //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bizdent.rpt"));
                        filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice_Bizdent.rpt";
                       myReportDocument.Load(filename);
                    }
                    else
                    {
                        filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice_New.rpt";

                        logMessage = "";
                        logMessage = "Before Rpt Load " + filename;

                        using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        {
                            Log(logMessage, w);
                        }
                        //myReportDocument.Load(System.Web.HttpContext.Current.Server.MapPath(@"~/Schedular/rpt_pp_CustomerInvoice_New.rpt"));
                        //filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpt_pp_CustomerInvoice_New.rpt";
                        //myReportDocument.Load("F:Schedular" + @"\rpt_pp_CustomerInvoice_New.rpt");
                        //filename = "F:Schedular" + @"\rpt_pp_CustomerInvoice_New.rpt";

                        myReportDocument.Load(filename);

                        logMessage = "";
                        logMessage = "End Rpt " + filename;

                        using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        {
                            Log(logMessage, w);
                        }
                        //logMessage = "";
                        //logMessage = "else CompanyName:" + CompanyName + "-"  + filename;

                        //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        //{
                        //    Log(logMessage, w);
                        //}
                        //myReportDocument.Load(filename);
                    }
                    //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_New.rpt"));
                }

                //logMessage = "";
                //logMessage = "Report Load";

                //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                //{
                //    Log(logMessage, w);
                //}

                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();


                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    DateTime varTransactionDate = Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i]["TransactionDate"]);
                    string varInvoiceNo = Sql_MyDataSet.Tables[0].Rows[i]["TransactionNumber"].ToString();

                    if (varInvoiceNo.Trim().Contains("/") == false)
                    {
                        try
                        {

                            logMessage = "";
                            logMessage = "Export to Disk Start  "+ serverPhysicalFilePath;

                            using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                            {
                                Log(logMessage, w);
                            }

                            ExporttoDisk_Bulk(Sql_MyDataSet.Tables[0].Rows[i]["TransactionNumber"].ToString(),
                                Sql_MyDataSet.Tables[0].Rows[i]["OrganizationUnit"].ToString(),
                                Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ReferenceID"].ToString()),
                                Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["CustomerInvoiceID"].ToString()),
                                Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["CustomerBranchID"]),
                                Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["CustomerID"]),
                                Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i]["TransactionDate"]),
                                Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["NetAmountInINR"]),
                                myReportDocument, Convert.ToInt32(6)
                                , serverPhysicalFilePath//Srinivas
                                , Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["OrganizationUnitID"].ToString()),//Srinivas
                                false, Sql_MyDataSet.Tables[0].Rows[i]["CC_PhoneNo"].ToString(),
                                Sql_MyDataSet.Tables[0].Rows[i]["CC_Email_ID"].ToString(),
                                Sql_MyDataSet.Tables[0].Rows[i]["CityName"].ToString(),
                               Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["DeliveryZoneID"].ToString()),
                               Sql_MyDataSet.Tables[0].Rows[i]["InvoiceOrganizationunit"].ToString(),
                               Sql_MyDataSet.Tables[0].Rows[i]["LegacyCode"].ToString(),
                                Sql_MyDataSet.Tables[0].Rows[i]["InvoiceOrganizationUnitCode"].ToString());
                        }
                        catch (Exception ex)
                        {

                            myReportDocument.Close();
                            myReportDocument.Dispose();
                            //ajxmngr.Alert(ex.Message);
                            MessageBox.Show(ex.Message);
                            return;
                        }
                    }
                }
                myReportDocument.Close();
                myReportDocument.Dispose();
                //ajxmngr.Alert("Export Success");
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnExport_Top);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ExporttoDisk_Bulk(string varInvoiceNo, string varOU, int varReferenceID, int varCustomerInvoiceID, int varCustomerBranchID, int varCustomerID, DateTime varTransactionDate, Decimal varNetAmountINR, ReportDocument myReportDocument, int varInvoiceTypeID, string serverPhysicalFilePath, int varOrganizationUnitID, bool varIsManual, string varCC_PhoneNo, string varCC_Email_ID, string varCity, int varDeliveryZoneID, string varInvoiceOrganizationunit, string OULegacyCode,
           string varInvoiceOrganizationUnitCode)

        {
            try
            {

                int varError_Number = 0;

                if (varInvoiceNo.Trim().Contains("/") == false)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    string FolderPath = string.Empty;
                    string Directory = string.Empty;
                    string logMessage = string.Empty;
                    string m_exePath = "F:";
                    int natureBusinessID = objLogin_Information.NatureOfBusinessID;

                    //logMessage = "";
                    //logMessage = "Export to Disk Start " + varOrganizationUnitID+ " " + varCustomerInvoiceID + "" + varCustomerBranchID + " " + varInvoiceNo + " " + varCustomerID + " " + varTransactionDate + " "+ varInvoiceOrganizationUnitCode + " " + varDeliveryZoneID;

                    //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                    //{
                    //    Log(logMessage, w);
                    //}                   

                    myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice_AutoInvoice(myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                    1,
                    1, 2,
                    Convert.ToInt32(varOrganizationUnitID), 1,
                    varReferenceID,
                    varCustomerInvoiceID,
                    varCustomerBranchID,
                    1,
                    0,
                    "", "", (null as DataSet), Convert.ToByte(6),
                    varTransactionDate,
                    varCustomerID,
                    Convert.ToString(varInvoiceNo), varInvoiceOrganizationUnitCode,
                    Convert.ToInt32(varDeliveryZoneID)
                   );

                    //logMessage = "";
                    //logMessage = "Get Detail of Invoice Data & before Image";

                    //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                    //{
                    //    Log(logMessage, w);
                    //}

                    try
                    {

                        string vaOUName = "";
                        string vaOUNameLogo = "";
                        vaOUName = varInvoiceOrganizationunit; //Convert.ToString(ViewState["InvoiceOrganizationunit"]);
                        vaOUNameLogo = varInvoiceOrganizationUnitCode;

            


                        FolderPath = "/OULogo/";
                        //myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + FolderPath) + (vaOUNameLogo).ToUpper() + ".JPG") + "\"";
                        string varFolderPath = "/QRCode/";
                        //myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + varFolderPath) + (vaOUName).ToUpper() + ".JPG") + "\"";

                        string OULogoPath = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\OULogo\" + (vaOUNameLogo).ToUpper() + ".JPG";

                        string QRCodePath = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\QRCode\" + (vaOUName).ToUpper() + ".JPG";
                        //myReportDocument.DataDefinition.FormulaFields["Location"].Text = OULogoPath;
                        //myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = QRCodePath;

                        using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        {
                            Log("OU Logo Path: " + OULogoPath, w);
                        }
                        using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        {
                            Log("QR Code Path: " + QRCodePath, w);
                        }

                        //myReportDocument.DataDefinition.FormulaFields["Location"].Text = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\OULogo\" + (vaOUNameLogo).ToUpper() + ".JPG";

                        //myReportDocument.DataDefinition.FormulaFields["QRCode"].Text = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\QRCode\" + (vaOUNameLogo).ToUpper() + ".JPG";

                    }
                    catch (Exception ex)
                    {
                        //ajxmngr.Alert(ex.Message);
                        MessageBox.Show(ex.Message);
                    }

                    myReportDocument.Refresh();

                    string AzurePath = "";
                    //logMessage = "";
                    //logMessage = "After Image";

                    //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                    //{
                    //    Log(logMessage, w);
                    //}

                    if (varInvoiceTypeID == 5)
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "WithoutPatient" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "WithoutPatient";
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "WithoutPatient";
                    }
                    else if (varOrganizationUnitID == 7 && objLogin_Information.LoginCompanyCode == "IDL")//City Wise- only for Mira Road OU in illusion company
                    {
                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";

                        //logMessage = "";
                        //logMessage = "PDF Path" + FolderPath;

                        //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        //{
                        //    Log(logMessage, w);
                        //}

                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varCity;

                        //logMessage = "";
                        //logMessage = "After Image1";

                        //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        //{
                        //    Log(logMessage, w);

                        //}

                    }
                    else
                    {
                        //logMessage = "";
                        //logMessage = "PDF Path";

                        //using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        //{
                        //    Log(logMessage, w);
                        //}

                        FolderPath = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varInvoiceNo.ToString().ToUpper() + ".PDF";
                        Directory = "~/Reports/Statements/" + OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard";
                        AzurePath = OULegacyCode + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + Convert.ToDateTime(DateTime.UtcNow).ToString("dd-MM-yyyy") + "/" + "Standard";
                    }

                    

                    string varServerFolderPath = string.Empty;
                    string varServerDirectory = string.Empty;
                    string varVirtualFolderPath = string.Empty;

                    varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                    varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);

                    logMessage = "";
                    logMessage = "Pad path End" + varServerFolderPath + varServerDirectory;

                    using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                    {
                        Log(logMessage, w);

                    }

                    string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                    
                    varPassword = varPassword + "_" + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);

                    varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(varInvoiceNo, varServerFolderPath, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, (int)BL_Common.Common.Enum_FolderID.CustomerInvoice);

                    if (File.Exists(varServerFolderPath))
                        File.Delete(varServerFolderPath);

                    if (!System.IO.Directory.Exists(varServerDirectory))
                    {
                        logMessage = "";
                        logMessage = "Exists" +  varServerDirectory;

                        using (StreamWriter w = File.AppendText(m_exePath + "\\" + "Schedular" + "\\" + "log.txt"))
                        {
                            Log(logMessage, w);

                        }
                        System.IO.Directory.CreateDirectory(varServerDirectory);
                    }
                    

                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);

                    //// Azure Start 
                    //new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.CustomerInvoice, varServerFolderPath, AzurePath, varServerDirectory);
                    ////Azure End

                    //21-11-2018 POD Merge in Invocie Vivek
                    if (1 == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        
                        ReportDocument myReportDocument_POD = new ReportDocument();
                        myReportDocument_POD = new ReportDocument();                              

                        string filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\POD.rpt";
                        // MessageBox.Show(filename);

                        myReportDocument_POD.Load(filename);

                        DataSet setupForOU = new DataSet();
                        setupForOU = new BL_Common.Form_Common_Method().POD(myReportDocument_POD, Convert.ToInt32(7), varTransactionDate, varInvoiceNo);

                        if (setupForOU.Tables[0].Rows.Count > 0)
                        {
                            varServerFolderPath = varServerFolderPath.Replace(varInvoiceNo, varInvoiceNo + "_POD");
                            myReportDocument_POD.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);


                        }
                        myReportDocument_POD.Close();
                        myReportDocument_POD.Dispose();
                    }

                    objWS_ProductionPlanning.Dispose();

                    if (objLogin_Information.NatureOfBusinessID != Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                    {
                        myReportDocument.Close();
                        myReportDocument.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                //MessageBox.Show(ex.Message);
            }
        }




    }
}
