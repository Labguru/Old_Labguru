using BL_Common;
using FireBaseProject.DataBase;
//using FireBaseProject.DataBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Azure; // Namespace for Azure Configuration Manager
using Microsoft.WindowsAzure.Storage; // Namespace for Storage Client Library
using Microsoft.WindowsAzure.Storage.Blob; // Namespace for Azure Blobs
using Microsoft.WindowsAzure.Storage.File; // Namespace for Azure Files

namespace DentaSoft
{
    public partial class Mobile : System.Web.UI.Page
    {
        public static bool ValidateServerCertificate(
                                                    object sender,
                                                    X509Certificate certificate,
                                                    X509Chain chain,
                                                    SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        public string RegisterDevice_FromAPI()
        {
            string text = "";
            string postDataContentType = "application/json";
            string varURL = "https://translation.googleapis.com/language/translate/v2?key=AIzaSyD8Kth_6jW-ayGIN92VGGYR4KTW02hXX-s";

            var data = new
            {
                q = "How are You?",
                source = "en",
                target = "fr"
            };
            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(data);

            ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(ValidateServerCertificate);
            //  
            //  MESSAGE CONTENT  
            byte[] byteArray = Encoding.UTF8.GetBytes(json);
            //  
            //  CREATE REQUEST  
            HttpWebRequest Request = (HttpWebRequest)WebRequest.Create(varURL);
            Request.Method = "POST";
            //  Request.KeepAlive = false;  
            Request.ContentType = postDataContentType;
            // Request.Headers.Add("apikey", apiKey);
            Request.ContentLength = byteArray.Length;
            Stream dataStream = Request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();

            try
            {
                WebResponse Response = Request.GetResponse();
                HttpStatusCode ResponseCode = ((HttpWebResponse)Response).StatusCode;

                if (ResponseCode.Equals(HttpStatusCode.Unauthorized) || ResponseCode.Equals(HttpStatusCode.Forbidden))
                {
                    var vartext = "Unauthorized - need new token";
                }
                else if (!ResponseCode.Equals(HttpStatusCode.OK))
                {
                    var vartext = "Response from web service isn't OK";
                }
                StreamReader Reader = new StreamReader(Response.GetResponseStream());
                string responseLine = Reader.ReadToEnd();
                Reader.Close();
                return responseLine;
            }
            catch (WebException webex)
            {
                WebResponse errResp = webex.Response;
                using (Stream respStream = errResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(respStream);
                    text = reader.ReadToEnd();
                }
            }

            return text;
        }
        public string RegisterDevice_FromAPI1()
        {
            string text = "";
            string postDataContentType = "application/json";
            string varURL = "https://translation.googleapis.com/language/translate/v2?key=AIzaSyD8Kth_6jW-ayGIN92VGGYR4KTW02hXX-s";

            var data = new
            {
                q = "How are You?",
                source = "en",
                target = "frd"
            };
            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(data);

            ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(ValidateServerCertificate);
            //  
            //  MESSAGE CONTENT  
            byte[] byteArray = Encoding.UTF8.GetBytes(json);
            //  
            //  CREATE REQUEST  
            HttpWebRequest Request = (HttpWebRequest)WebRequest.Create(varURL);
            Request.Method = "POST";
            //  Request.KeepAlive = false;  
            Request.ContentType = postDataContentType;
            // Request.Headers.Add("apikey", apiKey);
            Request.ContentLength = byteArray.Length;
            Stream dataStream = Request.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();

            try
            {
                WebResponse Response = Request.GetResponse();
                HttpStatusCode ResponseCode = ((HttpWebResponse)Response).StatusCode;

                if (ResponseCode.Equals(HttpStatusCode.Unauthorized) || ResponseCode.Equals(HttpStatusCode.Forbidden))
                {
                    var vartext = "Unauthorized - need new token";
                }
                else if (!ResponseCode.Equals(HttpStatusCode.OK))
                {
                    var vartext = "Response from web service isn't OK";
                }
                StreamReader Reader = new StreamReader(Response.GetResponseStream());
                string responseLine = Reader.ReadToEnd();
                Reader.Close();
                return responseLine;
            }
            catch (WebException webex)
            {
                WebResponse errResp = webex.Response;
                using (Stream respStream = errResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(respStream);
                    text = reader.ReadToEnd();
                }
            }

            return text;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // FirebaseDB firebaseDB = new FirebaseDB("https://illusion-dental-5d48c-84139.firebaseio.com/Badge/");
                //firebaseDB.Delete();
                //FirebaseDB firebaseDB2 = new FirebaseDB("https://illusion-dental-5d48c-84139.firebaseio.com/Communications/");
                //firebaseDB2.Delete();
                //FirebaseDB firebaseDB3 = new FirebaseDB("https://illusion-dental-5d48c-84139.firebaseio.com/NewOfficeChatEvent/");
                //firebaseDB3.Delete();

                // new BL_Common.Form_Common_Method().SetBadge_OnFirebase_New();
                //   new BL_Common.Form_Common_Method().SetBadge_OnFirebase_New1();

                //string a = "";
                //string b = "";
                //a = RegisterDevice_FromAPI();
                //b = RegisterDevice_FromAPI1();
                //var JSONObj2 = JsonConvert.DeserializeXmlNode(a);
                //var JSONObj3 = JSONObj2.InnerText;

                //var JSONObj4 = JsonConvert.DeserializeXmlNode(b);
                //var JSONObj5 = JSONObj4.InnerText;
                // PushFCMNotification("fOSEarjbFV4:APA91bEmXfvekoP4W-ibI_L3ehdRWOj0Y8d424TtI6152IG-wcp2iPEJuX40BQTajmzMus_GzXqXQCbZRDxsIB5RmeCi5nK9fJZ8Cu_Xivc8Yl6ss2pVpq7vl4xEg-Y2PIbv7cCwnc6w", "Hello from sanjay");
                // btnTest_Click(null, null);
                //string var = "Badge/24-1";
                //var data = new
                //{
                //    q = "How are You?",
                //    source = "en",
                //    target = "fr"
                //};
                //var serializer = new JavaScriptSerializer();
                //var json = serializer.Serialize(data);
                // ScriptManager.RegisterStartupScript(this, this.GetType(), "Hello", "Set_FireBase_Value('" + var + "','" + json + "');", true);
                //Page.ClientScript.RegisterStartupScript( this.GetType(), "Hello", "Hi2();", true);
                //Response.Write("success");
                // return;
                // if (Request.QueryString.Count > 0)
                // {
                //

                //if (Request.QueryString["SituationID"] != null &&  Convert.ToInt32(Request.QueryString["SituationID"]) == 1)
                //{
                //    int varLoginUserID = Convert.ToInt32(Request.QueryString["LoginUserID"]);
                //    int varLoginTypeID = Convert.ToInt32(Request.QueryString["LoginTypeID"]);
                //    List<PP_MCustomer_BranchDTO> PP_MCustomer_BranchDTO = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT_DTO(varLoginUserID, 0, 0, varLoginTypeID, 1, 0, null);
                //    if (PP_MCustomer_BranchDTO != null && PP_MCustomer_BranchDTO.Count != 0)
                //    {
                //        for (int i = 0; i < PP_MCustomer_BranchDTO.Count; i++)
                //        {
                //            Page.ClientScript.RegisterStartupScript(this.GetType(), i.ToString(), "Set_OfficeList_Count('" + Convert.ToString(varLoginUserID + "-" + varLoginTypeID) + "'," + Convert.ToUInt32(PP_MCustomer_BranchDTO[i].CustomerBranchID) + "," + Convert.ToInt32(PP_MCustomer_BranchDTO[i].CaseSearch_BranchCount) + ", " + PP_MCustomer_BranchDTO[i].Communication_BranchCount + ", " + PP_MCustomer_BranchDTO[i].CustomerID + ", '" + PP_MCustomer_BranchDTO[i].CustomerName + "');", true);
                //        }
                //    }

                //}
                //else
                //{
                //    Message_DTP Message_DTP_new = new Message_DTP();
                //    new BL_Common.Form_Common_Method().SetBadge_OnFirebase(1, "Pickup", "Badge/", "1-2/", "CommunicationCount", 0, Message_DTP_new);
                //}

                //CloudStorageAccount storageAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("StorageConnectionString"));
                //CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                //CloudBlobContainer container = bc.GetContainerReference("demoblobs");
                //container.CreateIfNotExists();
                //string[] fileEntries = Directory.GetFiles("f");
                //foreach (string file in fileEntries)
                //{
                //    string key = Path.GetFileName(file);
                //    UploadBlob(container, key, file);
                //}

            }

        }
        //static void UploadBlob(CloudBlobContainer container, string keys, string fileName)
        //{
        //    CloudBlockBlob b = container.GetBlockBlobReference(keys);
        //    using (var fs = System.IO.File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
        //    {
        //        b.UploadFromStream(fs);
        //    }
        //}



