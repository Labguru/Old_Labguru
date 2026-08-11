using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Finance
{
    public class FI_ACC_MExchangeRate
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        //public int Insert
        //    (   
        //        System.Web.SessionState.HttpSessionState Session,
        //        DateTime varAsOnDate,
        //        DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    int returnval = 0;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();            
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandText = "usp_insert_FI_acc_mexchangerate";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate);
        //        SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
        //        SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["FromCurrency"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ToCurrency"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ExchangeRate"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@TolerencePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TolerencePercentage"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@TolerenceLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TolerenceLimit"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyCommand.ExecuteNonQuery();

        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;

        //    }
        //    catch
        //    {
        //        returnval = -1;

        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return returnval;
        //}

        //public int Update
        //   (
        //        System.Web.SessionState.HttpSessionState Session,
        //        DateTime varAsOnDate,                
        //        DataSet SQL_MyDataSet_Detail_Information
        //    )
        //{
        //    int returnVal = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandText = "usp_update_FI_acc_mexchangerate";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
        //        SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["FromCurrency"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ToCurrency"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ExchangeRate"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@TolerencePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TolerencePercentage"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@TolerenceLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["TolerenceLimit"]));
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyCommand.ExecuteNonQuery();
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return returnVal;
        //}

        public int Delete
            (
                DateTime varAsOnDate,
                int varFromCurrency,
                int varToCurrency

            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();

                SQL_MyCommand.CommandText = "usp_delete_FI_acc_mexchangerate";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", varFromCurrency);
                SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", varToCurrency);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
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


        //  for Insert, Update, and Delete Record 
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                DateTime varAsOnDate,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_delete_FI_acc_mexchangerate";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AsOnDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AsOnDate"]));

                        }

                        SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromCurrency"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToCurrency"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AsOnDate"]) == true
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_FI_acc_mexchangerate";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate);
                        SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                        SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromCurrency"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToCurrency"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TolerencePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TolerencePercentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TolerenceLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TolerenceLimit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AsOnDate"]) == false
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_FI_acc_mexchangerate";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;



                        SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                        SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromCurrency"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToCurrency"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TolerencePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TolerencePercentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TolerenceLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TolerenceLimit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                DateTime varAsOnDate,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mexchangerate";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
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
                objLogin_Information = null;
            }

        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                (
                    System.Web.SessionState.HttpSessionState Session,
                    DateTime varAsOnDate,
                    int varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mexchangerate_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MExchangeRate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID",varSituationID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }


        public DateTime Check_Get_ExchangeRate_AsOnDate_Latest(System.Web.SessionState.HttpSessionState Session)
        {

            DateTime varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_ExchangeRate_AsOnDate_Latest]()";

                return varRetValue = Convert.ToDateTime(SQL_MyCommand.ExecuteScalar() == DBNull.Value ? objLogin_Information.NullDate : SQL_MyCommand.ExecuteScalar());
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

        public int Get_ExchangeRateDetail
           (
            System.Web.SessionState.HttpSessionState Session,
            DateTime varTransactionDate,
            byte varFromCurrency,
            out decimal varExchangeRate,
            out decimal varTolerencePercentage,
            out decimal varTolerenceLimit
            )
        {
            int returnval = 0;
            SqlCommand SQL_MyCommand = new SqlCommand();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Get_ExchangeRateDetail";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@FromCurrency", varFromCurrency);
                SQL_MyCommand.Parameters.AddWithValue("@ToCurrency", objLogin_Information.LocalCurrencyID);

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ExchangeRate", SqlDbType.Decimal, 6));
                SQL_MyCommand.Parameters["@ExchangeRate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@TolerencePercentage", SqlDbType.Decimal, 4));
                SQL_MyCommand.Parameters["@TolerencePercentage"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@TolerenceLimit", SqlDbType.Decimal, 4));
                SQL_MyCommand.Parameters["@TolerenceLimit"].Direction = ParameterDirection.Output;
                //Output Parameter

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varExchangeRate = Convert.ToDecimal(SQL_MyCommand.Parameters["@ExchangeRate"].Value);
                varTolerencePercentage = Convert.ToDecimal(SQL_MyCommand.Parameters["@TolerencePercentage"].Value);
                varTolerenceLimit = Convert.ToDecimal(SQL_MyCommand.Parameters["@TolerenceLimit"].Value);

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varExchangeRate = 0;
                varTolerencePercentage = 0;
                varTolerenceLimit = 0;
            }
            catch
            {
                returnval = -1;
                varExchangeRate = 0;
                varTolerencePercentage = 0;
                varTolerenceLimit = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ExchangeRate_Currency_QuickSearch
          (
            System.Web.SessionState.HttpSessionState Session,
            int varCurrencyID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_common_currency";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

    }
}
