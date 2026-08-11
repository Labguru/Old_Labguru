using BL_Common;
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
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Ionic.Zip;
using System.Diagnostics;

namespace CommunicationServiceScheduler
{
    public partial class Medit : Form
    {
        public Medit()
        {
            InitializeComponent();
        }

        private void btnRefreshToken_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            DataSet ds_RefreshToken = new DataSet();
            DataSet ds_CaseSearch = new DataSet();
            DataSet ds_CaseSearchUID = new DataSet();
            DataSet ds_CaseSearchFiles = new DataSet();

            string input_json = "";

            #region Refresh Token
            ds_RefreshToken = new BL_Common._3ShapeIntegration().Medit(0, "", "");

            //var client = new RestClient("https://stage-openapi-auth.meditlink.com/oauth/token");
            //client.Timeout = -1;
            //var request = new RestRequest(Method.POST);
            //request.AddHeader("Authorization", "Basic WUFZaTZidk5ycFh1YTZ6UFk2bGxESW9GUFU4ZHN2RlU6RndNbjZVdDY5T05pMXZtUEExWTRNUkxCZDc3S1RwdFo=");
            //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            //request.AddParameter("grant_type", "refresh_token");
            //request.AddParameter("refresh_token", "2d368c9f-b3d5-4fd1-b7e1-083bfa7317cf");
            //IRestResponse response = client.Execute(request);
            //Console.WriteLine(response.Content);


            var client_RefreshToken = new RestClient(Convert.ToString(ds_RefreshToken.Tables[0].Rows[0]["URL"]));
            client_RefreshToken.Timeout = -1;
            var request_RefreshToken = new RestRequest(Method.POST);
            request_RefreshToken.AddHeader("Authorization", Convert.ToString(ds_RefreshToken.Tables[0].Rows[0]["Authorization"]));
            request_RefreshToken.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request_RefreshToken.AddParameter("grant_type", "refresh_token");
            request_RefreshToken.AddParameter("refresh_token", Convert.ToString(ds_RefreshToken.Tables[0].Rows[0]["refresh_token"]));
            IRestResponse response_RefreshToken = client_RefreshToken.Execute(request_RefreshToken);
            input_json = "{response:" + response_RefreshToken.Content + "}";

            JToken json_Convert_RefreshToken = JObject.Parse(input_json);

            ds = new BL_Common._3ShapeIntegration().Medit(1, Convert.ToString(json_Convert_RefreshToken), "");
            //   Console.WriteLine(response_RefreshToken.Content);
            #endregion

            #region Case Search
            ds_CaseSearch = new BL_Common._3ShapeIntegration().Medit(2, Convert.ToString(json_Convert_RefreshToken), "");

            string URL = Convert.ToString(ds_CaseSearch.Tables[0].Rows[0]["URL"]);
            Int64 Start_MS = 0, End_MS = 0;
        //    Start_MS = (DateTimeOffset.UtcNow.AddHours(-DateTimeOffset.UtcNow.Hour).AddMinutes(-DateTimeOffset.UtcNow.Minute).AddSeconds(-DateTimeOffset.UtcNow.Second)).ToUnixTimeMilliseconds();
            Start_MS = (DateTimeOffset.UtcNow.AddHours(-120)).ToUnixTimeMilliseconds();
            End_MS = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            URL = URL.Replace("Start_MS", Start_MS.ToString());
            URL = URL.Replace("End_MS", End_MS.ToString());

