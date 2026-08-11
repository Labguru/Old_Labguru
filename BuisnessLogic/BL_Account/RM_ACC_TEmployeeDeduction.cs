using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace BL_Account
{
    public class RM_ACC_TEmployeeDeduction
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                string varReversalTransactionNumber,
                string varProcessedReversalTransactionNumber,
                decimal varOpeningAmount,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                int varEmployeeEarningID,
                int varEmployeeEarningReferenceID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeDeductionTransactionNumber,
                out int varEmployeeDeductionID,
                out int varEmployeeDeductionReferenceID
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
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, 0, 0,
                        varReferenceEntryNumber,
                        varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_RM_ACC_TEmployeeDeduction";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessedReversalTransactionNumber", varProcessedReversalTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@OpeningAmount", varOpeningAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DeductionAmount", varDeductionAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NumberOfInstallment", varNumberOfInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@InstallmentAmount", varInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningID", varEmployeeEarningID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningReferenceID", varEmployeeEarningReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptDueDate", varReceiptDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessedReversalRemark", varProcessedReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeDeductionID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeeDeductionID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeDeductionTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EmployeeDeductionTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeDeductionReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeeDeductionReferenceID"].Direction = ParameterDirection.Output;
                //Output Parameter

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varEmployeeDeductionTransactionNumber = SQL_MyCommand.Parameters["@EmployeeDeductionTransactionNumber"].Value.ToString();
                varEmployeeDeductionID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeDeductionID"].Value);
                varEmployeeDeductionReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeDeductionReferenceID"].Value);

                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varEmployeeDeductionReferenceID, 0, varDeductionAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, 0, varEmployeeDeductionID, varEmployeeDeductionReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varEmployeeDeductionReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varEmployeeDeductionID = 0;
                varEmployeeDeductionReferenceID = 0;
                varEmployeeDeductionTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varEmployeeDeductionID = 0;
                varEmployeeDeductionReferenceID = 0;
                varEmployeeDeductionTransactionNumber = "";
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
                int varEmployeeDeductionID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                decimal varOpeningAmount,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                decimal varInstallmentAmount,
                int varEmployeeEarningID,
                int varEmployeeEarningReferenceID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varBankCharges,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varIsProcessed,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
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
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt, varInvoiceReceiptID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_RM_ACC_TEmployeeDeduction";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeDeductionID", varEmployeeDeductionID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@OpeningAmount", varOpeningAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DeductionAmount", varDeductionAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NumberOfInstallment", varNumberOfInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@InstallmentAmount", varInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningID", varEmployeeEarningID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningReferenceID", varEmployeeEarningReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptDueDate", varReceiptDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BankCharges", varBankCharges);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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

                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varReferenceID, 0, varDeductionAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, 0, varEmployeeDeductionID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsProcessed == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, varEmployeeDeductionID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Process), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                objLogin_Information = null;
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varEmployeeDeductionID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                int varEmployeeDeductionAccountDefinationID,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varProcessedReversalTransactionNumber,
                DateTime varProcessedReversalTransactionDate,
                decimal varDeductionAmount,
                byte varNumberOfInstallment,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                DateTime varReceiptDueDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varRemark,
                string varReversalRemark,
                string varProcessedReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TEmployeeDeduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionID", varEmployeeDeductionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionNumber", varProcessedReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalTransactionDate", varProcessedReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeductionAmount", varDeductionAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberOfInstallment", varNumberOfInstallment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceiptDueDate", varReceiptDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessedReversalRemark", varProcessedReversalRemark);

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
                int varOrganizationUnitID,
                int varEmployeeDeductionID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                int varEmployeeID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TEmployeeDeduction_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionID", varEmployeeDeductionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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

        public byte Check_RM_ACC_TEmployeeDeduction
        (
            int varEmployeeDeductionID,
            int varEmployeeDeductionReferenceID,
            int varEmployeeEarningID,
            int varEmployeeEarningReferenceID,
            decimal varAmount,
            byte varSituationID
        )
        {
            byte varRetValue;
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_ACC_TEmployeeDeduction](" + varEmployeeDeductionID + " ," + varEmployeeDeductionReferenceID + " ," + varEmployeeEarningID + " ," + varEmployeeEarningReferenceID + " ," + varAmount + " ," + varSituationID + ")";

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
    }
}
