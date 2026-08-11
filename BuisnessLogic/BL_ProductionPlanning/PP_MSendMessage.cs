using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.IO;

namespace BL_ProductionPlanning
{
    public class PP_MSendMessage
    {
        //SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
       // SqlTransaction SQL_MyTran;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Customer
            (
                int varCustomerAreaID,
                int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Message";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch 
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Customer_Attribute_Email
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                DataSet SQL_MyDataSet,
                string varSubject,
                string varBody
            )
        {
            DataSet returnDataSet;
            SqlDataAdapter returnDataAdapter;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult1;
                for (int i = 0; i < SQL_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    SearchResult = BL_Common.Form_Common_Method.Send_Message_Attributes(varSoftwareSubComponentID,
                        Convert.ToInt32(SQL_MyDataSet.Tables[0].Rows[i]["CustomerID"]), 0, false, out returnDataSet, out returnDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        for (int j = 0; j < returnDataSet.Tables[0].Rows.Count; j++)
                        {
                            if (Convert.ToBoolean(returnDataSet.Tables[0].Rows[j]["ForEmail"]) == true)
                            {
                                SearchResult1 = BL_Common.Form_Common_Method.Send_Mail(varSubject, varBody, objLogin_Information.CompanyEmailAddress, objLogin_Information.CompanyEmailPassword,
                                    Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]));
                            }
                        }
                    }
                    else
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                returnDataSet = null;
                returnDataAdapter = null;
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Customer_Attribute_SMS
            (
                short varSoftwareSubComponentID,
                DataSet SQL_MyDataSet,
                string varSMS
            )
        {
            DataSet returnDataSet;
            SqlDataAdapter returnDataAdapter;
            try
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                for (int i = 0; i < SQL_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    SearchResult = BL_Common.Form_Common_Method.Send_Message_Attributes(varSoftwareSubComponentID,
                        Convert.ToInt32(SQL_MyDataSet.Tables[0].Rows[i]["CustomerID"]), 0, true, out returnDataSet, out returnDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        for (int j = 0; j < returnDataSet.Tables[0].Rows.Count; j++)
                        {

                            //string value1 = "COM1";
                            //BL_Common.SMSCOMMS SMSEngine = new BL_Common.SMSCOMMS(ref value1);
                            //SMSEngine.Open();
                            //SMSEngine.SendSMS(Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]), varSMS);
                            //SMSEngine.Close();
                            if (Convert.ToBoolean(returnDataSet.Tables[0].Rows[j]["ForSMS"]) == true)
                            {
                                try
                                {

                                    string varUristring = "http://www.unicel.in/SendSMS/sendmsg.php?uname=" + BL_Common.Common.Const_Unicel_UserName + "&pass=" + BL_Common.Common.Const_Unicel_PassWord + "&send=Unicel&dest=" + Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]) + "&msg=" + varSMS + "&prty=3&vp=30";
                                    Uri varUri = new Uri(varUristring);
                                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(varUri);

                                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                                    // Assign the response version to the String variable. 
                                    String ver = response.ProtocolVersion.ToString();
                                    /* Create and assign the response stream to the StreamReader variable.*/
                                    StreamReader reader = new StreamReader(response.GetResponseStream());

                                    reader.Close();
                                    response.Close();
                                }
                                catch
                                {
                                    string ERR = "SMS SENDING FAILED";
                                }
                            }
                        }
                    }
                    else
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch  
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                returnDataSet = null;
                returnDataAdapter = null;
            }
        }
    }
}
