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
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;

namespace DentaSoft.Reports1
{
    public partial class CreateLettter : System.Web.UI.Page
    {

       

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
               
            }
        }
       
         

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
           
        }

         
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {           
            string FolderPath="", Directory = "", customer="";
            DataSet ds_Customer = new DataSet();
            DataSet ds_Customer_Details = new DataSet();
            ds_Customer = new BL_Common.Form_Common_Method().Get_Customer_Price("", 0);
            for (int i = 0; i < ds_Customer.Tables[0].Rows.Count; i++)
            {
                try
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports1/Letter.rpt"));
                    myReportDocument.Refresh();

                    customer = ds_Customer.Tables[0].Rows[i]["Customer"].ToString();
                    ds_Customer_Details = new BL_Common.Form_Common_Method().Get_Customer_Price(customer, 1);

                    FolderPath = Server.MapPath(@"Rpts/" + customer + ".pdf");
                    Directory = Server.MapPath(@"Rpts");

                    if (File.Exists(FolderPath))
                        File.Delete(FolderPath);

                    if (!System.IO.Directory.Exists(Directory))
                    {
                        System.IO.Directory.CreateDirectory(Directory);
                    }

                    myReportDocument.SetDataSource(ds_Customer_Details.Tables["Get_Customer_Price"]);
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, FolderPath);
                    myReportDocument.Close();
                    myReportDocument.Dispose();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }
    }
}
