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
    public partial class JsonActivity : Form
    {
        public JsonActivity()
        {
            InitializeComponent();
            this.Load += new EventHandler(JsonActivity_Load);
        }

        private void JsonActivity_Load(object sender, EventArgs e)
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
                    ds = new BL_Common.Form_Common_Method().Json_Activity(6, 0);

                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        // Write that JSON to txt file,
                        if (!Directory.Exists(Path.GetDirectoryName(ds.Tables[0].Rows[0]["JsonFilePath"].ToString())))
                        {
                            Directory.CreateDirectory(ds.Tables[0].Rows[0]["JsonFilePath"].ToString());
                        }
                        var existingFile = new FileInfo(ds.Tables[0].Rows[0]["JsonFilePath"].ToString());
                        if (existingFile.Exists)
                            existingFile.Delete();
                        System.IO.File.WriteAllText(ds.Tables[0].Rows[0]["JsonFilePath"].ToString(), ds.Tables[0].Rows[0]["JsonData"].ToString());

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
