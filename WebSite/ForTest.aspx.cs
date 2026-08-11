using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Net.Mail;
using System.Drawing;
using System.IO;
using QRCoder;
using System.Net;
using FireBaseProject.DataBase;
using System.Data;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Linq;
using RestSharp;
using System.Data.SqlClient;
//using WhatsAppApi;
//using Twilio;
//using Twilio.Rest.Api.V2010.Account;

namespace DentaSoft
{
    public partial class ForTest : System.Web.UI.Page
    {

        private string GetIpAddress()
        {
            string ipAdd;
            //ipAdd = Request.UserHostAddress;
            TextBox1.Text = Request.UserHostAddress;
            ipAdd = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (string.IsNullOrEmpty(ipAdd))
            {
                ipAdd = Request.ServerVariables["REMOTE_ADDR"];
            }
            TextBox2.Text = ipAdd;

            string hostName = Dns.GetHostName(); // Retrive the Name of HOST   
                                                 // Get the IP  
                                                 //  string myIP = Dns.GetHostEntry(hostName).AddressList[0].ToString();
            string myIP = Dns.GetHostByName(hostName).AddressList.ToList()[0].ToString();
            TextBox3.Text = myIP;

            return ipAdd;


        }

        public string CreateXML(Object YourClassObject)
        {
            XmlDocument xmlDoc = new XmlDocument();   //Represents an XML document, 
                                                      // Initializes a new instance of the XmlDocument class.          
            XmlSerializer xmlSerializer = new XmlSerializer(YourClassObject.GetType());
            // Creates a stream whose backing store is memory. 
            using (MemoryStream xmlStream = new MemoryStream())
            {
                xmlSerializer.Serialize(xmlStream, YourClassObject);
                xmlStream.Position = 0;
                //Loads the XML document from the specified string.
                xmlDoc.Load(xmlStream);
                return xmlDoc.InnerXml;
            }
        }

        public   XmlDocument RemoveXmlns(String xml)
        {
            XDocument d = XDocument.Parse(xml);
            d.Root.Descendants().Attributes().Where(x => x.IsNamespaceDeclaration).Remove();

            foreach (var elem in d.Descendants())
                elem.Name = elem.Name.LocalName;

            var xmlDocument = new XmlDocument();
            xmlDocument.Load(d.CreateReader());

            return xmlDocument;
        }

        public static string RemoveAllNamespaces(string xmlDocument)
        {
            XElement xmlDocumentWithoutNs = RemoveAllNamespaces(XElement.Parse(xmlDocument));

            return xmlDocumentWithoutNs.ToString();
        }

        //Core recursion function
        private static XElement RemoveAllNamespaces(XElement xmlDocument)
        {
            if (!xmlDocument.HasElements)
            {
                XElement xElement = new XElement(xmlDocument.Name.LocalName);
                xElement.Value = xmlDocument.Value;

                foreach (XAttribute attribute in xmlDocument.Attributes())
                    xElement.Add(attribute);

                return xElement;
            }
            return new XElement(xmlDocument.Name.LocalName, xmlDocument.Elements().Select(el => RemoveAllNamespaces(el)));
        }

        public void getimage()
        {
            WebClient myClient = new WebClient();
            string myPageHTML = null;
            byte[] requestHTML;
            // Gets the url of the page
            string currentPageUrl = Request.Url.ToString();

            UTF8Encoding utf8 = new UTF8Encoding();

            // by setting currentPageUrl to mypage.aspx it will fetch the source (html) 
            // of the mypage.aspx and put it in the myPageHTML variable. 

            currentPageUrl = "https://forums.asp.net/t/2104234.aspx?Convert+HTML+string+URL+to+Image+using+asp+net+C+";

            requestHTML = myClient.DownloadData(currentPageUrl);

            myPageHTML = utf8.GetString(requestHTML);

            Response.Write(myPageHTML);
        } 

