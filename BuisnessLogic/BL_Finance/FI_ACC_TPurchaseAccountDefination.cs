using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_MPurchaseAccountDefination
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Save_Detail_Information
             (

            short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varPurchaseTypeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_DetailInformation

            )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PurchaseTypeAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_ACC_MPurchaseType_AccountDefination";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeAccountDefinationID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PurchaseTypeAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeSoftwareSubComponentID", varPurchaseTypeID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PurchaseTypeAccountDefinationID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SupplierGroupAccountDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_ACC_MPurchaseType_AccountDefination";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeSoftwareSubComponentID", varPurchaseTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ChartOfAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PurchaseTypeAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_ACC_MPurchaseType_AccountDefination";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeAccountDefinationID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PurchaseTypeAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToString(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Delete
          (int varPurchaseTypeID,int varPurchaseTypeAccountDefinationID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_ACC_MPurchaseType_AccountDefination";
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeSoftwareSubComponentID", varPurchaseTypeID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeAccountDefinationID", varPurchaseTypeAccountDefinationID);

                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                SQL_MyCommand_DetailInformation.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnval;
        }

        public DataSet Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPurchaseTypeAccountDefinationID,
                int varPurchaseTypeID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MPurchaseType_AccountDefination";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseTypeAccountDefinationID", varPurchaseTypeAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseTypeSoftwareSubComponentID", varPurchaseTypeID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }
    }


}

