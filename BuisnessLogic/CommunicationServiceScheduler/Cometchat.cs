using BL_ProductionPlanning;
using CrystalDecisions.CrystalReports.Engine;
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
    public partial class Cometchat : Form
    {
        public Cometchat()
        {
            InitializeComponent();
            this.Load += new EventHandler(Cometchat_Load);
        }

        private void Cometchat_Load(object sender, EventArgs e)
        {
            this.Hide();
            button1_Click(null, null);
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                try
                {

                    DataSet ds = new DataSet();
                    ds = new BL_Common.Form_Common_Method().CommoteChat_Activity(0, 0, 12);

                    string TransactionNumber = "", Code = "";

                    var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_GroupMessage");

                    for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                    {
                        try
                        {
                            TransactionNumber = ds.Tables[0].Rows[k]["TransactionNumber"].ToString();

                            client.Timeout = -1;
                            var request = new RestRequest(Method.POST);
                            request.AlwaysMultipartFormData = true;
                            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + TransactionNumber + "\",\"Code\":\"" + Code + "\"}");
                            IRestResponse response = client.Execute(request);
                            Console.WriteLine(response.Content);
                        }
                        catch
                        {

                        }
                    }

                }
                catch
                {

                }

            }
            catch (Exception)
            {

                // MessageBox.Show(ex.Message);
            }
        }
    }
}
