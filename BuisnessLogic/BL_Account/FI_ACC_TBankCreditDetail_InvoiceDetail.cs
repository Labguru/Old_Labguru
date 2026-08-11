using System;
using System.Data;
using System.Data.SqlClient;


namespace BL_Account
{
    public class FI_ACC_TBankCreditDetail_InvoiceDetail
    {
        //SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        //SqlTransaction SQL_MyTran;

        public DataSet Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                short varRefDocSoftwaresubcomponentID,
                string varRefDocNoFrom,
                string varRefDocNoTo,
                DateTime varRefDocDateFrom,
                DateTime varRefDocDateTo
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_tbankcreditdetail_invoicedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNoFrom", varRefDocNoFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNoTo", varRefDocNoTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDateFrom", varRefDocDateFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDateTo", varRefDocDateTo);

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



        public int Save_Detail_Information
            (
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCreditDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_tbankcreditdetail_invoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCreditDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_tbankcreditdetail_invoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCreditDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_tbankcreditdetail_invoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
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
            return returnVal;
        }


        public decimal Get_FI_acc_tbankcreditdetail_balanceamount(int varBankCreditDetailID)
        {
            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Get_FI_acc_tbankcreditdetail_balanceamount](" + varBankCreditDetailID + ")";
                return varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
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
}