            var client_CaseSearch = new RestClient(URL);
            client_CaseSearch.Timeout = -1;
            var request_CaseSearch = new RestRequest(Method.GET);
            request_CaseSearch.AddHeader("x-meditlink-client-id", Convert.ToString(ds_CaseSearch.Tables[0].Rows[0]["ClientID"]));
            request_CaseSearch.AddHeader("x-meditlink-group-uuid", Convert.ToString(ds_CaseSearch.Tables[0].Rows[0]["GroupID"]));
            request_CaseSearch.AddHeader("Authorization", Convert.ToString(ds_CaseSearch.Tables[0].Rows[0]["Authorization"]));
            IRestResponse response_CaseSearch = client_CaseSearch.Execute(request_CaseSearch);
            if (response_CaseSearch.Content != "")
            {
                input_json = "{response:" + response_CaseSearch.Content + "}";

                JToken json_Convert_CaseSearch = JObject.Parse(input_json);

                ds = new BL_Common._3ShapeIntegration().Medit(3, Convert.ToString(json_Convert_CaseSearch), "");
                // Console.WriteLine(response_CaseSearch.Content);
                #endregion

                ds_CaseSearch = new BL_Common._3ShapeIntegration().Medit(4, "", "");

                for (int i = 0; i < ds_CaseSearch.Tables[0].Rows.Count; i++)
                {
                    var CaseID_Case = Convert.ToString(ds_CaseSearch.Tables[0].Rows[i]["CaseID"]);

                    try
                    {


                        #region Case Search By UID

                        var client_CaseSearchUID = new RestClient(Convert.ToString(ds_CaseSearch.Tables[0].Rows[i]["URL"]));
                        client_CaseSearchUID.Timeout = -1;
                        var request_CaseSearchUID = new RestRequest(Method.GET);
                        request_CaseSearchUID.AddHeader("x-meditlink-client-id", Convert.ToString(ds_CaseSearch.Tables[0].Rows[i]["ClientID"]));
                        request_CaseSearchUID.AddHeader("x-meditlink-group-uuid", Convert.ToString(ds_CaseSearch.Tables[0].Rows[i]["GroupID"]));
                        request_CaseSearchUID.AddHeader("Authorization", Convert.ToString(ds_CaseSearch.Tables[0].Rows[i]["Authorization"]));
                        IRestResponse response_CaseSearchUID = client_CaseSearchUID.Execute(request_CaseSearchUID);

                        input_json = "{response:" + response_CaseSearchUID.Content + "}";

                        JToken json_Convert_CaseSearchUID = JObject.Parse(input_json);

                        ds_CaseSearchUID = new BL_Common._3ShapeIntegration().Medit(5, Convert.ToString(json_Convert_CaseSearchUID), CaseID_Case);

                        //Console.WriteLine(response_CaseSearchUID.Content);

                        #region Case Search Files
                        if (ds_CaseSearchUID.Tables.Count > 1)
                        {
                            string DestinationPath = "", DestinationFileName = "", ExtractedFolder = "", FinalPath = "";

                            for (int j = 0; j < ds_CaseSearchUID.Tables[1].Rows.Count; j++)
                            {
                                DestinationPath = Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["DestinationPath"]);
                                DestinationFileName = Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["DestinationFileName"]);

                                // DestinationPath = DestinationPath.Replace("E:", "D:");
                                //  DestinationFileName = DestinationFileName.Replace("E:", "D:");

                                ExtractedFolder = DestinationPath + "Extract";

                                if (!System.IO.Directory.Exists(DestinationPath))
                                {
                                    System.IO.Directory.CreateDirectory(DestinationPath);
                                }
                                if (!System.IO.Directory.Exists(ExtractedFolder))
                                {
                                    System.IO.Directory.CreateDirectory(ExtractedFolder);
                                }
                                var client_CaseSearchFiles = new RestClient(Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["URL"]));
                                client_CaseSearchFiles.Timeout = -1;
                                var request_CaseSearchFiles = new RestRequest(Method.GET);
                                request_CaseSearchFiles.AddHeader("x-meditlink-client-id", Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["ClientID"]));
                                request_CaseSearchFiles.AddHeader("x-meditlink-group-uuid", Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["GroupID"]));
                                request_CaseSearchFiles.AddHeader("Authorization", Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[j]["Authorization"]));
                                IRestResponse response_CaseSearchFiles = client_CaseSearchFiles.Execute(request_CaseSearchFiles);
                                //  Console.WriteLine(response_CaseSearchFiles.Content);
                                Medit_Files objMedit_Files = new Medit_Files();
                                objMedit_Files = (Medit_Files)Newtonsoft.Json.JsonConvert.DeserializeObject(response_CaseSearchFiles.Content, typeof(Medit_Files));


                                var wbclient = new WebClient();
                                var DowloadedFile = DestinationPath + objMedit_Files.downloadFileName.ToString();

