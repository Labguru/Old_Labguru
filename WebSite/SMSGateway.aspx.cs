using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;

namespace DentaSoft
{
    public partial class SMSGateway : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString.Count > 1)
            {
                string apiURL = String.Format(System.Configuration.ConfigurationManager.AppSettings["SMSURL"], Request.QueryString["Mobile"], Server.UrlEncode(Request.QueryString["Message"]), Request.QueryString["OUnit"]);
                //string Message = "Dear Doctor,Your case for patient QWQW , is out for delivery : Courier FedEx- (Tracking No: qw).Thanks";
                //string apiURL = String.Format(System.Configuration.ConfigurationManager.AppSettings["SMSURL"], "917498479074", HttpUtility.UrlEncode(Message), "1");
                Response.Write(ApiCall(apiURL));
            }
        }

        string ApiCall(string _apiURL)
        {
            string ResponseString = "SUCCESS";
            HttpWebRequest httpreq = (HttpWebRequest)WebRequest.Create(_apiURL);
            try
            {
                HttpWebResponse httpres = (HttpWebResponse)httpreq.GetResponse();
                StreamReader sr = new StreamReader(httpres.GetResponseStream());
                ResponseString = sr.ReadToEnd();

                sr.Close();
            }
            catch (Exception ex)
            {
                ResponseString = ex.Message;
            }
            return ResponseString;
        }
    }
}
