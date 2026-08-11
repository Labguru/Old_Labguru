using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace CommunicationServiceScheduler
{
    public partial class PP : Form
    {
        const string Connection = "Data Source=DEMOVMWARE;Initial Catalog=PP;User ID=labguru;Password=labguru";
        public PP()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string SMSPageUrl = System.Configuration.ConfigurationSettings.AppSettings["SMSPageUrl1"];
            CallPPSMSService(SMSPageUrl);
            MessageBox.Show("SMS sent successfully.");
        }

        public bool CallPPSMSService(string SMSPageUrl)
        {
            try
            {
                List<SMSTransationDTO> smsTransactionsList = Get_SMSTransactions();
                if (smsTransactionsList != null && smsTransactionsList.Count > 0)
                {
                    int i = 1;
                    progressBar1.Maximum = smsTransactionsList.Count;
                    string varErr = "";
                    foreach (var item in smsTransactionsList)
                    {
                        try
                        {
                            progressBar1.Value = i;
                            // SMS = HttpUtility.UrlEncode(item.MessageText);​
                            string retString = CallAPIUrl(SMSPageUrl, Convert.ToString(item.MobileNo), HttpUtility.UrlEncode(item.Message), 55, out varErr);
                             
                            item.Error = retString;
                            if (varErr == "")
                            {
                                item.Status = true;
                                //item.SentStatusMessage = "SMS Sent Successfully.";
                            }
                            else
                            {
                                item.Status = false;
                            }
                            Update_SMSTransaction(item);
                            // return true;
                        }
                        catch (Exception ex)
                        {
                            item.Error = ex.Message;
                            Update_SMSTransaction(item);
                            // return false;
                        }
                        i++;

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

        public List<SMSTransationDTO> Get_SMSTransactions()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_SMSTransaction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(Connection);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", commonDisplayDTO.SituationID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ID", commonDisplayDTO.ID);

                SQL_MyDataAdapter.Fill(returnDataSet);
                DataTable dtTable = new DataTable();
                if (returnDataSet != null)
                    dtTable = returnDataSet.Tables[0];
                List<SMSTransationDTO> SMSTransationDTOList = dtTable.DataTableToList<SMSTransationDTO>();

                return SMSTransationDTOList;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public bool Update_SMSTransaction(SMSTransationDTO smsTransactionDTO)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_SMSTransaction";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Connection = new SqlConnection(Connection);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@SMSID", smsTransactionDTO.SMSID);
                SQL_MyCommand.Parameters.AddWithValue("@Status", smsTransactionDTO.Status);
                SQL_MyCommand.Parameters.AddWithValue("@Error", smsTransactionDTO.Error);

                SQL_MyCommand.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }

    }
    public class SMSTransationDTO
    {

        //sanjay jj

        public int SMSID { get; set; }
        public string MobileNo { get; set; }
        public string Message { get; set; }
        public bool Status { get; set; }
        public string Error { get; set; }


    }



}
