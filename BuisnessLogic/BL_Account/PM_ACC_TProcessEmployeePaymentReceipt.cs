
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TProcessEmployeePaymentReceipt
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlCommand SQL_MyCommand_RelatedDetail_Information;//New Code
        SqlTransaction SQL_MyTran;
        DataSet SQL_ReportDataSet;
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
                int varCalendarID,
                int varCalendarDetailID,
                byte varPaymentReceiptID,
                decimal varAmount,
                DateTime varDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                bool varAuthorize,
                string varSelectedMonth,
                string varSelectedYear,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                out string varProcessEmployeePaymentReceiptTransactionNumber,
                out int varProcessEmployeePaymentReceiptID,
                out int varProcessEmployeePaymentReceiptReferenceID,
                int varEmployeeCategoryID
             )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;
            varProcessEmployeePaymentReceiptID = 0;
            varProcessEmployeePaymentReceiptReferenceID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, 0, 0, varReferenceEntryNumber, varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_acc_tprocessemployeepaymentreceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptTransactionNumber", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCategoryID", varEmployeeCategoryID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//


                SQL_MyCommand.ExecuteNonQuery();
                varProcessEmployeePaymentReceiptTransactionNumber = SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Value.ToString();
                varProcessEmployeePaymentReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptID"].Value);
                varProcessEmployeePaymentReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, 0, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyTran.Connection);
                //}
                if (returnval == 0)
                {
                    //returnval = Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    returnval = Save_Detail_Information_Bulk(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    if (varAuthorize == true && returnval == 0)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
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
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception)
            {
                returnval = -1;
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varProcessEmployeePaymentReceiptID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCalendarID,
                int varCalendarDetailID,
                byte varCalculationTypeID,
                decimal varAmount,
                DateTime varDueDate,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                bool varUpdateReferenceData,
                string varSelectedMonth,
                string varSelectedYear,
            byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
            decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int varEmployeeCategoryID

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
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, varReferenceEntryNumber, varRemark);
                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();


                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_acc_tprocessemployeepaymentreceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptID", varCalculationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCategoryID", varEmployeeCategoryID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, 0, varProcessEmployeePaymentReceiptID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyTran.Connection);
                //}

                if (returnVal == 0)
                {
                    //returnVal = Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    returnVal = Save_Detail_Information_Bulk(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
             (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varProcessEmployeePaymentReceiptID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReversalTransactionDate,
                int varCalendarID,
                int varCalendarDetailID,
                byte varPaymentReceiptID,
                string varRemark,
                string varReversalRemark,
            byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
               byte varCurrencyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            , int VarLoginCompanyID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tprocessemployeepaymentreceipt";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);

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
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
                objLogin_Information = null;
            }

        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session,
            int varOrganizationUnitID,
            int varProcessEmployeePaymentReceiptID,
            int varReferenceID,
            byte varStatusID,
            byte varPaymentReceiptID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tprocessemployeepaymentreceipt_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                 System.Web.SessionState.HttpSessionState Session,
                int varProcessEmployeePaymentReceiptDetailID,
                int varReferenceID,
                int varProcessEmployeePaymentReceiptID,
                int varEmployeeID,
                bool varIncludeCommission,
                bool varIncludeSalary,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varDepartmentID,
                int varParentGradeID,
                int varParentJobID,
                int varPositionID,
                int varCalendarDetailID,
                DateTime varTransactionDate,

                byte varSituationID,
            string varSelectedMonth,
                string varSelectedYear,
                decimal varAdjustmentAmount,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                byte varPaymentMode,
                 int varCategory
            , int VarLoginCompanyID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tprocessemployeepaymentreceiptdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", varProcessEmployeePaymentReceiptDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCommission", varIncludeCommission);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeSalary", varIncludeSalary);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentMode", varPaymentMode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCategoryID", varCategory);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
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
                int varProcessEmployeePaymentReceiptID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int varProcessEmployeePaymentReceiptDetailID = 0;
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {


                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_acc_tprocessemployeepaymentreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);



                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        if (SQL_MyDataSet_EarningRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_EarningRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_DeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_DeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftOTRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftDeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_CommissionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_CommissionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_PenaltyRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_PenaltyRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_acc_tprocessemployeepaymentreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PresentDays", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PresentDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDays", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftOT"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftDeduction"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LateCommingDeduction"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LateCommingDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDeduction"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftOT_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftDeduction_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LateCommingDeduction_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDeduction_Original"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Earning", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Earning"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleCommission", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleCommission"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Penalty", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Penalty"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSalary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSalary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Adjustment", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Adjustment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetPaymentReceipt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetPaymentReceipt"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VacationAllowenceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["VacationAllowenceAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AirTicketAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AirTicketAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraEarning", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExtraEarning"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExtraDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SeperationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SeperationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeNetPayableAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeNetPayableAmount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncludeSalary", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncludeSalary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptDetailID", SqlDbType.Int, 20));
                        SQL_MyCommand_DetailInformation.Parameters["@ProcessEmployeePaymentReceiptDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varProcessEmployeePaymentReceiptDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ProcessEmployeePaymentReceiptDetailID"].Value);

                        if (SQL_MyDataSet_EarningRelated_Information != null && returnVal == 0)
                        {
                            returnVal = SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_EarningRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_DeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_DeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftOTRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftDeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_CommissionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_CommissionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_PenaltyRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_PenaltyRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, varProcessEmployeePaymentReceiptDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }
                    }

                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_acc_tprocessemployeepaymentreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PresentDays", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PresentDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDays", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftOT"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Earning", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Earning"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleCommission", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleCommission"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Penalty", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Penalty"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSalary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSalary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Adjustment", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Adjustment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetPaymentReceipt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetPaymentReceipt"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LateCommingDeduction"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VacationAllowenceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["VacationAllowenceAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AirTicketAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AirTicketAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraEarning", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExtraEarning"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExtraDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SeperationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SeperationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeNetPayableAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeNetPayableAmount"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDeduction"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftOT_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShiftDeduction_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LateCommingDeduction_Original"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction_Original", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AbsentDeduction_Original"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        if (SQL_MyDataSet_EarningRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_EarningRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_DeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_DeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftOTRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_ShiftDeductionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_CommissionRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_CommissionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                        if (SQL_MyDataSet_PenaltyRelated_Information != null && returnVal == 0)
                        {
                            SaveRelatedDetailInformation(Session, i.ToString(), varSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), SQL_MyDataSet_PenaltyRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
                        }

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessEmployeePaymentReceiptDetailID"]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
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

        public int Save_Detail_Information_Bulk
         (
              System.Web.SessionState.HttpSessionState Session,
             short varSoftwareSubComponentID,
             int varProcessEmployeePaymentReceiptID,
             int varReferenceID,
             DataSet SQL_MyDataSet_Detail_Information,
             SqlTransaction SQL_MyTran,
             System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_PM_acc_tprocessemployeepaymentreceiptdetail_Bulk";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailXML", SQL_MyDataSet_Detail_Information.GetXml());


                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();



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

        public DataSet Search_RelatedDetail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptDetailDetailID,
               int varReferenceID,
               int varProcessEmployeePaymentReceiptDetailID,
               byte varOtherPaymentDeductionID,
               short varRefDocSoftwaresubcomponentID,
               int varCalenderID,
               int varEmployeeID,
               int varCalenderPeriodID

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", varProcessEmployeePaymentReceiptDetailDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", varProcessEmployeePaymentReceiptDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", varOtherPaymentDeductionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", varCalenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalenderPeriodID);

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

        public int SaveRelatedDetailInformation
               (
                 System.Web.SessionState.HttpSessionState Session,
                 string varRowIndex,
                 short varSoftwareSubComponentID,
                 int varProcessEmployeePaymentReceiptDetailID,
                 int varReferenceID,
                 int varOtherPaymentDeductionID,
                 int varEmployeeID,
                 DataSet SQL_MyDataSet_Detail_Information,
                 SqlTransaction SQL_MyTran,
                 System.Data.SqlClient.SqlConnection SQL_MyConnection
                )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (SQL_MyDataSet_Detail_Information.Tables.Count > 0 && SQL_MyDataSet_Detail_Information.Tables.Contains(varRowIndex) == true)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows.Count; i++)
                    {   //$$$ Check case for delete 
                        if ((((bool)SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["ProcessEmployeePaymentReceiptDetailDetailID"] != 0)))
                        {
                            SQL_MyCommand_RelatedDetail_Information = new SqlCommand();
                            SQL_MyCommand_RelatedDetail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_RelatedDetail_Information.CommandText = "usp_delete_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                            SQL_MyCommand_RelatedDetail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_RelatedDetail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["ProcessEmployeePaymentReceiptDetailDetailID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", varProcessEmployeePaymentReceiptDetailID);

                            SQL_MyCommand_RelatedDetail_Information.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_RelatedDetail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_RelatedDetail_Information.Connection.Open();
                            }

                            SQL_MyCommand_RelatedDetail_Information.ExecuteNonQuery();
                        }
                        //$$$ Check case for insert 
                        if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["ProcessEmployeePaymentReceiptDetailDetailID"].ToString()) == 0)) &&
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Select"]) == true))
                        {
                            SQL_MyCommand_RelatedDetail_Information = new SqlCommand();
                            SQL_MyCommand_RelatedDetail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_RelatedDetail_Information.CommandText = "usp_insert_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                            SQL_MyCommand_RelatedDetail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_RelatedDetail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", varProcessEmployeePaymentReceiptDetailID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OtherPaymentDeductionID", varOtherPaymentDeductionID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["RefDocSoftwaresubcomponentID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["RefDocID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["RefDocReferenceID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["RefDocDetailID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DueAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["DueAmount"]));

                            //if (varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics) || varOtherPaymentDeductionID == Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics))
                            //{
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["OverTime"]));
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["DeductionTime"]));
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTimeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["OverTimeRate"]));
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["DeductionRate"]));

                            //}
                            //else
                            //{
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTime", objLogin_Information.NullDate);
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionTime", objLogin_Information.NullDate);
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTimeRate", 0);
                            //    SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionRate", 0);

                            //}
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTime", objLogin_Information.NullDate);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionTime", objLogin_Information.NullDate);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@OverTimeRate", 0);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@DeductionRate", 0);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["CurrencyID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_RelatedDetail_Information.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_RelatedDetail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_RelatedDetail_Information.Connection.Open();
                            }

                            SQL_MyCommand_RelatedDetail_Information.ExecuteNonQuery();
                        }

                        //$$$ Check case for update 
                        if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["ProcessEmployeePaymentReceiptDetailDetailID"].ToString()) != 0)) &&
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Select"]) == true))// && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Amount"].ToString()) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Amount_Old"].ToString())))
                        {
                            SQL_MyCommand_RelatedDetail_Information = new SqlCommand();
                            SQL_MyCommand_RelatedDetail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_RelatedDetail_Information.CommandText = "usp_update_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                            SQL_MyCommand_RelatedDetail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_RelatedDetail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["ProcessEmployeePaymentReceiptDetailDetailID"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                            SQL_MyCommand_RelatedDetail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_RelatedDetail_Information.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_RelatedDetail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_RelatedDetail_Information.Connection.Open();
                            }

                            SQL_MyCommand_RelatedDetail_Information.ExecuteNonQuery();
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

        //public byte Check_PM_acc_TProcessEmployeePaymentReceipt(System.Web.SessionState.HttpSessionState Session, int varReferenceID, DateTime varTransactionDate, int varProcessEmployeePaymentReceiptID, short varRefDocSoftwaresubcomponentID, int varProcessEmployeePaymentReceiptReferenceID, byte varCurrencyID, decimal varExchangeRate, byte varCreditDebitID, byte varOutputSituationID)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    byte varRetValue;
        //    SqlCommand SQL_MyCommand = new SqlCommand();
        //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //    try
        //    {
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }
        //        SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[usp_check_account_PM_acc_tprocessEmployeepaymentreceipt](" + varReferenceID + "," + varTransactionDate + "," + varProcessEmployeePaymentReceiptID + "," + varProcessEmployeePaymentReceiptReferenceID + "," + varCurrencyID + "," + varExchangeRate + "," + varCreditDebitID + "," + varOutputSituationID + ")";
        //        return varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //}

        public byte Check_PM_acc_TProcessEmployeePaymentReceipt_Account(System.Web.SessionState.HttpSessionState Session,
        int varReferenceID,
        DateTime varTransactionDate,
        int varProcessEmployeePaymentReceiptID,
        short varRefDocSoftwaresubcomponentID,
        int varProcessEmployeePaymentReceiptReferenceID,
        byte varCurrencyID,
        decimal varExchangeRate,
        byte varCreditDebitID)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                byte varOutputSituationID = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_account_PM_acc_tprocessEmployeepaymentreceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptReferenceID", varProcessEmployeePaymentReceiptReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", varCreditDebitID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutputSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutputSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varOutputSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutputSituationID"].Value);
                return varOutputSituationID;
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

        public byte Check_PM_ACC_TProcessEmployeePaymentReceipt
         (
               int varProcessEmployeePaymentReceiptID,
               int varProcessEmployeePaymentReceiptReferenceID,
               int varCompanyID,
               int varCalendarDetailID,
               int varEmployeeID,
               decimal varSalaryAmount_ExcludingOTDed,
               int varRefDocSoftwaresubcomponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               decimal varRefDocAmount,
               decimal varAmount,
               byte varSituationID
         )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tprocessemployeepaymentreceipt] (" + varProcessEmployeePaymentReceiptID + "," + varProcessEmployeePaymentReceiptReferenceID + "," + varCompanyID + "," + varCalendarDetailID + "," + varEmployeeID + "," + varSalaryAmount_ExcludingOTDed + "," + varRefDocSoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + "," + varRefDocAmount + "," + varAmount + "," + varSituationID + ")";
                return Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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

        public int Get_Admin_mcalendardetailID(
           System.Web.SessionState.HttpSessionState Session,
           DateTime varDate)
        {

            int varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);//LoginPayrollCalendarID
                SQL_MyCommand.Parameters.AddWithValue("@Date", varDate.Date);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Get_Admin_mcalendardetailID]( @CalendarID, @Date)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                varRetValue = Convert.ToInt32(SQL_MyCommand.ExecuteScalar());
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


        public DataSet Show_Earning_Detail(
             System.Web.SessionState.HttpSessionState Session,
            int varEmployee,
            string varSelectedMonth,
            string varSelectedYear,
            int varSituationID
           )
        {
            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Earning_Deduction";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Situation", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet);
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }

        public int PaySlip_Insert
        (
            int varEmployeeID,
            string varServerFolderPath,
            string varEmployeeCode,
            string varMonth,
            string varYear,
            int varCreatedByID
        )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_hr_temployee_payslipdetail";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ServerFolderPath", varServerFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeCode", varEmployeeCode);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);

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
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public int PM_ACC_TProcessEmployeePaymentReceipt_Export
       (
            int varProcessEmployeePaymentReceiptID,
            int varReferenceID,
            int varEmployeeID,
            string varServerFolderPath,
            string varPassword,
            int varCreatedByID,
              string varMonth,
             int varYear
       )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Export_PM_acc_tProcessEmployeePaymentreceipt";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentreceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@serverPhysicalFilePath", varServerFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);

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

        public int Delete
         (int varProcessEmployeePaymentReceiptID,
             int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_acc_tProcessEmployeePaymentReceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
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











        //<<*<*<*<*<*<*<<*<*<*<*<*<*<*<*<*<<*<************>>*>*>*>*>*>>*>*>*>*>*>*>*>*>*>*>*>*>*>>
        public int PerformanceBonus_Payment_Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               int varOrganizationUnitID,
               byte varStatusID, int varNumberingsystemID,
               string varTransactionNumber, DateTime varTransactionDate,
               string varReferenceEntryNumber, DateTime varEntryDate,
               decimal varAmount, string varRemark,
               bool varAutomaticNumberingSystem, DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               bool varAuthorize, string varSelectedMonth,
               string varSelectedYear, byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID, int varBankDetailID,
               int varCashDetailID, string varInstrumentNumber,
               DateTime varInstrumentDate, byte varCurrencyID,
               decimal varExchangeRate,DateTime varFromDate,DateTime varToDate,
               out string varProcessEmployeePaymentReceiptTransactionNumber,
               out int varProcessEmployeePaymentReceiptID,
               out int varProcessEmployeePaymentReceiptReferenceID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;
            varProcessEmployeePaymentReceiptID = 0;
            varProcessEmployeePaymentReceiptReferenceID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, 0, 0, varReferenceEntryNumber, varRemark);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TPerformanceBonus_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);

                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);

                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptTransactionNumber", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@PerformanceBonusPaymentID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@PerformanceBonusPaymentID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@PerformanceBonusPaymentReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@PerformanceBonusPaymentReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varProcessEmployeePaymentReceiptTransactionNumber = SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Value.ToString();
                varProcessEmployeePaymentReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@PerformanceBonusPaymentID"].Value);
                varProcessEmployeePaymentReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@PerformanceBonusPaymentReferenceID"].Value);


                if (returnval == 0)
                {
                    returnval = PerformanceBonus_Payment_Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, SQL_MyDataSet_Detail_Information,
                         SQL_MyTran, SQL_MyCommand.Connection);
                    //returnval = Save_Detail_Information_Bulk(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    if (varAuthorize == true && returnval == 0)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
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
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex1)
            {
                returnval = -1;
                varProcessEmployeePaymentReceiptTransactionNumber = "";
                varProcessEmployeePaymentReceiptID = 0;
                varProcessEmployeePaymentReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }



        public int PerformanceBonus_Payment_Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varProcessEmployeePaymentReceiptID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                bool varUpdateReferenceData,
                string varSelectedMonth,
                string varSelectedYear,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                 DateTime varFromDate,
                DateTime varToDate,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varReferenceID, varReferenceEntryNumber, varRemark);
                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_TPerformanceBonus_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0)
                {
                    //returnVal = Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                     

                    returnVal = PerformanceBonus_Payment_Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varReferenceID, SQL_MyDataSet_Detail_Information,
                        SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment, varProcessEmployeePaymentReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int PerformanceBonus_Payment_Delete
        (int varProcessEmployeePaymentReceiptID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TPerformanceBonus_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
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

        public int PerformanceBonus_Payment_Save_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varPerformanceBonusPaymentID,
               int varReferenceID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int varPerformanceBonusPaymentDetailID = 0;
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_TPerformanceBonus_Paymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusPaymentID", varPerformanceBonusPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusPaymentDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_TPerformanceBonus_Paymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusPaymentID", varPerformanceBonusPaymentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PBAmount_HR", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PBAmount_HR"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PBAmount_PercentWise", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PBAmount_PercentWise"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalAmountPaid", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalAmountPaid"]));                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@PerformanceBonusPaymentDetailID", SqlDbType.Int, 20));
                        SQL_MyCommand_DetailInformation.Parameters["@PerformanceBonusPaymentDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varPerformanceBonusPaymentDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@PerformanceBonusPaymentDetailID"].Value);
                    }

                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusPaymentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_TPerformanceBonus_Paymentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusPaymentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusPaymentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformanceBonusPaymentID", varPerformanceBonusPaymentID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PBAmount_HR", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PBAmount_HR"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PBAmount_PercentWise", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PBAmount_PercentWise"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalAmountPaid", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalAmountPaid"]));
                       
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
            catch (Exception ex)
            {
                returnVal = -1;
            }

            return returnVal;
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session,
            int varOrganizationUnitID,
            int varPerformanceBonusPaymentID,
            int varReferenceID,
            byte varStatusID,
            byte varPaymentReceiptID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TPerformanceBonus_Payment_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varPerformanceBonusPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varProcessEmployeePaymentReceiptDetailID,
                int varReferenceID,
                int varProcessEmployeePaymentReceiptID,
                int varEmployeeID,
                int varOrganizationUnitID,
                int varDepartmentID,
                byte varSituationID,
                string varSelectedMonth,
                string varSelectedYear, int varPaymentMode,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varFromDate,
                DateTime varToDate, int varLoginUserID
            , int VarLoginCompanyID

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TPerformanceBonus_Paymentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentDetailID", varProcessEmployeePaymentReceiptDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentMode", varPaymentMode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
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
            catch(Exception ex)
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

        public DataSet Tooltipdetaildata(
                //System.Web.SessionState.HttpSessionState Session,
                int varProcessEmployeePaymentReceiptDetailID,
                int varReferenceID,
                int varProcessEmployeePaymentReceiptID,
                int varEmployeeID,
                int varOrganizationUnitID,
                int varDepartmentID,
                byte varSituationID,
                string varSelectedMonth,
                string varSelectedYear,
                DateTime varFromDate,
                DateTime varToDate

                 )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TPerformanceBonus_Paymentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentDetailID", varProcessEmployeePaymentReceiptDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentMode", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch(Exception ex)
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PerformanceBonus_Payment_Search
            (
               System.Web.SessionState.HttpSessionState Session,
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionNumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               DateTime varReversalTransactionDate,
               int varCalendarID,
               int varCalendarDetailID,
               byte varPaymentReceiptID,
               string varRemark,
               string varReversalRemark,
           byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID,
               int varBankDetailID,
               int varCashDetailID,
               string varInstrumentNumber,
               DateTime varInstrumentDate,
              byte varCurrencyID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TPerformanceBonus_Payment";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);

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
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
                objLogin_Information = null;
            }

        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TIncentive_Payment_QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session,
            int varOrganizationUnitID,
            int varPerformanceBonusPaymentID,
            int varReferenceID,
            byte varStatusID,
            byte varPaymentReceiptID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeIncentive_Payment_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", varPerformanceBonusPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeIncentive_Payment_Search
            (
               System.Web.SessionState.HttpSessionState Session,
               int varOrganizationUnitID,
               int varProcessEmployeePaymentReceiptID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionNumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               DateTime varReversalTransactionDate,
               int varCalendarID,
               int varCalendarDetailID,
               byte varPaymentReceiptID,
               string varRemark,
               string varReversalRemark,
           byte varPaymentReceiptRouteID,
               byte varPaymentReceiptModeID,
               int varBankDetailID,
               int varCashDetailID,
               string varInstrumentNumber,
               DateTime varInstrumentDate,
              byte varCurrencyID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeIncentive_Payment";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TPerformanceBonus_Payment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptID", varPaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);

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
                SQL_MyDataAdapter.SelectCommand.Connection.Close();
                objLogin_Information = null;
            }

        }

        public int EmployeeIncentive_Payment_Delete
        (int varProcessEmployeePaymentReceiptID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TEmployeeIncentive_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PerformanceBonusPaymentID", varProcessEmployeePaymentReceiptID);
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
    }
}