    protected void Page_Load(object sender, EventArgs e)
        {
            //Process.Start("C://Applications//LabguruAttachments//EmailAttachement//inbox/201503101805148340.eml");
            try
            {
             //   getimage();

                //List<Login_Output> objlogin = new List<Login_Output>();
                //objlogin.Add(new Login_Output { Code = "DD", LoginUserID = 1, LoginUser = "Administrator", Message = "" });
                //string strView = CreateXML(objlogin);

                //string xx= RemoveAllNamespaces(strView);
                //string xx1 = RemoveAllNamespaces(xx);

                //string xx2 = RemoveAllNamespaces(xx1);

                //FTP();

                // MakeDirectory();
                //  UploadFile();
                //DataSet ds = new DataSet();
                //ds = new BL_Common.Form_Common_Method().Get_Whatsapp_MessageDetail();
                //if (ds.Tables[0].Rows.Count > 0)
                //{
                //    long Mobileno = 0;
                //    string Message = "";
                //    string URL = "";
                //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                //    {
                //        Mobileno = Convert.ToInt64(ds.Tables[0].Rows[i]["MobileNo"]);
                //        Message = Convert.ToString(ds.Tables[0].Rows[i]["Message"]);
                //        URL = Convert.ToString(ds.Tables[0].Rows[i]["URL"]);
                //        try
                //        {
                //            new BL_Common.Form_Common_Method().Send_Message_on_Whatsapp(Mobileno, Message, URL);
                //        }
                //        catch (Exception ex)
                //        {


                //        }


                //    }

                //}

                //string Path = string.Empty;
                //FirebaseDB firebaseDB = new FirebaseDB(Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["FireBaseURl"]));
                //FirebaseDB firebaseDBTeams = firebaseDB.NodePath("Communications");
                //FirebaseResponse getResponse = firebaseDBTeams.Get();

                //if (getResponse.JSONContent != "null")
                //{
                //    FirebaseResponse postResponse = firebaseDBTeams.Delete();
                //}



                //   GetIpAddress();
                //var mailMessage = new MailMessage();
                //mailMessage.From = new MailAddress("someone@yourdomain.com");
                //mailMessage.Subject = "Your subject here";
                //mailMessage.IsBodyHtml = true;
                //mailMessage.Body = "<span style='font-size: 12pt; color: red;'>My HTML formatted body</span>";

                //// mailMessage.Attachments.Add(new Attachment("C://Myfile.pdf"));

                //var filename = "C://Applications//LabguruAttachments//EmailAttachement//inbox/201503101805148340.eml";

                ////save the MailMessage to the filesystem
                ////mailMessage.Save(filename);

                ////Open the file with the default associated application registered on the local machine
                //Process.Start(filename);

                //string from = "9076498770";
                //string to = "9076498770";//Sender Mobile
                //string msg = "Hell0";

                //WhatsApp wa = new WhatsApp(from, "BnXk*******B0=", "NickName", true, true);

                //wa.OnConnectSuccess += () =>
                //{


                //    wa.OnLoginSuccess += (phoneNumber, data) =>
                //    {
                //        wa.SendMessage(to, msg);
                //    };

                //    wa.OnLoginFailed += (data) =>
                //    {

                //    };

                //    wa.Login();
                //};

                //wa.OnConnectFailed += (ex) =>
                //{

                //};

                //wa.Connect();

                //const string accountSid = "AC5fe69fd387b66ead7810825e00fcf0f0";
                //const string authToken = "b91109679008f23cb3505d272af9b13d";

                //TwilioClient.Init(accountSid, authToken);

                //var message = MessageResource.Create(
                //    from: new Twilio.Types.PhoneNumber("9076498770"),
                //    body: "Hi Joe! Thanks for placing an order with us. We’ll let you know once your order has been processed and delivered. Your order number is O12235234",
                //    to: new Twilio.Types.PhoneNumber("+918655863014")
                //);
                //Console.WriteLine(message.Sid);


            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }


        private void FTP()
        {
            //10.10.0.200, admin, Myp@ss@009
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://10.10.8.254/sanjay.jpg");

            request.Method = WebRequestMethods.Ftp.UploadFile;

            // This example assumes the FTP site uses anonymous logon.
            request.Credentials = new NetworkCredential("idlpl/administrator", "interlogitech@105");

            // Copy the contents of the file to the request stream.
            byte[] fileContents;
            using (StreamReader sourceStream = new StreamReader("C:/Users/admin/Downloads/sanjay.jpg"))
            {
                fileContents = Encoding.UTF8.GetBytes(sourceStream.ReadToEnd());
            }

            request.ContentLength = fileContents.Length;

            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
            }
        }

