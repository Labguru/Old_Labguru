using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace CommunicationServiceScheduler
{
    public partial class AI : Form
    {
        public AI()
        {
            InitializeComponent();
            this.Load += new EventHandler(Email_Load);
        }

        void Email_Load(object sender, EventArgs e)
        {
            this.Hide();

            try
            {
              //  West_India1();
                //West_India();
            }
            catch (Exception ex)
            {
                Console.Write("Error in West_India:" + ex.Message);
            }

            //try
            //{
            //    Send_Auto_NotificationFor_Messenger();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in Send_Auto_NotificationFor_Messenger:" + ex.Message);
            //}

            //try
            //{
            //    Send_SelfReminder_Messenger();
            //}
            //catch (Exception ex)
            //{
            //    Console.Write("Error in Send_SelfReminder_Messenger:" + ex.Message);
            //}

            try
            {
                Send_Notification_Alert_Daily_Mobile();
            }
            catch (Exception ex)
            {
                Console.Write("Error in Send_Notification_Alert_Daily_Mobile:" + ex.Message);
            }

            Application.Exit();
        }

        public void Send_Auto_NotificationFor_Messenger()
        {
            BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
            DataSet Get_OneSignalActivity_Data = new BL_Common.Form_Common_Method().Notification_For_AI(null);

            if (Get_OneSignalActivity_Data != null && Get_OneSignalActivity_Data.Tables[0].Rows.Count != 0)
            {
                try
                {
                    long LastActivity = (long)System.DateTime.Now.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                    for (int j = 0; j < Get_OneSignalActivity_Data.Tables[0].Rows.Count; j++)
                    {
                        new BL_Common.Form_Common_Method().Set_Firebase_Chat_For_AI(LastActivity, "System", Get_OneSignalActivity_Data.Tables[0].Rows[j]["Message"].ToString(), "en", "Text",
                            Get_OneSignalActivity_Data.Tables[0].Rows[j]["TopicCode"].ToString(), 1, false, false, Get_OneSignalActivity_Data.Tables[0].Rows[j]["GroupCode"].ToString());
                    }
                }
                catch (Exception)
                {
                }

                try
                {
                    int AI_ID = 0;
                    for (int i = 0; i < Get_OneSignalActivity_Data.Tables[0].Rows.Count; i++)
                    {
                        Message_DTP_new.URL = Get_OneSignalActivity_Data.Tables[0].Rows[i]["URL"].ToString();
                        Message_DTP_new.To = Get_OneSignalActivity_Data.Tables[0].Rows[i]["DeviceID"].ToString();
                        Message_DTP_new.DeviceID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["DeviceID"].ToString();
                        Message_DTP_new.Title = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Title"].ToString();
                        Message_DTP_new.Message = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Message"].ToString();
                        Message_DTP_new.Language = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Language"].ToString();
                        Message_DTP_new.Badge = Convert.ToInt32(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Badge"].ToString());
                        Message_DTP_new.Params = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params"].ToString();
                        Message_DTP_new.Params1 = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params1"].ToString();
                        Message_DTP_new.Page = "ChatPage";
                        Message_DTP_new.Text = Convert.ToString(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Message"]);
                        Message_DTP_new.RESTAPIKey = Get_OneSignalActivity_Data.Tables[0].Rows[i]["RESTAPIKey"].ToString();
                        Message_DTP_new.OneSignalAppID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["OneSignalAppID"].ToString();
                        AI_ID = Convert.ToInt32(Get_OneSignalActivity_Data.Tables[0].Rows[i]["AI_ID"].ToString() == "" ? "0" : Get_OneSignalActivity_Data.Tables[0].Rows[i]["AI_ID"]);

                        new BL_Common.Form_Common_Method().OneSignal_notification_Chat_For_AI(Message_DTP_new, AI_ID);
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        public void Send_SelfReminder_Messenger()
        {
            BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
            DataSet Get_OneSignalActivity_Data = new BL_Common.Form_Common_Method().Notification_For_SelfReminder(null);

            if (Get_OneSignalActivity_Data != null && Get_OneSignalActivity_Data.Tables[0].Rows.Count != 0)
            {
                //try
                //{
                //    long LastActivity = (long)System.DateTime.Now.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                //    for (int j = 0; j < Get_OneSignalActivity_Data.Tables[0].Rows.Count; j++)
                //    {
                //        new BL_Common.Form_Common_Method().Set_Firebase_Chat_For_AI(LastActivity, "System", Get_OneSignalActivity_Data.Tables[0].Rows[j]["Message"].ToString(), "en", "Text",
                //            Get_OneSignalActivity_Data.Tables[0].Rows[j]["TopicCode"].ToString(), 1, false, false, Get_OneSignalActivity_Data.Tables[0].Rows[j]["GroupCode"].ToString());
                //    }
                //}
                //catch (Exception)
                //{
                //}
                try
                {
                    for (int i = 0; i < Get_OneSignalActivity_Data.Tables[0].Rows.Count; i++)
                    {
                        Message_DTP_new.URL = Get_OneSignalActivity_Data.Tables[0].Rows[i]["URL"].ToString();
                        Message_DTP_new.To = Get_OneSignalActivity_Data.Tables[0].Rows[i]["DeviceID"].ToString();
                        Message_DTP_new.DeviceID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["DeviceID"].ToString();
                        Message_DTP_new.Title = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Title"].ToString();
                        Message_DTP_new.Message = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Message"].ToString();
                        Message_DTP_new.Language = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Language"].ToString();
                        Message_DTP_new.Badge = Convert.ToInt32(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Badge"].ToString());
                        Message_DTP_new.Params = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params"].ToString();
                        Message_DTP_new.Params1 = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params1"].ToString();
                        Message_DTP_new.Page = "ChatPage";
                        Message_DTP_new.Text = Convert.ToString(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Message"]);
                        Message_DTP_new.RESTAPIKey = Get_OneSignalActivity_Data.Tables[0].Rows[i]["RESTAPIKey"].ToString();
                        Message_DTP_new.OneSignalAppID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["OneSignalAppID"].ToString();

                        new BL_Common.Form_Common_Method().OneSignal_notification_Chat_For_SelfReminder(Message_DTP_new);
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        public string West_India1()
        {
            string key = "LaxMi32INdia454$$$!";
            string uri = "";
            //uri = "https://westindiawebservices.azurewebsites.net/api/FileDownloadWestIndia/GetWorkTicketFileDataAsDataSet?SharedSecret=" + key+"&CaseID=60051212";;
            uri = "https://westindiawebservices.azurewebsites.net/api/FileDownloadWestIndia/GetWorkTicketFileDataAsDataSet?SharedSecret=LaxMi32INdia454$$$!&CaseID=60051212";



            string urlAddress = uri;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(urlAddress);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                Stream receiveStream = response.GetResponseStream();
                StreamReader readStream = null;
                if (response.CharacterSet == null)
                    readStream = new StreamReader(receiveStream);
                else
                    readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
                string data = readStream.ReadToEnd();
                //Retrun = data;

                return "";
            }
            return "";
        }
        public string West_India()
        {
            string key = "LaxMi32INdia454$$$!";
            string uri = "";
            //uri = "https://westindiawebservices.azurewebsites.net/api/FileDownloadWestIndia/GetWorkTicketFileDataAsDataSet?SharedSecret=key&CaseID=60051212";
            //uri = "https://westindiawebservices.azurewebsites.net/api/FileDownloadWestIndia/GetDigitalFileDataAsDataSet?SharedSecret=key&DigitalFileID=26832";
            uri = "https://westindiawebservices.azurewebsites.net/api/FileDownloadWestIndia/GetWorkTicketFileDataAsDataSet?SharedSecret=" + key;

            ////Create a HTTP Web Request Instance
            //var httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
            ////Set the request type to Get
            //httpWebRequest.Method = "GET";
            ////Set Credential
            //String UserName = "UserName";
            //String UserPassword = "somePassword";
            //String DomainName = "SomeDomain";
            //NetworkCredential networkCredential = new NetworkCredential(UserName, UserPassword, DomainName);
            //httpWebRequest.Credentials = networkCredential;
            ////Set the maximum redirection
            //httpWebRequest.MaximumAutomaticRedirections = 3;
            ////Set time out
            //httpWebRequest.Timeout = 5000;
            //Console.WriteLine("Sending HTTP Request");
            ////Create a HTTP Web Response Instance
            //var httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            ////Get the Response Stream
            //var responseStream = httpWebResponse.GetResponseStream();
            //if (responseStream != null)
            //{
            //    //Read Response Stream Using Stream Reader
            //    var streamReader = new StreamReader(responseStream);
            //    Console.WriteLine("HTTP Response is: ");
            //    Console.WriteLine(streamReader.ReadToEnd());
            //}
            ////Close Stream Response
            //if (responseStream != null) responseStream.Close();
            string Retrun = "";


            string urlAddress = uri;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(urlAddress);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                Stream receiveStream = response.GetResponseStream();
                StreamReader readStream = null;
                if (response.CharacterSet == null)
                    readStream = new StreamReader(receiveStream);
                else
                    readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
                string data = readStream.ReadToEnd();
                //Retrun = data;


                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(data));
                DataTable Dt = new DataTable(Name);
                try
                {

                    XmlNode NodoEstructura = doc.FirstChild.FirstChild;
                    //  Table structure (columns definition) 
                    foreach (XmlNode columna in NodoEstructura.ChildNodes)
                    {
                        Dt.Columns.Add(columna.Name, typeof(String));
                    }

                    XmlNode Filas = doc.FirstChild;
                    //  Data Rows 
                    foreach (XmlNode Fila in Filas.ChildNodes)
                    {
                        List<string> Valores = new List<string>();
                        foreach (XmlNode Columna in Fila.ChildNodes)
                        {
                            Valores.Add(Columna.InnerText);
                        }
                        Dt.Rows.Add(Valores.ToArray());
                    }
                }
                catch (Exception)
                {

                }


                response.Close();
                readStream.Close();
            }
            return Retrun;
        }


        public void Send_Notification_Alert_Daily_Mobile()
        {
            BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
            DataSet Get_OneSignalActivity_Data = new BL_Common.Form_Common_Method().Send_Notification_Alert_Daily_Mobile(null);

            if (Get_OneSignalActivity_Data != null && Get_OneSignalActivity_Data.Tables[0].Rows.Count != 0)
            {                
                try
                {
                    for (int i = 0; i < Get_OneSignalActivity_Data.Tables[0].Rows.Count; i++)
                    {
                        Message_DTP_new.URL = Get_OneSignalActivity_Data.Tables[0].Rows[i]["URL"].ToString();
                        Message_DTP_new.To = Get_OneSignalActivity_Data.Tables[0].Rows[i]["To"].ToString();
                        Message_DTP_new.DeviceID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["To"].ToString();
                        Message_DTP_new.Title = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Title"].ToString();
                        Message_DTP_new.Message = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Text"].ToString();
                        Message_DTP_new.Language = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Language"].ToString();
                        Message_DTP_new.Badge = Convert.ToInt32(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Badge"].ToString());
                        Message_DTP_new.Params = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params"].ToString();
                        Message_DTP_new.Params1 = Get_OneSignalActivity_Data.Tables[0].Rows[i]["Params1"].ToString();
                        Message_DTP_new.Page = "ChatPage";
                        Message_DTP_new.Text = Convert.ToString(Get_OneSignalActivity_Data.Tables[0].Rows[i]["Text"]);
                        Message_DTP_new.RESTAPIKey = Get_OneSignalActivity_Data.Tables[0].Rows[i]["RESTAPIKey"].ToString();
                        Message_DTP_new.OneSignalAppID = Get_OneSignalActivity_Data.Tables[0].Rows[i]["OneSignalAppID"].ToString();

                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                    }
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
