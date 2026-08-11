using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using EAGetMail;
using BL_Common;
using System.Data.SqlClient;
using OpenPop.Mime;
using OpenPop.Mime.Header;
using OpenPop.Pop3.Exceptions;
using OpenPop.Common;
using OpenPop.Common.Logging;
using Message = OpenPop.Mime.Message;
using OpenPop.Pop3;
using OpenPop.TestApplication;
using System.Text.RegularExpressions;
using OfficeOpenXml;

namespace CommunicationServiceScheduler
{
    public partial class MailsEntry_Once : Form
    {
        public MailsEntry_Once()
        {
            InitializeComponent();
            this.Load += new EventHandler(Email_Load);
        }

        void Email_Load(object sender, EventArgs e)
        {
            this.Hide();
            SendEmail();
            SendEmail_New();
            SendEmail_Verify_Barcodes_Stock();

            Application.Exit();
        }

        void SendEmail()
        {
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_SALESANALYSIS_EMAIL();

            if (ds.Tables.Count > 0)
            {
                if (ds.Tables[1].Rows.Count > 0)
                {
                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.SalesAnalysisMail);
                    string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                    string FileNameDate = ds.Tables[1].Rows[0]["FileName"].ToString();// DateTime.Now.Date.Date.Year + "_" + DateTime.Now.Date.Date.Month + "_" + DateTime.Now.Date.Date.AddDays(-1).Day;
                    string CompleteFileName = folderPath + FileNameDate + ".xlsx";
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    var existingFile = new FileInfo(CompleteFileName);
                    if (existingFile.Exists)
                        existingFile.Delete();
                    using (ExcelPackage pck = new ExcelPackage(existingFile))
                    {
                        for (int i = 1; i < ds.Tables.Count; i++)
                        {
                            if (ds.Tables[i].Columns.Contains("FileName"))
                            {
                                ds.Tables[i].Columns.Remove("FileName");
                            }

                            if (i == 1)
                            {                               
                                ds.Tables[i].TableName = "Fall";
                            }
                            else
                            {
                                ds.Tables[i].TableName = "Growth";
                            }
                            ExcelWorksheet ws = pck.Workbook.Worksheets.Add(ds.Tables[i].TableName);
                            ws.Cells["A1"].LoadFromDataTable(ds.Tables[i], true);
                        }
                       // pck.SaveAs(new FileInfo(CompleteFileName));
                       pck.Save();
                    }
                }
            }
        }


