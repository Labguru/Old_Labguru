using BL_ProductionPlanning;
using CrystalDecisions.CrystalReports.Engine;
using Newtonsoft.Json.Linq;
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
    public partial class ReportComponent : Form  
    {
        public ReportComponent()
        {
            InitializeComponent();
            this.Load += new EventHandler(ReportComponent_Load);
        }

        private void ReportComponent_Load(object sender, EventArgs e)
        {
            this.Hide();
            button1_Click(null, null);
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {


                DataSet ds = new DataSet();
                List<Job_Delivery_Input> objInput = new List<Job_Delivery_Input>();
                string filename = "";

                ds = new BL_Common.Form_Common_Method().Get_Export_Queue(0, 0, "");
                objInput = (List<Job_Delivery_Input>)Newtonsoft.Json.JsonConvert.DeserializeObject(ds.Tables[0].Rows[0]["Result"].ToString(), typeof(List<Job_Delivery_Input>));

                BL_ProductionPlanning.ReportComponent obj = new BL_ProductionPlanning.ReportComponent();
                ReportDocument myReport_Chalan = new ReportDocument();
                ReportDocument myReport_JobOut = new ReportDocument();
                ReportDocument myReport_JobDispatch = new ReportDocument();

                for (int i = 0; i < objInput.Count; i++)
                {
                    try
                    {
                        

                        if (objInput[i].SSCID == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery)
                        {

                            if (objInput[i].CompanyCode == "IDL")
                            {
                                filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpts\rpt_pp_Delivery_Challan_Bulk.rpt";

                            }
                            else
                            {
                                filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpts\rpt_pp_Delivery_Challan.rpt";

                            }

                            myReport_Chalan.Load(filename);

                            myReport_Chalan = obj.Export_PP_Delivery(myReport_Chalan, objInput[i]);

                            if (!System.IO.Directory.Exists(Path.GetDirectoryName(objInput[i].FilePath)))
                            {
                                System.IO.Directory.CreateDirectory(Path.GetDirectoryName(objInput[i].FilePath));
                            }

                            myReport_Chalan.Refresh();
                            myReport_Chalan.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, objInput[i].FilePath);

                        }
                        else if (objInput[i].SSCID == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut)
                        {

                            filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpts\rpt_pp_Job_Out_Bulk_New.rpt";

                            myReport_JobOut.Load(filename);

                            myReport_JobOut = obj.Export_PP_JobOut(myReport_JobOut, objInput[i]);

                            if (!System.IO.Directory.Exists(Path.GetDirectoryName(objInput[i].FilePath)))
                            {
                                System.IO.Directory.CreateDirectory(Path.GetDirectoryName(objInput[i].FilePath));
                            }

                            myReport_JobOut.Refresh();
                            myReport_JobOut.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, objInput[i].FilePath);

                        }

                        else if (objInput[i].SSCID == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch)
                        {

                            filename = Application.StartupPath.Substring(0, Application.StartupPath.Substring(0, Application.StartupPath.LastIndexOf("\\")).LastIndexOf("\\")) + @"\rpts\rpt_pp_Dispatch_Challan.rpt";

                            myReport_JobDispatch.Load(filename);

                            myReport_JobDispatch = obj.Export_PP_JobDispatch(myReport_JobDispatch, objInput[i]);

                            if (!System.IO.Directory.Exists(Path.GetDirectoryName(objInput[i].FilePath)))
                            {
                                System.IO.Directory.CreateDirectory(Path.GetDirectoryName(objInput[i].FilePath));
                            }

                            myReport_JobDispatch.Refresh();
                            myReport_JobDispatch.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, objInput[i].FilePath);
                        }

                       

                        new BL_Common.AzureStorage().UploadFileOnAzure_2020(objInput[i].FilePath, objInput[i].StorageConnectionString, objInput[i].AzureFolderPath);

                        var Data = Newtonsoft.Json.JsonConvert.SerializeObject(objInput[i]);

                        string input_json = Data;
                        JToken json_Convert = JObject.Parse(input_json);

                        ds = new BL_Common.Form_Common_Method().Get_Export_Queue(objInput[i].QueueID, 1, json_Convert.ToString());



                    }

                    catch (Exception ex)
                    {
                       new BL_Common.Form_Common_Method().Get_Export_Queue(objInput[i].QueueID, 2, ex.Message);

                        
                    }
                }

                myReport_Chalan.Close();
                myReport_Chalan.Dispose();
                myReport_JobOut.Close();
                myReport_JobOut.Dispose();
                myReport_JobDispatch.Close();
                myReport_JobDispatch.Dispose();

                //MessageBox.Show("Success");
            }
            catch (Exception  )
            {

               // MessageBox.Show(ex.Message);
            }
        }
    }
}
