using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_MaterialManagement
{
    public class MM_TStockIssue
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;

        public int Insert
            (   short varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                short varTransactiontypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
		        string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                int varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTransactionnumberout
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();                
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TStockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactiontypeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Entrydate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationCode", varStorageLocationCode);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierCode", varSupplierCode);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Transactionnumberout", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@Transactionnumberout"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varTransactionnumberout = SQL_MyCommand.Parameters["@Transactionnumberout"].Value.ToString();

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTransactionnumberout = "";

            }
            catch
            {
                returnval = -1;
                varTransactionnumberout = "";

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

        public int Update
        (       int varStockIssueID,
                int varReferenceID,
                short varTransactiontypeID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                int varModifyByID
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TStockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactiontypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Entrydate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationCode", varStorageLocationCode);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierCode", varSupplierCode);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public int Delete
            (int varStockIssueID,
             int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TStockissue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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

        public DataSet Search
            (short varSoftwareSubComponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                short varTransactiontypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varRefDocSoftwareSubComponentID,
                string varRefDocNo,
                int varOrganizationUnitID,
                string varStorageLocationCode,
                string varSupplierCode,
                string varParticulars,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TStockissue";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactiontypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Entrydate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageLocationCode", varStorageLocationCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCode", varSupplierCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch 
            {

            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

    }
}
