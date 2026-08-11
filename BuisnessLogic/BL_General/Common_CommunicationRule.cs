using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics;
using System.Net.Mail;

namespace BL_General
{
    public class Common_CommunicationRule
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code       

        public DataSet Search_Detail_Information
            (short varSoftwareSubComponentID,
                int varModuleID,
                byte varLoginLanguageID,
                int varLoginCompanyID,
                int varLoginOrganisationUnitID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_CommunicationRule";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganisationUnitID", varLoginOrganisationUnitID);


                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {
                returnDataSet = null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }
        //Grid New Code

        public int SaveDetailInformation
            (short varSoftwareSubComponentID,
                int varModuleID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
               )
        {
            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    ////$$$ Check case for delete //Commented by Vikash- We will insert and update the table
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Common_CommunicationRule";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SituationID", new Guid(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SituationID"].ToString()));

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for insert and update 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true))// && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Common_CommunicationRule";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsSMSEnabled", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSMSEnabled"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsEmailEnabled", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsEmailEnabled"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SituationID", new Guid(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SituationID"].ToString()));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifiedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsSMSNotificationEnabled", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsSMSNotificationEnabled"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RespondInTime", (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RespondInTime"]) != DateTime.MinValue) ? Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RespondInTime"]) : (object)DBNull.Value);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ContactSource", (byte)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ContactSource"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmailSource", (byte)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailSource"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsWhatsappEnabled", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsWhatsappEnabled"]).ToString());


                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                }
                SQL_MyCommand_Detail_Information.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }

            return returnVal;
        }
        //Grid New Code

        public bool Check_Communication_Rule_Exists(short varSoftwareSubComponentID, int varModuleID, int varCompanyID, int varExcludeModuleID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Common_AvailabilityRule_Exists](" + varSoftwareSubComponentID + "," + varModuleID + "," + varCompanyID + "," + varExcludeModuleID + ")";


                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }

        public bool SendSMS(string SMSPageUrl)
        {
            try
            {
                List<BL_Common.SMSTransationDTO> smsTransactionsList = new BL_Common.Form_Common_Method().Get_SMSTransactions(new BL_Common.SMSTransationDTO());
                if (smsTransactionsList != null && smsTransactionsList.Count > 0)
                {
                    string varErr = "";
                    foreach (var item in smsTransactionsList)
                    {
                        try
                        {
                            string retString = "";
                            if (item.isKarixService == false)
                            {
                                retString = CallAPIUrl(SMSPageUrl, item.MobileNumber, HttpUtility.UrlEncode(item.MessageText), item.OrganisationUnitID, out varErr);
                            }
                            else

                            {
                                retString = CallKarixSMSAPIUrl(item.fullAPIURL, out varErr);

                            }
                            item.SentOn = DateTime.Now;
                            item.SentStatusMessage = retString;
                            if (varErr == "")
                            {
                                item.SentStatus = true;
                                //item.SentStatusMessage = "SMS Sent Successfully.";
                            }
                            else
                            {
                                item.SentStatus = false;
                            }
                            BL_Common.Form_Common_Method.Update_SMSTransaction(item);
                            // return true;
                        }
                        catch (Exception ex)
                        {
                            item.SentStatusMessage = ex.Message;
                            item.SentOn = DateTime.Now;
                            BL_Common.Form_Common_Method.Update_SMSTransaction(item);
                            // return false;
                        }

                    }
                    return true;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string CallAPIUrl(string SMSPageUrl, string mobileno, string message, int OUnit, out string Err)
        {
            string ResponseString = "SUCCESS";
            string varSingleMobileNo = "0";

            Err = "";
            if (mobileno == "0")
            {
                return ResponseString;
            }

            for (int i = 0; i < mobileno.Split(',').Length; i++)
            {
                varSingleMobileNo = mobileno.Split(',')[i];
                if (varSingleMobileNo != "")
                {
                    //mobileno = "8655365375";//Hard coded Value, Not to send SMS to others nos. Test Code - Remove this after test.
                    if (!varSingleMobileNo.StartsWith("91") || varSingleMobileNo.Length < 12)
                    {
                        varSingleMobileNo = "91" + varSingleMobileNo;
                    }
                    string UrltoCall = String.Format(SMSPageUrl, varSingleMobileNo, message, OUnit);//String.Format("http://localhost:2563/SMSGateway.aspx?Mobile={0}&Message={1}", mobileno, message);
                    System.Net.HttpWebRequest httpreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(UrltoCall);
                    try
                    {
                        System.Net.HttpWebResponse httpres = (System.Net.HttpWebResponse)httpreq.GetResponse();
                        System.IO.StreamReader sr = new System.IO.StreamReader(httpres.GetResponseStream());
                        ResponseString = sr.ReadToEnd();
                        ResponseString = ResponseString.Substring(0, ResponseString.IndexOf("\r\n\r\n"));
                        sr.Close();
                    }
                    catch (Exception ex)
                    {
                        ResponseString = ex.Message;
                        Err = ex.Message;
                    }
                }
            }
            return ResponseString;


        }

        public string CallKarixSMSAPIUrl(string SMSURL, out string Err)
        {
            string ResponseString = "SUCCESS";

            Err = "";

            string UrltoCall = String.Format(SMSURL);
            System.Net.HttpWebRequest httpreq = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(UrltoCall);
            try
            {
                System.Net.HttpWebResponse httpres = (System.Net.HttpWebResponse)httpreq.GetResponse();
                System.IO.StreamReader sr = new System.IO.StreamReader(httpres.GetResponseStream());
                ResponseString = sr.ReadToEnd();
              //  ResponseString = ResponseString.Substring(0, ResponseString.IndexOf("\r\n\r\n"));
                sr.Close();
            }
            catch (Exception ex)
            {
                ResponseString = ex.Message;
                Err = ex.Message;
            }

            return ResponseString;


        }

        //Grid New Code

        public bool SendEmail()
        {
            //Stream myFile = File.Create(@"C:\\inetpub\wwwroot\ErrorLog\Error.log");
            //TextWriterTraceListener myTextListener = new
            //TextWriterTraceListener(myFile);
            //Trace.Listeners.Add(myTextListener);

            //// Write output to the file.
            //Trace.WriteLine("Start !");



            try
            {
                List<BL_Common.EmailTransactionDTO> emailTransactionsList = new BL_Common.Form_Common_Method().Get_EmailTransactions(new BL_Common.EmailTransactionDTO());
                if (emailTransactionsList != null && emailTransactionsList.Count > 0)
                {
                    foreach (var item in emailTransactionsList)
                    {
                        try
                        {
                            EmailDTO emailDTO = new EmailDTO();
                            emailDTO.EmailTo = item.EmailTo;
                            emailDTO.EmailToName = item.EmailToName;
                            emailDTO.EmailCC = item.EmailCC;
                            emailDTO.EmailBCC = item.EmailBcc;
                            emailDTO.EmailFrom = item.EmailFrom;
                            emailDTO.EmailFromName = item.EmailFromName;
                            emailDTO.Subject = item.Subject;
                            emailDTO.MessageBody = item.MessageText;
                            emailDTO.Status = item.Status;
                            emailDTO.SentStatus = false;
                            emailDTO.IsBodyHtml = true;

                            emailDTO.UserName = item.UserName;
                            emailDTO.Password = item.Password;
                            emailDTO.SenderName = item.SenderName;
                            emailDTO.Host = item.Host;
                            emailDTO.Port = item.Port;
                            emailDTO.SmtpServer = item.Host;

                            if (item.EmailAttachmentsID != null && item.EmailAttachmentsID != Guid.Empty)
                            {
                                emailDTO.Attachments = new List<System.Net.Mail.Attachment>();
                                List<BL_Common.Document_FilesDTO> attachedDocList = new List<BL_Common.Document_FilesDTO>();
                                attachedDocList = new BL_Common.Form_Common_Method().GetAllAttachedDocuments(item.TransactionNumber, item.EmailAttachmentsID);

                                DataSet Ds;
                                Ds = new BL_Common.Form_Common_Method().SelectServerFolderPath();
                                string AzurePath = "";

                                if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                                {
                                    AzurePath = Ds.Tables[0].Rows[0]["AzurePath"].ToString();
                                }

                                if (attachedDocList != null && attachedDocList.Count > 0)
                                {
                                    foreach (var attachment in attachedDocList)
                                    {
                                        try
                                        {
                                            if (!attachment.PhysicalFilePath.Contains(AzurePath))
                                            {
                                                System.Net.Mail.Attachment _attachmenttoSend = null;
                                                string FullFileName = attachment.PhysicalFilePath + attachment.FileName + "." + attachment.FileType;
                                                _attachmenttoSend = new System.Net.Mail.Attachment(FullFileName);
                                                _attachmenttoSend.Name = attachment.FileName + "." + attachment.FileType;
                                                emailDTO.Attachments.Add(_attachmenttoSend);
                                            }
                                            else if (new BL_Common.AzureStorage().URLExists(attachment.PhysicalFilePath + attachment.FileName + "." + attachment.FileType))
                                            {
                                                byte[] thumbnail = new BL_Common.AzureStorage().GetBytesFromFilePath(attachment.PhysicalFilePath + attachment.FileName + "." + attachment.FileType);
                                                Attachment att = new Attachment(new MemoryStream(thumbnail), attachment.FileName + "." + attachment.FileType, System.Net.Mime.MediaTypeNames.Application.Octet);
                                                emailDTO.Attachments.Add(att);
                                            }
                                        }
                                        catch (Exception)
                                        {

                                        }
                                    }
                                }
                            }
                            string varErrorMsg;
                            bool sentStatus = new EmailComponent().SendEmail(emailDTO, out varErrorMsg);
                            item.SentOn = DateTime.Now;
                            if (sentStatus)
                            {
                                item.Status = 1;//Sent     
                                item.ErrorMsg = "Email Sent Successfully.";
                            }
                            else
                            {
                                item.ErrorMsg = varErrorMsg;
                            }
                            BL_Common.Form_Common_Method.Update_EmailTransaction(item);

                            // Trace.WriteLine("Email Sent Successfully.");
                        }
                        catch (Exception ex)
                        {
                            item.ErrorMsg = ex.Message;
                            item.SentOn = DateTime.Now;
                            BL_Common.Form_Common_Method.Update_EmailTransaction(item);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                BL_Common.EmailTransactionDTO emailTransactionsList1 = new BL_Common.EmailTransactionDTO();

                emailTransactionsList1.ErrorMsg = ex.Message;
                emailTransactionsList1.SentOn = DateTime.Now;
                BL_Common.Form_Common_Method.Update_EmailTransaction(emailTransactionsList1);
                // Trace.WriteLine(ex.Message);

                return false;
            }
            finally
            {
                // Flush the output.
                // Trace.Flush();
            }
        }



    }
}
