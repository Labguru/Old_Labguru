using BL_Common;
using Ionic.Zip;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json.Linq;
using RestSharp;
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
    public partial class _3Shape : Form
    {
        public _3Shape()
        {
            InitializeComponent();
        }

        private void btnRefreshToken_Click(object sender, EventArgs e)
        {
            //var tokan = "75S-gwcYCE68YJlrVucA1hDO8CuxoP5K1qlyvXy5h7U";
            //var client = new RestClient("https://staging-identity.3shape.com/connect/token");
            //client.Timeout = -1;
            //var request = new RestRequest(Method.POST);
            //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            //request.AddHeader("Authorization", "Basic SWxsdXNpb25EZW50YWwuU3RhZ2luZzo2UlhMZW1SRVhaTVE1VUx3OTJ2cjQ5UEpjeEZFM0ZBZw==");
            //request.AddParameter("grant_type", "refresh_token");
            //request.AddParameter("refresh_token", tokan);
            //IRestResponse response = client.Execute(request);
            //Console.WriteLine(response.Content);

            DataSet ds_ParentID = new DataSet();
            byte ParentID = 0;

            ds_ParentID = new BL_Common._3ShapeIntegration().RefreshToken(10, "", "", 0);

            for (int p = 0; p < ds_ParentID.Tables[0].Rows.Count; p++)
            {
                ParentID = Convert.ToByte(ds_ParentID.Tables[0].Rows[p]["ParentID"]);
                try
                {


                    #region Refresh Token
                    DataSet ds = new DataSet();
                    ds = new BL_Common._3ShapeIntegration().RefreshToken(0, "", "", ParentID);
                    string input_json = "";
                    var client = new RestClient(Convert.ToString(ds.Tables[0].Rows[0]["URL"]));
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request.AddHeader("Authorization", Convert.ToString(ds.Tables[0].Rows[0]["Authorization"]));
                    request.AddParameter("grant_type", Convert.ToString(ds.Tables[0].Rows[0]["grant_type"]));
                    request.AddParameter("refresh_token", Convert.ToString(ds.Tables[0].Rows[0]["refresh_token"]));
                    IRestResponse response = client.Execute(request);

                    input_json = "{response:" + response.Content + "}";

                    JToken json_Convert = JObject.Parse(input_json);

                    ds = new BL_Common._3ShapeIntegration().RefreshToken(1, Convert.ToString(json_Convert), "", ParentID);
                    Console.WriteLine(response.Content);

                    #endregion


                    DataSet DS_Servers = new DataSet();
                    DS_Servers = new BL_Common._3ShapeIntegration().RefreshToken(2, "", "0", ParentID);

                    for (int k = 0; k < DS_Servers.Tables[0].Rows.Count; k++)
                    {


                        #region Cases
                        var client_Cases = new RestClient(Convert.ToString(DS_Servers.Tables[0].Rows[k]["URL"]));
                        client_Cases.Timeout = -1;
                        var request_Cases = new RestRequest(Method.GET);
                        request_Cases.AddHeader("Authorization", Convert.ToString(DS_Servers.Tables[0].Rows[k]["Authorization"]));
                        request_Cases.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                        IRestResponse response_cases = client_Cases.Execute(request_Cases);

                        input_json = "{response:" + response_cases.Content + "}";

                        threeshape_cases objthreeshape_cases = new threeshape_cases();
                        objthreeshape_cases = (threeshape_cases)Newtonsoft.Json.JsonConvert.DeserializeObject(response_cases.Content, typeof(threeshape_cases));

                        JToken json_Convert_Cases = JObject.Parse(input_json);

                        ds = new BL_Common._3ShapeIntegration().RefreshToken(3, Convert.ToString(json_Convert_Cases), "", ParentID);
                        Console.WriteLine(response_cases.Content);

                        decimal pagesize = 10;

                        if (objthreeshape_cases.count > pagesize)
                        {

                            int varCounter = Convert.ToInt32(Math.Round(objthreeshape_cases.count / pagesize, 0, MidpointRounding.AwayFromZero));

                            InsertCase_Pagewise(DS_Servers.Tables[0].Rows[k]["BaseURL"].ToString(), varCounter, ParentID);
                        }


                        #endregion


                        #region Cases Detail to be saved

                        DataSet ds_Cases = new BL_Common._3ShapeIntegration().RefreshToken(4, Convert.ToString(DS_Servers.Tables[0].Rows[k]["BaseURL"]), "", ParentID);

                        for (int i = 0; i < ds_Cases.Tables[0].Rows.Count; i++)
                        {

                            var CaseID_Case = Convert.ToString(ds_Cases.Tables[0].Rows[i]["CaseID"]);
                            var client_Case = new RestClient(Convert.ToString(ds_Cases.Tables[0].Rows[i]["URL"]));
                            client_Case.Timeout = -1;
                            var request_Case = new RestRequest(Method.GET);
                            request_Case.AddHeader("Authorization", Convert.ToString(ds_Cases.Tables[0].Rows[i]["Authorization"]));
                            IRestResponse response_Case = client_Case.Execute(request_Case);
                            Console.WriteLine(response_Case.Content);

                            input_json = "{response:" + response_Case.Content + "}";
                            json_Convert = JObject.Parse(input_json);

                            #region Cases Entry with Attachment
                            DataSet ds_Att = new BL_Common._3ShapeIntegration().RefreshToken(5, Convert.ToString(json_Convert), CaseID_Case, ParentID);

                            if (ds_Att.Tables.Count > 1)
                            {
                                string DestinationPath = "", DestinationFileName = ""; string RxFilePath = ""; string filePath = "";
                                try
                                {

                                    using (ZipFile zip = new ZipFile())
                                    {
                                        for (int j = 0; j < ds_Att.Tables[1].Rows.Count; j++)
                                        {

                                            var client_Att = new RestClient(Convert.ToString(ds_Att.Tables[1].Rows[j]["URL"]));
                                            client_Att.Timeout = -1;
                                            var request_Att = new RestRequest(Method.GET);
                                            request_Att.AddHeader("Authorization", Convert.ToString(ds_Att.Tables[1].Rows[j]["Authorization"]));
                                            IRestResponse response_Att = client_Att.Execute(request_Att);
                                            Console.WriteLine(response_Att.Content);

                                            // FolderPath = @"C:\Users\Admin\Desktop\3 Shape\Att" + "_" + i.ToString();

                                            DestinationPath = Convert.ToString(ds_Att.Tables[1].Rows[0]["DestinationPath"]);
                                            DestinationFileName = Convert.ToString(ds_Att.Tables[1].Rows[0]["DestinationFileName"]);

                                            //        DestinationPath = DestinationPath.Replace("E:", "D:");
                                            //        DestinationFileName = DestinationFileName.Replace("E:", "D:");

                                            if (!System.IO.Directory.Exists(DestinationPath))
                                            {
                                                System.IO.Directory.CreateDirectory(DestinationPath);
                                            }

                                            if (Convert.ToString(ds_Att.Tables[1].Rows[j]["FileName"]).ToUpper() == "PrintableOrderForm.html".ToUpper())
                                            {
                                                filePath = DestinationPath + Convert.ToString(ds_Att.Tables[1].Rows[j]["TransactionNumber"]) + "_Rx.html";
                                                RxFilePath = DestinationPath + Convert.ToString(ds_Att.Tables[1].Rows[j]["TransactionNumber"]) + "_Rx.html";

                                            }
                                            else
                                            {
                                                filePath = DestinationPath + Convert.ToString(ds_Att.Tables[1].Rows[j]["FileName"]);
                                            }
                                            File.WriteAllBytes(filePath, response_Att.RawBytes);


                                            FileInfo myfile = new FileInfo(filePath);
                                            if (myfile.Exists && Convert.ToString(ds_Att.Tables[1].Rows[j]["FileName"]).ToUpper() != "PrintableOrderForm.html".ToUpper())
                                            {
                                                zip.AddFile(filePath, "Files").FileName = j.ToString() + "_" + Convert.ToString(ds_Att.Tables[1].Rows[j]["FileName"]);
                                            }
                                        }

                                        string FinalPath = DestinationPath + DestinationFileName;
                                        zip.Save(FinalPath);


                                        try
                                        {
                                            #region Cloud storage code...

                                            AzureActivity(Convert.ToString(ds_Att.Tables[1].Rows[0]["StorageConnectionString"]), Convert.ToString(ds_Att.Tables[1].Rows[0]["AzurePath"]), FinalPath);
                                            AzureActivity_HTML(Convert.ToString(ds_Att.Tables[1].Rows[0]["StorageConnectionString"]), Convert.ToString(ds_Att.Tables[1].Rows[0]["AzurePath"]), RxFilePath);

                                            //CloudStorageAccount storageAccount = CloudStorageAccount.Parse(Convert.ToString(ds_Att.Tables[1].Rows[0]["StorageConnectionString"]));
                                            //CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                            //CloudBlobContainer container = bc.GetContainerReference(Convert.ToString(ds_Att.Tables[1].Rows[0]["AzurePath"]));
                                            //string key = Path.GetFileName(FinalPath);
                                            //new BL_Common.AzureStorage().UploadBlob(container, key, FinalPath);
                                            #endregion
                                        }
                                        catch (Exception ex)
                                        {
                                            new BL_Common._3ShapeIntegration().RefreshToken(6, ex.Message, CaseID_Case, ParentID);
                                        }



                                        DirectoryInfo dinfo = new DirectoryInfo(DestinationPath);
                                        FileInfo[] args = dinfo.GetFiles();

                                        for (int j = 0; j < args.Length; j++)
                                        {
                                            //if (args[j].Name != DestinationFileName)
                                            //{
                                            args[j].Delete();
                                            // }
                                        }
                                    }

                                    //Success 
                                    new BL_Common._3ShapeIntegration().RefreshToken(6, "Files Saved Successfully", CaseID_Case, ParentID);
                                }
                                catch (Exception ex)
                                {
                                    new BL_Common._3ShapeIntegration().RefreshToken(6, ex.Message, CaseID_Case, ParentID);
                                    Application.Exit();
                                    //Fail
                                }


                            }
                            #endregion
                        }
                        #endregion

                    }

                }
                catch (Exception)
                {

                    throw;
                }

            }
            //  MessageBox.Show("Success");
        }

        private void AzureActivity(string StorageConnectionString, string AzurePath, string FinalPath)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(Convert.ToString(StorageConnectionString));
            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = bc.GetContainerReference(Convert.ToString(AzurePath));
            string key = Path.GetFileName(FinalPath);
            new BL_Common.AzureStorage().UploadBlob(container, key, FinalPath);
        }
        private void AzureActivity_HTML(string StorageConnectionString, string AzurePath, string FinalPath)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(Convert.ToString(StorageConnectionString));
            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = bc.GetContainerReference(Convert.ToString(AzurePath));
            string key = Path.GetFileName(FinalPath);
            new BL_Common.AzureStorage().UploadBlob_HTML(container, key, FinalPath);
        }


        public void InsertCase_Pagewise(string URL, int varCounter , byte ParentID)
        {
            int Localcounter = 1;
            while (Localcounter < varCounter)

            {
                DataSet ds = new DataSet();
                string input_json = "";
                ds = new BL_Common._3ShapeIntegration().RefreshToken(7, URL, Localcounter.ToString(), ParentID);

                var client_Cases = new RestClient(Convert.ToString(ds.Tables[0].Rows[0]["URL"]));
                client_Cases.Timeout = -1;
                var request_Cases = new RestRequest(Method.GET);
                request_Cases.AddHeader("Authorization", Convert.ToString(ds.Tables[0].Rows[0]["Authorization"]));
                request_Cases.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                IRestResponse response_cases = client_Cases.Execute(request_Cases);

                input_json = "{response:" + response_cases.Content + "}";

                JToken json_Convert_Cases = JObject.Parse(input_json);

                ds = new BL_Common._3ShapeIntegration().RefreshToken(3, Convert.ToString(json_Convert_Cases), "", ParentID);
                Console.WriteLine(response_cases.Content);
                Localcounter++;
            }
        }

        private void _3Shape_Load(object sender, EventArgs e)
        {
            this.Hide();
            btnRefreshToken_Click(null, null);
            Application.Exit();
        }
    }
}
