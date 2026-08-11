using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft.General
{
    public partial class pg_General_UDownloadSupport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            byte[] ImageArray = Session["ImageArray"] as byte[];

            string FileName = Request.QueryString["filename"];
            if (ImageArray != null)
            {
                HttpContext.Current.Response.Buffer = true;
                HttpContext.Current.Response.Clear();

                HttpContext.Current.Response.ContentType = "image/jpeg";
                HttpContext.Current.Response.AppendHeader("content-disposition", "attachment;filename=" + FileName);
                HttpContext.Current.Response.BinaryWrite(ImageArray);
                HttpContext.Current.Response.Flush();
            }

        }
    }
}
