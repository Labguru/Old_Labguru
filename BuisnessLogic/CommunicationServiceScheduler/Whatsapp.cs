using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    public partial class Whatsapp : Form
    {
        public Whatsapp()
        {
            InitializeComponent();

            this.Load += new EventHandler(Whatsapp_Load);
        }
        private void Whatsapp_Load(object sender, EventArgs e)
        {
          //  btnSendMessage_Click(null, null);
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();              
              
                ds = new BL_Common.Form_Common_Method().Get_Whatsapp_Message_Log(0, 0, false, "");
                label1.Text = "Started";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    label1.Text = ds.Tables[0].Rows.Count.ToString();
                    progressBar1.Maximum = ds.Tables[0].Rows.Count;

                    long Mobileno = 0;
                    string result = "";
                    string Message = "";
                    string API = "";
                    int ID = 0;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        progressBar1.Value = i + 1;
                        ID = Convert.ToInt32(ds.Tables[0].Rows[i]["ID"]);
                        Mobileno = Convert.ToInt64(ds.Tables[0].Rows[i]["MobileNo"]);
                        Message = Convert.ToString(ds.Tables[0].Rows[i]["Message"]);
                        API = Convert.ToString(ds.Tables[0].Rows[i]["API"]);
                        result = new BL_Common.Form_Common_Method().Send_Message_on_Whatsapp(ID, Convert.ToInt64(Mobileno), Message, API);
                        label1.Text = result;
                        i++;
                    }
                    //MessageBox.Show("Success");
                }

            }
            catch (Exception ex)
            {
                label1.Text = ex.Message;
                //  MessageBox.Show(ex.Message);
            }
        }

      
    }
}
