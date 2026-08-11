using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_CustomerAnalysis_New_Attempts
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
       //SqlTransaction SQL_MyTran;

        public DataSet Search_Attempt_Detail_Information(byte varTypeOfReportID, byte varHeaderTypeID, string varCustomerCode, string varMonth, string varYear)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_CustomerAnalysis_New_Attempts";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeOfReportID", varTypeOfReportID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HeaderTypeID", varHeaderTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCode", varCustomerCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);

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

        public int Save_Prospect_Attempt_Information
         (
           byte varTypeOfReportID,
           byte varHeaderTypeID,
           string varCustomerCode,
           string varMonth,
           string varYear,
           int varCreatedByID,
           DataSet SQL_MyDataSet_Detail_Information,
           string varHeaderName
         )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_delete_PP_CustomerAnalysis_New_Attempts";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand.Transaction = SQL_MyTran;

                    //    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@AttemptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]));


                    //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();

                    //}
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) != 0) &&
                    //    Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_update_PP_CustomerAnalysis_New_Attempts";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand.Transaction = SQL_MyTran;
                       
                    //    SQL_MyCommand.Parameters.AddWithValue("@AttemptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                    //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();
                    //}
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_CustomerAnalysis_New_Attempts";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TypeOfReportID", varTypeOfReportID);
                        SQL_MyCommand.Parameters.AddWithValue("@HeaderTypeID", varHeaderTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerCode", varCustomerCode);
                        SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                        SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@HeaderName", varHeaderName);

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
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }
        public DataSet Search_CustomerFollowUp_Detail_Information
           (
            int varCustomerID,
            DateTime varForm,
            DateTime varTo
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_CustomerFollowUp";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varForm);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varTo);
                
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
    }
}
