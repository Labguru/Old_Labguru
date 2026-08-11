using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using System.IO;


namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_viewPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    if (Session["PDFContent"] != null)
                    {
                        viewPDFPage(Session["PDFContent"] as byte[]);
                        Session["PDFContent"] = null;
                    }
                    if (Session["WordContent"] != null)
                    {
                        viewPage(Convert.ToString(Session["WordContent"]), "DOC");
                        Session["WordContent"] = null;
                    }
                    if (Session["ExcelContent"] != null)
                    {
                        viewPage(Convert.ToString(Session["ExcelContent"]), "XLS");
                        Session["ExcelContent"] = null;
                    }
                    if (Session["ImageContent"] != null)
                    {
                        viewPage(Convert.ToString(Session["ImageContent"]), "img");
                        Session["ImageContent"] = null;
                    }
                    if (Session["EmailContent"] != null)
                    {
                        viewPage(Convert.ToString(Session["EmailContent"]), "eml");
                        Session["EmailContent"] = null;
                    }
                    // End the response
                    Response.Flush();
                    ajxmngr.Alert("File Downloaded successfully");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                   
                }
                catch 
                {
                }
                finally
                {

                }
            }
        }

        void viewPDFPage(byte[] content)
        {
            //WebClient client = new WebClient();
            Byte[] buffer = content;// client.DownloadData(path);
            if (buffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);
            }
        }

        void viewPage(string FilePath, string filetype)
        {
            FileInfo myfile = new FileInfo(FilePath);
            if (myfile.Exists)
            {
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                // Add the file size into the response header
                Response.AddHeader("Content-Length", myfile.Length.ToString());
                // Set the ContentType
                Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                Response.TransmitFile(myfile.FullName);
            }
        }


        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }
    }
}
