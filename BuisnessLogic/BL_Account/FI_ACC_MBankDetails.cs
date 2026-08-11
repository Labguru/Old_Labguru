//CHANGED BY HEMANT
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_ACC_MBankDetails
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session, 
             string varBankReference,
             string varBankName,
             string varBankCleringNo,
             string varRemark,
             string varAddress,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            int varBankID = 0;
            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, 0, null, varRemark, null, null, null, null, null, null, null, null, varBankName);
                    varRemark = arr[0].ToString();
                    varBankName = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_FI_acc_mbank";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@BankReference", varBankReference);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@BankCleringNo", varBankCleringNo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Address", varAddress);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@BankID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@BankID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varBankID = Convert.ToInt32(SQL_MyCommand.Parameters["@BankID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, varBankID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varBankID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                }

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
                varBankID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varBankID = 0;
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
             (
                System.Web.SessionState.HttpSessionState Session, 
              int varBankID,
              string varBankReference,
              string varBankName,
              string varBankCleringNo,
              string varRemark,
              string varAddress,
              bool varAutomaticNumberingSystem,
              DataSet SQL_MyDataSet_Detail_Information,
              DataSet SQL_MyDataSet_LanguageSetting_Information,
              DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
              )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, varBankID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, varBankID, null, varRemark, null, null, null, null, null, null, null, null, varBankName);
                    varRemark = arr[0].ToString();
                    varBankName = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_FI_acc_mbank";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@BankID", varBankID);
                SQL_MyCommand.Parameters.AddWithValue("@BankReference", varBankReference);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@BankCleringNo", varBankCleringNo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Address", varAddress);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, varBankID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varBankID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                }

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
            (int varBankID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_mbank";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@BankID", varBankID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            catch (Exception ex)
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
                throw ex;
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
            (
                System.Web.SessionState.HttpSessionState Session, 
             int varBankID,
             string varBankReference,
             string varBankName,
             string varBankCleringNo,
             string varRemark,
             string varAddress,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mbank";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankID", varBankID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankReference", varBankReference);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCleringNo", varBankCleringNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Address", varAddress);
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

        public DataSet Search_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session, 
               int varBankDetailID,
               int varBankID
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mbankdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankID", varBankID);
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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                int varBankID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            int returnVal = 0;
            int varBankDetailID = 0;
            string varDescription = "";
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString();
                    //sudhir 
                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"]), 0, Convert.ToInt16(i + 1), SQL_MyTran, SQL_MyTran.Connection, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString());
                    //    varDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString();
                    //}

                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mbankdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankID", varBankID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_mbankdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankID", varBankID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Code", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", varDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deactivate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankAccountNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccountNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankAccountName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccountName"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DrawableLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DrawableLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OverdraftAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverdraftAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveDateForInterestRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveDateForInterestRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForOverdraftBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForOverdraftBalance"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForCRBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForCRBalance"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForDRBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForDRBalance"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IFSCCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IFSCCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MICRCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IBAN", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IBAN"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SwiftCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SwiftCode"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningReconciliationDifference", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningReconciliationDifference"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                        //New Added Code//
                        //Output Parameter
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@BankDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@BankDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varBankDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@BankDetailID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, varBankDetailID, 0, Convert.ToInt16(i + 1), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_mbankdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Code", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", varDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deactivate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankAccountNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccountNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankAccountName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccountName"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DrawableLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DrawableLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OverdraftAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverdraftAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveDateForInterestRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveDateForInterestRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForOverdraftBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForOverdraftBalance"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForCRBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForCRBalance"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InterestRateForDRBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestRateForDRBalance"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IFSCCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IFSCCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MICRCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IBAN", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IBAN"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SwiftCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SwiftCode"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningReconciliationDifference", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningReconciliationDifference"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDetailID"]), 0, Convert.ToInt16(i + 1), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Bank_Detail_Code
        (
            int varExcludeBankDetailID,
            string varIFSCCode,
            string varSWIFTCode,
            string varMICRCode,
            string varIBAN,
            out bool varIFSCCode_Exists,
            out bool varSWIFTCode_Exists,
            out bool varMICRCode_Exists,
            out bool varIBAN_Exists
        )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnValue = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_fi_acc_mbankdetail_UK";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ExcludeBankDetailID", varExcludeBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@IFSCCode", varIFSCCode);
                SQL_MyCommand.Parameters.AddWithValue("@SWIFTCode", varSWIFTCode);
                SQL_MyCommand.Parameters.AddWithValue("@MICRCode", varMICRCode);
                SQL_MyCommand.Parameters.AddWithValue("@IBAN", varIBAN);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IFSCCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IFSCCode_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SWIFTCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@SWIFTCode_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MICRCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@MICRCode_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IBAN_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IBAN_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varIFSCCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@IFSCCode_Exists"].Value);

                varSWIFTCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@SWIFTCode_Exists"].Value);

                varMICRCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@MICRCode_Exists"].Value);

                varIBAN_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@IBAN_Exists"].Value);

            }
            catch (SqlException ex)
            {
                throw ex;
            }
            catch
            {
                varIFSCCode_Exists = false;
                varSWIFTCode_Exists = false;
                varMICRCode_Exists = false;
                varIBAN_Exists = false;
                returnValue = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnValue;
        }

        public bool Check_FI_acc_mbankdetail_mapped(int varBankDetailID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_acc_mbankdetail_mapped](" + varBankDetailID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
           (
                System.Web.SessionState.HttpSessionState Session, 
                int varBankDetailID,
                int varBankID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                byte varCurrencyID,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
               )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mbankdetail_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankID", varBankID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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

        public bool Check_FI_ACC_MBankDetail_Deactivate(int varBankDetailID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_acc_mbankdetail_deactivate](" + varBankDetailID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;
        }

        public decimal Get_FI_ACC_MBankDetail_CreditLimit(int varBankDetailID)
        {
            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_get_FI_ACC_MBankDetail_CreditLimit](" + varBankDetailID + ")";

                varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;
        }
    }
}
