using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Mail;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.ComponentModel;
using System.Configuration;

namespace BL_General
{
    public class EmailDTO
    {
        public string EmailTo { get; set; }
        public string EmailToName { get; set; }
        public string EmailFrom { get; set; }
        public string EmailFromName { get; set; }
        public string EmailCC { get; set; }
        public string EmailBCC { get; set; }
        public string Subject { get; set; }
        public string MessageBody { get; set; }
        public string SmtpServer { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderName { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }


        public int Status { get; set; }
        public Int64 EmailTransactionID { get; set; }
        public NetworkCredential smtpCredentials { get; set; }
        public bool SentStatus { get; set; }
        public string SentStatusMessage { get; set; }
        public List<Attachment> Attachments { get; set; }
        public bool IsBodyHtml { get; set; }
    }

    public class EmailComponent
    {
        public bool SendEmail(EmailDTO emailDTO, out string varErrorMsg)
        {
            varErrorMsg = "";
            try
            {
                //temporary..
                //return true;

                MailMessage Message = new MailMessage();
                Message.IsBodyHtml = emailDTO.IsBodyHtml;

                //string[] varEmailID = emailDTO.EmailTo.Split(',');
                //if (varEmailID.Length > 0)
                //{
                //    Message.To.Add(new MailAddress(varEmailID[0]));

                //    for (int i = 1; i < varEmailID.Length; i++)
                //    {
                //        Message.CC.Add(new MailAddress(varEmailID[i]));
                //    }
                //}

                if (string.IsNullOrEmpty(emailDTO.EmailToName))
                    Message.To.Add(new MailAddress(emailDTO.EmailTo));
                else
                    Message.To.Add(new MailAddress(emailDTO.EmailTo, emailDTO.EmailToName));

                if (string.IsNullOrEmpty(emailDTO.EmailFromName))
                    Message.From = (new MailAddress(emailDTO.EmailFrom));
                else
                    Message.From = (new MailAddress(emailDTO.EmailFrom, emailDTO.EmailFromName));

                //if (!string.IsNullOrEmpty(emailDTO.EmailCC))
                //    Message.CC.Add(new MailAddress(emailDTO.EmailCC));

                string[] varEmailID = emailDTO.EmailCC.Split(',');

                if (varEmailID[0] != "" && varEmailID.Length > 0 )
                {                   
                    for (int i = 0; i < varEmailID.Length; i++)
                    {
                        Message.CC.Add(new MailAddress(varEmailID[i]));
                    }
                }
                //if (!string.IsNullOrEmpty(emailDTO.EmailBCC))
                //    Message.Bcc.Add(new MailAddress(emailDTO.EmailBCC));

                string[] EmailBCC = emailDTO.EmailBCC.Split(',');

                if (EmailBCC[0] != "" && EmailBCC.Length > 0)
                {
                    for (int i = 0; i < EmailBCC.Length; i++)
                    {
                        Message.Bcc.Add(new MailAddress(EmailBCC[i]));
                    }
                }             
                
                Message.Subject = emailDTO.Subject;
                Message.Body = emailDTO.MessageBody;

                if (emailDTO.Attachments != null && emailDTO.Attachments.Count > 0)
                {
                    foreach (Attachment _attach in emailDTO.Attachments)
                        Message.Attachments.Add(_attach);
                }


                /* Hard coded for testing*/
                string EmailAuthenticationRequired = "1";
                try
                {
                    EmailAuthenticationRequired = System.Configuration.ConfigurationSettings.AppSettings["EmailAuthenticationRequired"].ToString();
                }
                catch 
                {
                    EmailAuthenticationRequired = "1";
                }


                SmtpClient sc = new SmtpClient();
                if (EmailAuthenticationRequired == "1")
                {
                    //if (string.IsNullOrEmpty(emailDTO.SmtpServer))
                    //{
                    //    emailDTO.SmtpServer = System.Configuration.ConfigurationSettings.AppSettings["EmailSMTPServer"].ToString();
                    //    emailDTO.UserName = System.Configuration.ConfigurationSettings.AppSettings["EmailUserName"].ToString();
                    //    emailDTO.Password = System.Configuration.ConfigurationSettings.AppSettings["EmailPassword"].ToString();
                    //}
                    sc.Host = emailDTO.SmtpServer;
                    sc.Port = Convert.ToInt32(emailDTO.Port);

                    NetworkCredential nc = new NetworkCredential(emailDTO.UserName, emailDTO.Password);
                    sc.UseDefaultCredentials = false;
                    sc.Credentials = nc;
                }

                sc.EnableSsl = true;
                sc.Send(Message);

                return true;
            }
            catch (Exception ex)
            {
                varErrorMsg = ex.Message;
                return false;

            }

        }
    }
}
