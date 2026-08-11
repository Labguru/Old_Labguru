using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TSupplierDebitCreditNote
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                bool varAutoAdjust,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                string varRemark,
                decimal varAmount,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                int varPurchaseCategoryID,
            decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
            decimal varAdjustmentAmount,
                DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierDebitCreditTransactionNumber

              )
        {
            int returnval = 0;
            int varSupplierDebitCreditNoteID = 0;
            int varSupplierDebitCreditReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varSupplierName,
                        varSupplierNoteNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                    varSupplierNoteNumber = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_ACC_TSupplierDebitCreditNote";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierCreditDebitSoftwareSubComponentID", varSupplierCreditDebitSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurposeUserDefineTypeID", varPurposeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteTypeUserDefineTypeID", varSupplierNoteTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AutoAdjust", varAutoAdjust);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteNumber", varSupplierNoteNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteDate", varSupplierNoteDate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                //SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                //SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TaxChargesAmount", varTaxChargesAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDebitCreditTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierDebitCreditTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDebitCreditNoteID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierDebitCreditNoteID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDebitCreditReferenceID", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierDebitCreditReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varSupplierDebitCreditTransactionNumber = SQL_MyCommand.Parameters["@SupplierDebitCreditTransactionNumber"].Value.ToString();
                varSupplierDebitCreditNoteID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierDebitCreditNoteID"].Value);
                varSupplierDebitCreditReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierDebitCreditReferenceID"].Value);

                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, varSoftwareSubComponentID, 0, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                //if (returnval == 0)
                //{
                //    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran);
                //}
                if (returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false,  Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varSupplierDebitCreditReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSupplierDebitCreditTransactionNumber = "";
                varSupplierDebitCreditNoteID = 0;
                varSupplierDebitCreditReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSupplierDebitCreditTransactionNumber = "";
                varSupplierDebitCreditNoteID = 0;
                varSupplierDebitCreditReferenceID = 0;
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
                short varSoftwareSubComponentID,
                int varSupplierDebitCreditNoteID,
                int varReferenceID,
                short varStatusID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                bool varAutoAdjust,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
            // int varGroupTCDID,
            //byte varPaymentReceiptModeID,
            //byte varRoundTypeID,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                int varPurchaseCategoryID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varAdjustmentAmount,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                 DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int varSupplierCreditDebitSoftwareSubComponentID
            )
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
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varSupplierName,
                        varSupplierNoteNumber);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                    varSupplierNoteNumber = arr[3].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_ACC_TSupplierDebitCreditNote";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurposeUserDefineTypeID", varPurposeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteTypeUserDefineTypeID", varSupplierNoteTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AutoAdjust", varAutoAdjust);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteNumber", varSupplierNoteNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierNoteDate", varSupplierNoteDate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                //SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                //SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TaxChargesAmount", varTaxChargesAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, 0, varSupplierDebitCreditNoteID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, varSupplierDebitCreditNoteID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            (int varSupplierDebitCreditNoteID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_ACC_TSupplierDebitCreditNote";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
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
                int varCompanyID,
                int varOrganizationUnitID,
                int varSupplierDebitCreditNoteID,
                int varReferenceID,
                byte varStatusID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varPurposeUserDefineTypeID,
                int varSupplierNoteTypeUserDefineTypeID,
                int varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
            string varSupplierNoteNumber,
                DateTime varSupplierNoteDate,
                byte varCurrencyID,
                int varPayTermID,
            // byte varPaymentReceiptModeID,
            //byte varRoundTypeID,
            //int varGroupTCDID,
                string varRemark,
                string varReversalRemark,
                int varPurchaseCategoryID,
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

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierDebitCreditNote";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCreditDebitSoftwareSubComponentID", varSupplierCreditDebitSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurposeUserDefineTypeID", varPurposeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierNoteTypeUserDefineTypeID", varSupplierNoteTypeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierNoteNumber", varSupplierNoteNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierNoteDate", varSupplierNoteDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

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


        public byte check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate
            (

            short varSupplierCreditDebitSoftwareSubComponentID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            decimal varRefDocAmount,
            decimal varDebitCreditNoteAmount,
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tsupplierdebitcreditnote](" + varSupplierCreditDebitSoftwareSubComponentID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varRefDocAmount + " ," + varDebitCreditNoteAmount + " ," + varSituationID + ")";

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
        public string check_PM_ACC_TSupplierDebitCreditNote_RefDocNo_Deactivate_Delete
           (

           short varSupplierCreditDebitSoftwareSubComponentID,
           short varRefDocSoftwaresubcomponentID,
           int varRefDocID,
           int varRefDocReferenceID,
           decimal varRefDocAmount,
           decimal varDebitCreditNoteAmount,
           int varSituationID
           )
        {
            string varRetValue = "";
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_PM_acc_tsupplierdebitcreditnote_New](" + varSupplierCreditDebitSoftwareSubComponentID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varRefDocAmount + " ," + varDebitCreditNoteAmount + " ," + varSituationID + ")";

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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierDebitCreditNoteDetailID,
                int varReferenceID,
                int varSupplierDebitCreditNoteID,
                short varSupplierCreditDebitSoftwareSubComponentID,
                short varRefDocSoftwareSubcomponentID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varCurrencyID,
                decimal varFromDocAmount,
                decimal varToDocAmount,
                int varDefaultGeneralLedgerAccountID,
                bool varAutoAdjust,
                byte varSituationID,
                string varSupplierinvno,
            DataSet varDataSet,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierDebitCreditNotedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@supplierCreditDebitSoftwareSubComponentID", varSupplierCreditDebitSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteDetailID", varSupplierDebitCreditNoteDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Supplier", varSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDocAmount", varFromDocAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDocAmount", varToDocAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DefaultGeneralLedgerAccountID", varDefaultGeneralLedgerAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AutoAdjust", varAutoAdjust);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Supplierinvno", varSupplierinvno);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginChartOfAccountID", objLogin_Information.LoginCompanyChartOfAccountID);
                //if (varDataSet == null)
                //{
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                //}
                //else
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", varDataSet.GetXml());
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSet.DataSetName);
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varDataSet.Tables[0].TableName);
                //}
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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varSupplierDebitCreditNoteID,
                int varReferenceID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            int varSupplierDebitCreditNoteDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_ACC_TSupplierDebitCreditNotedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDebitCreditNoteDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        BL_General.Common_CostCenterDetail.RemoveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"]), SQL_MyTran, SQL_MyConnection);
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSupplierDebitCreditNotedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SupplierDebitCreditNoteDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@SupplierDebitCreditNoteDetailID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSupplierDebitCreditNoteDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@SupplierDebitCreditNoteDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, varSupplierDebitCreditNoteDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
                        }
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSupplierDebitCreditNotedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDebitCreditNoteDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varSupplierDebitCreditNoteDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDebitCreditNoteDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varSupplierDebitCreditNoteID, varReferenceID, varSupplierDebitCreditNoteDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session,
            int varCompanyID,
            int varOrganizationUnitID,
            int varSupplierDebitCreditNoteID,
            int varReferenceID,
            byte varStatusID,
            int varPurchasingOrganizationID,
            short varSupplierCreditDebitSoftwareSubComponentID,
            string varTransactionnumber,
            int varOnetimeRegularID,
            int varSupplierID,
            string varSupplierName,
            byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsupplierdebitcreditnote_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCreditDebitSoftwareSubComponentID", varSupplierCreditDebitSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOnetimeRegularID);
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
                objLogin_Information = null;
            }
        }
    }
}
