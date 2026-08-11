using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    public partial class Cleanup : Form
    {
        public Cleanup()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {


            try
            {
                DataSet Ds = new BL_Common.Form_Common_Method().get_Delete_Entry_On_Firebase();
                if (Ds.Tables[0].Rows.Count != 0)
                {
                    progressBar1.Maximum = Ds.Tables[0].Rows.Count;
                    for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                    {
                        progressBar1.Value = i + 1;
                        string varImpressionNo = Ds.Tables[0].Rows[i]["ImpNo"].ToString();
                        new BL_Common.Form_Common_Method().Set_Query_Firebase_Delete_Entry(varImpressionNo);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Write("Error in Get_Delete_Entry_On_Firebase:" + ex.Message);
            }

            MessageBox.Show("Done");
        }

        private void btnFolder_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dt = new DataSet();
                dt = new BL_Common.Form_Common_Method().GET_DOCUMENT_FOLDERS(1);
                progressBar1.Maximum = dt.Tables[0].Rows.Count;
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    
                    progressBar1.Value = i + 1;
                    try
                    {
                        string[] files = Directory.GetFiles(dt.Tables[0].Rows[i]["PhysicalFilePath"].ToString());

                        foreach (string file in files)
                        {
                            FileInfo fi = new FileInfo(file);
                            if (fi.LastAccessTime < DateTime.Now.AddDays(-7))
                                fi.Delete();
                        }
                    }
                    catch (Exception)
                    {

                    }

                }
            }
            catch (Exception ex)
            {
                Console.Write("Error in GET_DOCUMENT_FOLDERS:" + ex.Message);
            }
            MessageBox.Show("Done");
        }
    }
}