        void SendEmail_New()
        {
            DataSet ds = new DataSet();
            DataSet ds_new = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_EMAILS(0, "");

            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    ds_new = new BL_Common.Form_Common_Method().Get_EMAILS(1, ds.Tables[0].Rows[j]["ProcedureName"].ToString());
                    if (ds_new.Tables.Count > 0 && ds_new.Tables[1].Rows.Count > 0)
                    {
                        string folderPath = ds.Tables[0].Rows[j]["PhysicalFilePath"].ToString();
                        string FileName = ds.Tables[0].Rows[j]["FileName"].ToString();

                       // string FileNameDate = DateTime.Now.Date.Date.Year + "_" + DateTime.Now.Date.Date.Month + "_" + DateTime.Now.Date.Date.AddDays(-1).Day;
                        string FileNameDate = ds_new.Tables[1].Rows[0]["FileName"].ToString();
                        string CompleteFileName = folderPath + FileNameDate + ".xlsx";
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        var existingFile = new FileInfo(CompleteFileName);
                        if (existingFile.Exists)
                            existingFile.Delete();

                        using (ExcelPackage pck = new ExcelPackage(existingFile))
                        {
                            if (ds_new.Tables[1].Columns.Contains("FileName"))
                            {
                                ds_new.Tables[1].Columns.Remove("FileName");
                            }
                            ds_new.Tables[1].TableName = FileName;
                            ExcelWorksheet ws = pck.Workbook.Worksheets.Add(ds_new.Tables[1].TableName);
                            ws.Cells["A1"].LoadFromDataTable(ds_new.Tables[1], true);
                            ws.View.FreezePanes(2, 2);
                            if (FileName == "JobDelivery_Daily")
                            {
                                ds_new.Tables[2].TableName = "Turn Around Days";
                                ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add(ds_new.Tables[2].TableName);
                                ws2.View.FreezePanes(2, 2);
                                ws2.Cells["A1"].LoadFromDataTable(ds_new.Tables[2], true);
                            }


                            if (FileName == "ZeroAmountCases_Daily")
                            {
                                if (ds_new.Tables[2].Columns.Contains("FileName"))
                                {
                                    ds_new.Tables[2].Columns.Remove("FileName");
                                }
                                ds_new.Tables[2].TableName = "Changed Price Cases";
                                ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add(ds_new.Tables[2].TableName);
                                ws2.View.FreezePanes(2, 2);
                                ws2.Cells["A1"].LoadFromDataTable(ds_new.Tables[2], true);
                            }

                           // pck.Save();
                            pck.SaveAs(new FileInfo(CompleteFileName));
                            if (FileName == "NewJobEntries")
                            {
                                Create_PivotTable_EPP(ds_new.Tables[1], CompleteFileName);
                            }
                            if (FileName == "JobDispatch_Daily")
                            {
                                Create_PivotTable_EPP_Dispatch(ds_new.Tables[1], CompleteFileName);
                            }
                        }
                    }
                }
            }
        }

        void SendEmail_Verify_Barcodes_Stock()
        {
            DataSet ds = new DataSet();
            DataSet ds_new = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_EMAILS_VERIFY_BARCODES_STOCK(0,0);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    ds_new = new BL_Common.Form_Common_Method().Get_EMAILS_VERIFY_BARCODES_STOCK(Convert.ToInt32(ds.Tables[0].Rows[j]["OUID"]),1);
                    if (ds_new.Tables.Count > 1)
                    {
                        if (ds_new.Tables[1].Rows.Count > 0)
                        {
                            string folderPath = ds_new.Tables[1].Rows[0]["PhysicalFilePath"].ToString();
                            string FileName = ds_new.Tables[1].Rows[0]["FileName"].ToString();
                            string OU = ds.Tables[0].Rows[j]["OU"].ToString();

                            string CompleteFileName = folderPath + FileName + ".xlsx";
                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }

                            var existingFile = new FileInfo(CompleteFileName);
                            //if (existingFile.Exists)
                            //    existingFile.Delete();

                            using (ExcelPackage pck = new ExcelPackage(existingFile))
                            {
                                if (ds_new.Tables[1].Columns.Contains("FileName"))
                                {
                                    ds_new.Tables[1].Columns.Remove("FileName");
                                    ds_new.Tables[1].Columns.Remove("PhysicalFilePath");
                                }
                                ds_new.Tables[0].TableName = OU;
                                if (pck.Workbook.Worksheets[OU] == null)
                                {
                                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add(ds_new.Tables[0].TableName);
                                    ws.Cells["A1"].LoadFromDataTable(ds_new.Tables[1], true);
                                    ws.View.FreezePanes(2, 2);

                                    pck.SaveAs(new FileInfo(CompleteFileName));
                                }
                            }
                        }
                    }
                }
            }
        }

        void Create_PivotTable_Spire()
        {
            try
            {
                //Spire.Xls.Workbook workbook = new Spire.Xls.Workbook();
                //workbook.LoadFromFile(@"C:\Applications\LabguruAttachments\NewJobEntries\New Job Entries Mail_2016_1_13_1.xlsx");
                //Spire.Xls.Worksheet sheet = workbook.Worksheets[0];
                //sheet.Name = "Data Source";
                //Spire.Xls.Worksheet sheet2 = workbook.CreateEmptySheet();
                //sheet2.Name = "Pivot Table";


                //Spire.Xls.CellRange dataRange = sheet.Range["A1:N598"];
                //Spire.Xls.PivotCache cache = workbook.PivotCaches.Add(dataRange);
                //Spire.Xls.PivotTable pt = sheet2.PivotTables.Add("Pivot Table", sheet.Range["A1"], cache);

                //var r1 = pt.PivotFields["category"];
                //r1.Axis = Spire.Xls.AxisTypes.Row;
                //pt.Options.RowHeaderCaption = "Group";
                //var r2 = pt.PivotFields["group"];
                //r2.Axis = Spire.Xls.AxisTypes.Row;
                // Spire.Xls.AxisTypes.;
                //var C1 = pt.PivotFields["OU"];
                //C1.Axis = Spire.Xls.AxisTypes.Column;

                //pt.DataFields.Add(pt.PivotFields["unit"], "Total Units", Spire.Xls.SubtotalTypes.Count);
                ////pt.DataFields.Add(pt.PivotFields["OnHand"], "SUM of OnHand", Spire.Xls.SubtotalTypes.Sum);
                ////pt.DataFields.Add(pt.PivotFields["OnOrder"], "SUM of OnOrder", Spire.Xls.SubtotalTypes.Sum);
                ////pt.DataFields.Add(pt.PivotFields["Population"], "Averrage of Population", Spire.Xls.SubtotalTypes.Average);
                //pt.BuiltInStyle = Spire.Xls.PivotBuiltInStyles.PivotStyleMedium12;

                //workbook.SaveToFile(@"C:\Applications\LabguruAttachments\NewJobEntries\New Job Entries Mail_2016_1_13_1.xlsx", Spire.Xls.ExcelVersion.Version2010);
                //System.Diagnostics.Process.Start(@"C:\Applications\LabguruAttachments\NewJobEntries\sanjay.xlsx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        //void Create_PivotTable_EPP(DataTable dt, string CompleteFileName, ExcelWorksheet ws)
        //{
        //    try
        //    {
        //        FileInfo newFile = new FileInfo(CompleteFileName);
        //        ExcelPackage pkg = new ExcelPackage(newFile);

        //        pkg.Workbook.Worksheets[0].Select(@"C:\Applications\LabguruAttachments\NewJobEntries\New Job Entries Mail_2016_1_13_1.xlsx");
        //        ExcelWorksheet worksheet = pkg.Workbook.Worksheets[0];
        //        worksheet.Name = "Data Source";
        //        ExcelWorksheet worksheet1 = pkg.Workbook.Worksheets[1];
        //        worksheet1.Name = "Pivot Table";


        //        pkg.Workbook.Worksheets[0].SelectedRange.Value = pkg.Workbook.Worksheets[0].SelectedRange["A1:N598"]; //  worksheet.SelectedRange = worksheet.SelectedRange["A1:N10"];
        //        //Spire.Xls.CellRange dataRange = sheet.Range["A1:N598"];
        //        //Spire.Xls.PivotCache cache = workbook.PivotCaches.Add(dataRange);
        //        pkg.Workbook.Worksheets[1].PivotTables.Add(pkg.Workbook.Worksheets[1].SelectedRange, pkg.Workbook.Worksheets[0].SelectedRange["A1:N598"], "PVT");

        //        var r1 = pt.PivotFields["category"];
        //        // r1.Axis = Spire.Xls.AxisTypes.Row;
        //        pt.Options.RowHeaderCaption = "Group";
        //        var r2 = pt.PivotFields["group"];
        //        // r2.Axis = Spire.Xls.AxisTypes.Row;

        //        var C1 = pt.PivotFields["OU"];
        //        // C1.Axis = Spire.Xls.AxisTypes.Column;

        //        pt.DataFields.Add(pt.PivotFields["unit"], "Total Units", Spire.Xls.SubtotalTypes.Count);
        //        //pt.DataFields.Add(pt.PivotFields["OnHand"], "SUM of OnHand", Spire.Xls.SubtotalTypes.Sum);
        //        //pt.DataFields.Add(pt.PivotFields["OnOrder"], "SUM of OnOrder", Spire.Xls.SubtotalTypes.Sum);
        //        //pt.DataFields.Add(pt.PivotFields["Population"], "Averrage of Population", Spire.Xls.SubtotalTypes.Average);
        //        //pt.BuiltInStyle = Spire.Xls.PivotBuiltInStyles.PivotStyleMedium12;

        //        //workbook.SaveToFile(@"C:\Applications\LabguruAttachments\NewJobEntries\New Job Entries Mail_2016_1_13_1.xlsx", Spire.Xls.ExcelVersion.Version2010);
        //        System.Diagnostics.Process.Start(@"C:\Applications\LabguruAttachments\NewJobEntries\sanjay.xlsx");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}



        void Create_PivotTable_EPP(DataTable dt, string CompleteFileName)
        {
            try
            {


                FileInfo newFile = new FileInfo(CompleteFileName);
                ExcelPackage pkg = new ExcelPackage(newFile);

                ////Create worksheet - HAVE TO DELETE PREVIOUS EXCEL SHEET IN FOLDER IF ERRORS
                ExcelWorksheet worksheet = pkg.Workbook.Worksheets["NewJobEntries"];

                //<<Job Entries New
                DataTable dt_New = new DataTable();
                DataTable dt_Redo = new DataTable();
                DataTable dt_Correction = new DataTable();
                ExcelWorksheet worksheet_New = pkg.Workbook.Worksheets.Add("New");

                DataView dv_New = new DataView(dt, "[Job Type] = 'New Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Redo = new DataView(dt, "[Job Type] = 'Redo Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Correction = new DataView(dt, "[Job Type] = 'Correction Job'", "", DataViewRowState.OriginalRows);

                dt_New = dv_New.ToTable();
                dt_Redo = dv_Redo.ToTable();
                dt_Correction = dv_Correction.ToTable();
                worksheet_New.Cells["A101"].LoadFromDataTable(dt_New, true, OfficeOpenXml.Table.TableStyles.Custom); //add datatable values t
                worksheet_New.View.FreezePanes(3, 2);
                var pivotTable_New = worksheet_New.PivotTables.Add(worksheet_New.Cells["A1"], worksheet_New.Cells["A101:P1501"], "PivotSheet");

                pivotTable_New.ShowHeaders = true;
                pivotTable_New.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_New.FirstDataCol = 7; // first col of data Category
                pivotTable_New.FirstDataRow = 12; // first row of data OU
                
                ////Row Labels
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Category"]);
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Group"]);

                // Column Labels
                pivotTable_New.ColumnFields.Add(pivotTable_New.Fields["OU"]);
                //Values
                pivotTable_New.DataFields.Add(pivotTable_New.Fields["Unit"]).Field.SubtotalTop = true;


                pivotTable_New.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Redo

                ExcelWorksheet worksheet_Redo = pkg.Workbook.Worksheets.Add("Redo");
                worksheet_Redo.Cells["A101"].LoadFromDataTable(dt_Redo, true); //add datatable values t
                worksheet_Redo.View.FreezePanes(3, 2);
                var pivotTable_Redo = worksheet_Redo.PivotTables.Add(worksheet_Redo.Cells["A1"], worksheet_Redo.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Redo.ShowHeaders = true;
                pivotTable_Redo.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Redo.FirstDataCol = 7; // first col of data Category
                pivotTable_Redo.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Category"]);
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Group"]);
                // Column Labels
                pivotTable_Redo.ColumnFields.Add(pivotTable_Redo.Fields["OU"]);
                //Values
                pivotTable_Redo.DataFields.Add(pivotTable_Redo.Fields["Unit"]);


                pivotTable_Redo.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Correction

                ExcelWorksheet worksheet_Correction = pkg.Workbook.Worksheets.Add("Correction");
                worksheet_Correction.Cells["A101"].LoadFromDataTable(dt_Correction, true); //add datatable values t
                worksheet_Correction.View.FreezePanes(3, 2);
                var pivotTable_Correction = worksheet_Correction.PivotTables.Add(worksheet_Correction.Cells["A1"], worksheet_Correction.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Correction.ShowHeaders = true;
                pivotTable_Correction.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Correction.FirstDataCol = 7; // first col of data Category
                pivotTable_Correction.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Category"]);
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Group"]);
                // Column Labels
                pivotTable_Correction.ColumnFields.Add(pivotTable_Correction.Fields["OU"]);
                //Values
                pivotTable_Correction.DataFields.Add(pivotTable_Correction.Fields["Unit"]);


                pivotTable_Correction.DataOnRows = false;

                //>>>>>>>>>>>>>>>
                ////Save File
                pkg.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public DataTable XElementToDataTable()
        //{
        //DataTable dtable = new DataTable();

        //XElement setup = (from p in x.Descendants() select p).First();
        //// build your DataTable
        //foreach (XElement xe in setup.Descendants())
        //    dtable.Columns.Add(new DataColumn(xe.Name.ToString(), typeof(string))); // add columns to your dt

        //var all = from p in x.Descendants(setup.Name.ToString()) select p;
        //foreach (XElement xe in all)
        //{
        //    DataRow dr = dtable.NewRow();
        //    foreach (XElement xe2 in xe.Descendants())
        //        dr[xe2.Name.ToString()] = xe2.Value; //add in the values
        //    dtable.Rows.Add(dr);
        //}
        //return dtable;
        //}


        void Create_PivotTable_EPP_Dispatch(DataTable dt, string CompleteFileName)
        {
            try
            {


                FileInfo newFile = new FileInfo(CompleteFileName);
                ExcelPackage pkg = new ExcelPackage(newFile);

                ////Create worksheet - HAVE TO DELETE PREVIOUS EXCEL SHEET IN FOLDER IF ERRORS
                ExcelWorksheet worksheet = pkg.Workbook.Worksheets["JobDispatch_Daily"];

                //<<Metal Trail
                DataTable dt_MT = new DataTable();
                DataTable dt_BT = new DataTable();
                DataTable dt_CT = new DataTable();
                DataTable dt_Finish = new DataTable();
                ExcelWorksheet worksheet_MT = pkg.Workbook.Worksheets.Add("Metal Trail");

                DataView dv_MT = new DataView(dt, "[Job Stage] = 'Metal Trail'", "", DataViewRowState.OriginalRows);
                DataView dv_BT = new DataView(dt, "[Job Stage] = 'Bisque Trail'", "", DataViewRowState.OriginalRows);
                DataView dv_CT = new DataView(dt, "[Job Stage] = 'Copping Trail'", "", DataViewRowState.OriginalRows);
                DataView dv_Finish = new DataView(dt, "[Job Stage] = 'Finish'", "", DataViewRowState.OriginalRows);

                dt_MT = dv_MT.ToTable();
                dt_BT = dv_BT.ToTable();
                dt_CT = dv_CT.ToTable();
                dt_Finish = dv_Finish.ToTable();

                worksheet_MT.Cells["A101"].LoadFromDataTable(dt_MT, true, OfficeOpenXml.Table.TableStyles.Custom); //add datatable values t
                worksheet_MT.View.FreezePanes(3, 2);
                var pivotTable_MT = worksheet_MT.PivotTables.Add(worksheet_MT.Cells["A1"], worksheet_MT.Cells["A101:S1501"], "PivotSheet");

                pivotTable_MT.ShowHeaders = true;
                pivotTable_MT.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_MT.FirstDataCol = 7; // first col of data Category
                pivotTable_MT.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_MT.RowFields.Add(pivotTable_MT.Fields["Category"]);
                pivotTable_MT.RowFields.Add(pivotTable_MT.Fields["Group"]);

                // Column Labels
                pivotTable_MT.ColumnFields.Add(pivotTable_MT.Fields["OU"]);
                //Values
                pivotTable_MT.DataFields.Add(pivotTable_MT.Fields["Unit"]).Field.SubtotalTop = true;


                pivotTable_MT.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Bisque Trail

                ExcelWorksheet worksheet_BT = pkg.Workbook.Worksheets.Add("Bisque Trail");
                worksheet_BT.Cells["A101"].LoadFromDataTable(dt_BT, true); //add datatable values t
                worksheet_BT.View.FreezePanes(3, 2);
                var pivotTable_BT = worksheet_BT.PivotTables.Add(worksheet_BT.Cells["A1"], worksheet_BT.Cells["A101:S1501"], "PivotSheet");

                pivotTable_BT.ShowHeaders = true;
                pivotTable_BT.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_BT.FirstDataCol = 7; // first col of data Category
                pivotTable_BT.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_BT.RowFields.Add(pivotTable_BT.Fields["Category"]);
                pivotTable_BT.RowFields.Add(pivotTable_BT.Fields["Group"]);
                // Column Labels
                pivotTable_BT.ColumnFields.Add(pivotTable_BT.Fields["OU"]);
                //Values
                pivotTable_BT.DataFields.Add(pivotTable_BT.Fields["Unit"]);


                pivotTable_BT.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Copping Trail

                ExcelWorksheet worksheet_CT = pkg.Workbook.Worksheets.Add("Copping Trail");
                worksheet_CT.Cells["A101"].LoadFromDataTable(dt_CT, true); //add datatable values t
                worksheet_CT.View.FreezePanes(3, 2);
                var pivotTable_CT = worksheet_CT.PivotTables.Add(worksheet_CT.Cells["A1"], worksheet_CT.Cells["A101:S1501"], "PivotSheet");

                pivotTable_CT.ShowHeaders = true;
                pivotTable_CT.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_CT.FirstDataCol = 7; // first col of data Category
                pivotTable_CT.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_CT.RowFields.Add(pivotTable_CT.Fields["Category"]);
                pivotTable_CT.RowFields.Add(pivotTable_CT.Fields["Group"]);
                // Column Labels
                pivotTable_CT.ColumnFields.Add(pivotTable_CT.Fields["OU"]);
                //Values
                pivotTable_CT.DataFields.Add(pivotTable_CT.Fields["Unit"]);


                pivotTable_CT.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Finish

                ExcelWorksheet worksheet_Finish = pkg.Workbook.Worksheets.Add("Finish");
                worksheet_Finish.Cells["A101"].LoadFromDataTable(dt_Finish, true); //add datatable values t
                worksheet_Finish.View.FreezePanes(3, 2);
                var pivotTable_Finish = worksheet_Finish.PivotTables.Add(worksheet_Finish.Cells["A1"], worksheet_Finish.Cells["A101:S1501"], "PivotSheet");

                pivotTable_Finish.ShowHeaders = true;
                pivotTable_Finish.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Finish.FirstDataCol = 7; // first col of data Category
                pivotTable_Finish.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Finish.RowFields.Add(pivotTable_Finish.Fields["Category"]);
                pivotTable_Finish.RowFields.Add(pivotTable_Finish.Fields["Group"]);
                // Column Labels
                pivotTable_Finish.ColumnFields.Add(pivotTable_Finish.Fields["OU"]);
                //Values
                pivotTable_Finish.DataFields.Add(pivotTable_Finish.Fields["Unit"]);


                pivotTable_Finish.DataOnRows = false;

                //>>>>>>>>>>>>>>>
                ////Save File
                pkg.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
