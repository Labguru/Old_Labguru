using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    public partial class WC : Form
    {
        public WC()
        {
            InitializeComponent();
            this.Load += new EventHandler(WC_Load);
        }


        private void WC_Load(object sender, EventArgs e)
        {
            this.Hide();

            Common();
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Common();
        }
        private void Common()
        {
            try
            {
                DataSet WarrantyCard_DataSet = new DataSet();
                WarrantyCard_DataSet = new BL_Common.Form_Common_Method().WarrantyCard_Export_EmailInsert("", "","", 0);
                //  MessageBox.Show("Welcome");
               
                //MessageBox.Show("Hi");
                if (WarrantyCard_DataSet.Tables.Count > 0 && WarrantyCard_DataSet.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < WarrantyCard_DataSet.Tables[0].Rows.Count; j++)
                    {
                        try
                        {
                            ReportDocument myReportDocument = new ReportDocument(); 
                            string filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\WarrantyCard.rpt";
                           // MessageBox.Show(filename);
                            myReportDocument.Load(filename);
                           // MessageBox.Show("After Load");
                            string varStatus = "";
                            varStatus = new BL_Common.Form_Common_Method().Common_WarrantyCard(Convert.ToInt32(WarrantyCard_DataSet.Tables[0].Rows[j]["OrganizationUnitID"]),
                                myReportDocument, Convert.ToString(WarrantyCard_DataSet.Tables[0].Rows[j]["Transactionnumber"]));
                           // MessageBox.Show("After Common_WarrantyCard");
                            new BL_Common.Form_Common_Method().PP_TJobentry_Warrantycard_Log(Convert.ToString(WarrantyCard_DataSet.Tables[0].Rows[j]["Transactionnumber"]), "Normal- " + varStatus);
                          //  MessageBox.Show("After PP_TJobentry_Warrantycard_Log");
                            myReportDocument.Close();
                            myReportDocument.Dispose();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            new BL_Common.Form_Common_Method().PP_TJobentry_Warrantycard_Log(Convert.ToString(WarrantyCard_DataSet.Tables[0].Rows[j]["Transactionnumber"]), "Error- " + ex.Message); 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message);
                Console.Write("Error in SendEmail_For_WarrantyCard:" + ex.Message);
            }
        }
    }
}
