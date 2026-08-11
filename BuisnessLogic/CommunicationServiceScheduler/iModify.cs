using BL_Common;
using Ionic.Zip;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    public partial class iModify : Form
    {
        public iModify()
        {
            InitializeComponent();
        }

        private void btnRefreshToken_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();

            #region Refresh Token

            ds = new BL_Common.Form_Common_Method().GetiModify_PendingFilesInfo(0, "0", false, "");

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                try
                {

                    var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Aligner/iModify_GetTransitionalFiles");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AlwaysMultipartFormData = true;
                   // request.AddParameter("CommonData", "{\"OrderID\":\"237249\",\"SituationID\":1}");
                    request.AddParameter("CommonData", "{\"OrderID\":\"" + Convert.ToString(ds.Tables[0].Rows[i]["OrderID"]) + "\",\"SituationID\":1}");
                    IRestResponse response = client.Execute(request);

                      new BL_Common.Form_Common_Method().GetiModify_PendingFilesInfo(1, Convert.ToString(ds.Tables[0].Rows[i]["OrderID"]), true, "Success");

                }
                catch (Exception ex)
                {

                     new BL_Common.Form_Common_Method().GetiModify_PendingFilesInfo(1, Convert.ToString(ds.Tables[0].Rows[i]["OrderID"]), false, ex.Message);
                }
            }
            #endregion

        }



        private void iModify_Load(object sender, EventArgs e)
        {
            this.Hide();
            btnRefreshToken_Click(null, null);
            Application.Exit();
        }
    }
}
