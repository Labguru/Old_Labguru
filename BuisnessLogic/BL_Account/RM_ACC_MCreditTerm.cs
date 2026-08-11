//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class RM_ACC_MCreditTerm
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_Detail_Information;//New Code
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        const byte pconstDataSet_Table_CreditTerm = 0;
        const byte pconstDataSet_Table_User_CreditTermDetail = 1;

        public int Insert
            (
            System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                byte varCurrencyID,
                byte varCreditTypeID,
                bool varAutoNumberingSystem,
                out string varCreditTermCode,
                out int varCreditTermID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, 0,0,varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_rm_acc_mcreditterm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreditLimit", varCreditLimit);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditTypeID", varCreditTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutoNumberingSystem", varAutoNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CreditTermCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CreditTermCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CreditTermID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CreditTermID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varCreditTermCode = SQL_MyCommand.Parameters["@CreditTermCode"].Value.ToString();
                varCreditTermID = Convert.ToInt32(SQL_MyCommand.Parameters["@CreditTermID"].Value);
                returnval = Save_Detail_Information(Session, varCreditTermID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, 0, varCreditTermID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varCreditTermCode = "";
                varCreditTermID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCreditTermCode = "";
                varCreditTermID = 0;
                SQL_MyCommand.Transaction.Rollback();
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


        public int Update
             (System.Web.SessionState.HttpSessionState Session,
                int varCreditTermID,
                string varCode,
                string varDescription,
                decimal varCreditLimit,
                byte varCurrencyID,
                byte varCreditTypeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, varCreditTermID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, varCreditTermID, 0, varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_rm_acc_mcreditterm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CreditTermID", varCreditTermID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreditLimit", varCreditLimit);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditTypeID", varCreditTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_Detail_Information(Session, varCreditTermID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, 0, varCreditTermID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Delete
            (
                int varCreditTermID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_rm_acc_mcreditterm";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CreditTermID", varCreditTermID);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                byte varCreditTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )

        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rm_acc_mcreditterm";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditTypeID", varCreditTypeID);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Quicksearch
          (
            System.Web.SessionState.HttpSessionState Session,
              string varCodeDescription,
              byte varCurrencyID,
              byte varCreditTypeID,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter
          )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();


                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_mcreditterm_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditTypeID", varCreditTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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




        //Grid New Code
        public DataSet Search_Detail_Information
            (
            System.Web.SessionState.HttpSessionState Session,
                int varCreditTermID
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_mcredittermdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditTermID", varCreditTermID);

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


        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCreditTermID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount_Old"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_RM_acc_mcredittermdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditTermID", varCreditTermID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditDocumentTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["CreditDocumentTypeID"]));

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount_Old"]) == 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["Select_Old"]) == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_RM_acc_mcredittermdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditTermID", varCreditTermID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditDocumentTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["CreditDocumentTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SingleTransactionAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount"]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount_Old"])) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["Select_Old"]) == true)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_RM_acc_mcredittermdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditTermID", varCreditTermID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditDocumentTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["CreditDocumentTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SingleTransactionAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CreditTerm].Rows[i]["SingleTransactionAmount"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public bool Check_Single_Transaction_Credit_Allowed(
        int varCustomerID,
        int varOrganizationUnitID,
        decimal varExchangeRate,
        decimal varAmount,
        byte varCreditDocumentTypeID,
        out bool varValid,
        out byte varOutPutSituationID,        
        out decimal varAvaialableAmount
        )
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.CommandText = "usp_check_Single_Transaction_Credit_Allowed";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@CreditDocumentTypeID", varCreditDocumentTypeID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutputSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutputSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AvaialableAmount", SqlDbType.Money));
                SQL_MyCommand.Parameters["@AvaialableAmount"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                
                varAvaialableAmount = Convert.ToDecimal(SQL_MyCommand.Parameters["@AvaialableAmount"].Value);
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutputSituationID"].Value);
                
                return varValid;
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

        public bool Check_RM_ACC_MCreditTerm_IsMapped
            (
                int varCreditTermID
            )
        {
            bool varRetValue;

            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_ACC_MCreditTerm_IsMapped](" + varCreditTermID + ")";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