                                try
                                {
                                    wbclient.DownloadFile(Convert.ToString(objMedit_Files.url), DowloadedFile);
                                }
                                catch (Exception ex)
                                {

                                    new BL_Common._3ShapeIntegration().Medit(6, ex.Message + ":on Download" + ex.StackTrace, CaseID_Case);
                                    return;
                                }

                            }

                            DirectoryInfo dinfo_Extract = new DirectoryInfo(DestinationPath);
                            FileInfo[] args_Extract = dinfo_Extract.GetFiles();


                            for (int z = 0; z < args_Extract.Length; z++)
                            {
                                try
                                {
                                    // SevenZipNET.SevenZipExtractor zz = new SevenZipNET.SevenZipExtractor(args[z].FullName);
                                    //  ExtractedFolder = ExtractedFolder + @"\" + args[z].Name;

                                    if (!System.IO.Directory.Exists(ExtractedFolder))
                                    {
                                        System.IO.Directory.CreateDirectory(ExtractedFolder);
                                    }

                                    ExtractFile(args_Extract[z].FullName, ExtractedFolder);

                                    //  zz.ExtractAll(ExtractedFolder);
                                }
                                catch (Exception ex)
                                {
                                    new BL_Common._3ShapeIntegration().Medit(6, ex.Message + ":on SevenZipExtractor" + ex.StackTrace, CaseID_Case);
                                    return;
                                }
                            }


                            DirectoryInfo dinfo = new DirectoryInfo(ExtractedFolder);
                            FileInfo[] args = dinfo.GetFiles();

                            using (ZipFile zip = new ZipFile())
                            {
                                for (int z = 0; z < args.Length; z++)
                                {
                                    if (args[z].Exists && args[z].Extension.ToLower() == ".stl")
                                    {
                                        zip.AddFile(args[z].FullName, "Files").FileName = args[z].Name;
                                    }
                                }
                                FinalPath = DestinationPath + DestinationFileName;
                                zip.Save(FinalPath);
                            }



                            try
                            {
                                #region Cloud storage code...

                                AzureActivity(Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[0]["StorageConnectionString"]), Convert.ToString(ds_CaseSearchUID.Tables[1].Rows[0]["AzurePath"]), FinalPath);
                                #endregion
                            }
                            catch (Exception ex)
                            {
                                new BL_Common._3ShapeIntegration().Medit(6, ex.Message + ":" + ex.InnerException, CaseID_Case);
                            }

                            //  System.IO.DirectoryInfo di = new DirectoryInfo(DestinationPath);

                            //foreach (FileInfo file in di.GetFiles())
                            //{
                            //    file.Delete();
                            //}
                            //foreach (DirectoryInfo dir in di.GetDirectories())
                            //{
                            //    dir.Delete(true);
                            //}



                        }
                        #endregion

                        new BL_Common._3ShapeIntegration().Medit(6, "Files Saved Successfully", CaseID_Case);

                    }
                    catch (Exception ex)
                    {
                        new BL_Common._3ShapeIntegration().Medit(6, ex.Message + ":" + ex.InnerException, CaseID_Case);
                        Application.Exit();
                        //Fail
                    }
                    #endregion
                }
            }

        }

        public void ExtractFile(string source, string destination)
        {
            string zPath = @"C:\Program Files\7-Zip\7zG.exe";
            try
            {
                ProcessStartInfo pro = new ProcessStartInfo();
                pro.WindowStyle = ProcessWindowStyle.Hidden;
                pro.FileName = zPath;
                pro.Arguments = "x \"" + source + "\" -o" + destination;
                Process x = Process.Start(pro);
                x.WaitForExit();
            }
            catch (System.Exception Ex) { }
        }

        private void AzureActivity(string StorageConnectionString, string AzurePath, string FinalPath)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(Convert.ToString(StorageConnectionString));
            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = bc.GetContainerReference(Convert.ToString(AzurePath));
            string key = Path.GetFileName(FinalPath);
            new BL_Common.AzureStorage().UploadBlob(container, key, FinalPath);
        }



        private void Medit_Load(object sender, EventArgs e)
        {
            this.Hide();
            btnRefreshToken_Click(null, null);
            Application.Exit();
        }
    }
}