        public string UploadFile()
        {
            string sRetVal = string.Empty;
            string sFullDestination = "ftp://123.252.238.138/Zircon/DesignFiles/2020/February/Ultra/VideoFile.webm";
            try
            {


                FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(sFullDestination);
                ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
                ftpRequest.Credentials = new NetworkCredential("sujit", "Dental@007");
                ftpRequest.UsePassive = true;
                ftpRequest.UseBinary = true;
                ftpRequest.EnableSsl = false;

                byte[] fileContents;
                using (BinaryReader binReader = new BinaryReader(File.OpenRead("C:/Users/admin/Desktop/E Books/VideoFile.webm")))
                {
                    FileInfo fi = new FileInfo("C:/Users/admin/Desktop/E Books/VideoFile.webm");
                    binReader.BaseStream.Position = 0;
                    fileContents = binReader.ReadBytes((int)fi.Length);
                }

                ftpRequest.ContentLength = fileContents.Length;
                using (Stream requestStream = ftpRequest.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }

                using (FtpWebResponse response = (FtpWebResponse)ftpRequest.GetResponse())
                {
                    sRetVal = string.Format("Upload File Complete, status {0}", response.StatusDescription);
                }
            }
            catch (WebException ex)
            {
                throw new Exception((ex.Response as FtpWebResponse).StatusDescription);
            }
            return "";
        }


        public string MakeDirectory()
        {
            //string sRetVal = string.Empty;
            //Stream ftpStream = null;
            string sFullDestination = "ftp://123.252.238.139/Zircon/DesignFiles/2020/February/Ultra";
            //try
            //{
            //    FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(sFullDestination);
            //    ftpRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
            //    ftpRequest.UseBinary = true;
            //    ftpRequest.Credentials = new NetworkCredential("sujit", "Dental@007");
            //    FtpWebResponse response = (FtpWebResponse)ftpRequest.GetResponse();
            //    ftpStream = response.GetResponseStream();
            //    ftpStream.Close();
            //    response.Close();
            //}
            //catch (WebException ex)
            //{
            //    throw new Exception((ex.Response as FtpWebResponse).StatusDescription);
            //}

            FtpWebRequest reqFTP = null;
            Stream ftpStream = null;

            string[] subDirs = ("Zircon/DesignFiles/2020/February/Ultra").Split('/');

            string currentDir = string.Format("ftp://123.252.238.138");

            foreach (string subDir in subDirs)
            {
                try
                {
                    currentDir = currentDir + "/" + subDir;
                    reqFTP = (FtpWebRequest)FtpWebRequest.Create(currentDir);
                    reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
                    reqFTP.UseBinary = true;
                    reqFTP.Credentials = new NetworkCredential("sujit", "Dental@007");
                    FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
                    ftpStream = response.GetResponseStream();
                    ftpStream.Close();
                    response.Close();
                }
                catch (Exception ex)
                {
                    //directory already exist I know that is weak but there is no way to check if a folder exist on ftp...
                }
            }


            return "";
        }

