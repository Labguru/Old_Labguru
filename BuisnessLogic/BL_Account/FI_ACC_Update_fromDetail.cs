//AdDeD BY vIvEK
using System;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_ACC_Update_fromDetail
    {

        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;
        //SqlCommand SQL_MyCommand_DetailInformation;

        public DataSet Search_Detail_Information
           (
                int varPageID,
                DateTime varStartDate,
                DateTime varEndDate,
                int varOUID,
                int varLoginCompanyID
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_Pending_FormDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PageID", varPageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varLoginCompanyID);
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
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        public DataSet Update_Detail_Information
          (
                int varPageID,
                string varTransactionNumber,
                int varReferenceID,
                DateTime varFormIssueDate,
                string varFormSerialNo
               )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Update_FI_ACC_Pending_FormDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PageID", varPageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormIssueDate", varFormIssueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormSerialNo", varFormSerialNo);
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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

    }
}
