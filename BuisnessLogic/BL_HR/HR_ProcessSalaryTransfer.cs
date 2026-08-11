using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_ProcessSalaryTransfer
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;

        public DataSet Get_TProcessSalaryTransfer(DateTime varTransferDate, int varProcessEmployeePaymentReceiptID, int varReferenceID,
                                                string varRemark, int varCreatedbyID, int varSituationID, int varLoginLanguageID, string vatMonth, int varYear)

        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Process_PM_acc_TProcessSalaryTransfer";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransferDate", varTransferDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remarks", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", vatMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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


        public int Save_TProcessSalaryTransfer
         (
             System.Web.SessionState.HttpSessionState Session,
             DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptID"]) != 0)
                        && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualTransfer"]) == false
                         && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_Process_PM_acc_TProcessSalaryTransfer";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@TransferDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransferDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", Convert.ToInt32(objLogin_Information.LoginUserID));
                        SQL_MyCommand.Parameters.AddWithValue("@SituationID", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToInt32(objLogin_Information.LoginLanguageID));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", "");
                        SQL_MyCommand.Parameters.AddWithValue("@Year", 0);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                }


            }

            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }



        public DataSet Get_TProcessIncentiveTransfer(DateTime varTransferDate, int varProcessEmployeePaymentReceiptID, int varReferenceID,
                                                string varRemark, int varCreatedbyID, int varSituationID, int varLoginLanguageID, string vatMonth, int varYear,
                                                int ParenttypeID, int IncentivetypeID, DateTime Fromdate, DateTime Todate)

        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Process_HR_TEmployeeIncentive_Payment";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransferDate", varTransferDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remarks", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", vatMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeParentID", ParenttypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeID", IncentivetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Fromdate", Fromdate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Todate", Todate);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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

        public int Save_TProcessIncentiveTransfer
         (
             System.Web.SessionState.HttpSessionState Session,
             DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncentivePaymentID"]) != 0)
                        && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualTransfer"]) == false
                         && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_Process_HR_TEmployeeIncentive_Payment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@TransferDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TransferDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeIncentivePaymentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", Convert.ToInt32(objLogin_Information.LoginUserID));
                        SQL_MyCommand.Parameters.AddWithValue("@SituationID", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToInt32(objLogin_Information.LoginLanguageID));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", "");
                        SQL_MyCommand.Parameters.AddWithValue("@Year", 0);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                }


            }

            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }
    }
}
