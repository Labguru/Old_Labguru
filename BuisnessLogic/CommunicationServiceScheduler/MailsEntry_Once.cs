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
            

            //try
            //{
            //    DataSet dt = new DataSet();
            //    dt = new BL_Common.Form_Common_Method().GET_DOCUMENT_FOLDERS(1);
            //    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            //    {
            //        try
            //        {
            //            string[] files = Directory.GetFiles(dt.Tables[0].Rows[i]["PhysicalFilePath"].ToString());

            //            foreach (string file in files)
            //            {
            //                FileInfo fi = new FileInfo(file);
            //                if (fi.LastAccessTime < DateTime.Now.AddDays(-7))
            //                    fi.Delete();
            //            }
            //        }
            //        catch (Exception)
            //        {

            //        }

            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in GET_DOCUMENT_FOLDERS:" + ex.Message);
            //}

            try
            {
                new BL_Common.Form_Common_Method().SendEmail_Pending_Jobs_CityGroupWise();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SendEmail_For_CityGroup:" + ex.Message);
            }

            try
            {
                new BL_Common.Form_Common_Method().SendEmail_Pending_Jobs_CityGroupWise_Solitaire();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SendEmail_Pending_Jobs_CityGroupWise_Solitaire:" + ex.Message);
            }


            try
            {
                new BL_Common.Form_Common_Method().Email_15Days_DoctorOrCitywise();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Email_15Days_DoctorOrCitywise:" + ex.Message);
            }


            try
            {
                new BL_Common.Form_Common_Method().SALESANALYSIS_Email();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SALESANALYSIS_EMAIL:" + ex.Message);
            }

            //try
            //{
            //    new BL_Common.Form_Common_Method().SALESANALYSIS_Email_For_Kerela_City();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in SALESANALYSIS_Email_For_Kerela_City:" + ex.Message);
            //}


            try
            {
                new BL_Common.Form_Common_Method().SendEmail_Active_Flag();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Proc Mail 12.5:" + ex.Message);
            }
            try
            {
                new BL_Common.Form_Common_Method().SendEmail_For_ReorderPoint_Dailly();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SendEmail_For_ReorderPoint_Dailly:" + ex.Message);
            }


            //try
            //{
            //    new BL_Common.Form_Common_Method().SendEmail_Verify_Barcodes_Stock();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in SendEmail_Verify_Barcodes_Stock:" + ex.Message);
            //}

            //try
            //{
            //    new BL_Common.Form_Common_Method().SendEmail_Verify_Stock();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in SendEmail_Verify_Stock:" + ex.Message);
            //}

            // SendEmail_Moving_NotMoving_for_Mail();
            //Stock_Report_JOBS_EMAIL_DAILY();
            try
            {
                new BL_Common.Form_Common_Method().AUTO_PP_TURNAROUNDDAYS_Local_Mail_Main();
            }
            catch (Exception ex)
            {
                Console.Write("Error in AUTO_PP_TURNAROUNDDAYS_Local_Mail:" + ex.Message);
            }
            try
            {
                new BL_Common.Form_Common_Method().AUTO_PP_TURNAROUNDDAYS_USA_Mail_Main();
            }
            catch (Exception ex)
            {
                Console.Write("Error in AUTO_PP_TURNAROUNDDAYS_USA_Mail:" + ex.Message);
            }
            try
            {
                new BL_Common.Form_Common_Method().SendEmail_EMAILS_PP_TJobEntry_Changed_Price_for_Mail();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SendEmail_EMAILS_PP_TJobEntry_Changed_Price_for_Mail:" + ex.Message);
            }
            //try
            //{
            //    new BL_Common.Form_Common_Method().SendEmail_EMAILS_SS_Receipt_for_Mail();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in SendEmail_EMAILS_SS_Receipt_for_Mail:" + ex.Message);
            //}
            //try
            //{
            //    Get_Delete_Entry_On_Firebase();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in Get_Delete_Entry_On_Firebase:" + ex.Message);
            //}

            try
            {
                new BL_Common.Form_Common_Method().SALESANALYSIS_Email_Parent();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SALESANALYSIS_Email_Parent:" + ex.Message);
            }

            //try
            //{
            //    new BL_Common.Form_Common_Method().Customer_mailfor_weekly_Chalan();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in SendEmail_Customer_mailfor_weekly_Chalan:" + ex.Message);
            //}

            try
            {
                new BL_Common.Form_Common_Method().Auto_Email_ENE_TAppointment_Todays();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Auto_Email_ENE_TAppointment_Todays:" + ex.Message);
            }

            try
            {
                new BL_Common.Form_Common_Method().Get_SA_TJOBENTRY_EMAIL();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Get_SA_TJOBENTRY_EMAIL:" + ex.Message);
            }


            try
            {
                new BL_Common.Form_Common_Method().Get_Folder_Path();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Get_Folder_Path:" + ex.Message);
            }

            //try
            //{
            //    new BL_Common.Form_Common_Method().Get_SA_TJOBENTRY_Production_Monthly_Production_Cases();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in Get_SA_TJOBENTRY_Production_CasesReport_Value:" + ex.Message);
            //}

            Application.Exit();
        }

        public void SendEmail_EMAILS_PP_TJobEntry_Changed_Price_for_Mail()
        {
            DataSet ds = new DataSet();
            DataSet ds_new = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_EMAILS_PP_TJobEntry_Changed_Price_for_Mail(0, 0);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    ds_new = new BL_Common.Form_Common_Method().Get_EMAILS_PP_TJobEntry_Changed_Price_for_Mail(Convert.ToInt32(ds.Tables[0].Rows[j]["OUID"]), 1);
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
        public void Get_Delete_Entry_On_Firebase()
        {
            DataSet Ds = new BL_Common.Form_Common_Method().get_Delete_Entry_On_Firebase();
            if (Ds.Tables[0].Rows.Count != 0)
            {
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    string varImpressionNo = Ds.Tables[0].Rows[i]["ImpNo"].ToString();
                    new BL_Common.Form_Common_Method().Set_Query_Firebase_Delete_Entry(varImpressionNo);
                }
            }
        }
    }
}