        public string PushFCMNotification(string deviceId, string message)
        {
            string SERVER_API_KEY = "AAAAAbk3-_U:APA91bEPjY48Fi1WmYjkP7UtYMOOWVh9xH_4taY2od211JTI2yDNb9p8J8AQep3LbfdMPqXxugHH5EtO6jjq5NrnMG7m2BxRyZznMiGAX-XndM6qfunt8yzvp9J1m6By5z-7A_fGBbtC";
            //  var SENDER_ID = "fOSEarjbFV4:APA91bEmXfvekoP4W-ibI_L3ehdRWOj0Y8d424TtI6152IG-wcp2iPEJuX40BQTajmzMus_GzXqXQCbZRDxsIB5RmeCi5nK9fJZ8Cu_Xivc8Yl6ss2pVpq7vl4xEg-Y2PIbv7cCwnc6w";
            var value = message;
            WebRequest tRequest;
            tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
            tRequest.Method = "post";
            tRequest.ContentType = "application/json";
            tRequest.Headers.Add(string.Format("Authorization: key={0}", SERVER_API_KEY));

            //tRequest.Headers.Add(string.Format("Sender: id={0}", SENDER_ID));

            var data = new
            {
                to = deviceId,
                notification = new
                {
                    body = "This is the message",
                    title = "This is the title",
                    icon = "myicon"
                }
            };

            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(data);

            Byte[] byteArray = Encoding.UTF8.GetBytes(json);

            tRequest.ContentLength = byteArray.Length;

            Stream dataStream = tRequest.GetRequestStream();
            dataStream.Write(byteArray, 0, byteArray.Length);
            dataStream.Close();

            WebResponse tResponse = tRequest.GetResponse();

            dataStream = tResponse.GetResponseStream();

            StreamReader tReader = new StreamReader(dataStream);

            String sResponseFromServer = tReader.ReadToEnd();


            tReader.Close();
            dataStream.Close();
            tResponse.Close();
            return sResponseFromServer;
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            hdfid.Value = "1";
            FireBaseActivity();
            //if (Convert.ToInt32(Request.QueryString["SituationID"].ToString() == "" ? "0" : Request.QueryString["SituationID"].ToString()) == 1)
            // {
            int varLoginUserID = Convert.ToInt32(639);
            int varLoginTypeID = Convert.ToInt32(3);
            List<PP_MCustomer_BranchDTO> PP_MCustomer_BranchDTO = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT_DTO(varLoginUserID, 0, 0, varLoginTypeID, 1, 0, null);
            if (PP_MCustomer_BranchDTO != null && PP_MCustomer_BranchDTO.Count != 0)
            {
                for (int i = 0; i < PP_MCustomer_BranchDTO.Count; i++)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), i.ToString(), "Set_OfficeList_Count('" + Convert.ToString(varLoginUserID + "-" + varLoginTypeID) + "'," + Convert.ToUInt32(PP_MCustomer_BranchDTO[i].CustomerBranchID) + "," + Convert.ToInt32(PP_MCustomer_BranchDTO[i].CaseSearch_BranchCount) + ", " + PP_MCustomer_BranchDTO[i].Communication_BranchCount + ", " + PP_MCustomer_BranchDTO[i].CustomerID + ", '" + PP_MCustomer_BranchDTO[i].CustomerName + "');", true);

                }
            }
            //}


            //    try
            //    {


            //        // Instanciating with base URL
            //        FirebaseDB firebaseDB = new FirebaseDB("https://illusion-dental-5d48c.firebaseio.com/");

            //        // Referring to Node with name "Teams"
            //        FirebaseDB firebaseDBTeams = firebaseDB.Node("Teams");

            //        var data = @"{
            //                    'Team-Awesome': {
            //                        'Members': {
            //                            'M1': {
            //                                'City': 'Hyderabad',
            //                                'Name': 'Ashish'
            //                                },
            //                            'M2': {
            //                                'City': 'Cyberabad',
            //                                'Name': 'Vivek'
            //                                },
            //                            'M3': {
            //                                'City': 'Secunderabad',
            //                                'Name': 'Pradeep'
            //                                }
            //                           }
            //                       }
            //                  }";


            //        FirebaseResponse getResponse = firebaseDBTeams.Get();

            //        FirebaseResponse putResponse = firebaseDBTeams.Put(data);

            //        FirebaseResponse postResponse = firebaseDBTeams.Post(data);

            //        FirebaseResponse patchResponse = firebaseDBTeams
            //            // Use of NodePath to refer path lnager than a single Node
            //            .NodePath("Team-Awesome/Members/M1")
            //            .Patch("{\"Designation\":\"CRM Consultant\"}");

            //        // FirebaseResponse deleteResponse = firebaseDBTeams.Delete();

            //    }
            //    catch (Exception ex)
            //    {

            //        throw;
            //    }
            //}
        }


        public void FireBaseActivity()
        {
            try
            {


                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();

                Message_DTP_new.To = "e832a999-e003-4bf2-ae95-5e512f33f89c";  //IDL                
                Message_DTP_new.OneSignalAppID = Convert.ToString("4e6dcad0-792d-4897-b4cb-1a7a40540d14");                
                Message_DTP_new.RESTAPIKey = Convert.ToString("NDFlNTgwZWQtNDk3MS00MGMzLTllOTctN2VlN2NlOTNlNmZk");


                //Message_DTP_new.To = "964dc28c-f934-48dc-a253-49343564f1d3";  //LTM
                //Message_DTP_new.OneSignalAppID = Convert.ToString("88b19d42-ea0e-4fa7-b35a-cf754a5ce4aa"); //LTM
                //Message_DTP_new.RESTAPIKey = Convert.ToString("OWQ3MTY3M2QtNDE5ZC00M2FkLTkzY2UtZGJhOTE4ZDA1ZjYz"); //LTM

                Message_DTP_new.Page = "ChatPage";
                Message_DTP_new.Params = Convert.ToString("TR-37959-GJ");
                Message_DTP_new.Params1 = Convert.ToString("M34121");

                Message_DTP_new.Text = Convert.ToString("Mila ki nahi..");



                Message_DTP_new.Badge = 2;
                //                Message_DTP_new.Title = Convert.ToString("Illusion Dental");
                Message_DTP_new.Title = "Laxmi Task Manager";
                Message_DTP_new.OnlyData = false;
                Message_DTP_new.Sound = Convert.ToString("default");
                Message_DTP_new.DeviceOS = Convert.ToString("Android");
                Message_DTP_new.URL = Convert.ToString("https://onesignal.com/api/v1/notifications");


                int varLoginTypeID = Convert.ToInt32(3);
                string varParent = Convert.ToString("Badge");
                string varChild = Convert.ToString("639-3");
                int varBranchID = Convert.ToInt32(6858);
                string varDoctor = Convert.ToString("Dr. Parag");
                int varQuery = Convert.ToInt32(5);
                int varPickup = Convert.ToInt32(6);
                int varCase = Convert.ToInt32(7);
                int varTotal = Convert.ToInt32(18);
                int varUserID = Convert.ToInt32(639);

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Badge" + 1, "Set_Badge_Count('Query','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                if (Message_DTP_new.To != "")
                {
                    //<<<<<< one signal
                    try
                    {
                        Message_DTP_new.Badge = varTotal;
                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    public class Data
    {
        List<translations> translations { get; set; }
    }

    public class translations
    {
        public string translatedText { get; set; }

    }
}