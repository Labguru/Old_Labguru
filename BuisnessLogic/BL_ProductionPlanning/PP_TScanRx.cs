using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_TScanRx
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;

        public int PP_TScanRx_Save_Detail_Information(
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                int varReceiveRowJobID,
                int varReferenceID,
                int varReceivingJobDetailID,
                int varModifyByID
           )
        {
            int returnVal = 0;
            try
            {
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightBookID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_Delete_PP_TWeightBook";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    //    SQL_MyCommand.Parameters.AddWithValue("@WeightBookID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightBookID"]));

                    //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();

                    //}
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightBookID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //{
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TScanRx";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReceiveRowJobID", varReceiveRowJobID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReceivingJobDetailID", varReceivingJobDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    //}

                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightBookID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_update_PP_TWeightBook";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    //    SQL_MyCommand.Parameters.AddWithValue("@WeightBookID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightBookID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Value", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyWeight"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                    //    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();
                    //}
                //}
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
                if (SQL_MyCommand != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }

        //public DataSet PP_TScanRx_Search(int varCustomerID, int varOfficeID, string varBarcodeNo, int varSituationID)
        //{
        //    DataSet returnDataSet = new DataSet();
        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TScanRx";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficeID", varOfficeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.Fill(returnDataSet);

        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return returnDataSet;
        //}


        public DataSet Search_PP_TScanRx
        (
           System.Web.SessionState.HttpSessionState Session,
           int varReceiveRowJobID,
           int varReferenceID,
           int varReceivingJobDetailID, 
           int varCustomerID,
           int varOfficeID,
           string varBarcodeNo,
           int varSituationID 
        )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TScanRx";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingRowJobID", varReceiveRowJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingJobDetailID", varReceivingJobDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficeID", varOfficeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

    }
}
