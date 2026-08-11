using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TSundryPayment
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
        #region
        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varLoginOrganizationUnitID,
                byte varStatusID,
                byte varPaymentToID,
                bool varIsPrepaymentExpense,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPayTypeUserDefineTypeID,
                int varCustomerID,
                int varSalesPersonEmployeeID,
                string varPayee,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSundryPaymentTransactionNumber,
                 int varEmployeeID,
                int varSupplierID, byte varUsage
                )
        {
            int returnval = 0;
            int varSundryPaymentID = 0;
            int varSundryPaymentReferenceID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varPayee,
                        "",
                        "",
                        varInstrumentNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varPayee = arr[2].ToString();
                    varInstrumentNumber = arr[5].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_ACC_TSundryPayment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentToID", varPaymentToID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrepaymentExpense", varIsPrepaymentExpense);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPayTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Payee", varPayee);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustedAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TotalDiscountAmount", varTotalDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UsageID", varUsage);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SundryPaymentTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SundryPaymentID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SundryPaymentReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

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
                varSundryPaymentTransactionNumber = SQL_MyCommand.Parameters["@SundryPaymentTransactionNumber"].Value.ToString();
                varSundryPaymentID = Convert.ToInt32(SQL_MyCommand.Parameters["@SundryPaymentID"].Value);
                varSundryPaymentReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SundryPaymentReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0, varSundryPaymentID, varSundryPaymentReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (varPaymentToID == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer) ||
                    varPaymentToID == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Employee) ||
                    varPaymentToID == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Supplier))
                {
                    if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                    {
                        BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varSundryPaymentReferenceID, 0, varPayAmount, varIsPrepaymentExpense, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                else
                {
                    if (returnval == 0)
                    {
                        returnval = Save_Detail_Information(Session, varSundryPaymentID, varSundryPaymentReferenceID, varIsPrepaymentExpense, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varSundryPaymentReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsProcess == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varSundryPaymentReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSundryPaymentTransactionNumber = "";
                varSundryPaymentID = 0;
                varSundryPaymentReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSundryPaymentTransactionNumber = "";
                varSundryPaymentID = 0;
                varSundryPaymentReferenceID = 0;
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
                int varSundryPaymentID,
                int varReferenceID,
                bool varIsPrepaymentExpense,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPayTypeUserDefineTypeID,
                byte varPaymentToID,
                int varCustomerID,
                int varSalesPersonEmployeeID,
                string varPayee,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                 int varEmployeeID,
                int varSupplierID, byte varUsage)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varPayee,
                        "",
                        "",
                        varInstrumentNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varPayee = arr[2].ToString();
                    varInstrumentNumber = arr[5].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_ACC_TSundryPayment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrepaymentExpense", varIsPrepaymentExpense);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPayTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Payee", varPayee);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustedAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TotalDiscountAmount", varTotalDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@UsageID", varUsage);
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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0, varSundryPaymentID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (varPaymentToID == Convert.ToByte(BL_Common.Common.Enum_Auto_pm_acc_paymentto.Customer))
                {
                    if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                    {
                        BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, 0, varPayAmount, varIsPrepaymentExpense, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                else
                {
                    if (returnVal == 0)
                    {
                        returnVal = Save_Detail_Information(Session, varSundryPaymentID, varReferenceID, varIsPrepaymentExpense, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsProcess == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            }
            return returnVal;
        }

        public int Delete
            (int varSundryPaymentID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_ACC_TSundryPayment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varLoginOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                byte varPaymentToID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                int varPayTypeUserDefineTypeID,
                int varCustomerID,
                int varSalesPersonEmployeeID,
                string varPayee,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSundryPayment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentToID", varPaymentToID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionNumber", varProcessedReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionDate", varProcessedReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPayTypeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Payee", varPayee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalRemark", varProcessReversalRemark);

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
                int varSundryPaymentDetailID,
                int varReferenceID,
                int varSundryPaymentID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSundryPaymentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentDetailID", varSundryPaymentDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);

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
                int varSundryPaymentID,
                int varReferenceID,
                bool varIsPrepaymentExpense,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            int varSundryPaymentDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_ACC_TSundryPaymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        BL_General.Common_CostCenterDetail.RemoveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), SQL_MyTran, SQL_MyConnection);
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSundryPaymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsCapital", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsCapital"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsPrepaymentExpense", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsPrepaymentExpense"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SundryPaymentDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@SundryPaymentDetailID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@SundryPaymentDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, varSundryPaymentDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), varIsPrepaymentExpense, Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"]), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"]), SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }

                    }

                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSundryPaymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsCapital", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsCapital"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsPrepaymentExpense", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsPrepaymentExpense"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID, varSundryPaymentDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), varIsPrepaymentExpense, Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"]), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"]), SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }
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

        public byte check_PM_ACC_TSundryPayment_RefDocNo_Validation
        (
            int varSundryPaymentID,
            int varSundryPaymentReferenceID,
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tsundrypayment](" + varSundryPaymentID + " ," + varSundryPaymentReferenceID + " ," + varSituationID + ")";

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                string varTransactionnumber,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsundrypayment_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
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
                objLogin_Information = null;
            }
        }
        #endregion

        /////////<<**>>FOR BULK<<**>>\\\\\\\
        #region For Sundry Payment Bulk
        public int Sundry_Payment_Bulk_Insert
                   (
                       System.Web.SessionState.HttpSessionState Session,
                       int varLoginOrganizationUnitID,
                       byte varStatusID,
                       int varNumberingsystemID,
                       string varTransactionNumber,
                       DateTime varTransactionDate,
                       string varReferenceEntryNumber,
                       DateTime varEntryDate,
                       int varSalesPersonEmployeeID,
                       byte varcurrencyID,
                       decimal varPayAmount,
                        decimal varExchangeRate,
                       byte varPaymentReceiptRouteID,
                       int varBankDetailID,
                       int varCashDetailID,
                       byte varPaymentReceiptModeID,
                       DateTime varPaymentDueDate,
                       string varInstrumentNumber,
                       DateTime varInstrumentDate,
                       decimal varAdjustmentAmount,
                       decimal varTotalDiscountAmount,
                       decimal varBankCharges,
                       string varRemark,
                       bool varAutomaticNumberingSystem,
                       bool varIsAuthorize,
                       bool varIsProcess,
                       DataSet SQL_MyDataSet_Detail_Information,
                       DataSet SQL_MyDataSet_LanguageSetting_Information,
                       DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                       DataSet SQL_MyDataSet_CostCenterDetail_Information,
                       out string varSundryPaymentTransactionNumber
                       )
        {
            int returnval = 0;
            int varSundryPaymentID = 0;
            int varSundryPaymentReferenceID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        //varPayee pass blank,
                        "",
                        "",
                        "",
                        varInstrumentNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    // varPayee = arr[2].ToString();
                    varInstrumentNumber = arr[5].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_acc_tsundrypayment_Bulk";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustedAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TotalDiscountAmount", varTotalDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varcurrencyID);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SundryPaymentTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SundryPaymentID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SundryPaymentReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SundryPaymentReferenceID"].Direction = ParameterDirection.Output;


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
                varSundryPaymentTransactionNumber = SQL_MyCommand.Parameters["@SundryPaymentTransactionNumber"].Value.ToString();
                varSundryPaymentID = Convert.ToInt32(SQL_MyCommand.Parameters["@SundryPaymentID"].Value);
                varSundryPaymentReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SundryPaymentReferenceID"].Value);
                              
              
              
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_Bulk(Session, varSundryPaymentID, varSundryPaymentReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                //}
                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varSundryPaymentReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSundryPaymentTransactionNumber = "";
                varSundryPaymentID = 0;
                varSundryPaymentReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSundryPaymentTransactionNumber = "";
                varSundryPaymentID = 0;
                varSundryPaymentReferenceID = 0;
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

        public int Save_Detail_Information_Bulk
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSundryPaymentID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            int varSundryPaymentDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_ACC_TSundryPaymentdetail_Bulk";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        BL_General.Common_CostCenterDetail.RemoveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), SQL_MyTran, SQL_MyConnection);
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSundryPaymentdetail_bulk";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PaymentToID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Payee", (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Payee"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UsageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SundryPaymentDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@SundryPaymentDetailID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@SundryPaymentDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varReferenceID, varSundryPaymentDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate , objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }

                    }

                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSundryPaymentdetail_Bulk";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SundryPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsCapital", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsCapital"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PaymentToID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentToID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StartDate"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EndDate"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsPrepaymentExpense", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsPrepaymentExpense"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Payee", (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Payee"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UsageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSundryPaymentDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varReferenceID, varSundryPaymentDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate , objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }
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
        public DataSet Search_Detail_Information_Bulk
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSundryPaymentDetailID,
                int varReferenceID,
                int varSundryPaymentID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSundryPaymentdetail_Bulk";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentDetailID", varSundryPaymentDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);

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

        public int Sundry_Payment_Bulk_Delete
            (
                int varSundryPaymentID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_ACC_TSundryPayment_Bulk";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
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
        public int Sundry_Payment_Bulk_Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSundryPaymentID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varPayAmount,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varAdjustmentAmount,
                decimal varTotalDiscountAmount,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcess,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_CostCenterDetail_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, varSundryPaymentID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        //varPayee blank pass ,
                      "", "",
                        "",
                        varInstrumentNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    //varPayee = arr[2].ToString();
                    varInstrumentNumber = arr[5].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_ACC_TSundryPayment_Bulk";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                //SQL_MyCommand.Parameters.AddWithValue("@IsPrepaymentExpense", varIsPrepaymentExpense);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                //SQL_MyCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPayTypeUserDefineTypeID);
                // SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@Payee", varPayee);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayAmount", varPayAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustedAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TotalDiscountAmount", varTotalDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                              
                if (returnVal == 0)
                {           
                    returnVal = Save_Detail_Information_Bulk(Session, varSundryPaymentID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                }
                //}

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk, varSundryPaymentID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sundry_Payment_Bulk_Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varLoginOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varPaymentDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSundryPayment_bulk";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentToID", varPaymentToID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionNumber", varProcessedReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionDate", varProcessedReversalTransactionDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPayTypeUserDefineTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Payee", varPayee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalRemark", varProcessReversalRemark);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Bulk_QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varOrganizationUnitID,
                int varSundryPaymentID,
                byte varStatusID,
                string varTransactionnumber,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsundrypayment_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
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
        
        #endregion

    }
}