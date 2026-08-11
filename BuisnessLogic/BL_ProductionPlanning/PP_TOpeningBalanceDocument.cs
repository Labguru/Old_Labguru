using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_ProductionPlanning
{
    public class PP_TOpeningBalanceDocument
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        //SqlTransaction SQL_MyTran;

        public DataSet Search_Detail_Information
            (byte varLanguageID,
               int varLoginUserID,
               int varReferenceID,
               short varSoftwareSubComponentID,
               int varModuleID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TOpeningBalanceDocument";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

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
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningBalanceDocumentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TOpeningBalanceDocument";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningBalanceDocumentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningBalanceDocumentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningBalanceDocumentID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMGroupDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TOpeningBalanceDocument";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyTransactiontypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyTransactiontypeID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceAmountLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmountLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningBalanceDocumentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TOpeningBalanceDocument";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningBalanceDocumentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningBalanceDocumentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyTransactiontypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyTransactiontypeID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceAmountLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmountLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
    }
}
