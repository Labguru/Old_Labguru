//Checked
//Remove code from insert, update, delete , select
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TSupplierAdvance
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                byte varStatusID,
                int varOrganizationUnitID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierAdvanceTransactionNumber,
                out int varSupplierAdvanceID,
                out int varSupplierAdvanceReferenceID
           )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varSupplierName);
                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_ACC_TSupplierAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAdvanceTypeSoftwareSubComponentID", varSupplierAdvanceTypeSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierAdvanceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierAdvanceTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierAdvanceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierAdvanceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierAdvanceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierAdvanceReferenceID"].Direction = ParameterDirection.Output;

                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();
                varSupplierAdvanceTransactionNumber = SQL_MyCommand.Parameters["@SupplierAdvanceTransactionNumber"].Value.ToString();
                varSupplierAdvanceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierAdvanceID"].Value);
                varSupplierAdvanceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierAdvanceReferenceID"].Value);

                //returnval = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@SupplierAdvanceID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, varSupplierAdvanceID, varSupplierAdvanceReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varSupplierAdvanceReferenceID, 0, varPayAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varSupplierAdvanceID, varSupplierAdvanceReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varSupplierAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsProcess == true && returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varSupplierAdvanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {

                SQL_MyCommand.Transaction.Rollback();

                returnval = ex.Number;
                varSupplierAdvanceTransactionNumber = "";
                varSupplierAdvanceID = 0;
                varSupplierAdvanceReferenceID = 0;
            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnval = -1;
                varSupplierAdvanceTransactionNumber = "";
                varSupplierAdvanceID = 0;
                varSupplierAdvanceReferenceID = 0;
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
                short varSoftwareSubComponentID,
                int varSupplierAdvanceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                DateTime varPaymentDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varSupplierName);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_ACC_TSupplierAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                //returnVal = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@SupplierAdvanceID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varReferenceID, 0, varPayAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0, varSupplierAdvanceID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varSupplierAdvanceID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsProcess == true)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, varSupplierAdvanceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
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
            (int varSupplierAdvanceID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_ACC_TSupplierAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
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
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varSupplierAdvanceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                string varProcessReversalTransactionNumber,
                DateTime varProcessReversalTransactionDate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varCashDetailID,
                int varBankDetailID,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
                string varProcessReversalRemark,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierAdvance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceTypeSoftwareSubComponentID", varSupplierAdvanceTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionNumber", varProcessReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionDate", varProcessReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalRemark", varProcessReversalRemark);

                returnDataAdapter = SQL_MyDataAdapter;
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }


        public DataSet Search_Detail_Information
                    (
                    System.Web.SessionState.HttpSessionState Session,
                    short varSoftwareSubComponentID,
                    int varSupplierAdvanceDetailID,
                    int varReferenceID,
                    int varSupplierAdvanceID,
                    byte varSituationID,
                    byte varOnetimeRegularID,
                    int varSupplierID,
                    string varSupplierName,
                    byte varCurrencyID,
                    short varRefDocSoftwareSubComponentID,
                    int varPurchasingOrganizationID,
                    string varFromRefDocNo,
                    string varToRefDocNo,
                    DateTime varFromRefDocDate,
                    DateTime varToRefDocDate
                )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierAdvancedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceDetailID", varSupplierAdvanceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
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

        //Grid New Code
        private int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varSupplierAdvanceID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
              )
        {
            int returnVal = 0;
            //int varSpecialDateID;
            //string varRemark = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark"].ToString();

                    //    if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //    {
                    //        SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]), 0, Convert.ToInt16(i), SQL_MyTran, null, varRemark);
                    //        varRemark = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark1"].ToString();
                    //    }

                    ////$$$ Check case for delete 
                    //if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]) != 0))
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_memployee_specialdatedetail";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SpecialDateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["EmployeeID"]));


                    //    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    ////$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierAdvanceDetailID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_acc_tsupplieradvancedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierAdvanceDetailID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierAdvanceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierAdvanceDetailID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSupplierAdvancedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierAdvanceDetailID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSupplierAdvancedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierAdvanceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierAdvanceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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


        //Grid New Code



        //public bool One_Time_Supplier(int varSupplierCustomerAccountDefinationID)
        //{

        //    bool varRetValue;
        //    SqlCommand SQL_MyCommand = new SqlCommand();
        //    try
        //    {
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State != ConnectionState.Open)
        //            SQL_MyCommand.Connection.Open();

        //        SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_onetimesupplier_exist](" + varSupplierCustomerAccountDefinationID + ")";

        //        varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        //    }

        //    catch (Exception)
        //    {
        //        varRetValue = true;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return varRetValue;
        //}

        //public int Update(short p, int varReferenceID, byte varSuppDirectInvoiceCategoryID, int varInvoiceTypeUserDefineTypeID, int varNumberingsystemID, string varTransactionnumber, DateTime varTransactiondate, string varReferenceEntryNumber, DateTime varEntryDate, int varSupplierID, int varPayTermID, byte varCurrencyID, Decimal varExchangeRate, byte varPaymentMethodID, byte varPaymentReceiptModeID, byte varPaymentReceiptRouteID, byte varRoundTypeID, bool varElectronicPayment, string varRemark, short varModifyByID, DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    throw new NotImplementedException();
        //}   


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varSupplierAdvanceID,
                byte varStatusID,
                int varPurchasingOrganizationID,
                short varSupplierAdvanceTypeSoftwareSubComponentID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                byte varSituationID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsupplieradvance_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceTypeSoftwareSubComponentID", varSupplierAdvanceTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                
                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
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
            }
        }

        public byte check_PM_ACC_TSupplierAdvance_RefDocNo_Validation
            (

            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varAmount,
            int varSituationID
            )
        {
            byte varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tsupplieradvance]('" + varSupplierAdvanceID + "' ," + varSupplierAdvanceReferenceID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varAmount + " ," + varSituationID + ")";

                return varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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
        public string check_PM_ACC_TSupplierAdvance_RefDocNo_Validation_Delete
            (

            int varSupplierAdvanceID,
            int varSupplierAdvanceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varAmount,
            int varSituationID
            )
        {
            string varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tsupplieradvance_New]('" + varSupplierAdvanceID + "' ," + varSupplierAdvanceReferenceID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varAmount + " ," + varSituationID + ")";

                return varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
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