        protected void BTNOK_Click(object sender, EventArgs e)
        {
            // WebApplication1.Controllers.AccountController obj = new WebApplication1.Controllers.AccountController();

        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
            System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
            imgBarCode.Height = 150;
            imgBarCode.Width = 150;
            using (Bitmap bitMap = qrCode.GetGraphic(20))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] byteImage = ms.ToArray();
                    imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                }
                plBarCode.Controls.Add(imgBarCode);
            }
        }

        //protected void ok_Click(object sender, EventArgs e)
        //{
        //    new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(0, 0, 0, true);
        //}

        protected void btnInvoke_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(3000);
            lblText.Text = "Processing completed";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if ((FileUpload1.PostedFile != null) && (FileUpload1.PostedFile.ContentLength > 0))
            {
                var count = 0;
                foreach (HttpPostedFile uploadedFile in FileUpload1.PostedFiles)
                {
                    string fn = System.IO.Path.GetFileName(uploadedFile.FileName);
                    string SaveLocation = Server.MapPath("Repository//rx") + "\\" + fn;
                    try
                    {
                        uploadedFile.SaveAs(SaveLocation);
                        count++;
                    }
                    catch (Exception ex)
                    {
                        FileUploadStatus.Text = "Error: " + ex.Message;
                    }
                }
                if (count > 0)
                {
                    FileUploadStatus.Text = count + " files has been uploaded.";
                }
            }
            else
            {
                FileUploadStatus.Text = "Please select a file to upload.";
            }
        }

        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_CreateUser_Test";
            SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
            }

            SQL_MyDataAdapter.Fill(returnDataSet);

            if (returnDataSet != null)
            {
                for (int i = 0; i < returnDataSet.Tables[0].Rows.Count; i++)
                {
                  var client = new RestClient("https://live.illusiondentallab.com/API_2020/api/Mobile/Cometchat_Login");
                   // var client = new RestClient("https://bizdent.illusiondentallab.com/Labguru_API/api/Mobile/Cometchat_Login");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AlwaysMultipartFormData = true;
                    // request.AddParameter("Cometchat", "{\"TransactionNumber\":\"app\",\"FlagID\":\"1\"}");
               
                    request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + returnDataSet.Tables[0].Rows[i]["Code"].ToString() + "\",\"FlagID\":\"1\"}");
                    IRestResponse response = client.Execute(request);
                    Console.WriteLine(response.Content);
                }
            }
           
        }

        protected void btnCreateGroup_Click(object sender, EventArgs e)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_CreateGroup_Test";
            SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Guid", "");

            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
            }

            SQL_MyDataAdapter.Fill(returnDataSet);

            if (returnDataSet != null)
            {
                for (int i = 0; i < returnDataSet.Tables[0].Rows.Count; i++)
                {
                    string GUID = returnDataSet.Tables[0].Rows[i]["guid"].ToString();
                    // var client = new RestClient("https://live.illusiondentallab.com/API_2020/api/Mobile/Cometchat_Chat_New");
                    var client = new RestClient("https://bizdent.illusiondentallab.com/Labguru_API/api/Mobile/Cometchat_Chat_New");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);

                    request.AlwaysMultipartFormData = true;
                    // request.AddParameter("Cometchat", "{\"TransactionNumber\":\"app\",\"FlagID\":\"1\"}");

                    request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + GUID + "\",\"FlagID\":\"1\"}");
                    IRestResponse response = client.Execute(request);
                    Console.WriteLine(response.Content);
                    SqlCommand SQL_MyCommand;
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_Select_CreateGroup_Test";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@SituationID", 1);
                    SQL_MyCommand.Parameters.AddWithValue("@Guid", GUID);
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }
                    SQL_MyCommand.ExecuteNonQuery();

                }
            }
        }
    }
}

public class Login_Output
{
     

    public int LoginUserID { get; set; }
    public string Code { get; set; }
    public string LoginUser { get; set; }

    public string Message { get; set; }


}

