using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using EAGetMail;
using BL_Common;
using System.Data.SqlClient;
using OpenPop.Mime;
using OpenPop.Mime.Header;
using OpenPop.Pop3.Exceptions;
using OpenPop.Common;
using OpenPop.Common.Logging;
using Message = OpenPop.Mime.Message;
using OpenPop.Pop3;
using OpenPop.TestApplication;
using System.Text.RegularExpressions;
using OfficeOpenXml;



namespace CommunicationServiceScheduler
{

    public partial class SMS_Mails_Every5Mins : Form
    {
        private readonly Dictionary<int, Message> messages = new Dictionary<int, Message>();
        private Pop3Client pop3Client;
        SqlCommand SQL_MyCommand_Detail_Information;
        public SMS_Mails_Every5Mins()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }

        void Form1_Load(object sender, EventArgs e)
        {
            this.Hide();
            try
            {
                if (Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["SMSEnabled"]) == "1")
                    CallSMSService();
                if (Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["EmailEnabled"]) == "1")
                    CallEmailService();
                //if (Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["EmailSyncEnabled"]) == "1")
                //    TrackUnreadEmails_New();
            }
            catch (Exception ex)
            {
                Console.Write("Error in SendEmail_DispatchedJobs:" + ex.Message);
            }
            Application.Exit();
        }

        
        private void CallSMSService()
        {
            //Call the BL for getting SMS Transactions and hit the sms gateway page
            //Update the SMS Transaction Table for SentOn and SentStatusMessage.
            string SMSPageUrl = System.Configuration.ConfigurationSettings.AppSettings["SMSPageUrl"];
            new BL_General.Common_CommunicationRule().SendSMS(SMSPageUrl);
        }

        private void CallEmailService()
        {
            //Call the BL for getting EMAIL Transactions 
            //Update the EMAIL Transaction Table for SentOn and SentStatusMessage.
            new BL_General.Common_CommunicationRule().SendEmail();
        }

        private void TrackUnreadEmails()
        {
            // Create a folder named "inbox" under current directory
            // to save the email retrieved.
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CC_EmailAttachements);
            string FolderPath = "";
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);

                string mailbox = String.Format("{0}inbox", FolderPath);

                // If the folder is not existed, create it.
                if (!Directory.Exists(mailbox))
                {
                    Directory.CreateDirectory(mailbox);
                }

                DataSet DT_MyDataSet = new DataSet();
                DT_MyDataSet = GetHostDetails();
                if (DT_MyDataSet != null)
                {
                    for (int x = 0; x < DT_MyDataSet.Tables[0].Rows.Count; x++)
                    {
                        string varUserID = DT_MyDataSet.Tables[0].Rows[x]["EmailID"].ToString();
                        string varPassword = DT_MyDataSet.Tables[0].Rows[x]["Password"].ToString();

                        MailServer oServer = new MailServer("pop.gmail.com",
                                    varUserID, varPassword, ServerProtocol.Pop3);
                        MailClient oClient = new MailClient("TryIt");

                        // If your POP3 server requires SSL connection,
                        // Please add the following codes:
                        oServer.SSLConnection = true;
                        oServer.Port = 995;

                        try
                        {
                            oClient.Connect(oServer);
                            MailInfo[] infos = oClient.GetMailInfos();
                            for (int i = 0; i < infos.Length; i++)
                            {
                                MailInfo info = infos[i];
                                Console.WriteLine("Index: {0}; Size: {1}; UIDL: {2}",
                                    info.Index, info.Size, info.UIDL);

                                // Read email from POP3 server
                                Mail oMail = oClient.GetMail(info);



                                Console.WriteLine("From: {0}", oMail.From.ToString());
                                Console.WriteLine("Subject: {0}\r\n", oMail.Subject);

                                // Generate an email file name based on date time.
                                System.DateTime d = System.DateTime.Now;
                                System.Globalization.CultureInfo cur = new
                                    System.Globalization.CultureInfo("en-US");
                                string sdate = d.ToString("yyyyMMddHHmmss", cur);
                                string fileName = String.Format("{0}/{1}{2}{3}.eml",
                                    mailbox, sdate, d.Millisecond.ToString("d3"), i);

                                // Save email to local disk
                                oMail.SaveAs(fileName, true);
                                // Mark email as deleted from POP3 server.
                                oClient.Delete(info);
                                EMailDTO objemail = new EMailDTO();
                                objemail.SenderID = oMail.From.ToString();
                                objemail.Subject = oMail.Subject.ToString();
                                objemail.Body = oMail.TextBody.ToString();
                                objemail.Body_HTML = oMail.HtmlBody;
                                objemail.BodyFileName = fileName;
                                objemail.HasAttechments = oMail.Attachments.Length > 0 ? true : false;
                                objemail.FolderPath = FolderPath;
                                objemail.CreatedBy = "Sanjay";
                                //from
                                objemail.FromID = oMail.From.Address.ToString();
                                objemail.FromName = oMail.From.Name.ToString();
                                // to
                                string varToID = "", varToName = "";
                                if (oMail.To.Length > 1)
                                {
                                    for (int j = 0; j < oMail.To.Length; j++)
                                    {
                                        varToID = varToID + ',' + oMail.To[j].Address;
                                        varToName = varToName + ',' + oMail.To[j].Name;
                                    }
                                    varToID = varToID.Substring(1);
                                    varToName = varToName.Substring(1);

                                    objemail.ToID = varToID;
                                    objemail.ToName = varToName;
                                }
                                else if (oMail.To.Length == 1)
                                {
                                    objemail.ToID = oMail.To[0].Address.ToString();
                                    objemail.ToName = oMail.To[0].Name.ToString();
                                }
                                else
                                {
                                    objemail.ToID = "";
                                    objemail.ToName = "";
                                }
                                // cc

                                string varCCID = "", varCCName = "";
                                if (oMail.Cc.Length > 1)
                                {
                                    for (int j = 0; j < oMail.Cc.Length; j++)
                                    {
                                        varCCID = varCCID + ',' + oMail.Cc[j].Address;
                                        varCCName = varCCName + ',' + oMail.Cc[j].Name;
                                    }
                                    varCCID = varCCID.Substring(1);
                                    varCCName = varCCName.Substring(1);

                                    objemail.CCID = varCCID;
                                    objemail.CCName = varCCName;
                                }
                                else if (oMail.Cc.Length == 1)
                                {
                                    objemail.CCID = oMail.Cc[0].Address.ToString();
                                    objemail.CCName = oMail.Cc[0].Name.ToString();
                                }
                                else
                                {
                                    objemail.CCID = "";
                                    objemail.CCName = "";
                                }
                                objemail.SentOn = oMail.ReceivedDate;

                                List<EMailAttechment> objatt = new List<EMailAttechment>();
                                if (oMail.Attachments.Length > 0)
                                {
                                    for (int j = 0; j < oMail.Attachments.Length; j++)
                                    {
                                        EMailAttechment objAttchement = new EMailAttechment();
                                        objAttchement.FileName = oMail.Attachments[j].Name;
                                        objatt.Add(objAttchement);
                                        SaveFilesToServer(oMail.Attachments[j].Content, oMail.Attachments[j].Name);
                                    }
                                }

                                InsertUnreadEmails(objemail, objatt);



                            }

                            // Quit and pure emails marked as deleted from POP3 server.
                            oClient.Quit();
                        }
                        catch (Exception ep)
                        {
                            Console.WriteLine(ep.Message);
                        }
                    }
                }
            }

        }
        private void TrackUnreadEmails_New()
        {

            DataSet DT_MyDataSet = new DataSet();
            DT_MyDataSet = GetHostDetails();
            if (DT_MyDataSet != null)
            {
                listMessages.Nodes.Clear();
                for (int x = 0; x < DT_MyDataSet.Tables[0].Rows.Count; x++)
                {
                    string varUserID = DT_MyDataSet.Tables[0].Rows[x]["EmailID"].ToString();
                    string varPassword = DT_MyDataSet.Tables[0].Rows[x]["Password"].ToString();
                    pop3Client = new Pop3Client();
                    //pop3Client.Disconnect();
                    pop3Client.Connect("pop.gmail.com", int.Parse("995"), true);
                    pop3Client.Authenticate(varUserID, varPassword);
                    int count = pop3Client.GetMessageCount();

                    try
                    {
                        for (int i = count; i >= 1; i -= 1)
                        {
                            if (IsDisposed)
                                return;

                            Application.DoEvents();

                            Message message = pop3Client.GetMessage(i);

                            // Add the message to the dictionary from the messageNumber to the Message
                            messages.Add(i, message);

                            // Create a TreeNode tree that mimics the Message hierarchy
                            TreeNode node = new TreeNodeBuilder().VisitMessage(message);

                            // Set the Tag property to the messageNumber
                            // We can use this to find the Message again later
                            node.Tag = i;

                            // Show the built node in our list of messages
                            listMessages.Nodes.Add(node);



                        }

                        TrackUnreadEmails_New1();
                    }


                    catch (Exception ep)
                    {
                        using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"C:\inetpub\wwwroot\ErrorLog\ErrorLog.txt"))
                        {
                            file.WriteLine(System.DateTime.Now);
                            file.WriteLine("--");
                            file.WriteLine(ep.Message);

                        }
                        Console.WriteLine(ep.Message);
                    }
                }
            }

        }
        private void TrackUnreadEmails_New1()
        {
            // Create a folder named "inbox" under current directory
            // to save the email retrieved.
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CC_EmailAttachements);
            string FolderPath = "";
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);

                string mailbox = String.Format("{0}inbox", FolderPath);

                // If the folder is not existed, create it.
                if (!Directory.Exists(mailbox))
                {
                    Directory.CreateDirectory(mailbox);
                }

                try
                {


                    for (int i = 0; i < listMessages.Nodes.Count; i++)
                    {
                        Message message = messages[GetMessageNumberFromSelectedNode(listMessages.Nodes[i])];

                        System.DateTime d = System.DateTime.Now;
                        System.Globalization.CultureInfo cur = new
                            System.Globalization.CultureInfo("en-US");
                        string sdate = d.ToString("yyyyMMddHHmmss", cur);
                        string fileName = String.Format("{0}/{1}{2}{3}.eml",
                            mailbox, sdate, d.Millisecond.ToString("d3"), i);


                        message.Save(new FileInfo(fileName));

                        EMailDTO objemail = new EMailDTO();
                        objemail.SenderID = message.Headers.From.ToString();
                        objemail.Subject = message.Headers.Subject.ToString();

                        MessagePart plainTextPart = message.FindFirstPlainTextVersion();
                        if (plainTextPart != null)
                        {
                            // The message had a text/plain version - show that one
                            objemail.Body = plainTextPart.GetBodyAsText();
                            objemail.Body_HTML = message.FindFirstHtmlVersion().GetBodyAsText();
                        }
                        else
                        {
                            // Try to find a body to show in some of the other text versions
                            List<MessagePart> textVersions = message.FindAllTextVersions();
                            if (textVersions.Count >= 1)
                            {
                                objemail.Body = textVersions[0].GetBodyAsText();
                                objemail.Body_HTML = message.FindFirstHtmlVersion().GetBodyAsText();
                            }
                            //else
                            //    messageTextBorx.Text = "<<OpenPop>> Cannot find a text version body in this message to show <<OpenPop>>";
                        }
                        // objemail.Body = message.MessagePart.GetBodyAsText();

                        //  objemail.Body_HTML = message..HtmlBody;
                        objemail.BodyFileName = fileName;
                        objemail.HasAttechments = message.FindAllAttachments().Count > 0 ? true : false;
                        objemail.FolderPath = FolderPath;
                        objemail.CreatedBy = "Sanjay";
                        //from
                        objemail.FromID = message.Headers.From.Address.ToString();
                        objemail.FromName = message.Headers.From.DisplayName.ToString();
                        objemail.SentOn = message.Headers.DateSent;
                        // to
                        string varToID = "", varToName = "";
                        if (message.Headers.To.Count > 1)
                        {
                            for (int j = 0; j < message.Headers.To.Count; j++)
                            {
                                varToID = varToID + ',' + message.Headers.To[j].Address;
                                varToName = varToName + ',' + message.Headers.To[j].DisplayName;
                            }
                            varToID = varToID.Substring(1);
                            varToName = varToName.Substring(1);

                            objemail.ToID = varToID;
                            objemail.ToName = varToName;
                        }
                        else if (message.Headers.To.Count == 1)
                        {
                            objemail.ToID = message.Headers.To[0].Address.ToString();
                            objemail.ToName = message.Headers.To[0].DisplayName.ToString();
                        }
                        else
                        {
                            objemail.ToID = "";
                            objemail.ToName = "";
                        }
                        // cc

                        string varCCID = "", varCCName = "";
                        if (message.Headers.Cc.Count > 1)
                        {
                            for (int j = 0; j < message.Headers.Cc.Count; j++)
                            {
                                varCCID = varCCID + ',' + message.Headers.Cc[j].Address;
                                varCCName = varCCName + ',' + message.Headers.Cc[j].DisplayName;
                            }
                            varCCID = varCCID.Substring(1);
                            varCCName = varCCName.Substring(1);

                            objemail.CCID = varCCID;
                            objemail.CCName = varCCName;
                        }
                        else if (message.Headers.Cc.Count == 1)
                        {
                            objemail.CCID = message.Headers.Cc[0].Address.ToString();
                            objemail.CCName = message.Headers.Cc[0].DisplayName.ToString();
                        }
                        else
                        {
                            objemail.CCID = "";
                            objemail.CCName = "";
                        }
                        // objemail.SentOn = message.Mess;

                        List<EMailAttechment> objatt = new List<EMailAttechment>();

                        if (message.FindAllAttachments().Count > 0)
                        {
                            for (int j = 0; j < message.FindAllAttachments().Count; j++)
                            {
                                EMailAttechment objAttchement = new EMailAttechment();
                                objAttchement.FileName = message.FindAllAttachments()[j].FileName;
                                objatt.Add(objAttchement);
                                SaveFilesToServer(message.FindAllAttachments()[j].Body, message.FindAllAttachments()[j].FileName);
                            }
                        }

                        InsertUnreadEmails(objemail, objatt);



                    }

                    // Quit and pure emails marked as deleted from POP3 server.
                    // oClient.Quit();
                }
                catch (Exception ep)
                {
                    Console.WriteLine(ep.Message);
                }
            }
        }


        private static int GetMessageNumberFromSelectedNode(TreeNode node)
        {
            if (node == null)
                throw new ArgumentNullException("node");

            // Check if we are at the root, by seeing if it has the Tag property set to an int
            if (node.Tag is int)
            {
                return (int)node.Tag;
            }

            // Otherwise we are not at the root, move up the tree
            return GetMessageNumberFromSelectedNode(node.Parent);
        }

        public void SaveFilesToServer(byte[] Contents, string FileName)
        {
            //Get the Folder path
            string FolderPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CC_EmailAttachements);
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";
                if (!System.IO.Directory.Exists(FolderPath))
                {
                    System.IO.Directory.CreateDirectory(FolderPath);
                }

                byte[] imageBytes = Contents;
                string FileType = FileName.Substring(FileName.LastIndexOf('.') + 1);

                if (imageBytes != null)
                {
                    System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                    using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                    {
                        if (FileType.ToUpper() == "GIF" ||
                            FileType.ToUpper() == "PNG" ||
                            FileType.ToUpper() == "JPG" ||
                            FileType.ToUpper() == "JPEG")
                        {
                            if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                format = System.Drawing.Imaging.ImageFormat.Jpeg;
                            if (FileType.ToUpper().Equals("PNG"))
                                format = System.Drawing.Imaging.ImageFormat.Png;
                            if (FileType.ToUpper().Equals("GIF"))
                                format = System.Drawing.Imaging.ImageFormat.Gif;

                            System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                            if (!System.IO.File.Exists(FolderPath + FileName))
                                img.Save(FolderPath + FileName, format);
                        }
                        else
                        {
                            if (FileType.ToUpper().Equals("PDF"))
                            {
                                if (!System.IO.File.Exists(FolderPath + FileName))
                                    File.WriteAllBytes(FolderPath + FileName, imageBytes);
                            }
                            if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                            {
                                if (!System.IO.File.Exists(FolderPath + FileName))
                                {
                                    byte[] wordContent = imageBytes;

                                    var tmpFile = FolderPath + FileName;
                                    var tmpFileStream = File.OpenWrite(tmpFile);
                                    tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                    tmpFileStream.Close();
                                }
                            }
                            if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                            {
                                if (!System.IO.File.Exists(FolderPath + FileName))
                                    File.WriteAllBytes(FolderPath + FileName, imageBytes);
                            }
                        }
                    }

                }
            }
        }


        public int InsertAttachement
           (int varEmailID,
           List<EMailAttechment> objatt,
           SqlConnection varConn

              )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < objatt.Count; i++)
                {
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Auto_Email_Receiver_Attachements";
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FileName", objatt[i].FileName);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmailID", varEmailID);
                    SQL_MyCommand_Detail_Information.Connection = varConn;

                    if (SQL_MyCommand_Detail_Information.Connection.State == System.Data.ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }
                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                }


            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }

            return returnVal;
        }

        public int InsertUnreadEmails
         (EMailDTO objemail,
         List<EMailAttechment> objatt

            )
        {
            int returnVal = 0;
            int varEmailID = 0;
            try
            {

                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Auto_Email_Receiver";
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SenderID", objemail.SenderID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Subject", objemail.Subject);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Body", objemail.Body);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Body_HTML", objemail.Body_HTML);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BodyFileName", objemail.BodyFileName);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@HasAttechments", objemail.HasAttechments);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FolderPath", objemail.FolderPath);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedBy", objemail.CreatedBy);

                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FromID", objemail.FromID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FromName", objemail.FromName);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ToID", objemail.ToID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ToName", objemail.ToName);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CCID", objemail.CCID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CCName", objemail.CCName);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SentOn", objemail.SentOn);

                if (SQL_MyCommand_Detail_Information.Connection.State == System.Data.ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }
                SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@EmailID", SqlDbType.Int, 15));
                SQL_MyCommand_Detail_Information.Parameters["@EmailID"].Direction = ParameterDirection.Output;

                SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                varEmailID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@EmailID"].Value);

                if (objatt.Count > 0 && varEmailID > 0)
                {
                    InsertAttachement(varEmailID, objatt, SQL_MyCommand_Detail_Information.Connection);
                }

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }

            return returnVal;
        }
        public DataSet GetHostDetails
       (

          )
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_OU_EmailSetup";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == System.Data.ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(returnDataSet);


            }
            catch
            {

            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == System.Data.ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }

            }

            return returnDataSet;
        }
        //Grid New Code

        void Create_PivotTable_EPP(DataTable dt, string CompleteFileName)
        {
            try
            {


                FileInfo newFile = new FileInfo(CompleteFileName);
                ExcelPackage pkg = new ExcelPackage(newFile);

                ////Create worksheet - HAVE TO DELETE PREVIOUS EXCEL SHEET IN FOLDER IF ERRORS
                ExcelWorksheet worksheet = pkg.Workbook.Worksheets["NewJobEntries"];

                //<<Job Entries New
                DataTable dt_New = new DataTable();
                DataTable dt_Redo = new DataTable();
                DataTable dt_Correction = new DataTable();
                ExcelWorksheet worksheet_New = pkg.Workbook.Worksheets.Add("New");

                DataView dv_New = new DataView(dt, "[Job Type] = 'New Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Redo = new DataView(dt, "[Job Type] = 'Redo Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Correction = new DataView(dt, "[Job Type] = 'Correction Job'", "", DataViewRowState.OriginalRows);

                dt_New = dv_New.ToTable();
                dt_Redo = dv_Redo.ToTable();
                dt_Correction = dv_Correction.ToTable();
                worksheet_New.Cells["A101"].LoadFromDataTable(dt_New, true, OfficeOpenXml.Table.TableStyles.Custom); //add datatable values t
                worksheet_New.View.FreezePanes(3, 2);
                var pivotTable_New = worksheet_New.PivotTables.Add(worksheet_New.Cells["A1"], worksheet_New.Cells["A101:P1501"], "PivotSheet");

                pivotTable_New.ShowHeaders = true;
                pivotTable_New.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_New.FirstDataCol = 7; // first col of data Category
                pivotTable_New.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Category"]);
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Group"]);

                // Column Labels
                pivotTable_New.ColumnFields.Add(pivotTable_New.Fields["OU"]);
                //Values
                pivotTable_New.DataFields.Add(pivotTable_New.Fields["Unit"]).Field.SubtotalTop = true;


                pivotTable_New.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Redo

                ExcelWorksheet worksheet_Redo = pkg.Workbook.Worksheets.Add("Redo");
                worksheet_Redo.Cells["A101"].LoadFromDataTable(dt_Redo, true); //add datatable values t
                worksheet_Redo.View.FreezePanes(3, 2);
                var pivotTable_Redo = worksheet_Redo.PivotTables.Add(worksheet_Redo.Cells["A1"], worksheet_Redo.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Redo.ShowHeaders = true;
                pivotTable_Redo.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Redo.FirstDataCol = 7; // first col of data Category
                pivotTable_Redo.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Category"]);
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Group"]);
                // Column Labels
                pivotTable_Redo.ColumnFields.Add(pivotTable_Redo.Fields["OU"]);
                //Values
                pivotTable_Redo.DataFields.Add(pivotTable_Redo.Fields["Unit"]);


                pivotTable_Redo.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Correction

                ExcelWorksheet worksheet_Correction = pkg.Workbook.Worksheets.Add("Correction");
                worksheet_Correction.Cells["A101"].LoadFromDataTable(dt_Correction, true); //add datatable values t
                worksheet_Correction.View.FreezePanes(3, 2);
                var pivotTable_Correction = worksheet_Correction.PivotTables.Add(worksheet_Correction.Cells["A1"], worksheet_Correction.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Correction.ShowHeaders = true;
                pivotTable_Correction.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Correction.FirstDataCol = 7; // first col of data Category
                pivotTable_Correction.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Category"]);
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Group"]);
                // Column Labels
                pivotTable_Correction.ColumnFields.Add(pivotTable_Correction.Fields["OU"]);
                //Values
                pivotTable_Correction.DataFields.Add(pivotTable_Correction.Fields["Unit"]);


                pivotTable_Correction.DataOnRows = false;

                //>>>>>>>>>>>>>>>
                ////Save File
                pkg.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //Added by sudhir 
        void Create_PivotTable_EPP_ForSingle(DataTable dt, string CompleteFileName)
        {
            try
            {


                FileInfo newFile = new FileInfo(CompleteFileName);
                ExcelPackage pkg = new ExcelPackage(newFile);

                ////Create worksheet - HAVE TO DELETE PREVIOUS EXCEL SHEET IN FOLDER IF ERRORS
                ExcelWorksheet worksheet = pkg.Workbook.Worksheets["SingleJobEntries"];

                //<<Job Entries New
                DataTable dt_New = new DataTable();
                DataTable dt_Redo = new DataTable();
                DataTable dt_Correction = new DataTable();
                ExcelWorksheet worksheet_New = pkg.Workbook.Worksheets.Add("New");

                DataView dv_New = new DataView(dt, "[Job Type] = 'New Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Redo = new DataView(dt, "[Job Type] = 'Redo Job'", "", DataViewRowState.OriginalRows);
                DataView dv_Correction = new DataView(dt, "[Job Type] = 'Correction Job'", "", DataViewRowState.OriginalRows);

                dt_New = dv_New.ToTable();
                dt_Redo = dv_Redo.ToTable();
                dt_Correction = dv_Correction.ToTable();
                worksheet_New.Cells["A101"].LoadFromDataTable(dt_New, true, OfficeOpenXml.Table.TableStyles.Custom); //add datatable values t
                worksheet_New.View.FreezePanes(3, 2);
                var pivotTable_New = worksheet_New.PivotTables.Add(worksheet_New.Cells["A1"], worksheet_New.Cells["A101:P1501"], "PivotSheet");

                pivotTable_New.ShowHeaders = true;
                pivotTable_New.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_New.FirstDataCol = 7; // first col of data Category
                pivotTable_New.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Category"]);
                pivotTable_New.RowFields.Add(pivotTable_New.Fields["Group"]);

                // Column Labels
                pivotTable_New.ColumnFields.Add(pivotTable_New.Fields["OU"]);
                //Values
                pivotTable_New.DataFields.Add(pivotTable_New.Fields["Unit"]).Field.SubtotalTop = true;


                pivotTable_New.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Redo

                ExcelWorksheet worksheet_Redo = pkg.Workbook.Worksheets.Add("Redo");
                worksheet_Redo.Cells["A101"].LoadFromDataTable(dt_Redo, true); //add datatable values t
                worksheet_Redo.View.FreezePanes(3, 2);
                var pivotTable_Redo = worksheet_Redo.PivotTables.Add(worksheet_Redo.Cells["A1"], worksheet_Redo.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Redo.ShowHeaders = true;
                pivotTable_Redo.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Redo.FirstDataCol = 7; // first col of data Category
                pivotTable_Redo.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Category"]);
                pivotTable_Redo.RowFields.Add(pivotTable_Redo.Fields["Group"]);
                // Column Labels
                pivotTable_Redo.ColumnFields.Add(pivotTable_Redo.Fields["OU"]);
                //Values
                pivotTable_Redo.DataFields.Add(pivotTable_Redo.Fields["Unit"]);


                pivotTable_Redo.DataOnRows = false;

                //>>>>>>>>>>>>>>>

                //<<Job Entries Correction

                ExcelWorksheet worksheet_Correction = pkg.Workbook.Worksheets.Add("Correction");
                worksheet_Correction.Cells["A101"].LoadFromDataTable(dt_Correction, true); //add datatable values t
                worksheet_Correction.View.FreezePanes(3, 2);
                var pivotTable_Correction = worksheet_Correction.PivotTables.Add(worksheet_Correction.Cells["A1"], worksheet_Correction.Cells["A101:P1501"], "PivotSheet");

                pivotTable_Correction.ShowHeaders = true;
                pivotTable_Correction.FirstHeaderRow = 7; // first row has headers Category
                pivotTable_Correction.FirstDataCol = 7; // first col of data Category
                pivotTable_Correction.FirstDataRow = 12; // first row of data OU

                ////Row Labels
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Category"]);
                pivotTable_Correction.RowFields.Add(pivotTable_Correction.Fields["Group"]);
                // Column Labels
                pivotTable_Correction.ColumnFields.Add(pivotTable_Correction.Fields["OU"]);
                //Values
                pivotTable_Correction.DataFields.Add(pivotTable_Correction.Fields["Unit"]);


                pivotTable_Correction.DataOnRows = false;

                //>>>>>>>>>>>>>>>
                ////Save File
                pkg.Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
