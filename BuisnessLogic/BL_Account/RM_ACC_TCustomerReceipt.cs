//Checked
//Remove code from insert, update, delete , select
//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class RM_ACC_TCustomerAdvanceReceipt
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                byte varStatusID,
                short varReceiptCategorySoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReferenceDocumentDate,
                int varReceiptTypeUserDefineTypeID,
                int varCustomerID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varReciptAmount,
                byte varPaymentReceiptRouteID,
                int varBankCashAccountDefinitionID,
                byte varPaymentReceiptModeID,
                DateTime varPostingDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varInstrumentAmount,
                string varMICRNumber,
                string varBankName,
                decimal varCharge,
                string varRemark,
                short varAuthorizationByID,
		        DateTime varAuthorizationDate,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                //DataSet SQL_MyDataSet_Detail_Information,
                out string varCustomerReceiptTransactionNumber)
        {
            BL_Common.Login_Information_1 objLogin_Information_1 = new BL_Common.Login_Information_1();
            objLogin_Information_1 = (Session["Login_Information"] as BL_Common.Login_Information_1);

            int returnval = 0;
            int varCustomerReceiptID = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_RM_ACC_TCustomerRecipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information_1.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information_1.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptCategorySoftwareSubComponentID", varReceiptCategorySoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceDocumentDate", varReferenceDocumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeUserDefineTypeID", varReceiptTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@ReciptAmount", varReciptAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PostingDate", varPostingDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentAmount", varInstrumentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@MICRNumber", varMICRNumber);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@Charge", varCharge);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information_1.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information_1.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationByID", varAuthorizationByID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationDate", varAuthorizationDate);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerReceiptTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CustomerReceiptTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerReceiptID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerReceiptID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varCustomerReceiptTransactionNumber = SQL_MyCommand.Parameters["@CustomerReceiptTransactionNumber"].Value.ToString();

                varCustomerReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerReceiptID"].Value);
                //New Added Code//
                //returnval = Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, (int)SQL_MyCommand.Parameters["@CustomerReceiptID"].Value, objLogin_Information_1.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                //add this case at the end of all the transaction
                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, varCustomerReceiptID, objLogin_Information_1.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran);
                }
                
                if (returnval == 0)
                {
                    SQL_MyTran.Commit();
                }
                else
                {
                    SQL_MyTran.Rollback();
                }
            }
            catch (SqlException ex)
            {
                //New Added Code//
                SQL_MyTran.Rollback();
                //New Added Code//
                returnval = ex.Number;
                varCustomerReceiptTransactionNumber = "";
                varCustomerReceiptID = 0;
            }
            catch
            {
                //New Added Code//
                SQL_MyTran.Rollback();
                //New Added Code//
                returnval = -1;
                varCustomerReceiptTransactionNumber = "";
                varCustomerReceiptID = 0;
            }
            finally
            {
                SQL_MyCommand.Connection.Close();
                objLogin_Information_1 = null;
            }
            return returnval;
       
        }

        public int Update
            (
            System.Web.SessionState.HttpSessionState Session,
                int varCustomerReceiptID,
                int varReferenceID,
                byte varStatusID,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                DateTime varReferenceDocumentDate,
                int varReceiptTypeUserDefineTypeID,
                int varCustomerID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varReciptAmount,
                byte varPaymentReceiptRouteID,
                int varBankCashAccountDefinitionID,
                byte varPaymentReceiptModeID,
                DateTime varPostingDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                decimal varInstrumentAmount,
                string varMICRNumber,
                string varBankName,
                decimal varCharge,
                string varRemark,
                bool varIsAuthorize)
            //, DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information_1 objLogin_Information_1 = new BL_Common.Login_Information_1();
            objLogin_Information_1 = (Session["Login_Information"] as BL_Common.Login_Information_1);

            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_RM_ACC_TCustomerRecipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceDocumentDate", varReferenceDocumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeUserDefineTypeID", varReceiptTypeUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@ReciptAmount", varReciptAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PostingDate", varPostingDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentAmount", varInstrumentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@MICRNumber", varMICRNumber);
                SQL_MyCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyCommand.Parameters.AddWithValue("@Charge", varCharge);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information_1.LoginUserID);

                SQL_MyCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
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
                //returnVal = Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, (int)SQL_MyCommand.Parameters["@CustomerReceiptID"].Value, objLogin_Information_1.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                //add this case at the end of all the transaction
                if (varIsAuthorize == true)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, varCustomerReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    SQL_MyTran.Commit();
                }
                else
                {
                    SQL_MyTran.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                //New Added Code//
                SQL_MyTran.Rollback();
                //New Added Code//
                returnVal = ex.Number;
            }
            catch
            {
                //New Added Code//
                SQL_MyTran.Rollback();
                //New Added Code//
                returnVal = -1;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                objLogin_Information_1 = null;
            }
            return returnVal;
        }

        public int Delete
            (int varCustomerReceiptID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_RM_ACC_TCustomerRecipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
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
                    SQL_MyCommand.Connection.Close();
                }
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerReceiptID,
                byte varStatusID,
                short varReceiptCategorySoftwareSubComponentID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varReceiptTypeUserDefineTypeID,
                int varCustomerID,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankCashAccountDefinitionID,
                byte varPaymentReceiptModeID,
                DateTime varPostingDate,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                string varMICRNumber,
                string varBankName,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information_1 objLogin_Information_1 = new BL_Common.Login_Information_1();
            objLogin_Information_1 = (Session["Login_Information"] as BL_Common.Login_Information_1);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();


                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TCustomerRecipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information_1.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information_1.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information_1.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information_1.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceiptCategorySoftwareSubComponentID", varReceiptCategorySoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceiptTypeUserDefineTypeID", varReceiptTypeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PostingDate", varPostingDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MICRNumber", varMICRNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankName", varBankName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);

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
                objLogin_Information_1 = null;
            }
         }


        //public DataSet Search_Detail_Information
        //            (byte objLogin_Information_1.OrganizationLanguageID,
        //                byte objLogin_Information_1.LoginLanguageID,
        //                int varCustomerReceiptID
        //            )
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TCustomerAdvanceReceiptdetail";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information_1.LoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information_1.OrganizationLanguageID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return returnDataSet;
        //}

        //public int Save_Detail_Information
        //    (   short (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt,
        //        int varCustomerReceiptID,
        //        short objLogin_Information_1.LoginUserID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        SqlTransaction SQL_MyTran
        //    )
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {   //$$$ Check case for delete 
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
        //            {
        //                //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
        //                //{
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_RM_ACC_TCustomerAdvanceReceiptdetail";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);

        //                SQL_MyCommand_DetailInformation.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }

        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //                //}
        //            }
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"].ToString()) == 0)
        //                && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
        //            //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_RM_ACC_TCustomerAdvanceReceiptdetail";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerReceiptID", varCustomerReceiptID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information_1.LoginUserID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information_1.LoginUserID);

        //                SQL_MyCommand_DetailInformation.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }

        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //            }

        //                //$$$ Check case for update
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_update_RM_ACC_TCustomerAdvanceReceiptdetail";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information_1.LoginUserID);

        //                SQL_MyCommand_DetailInformation.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }
        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    return returnVal;
        //}

        //public bool One_Time_Supplier(int varSupplierCustomerAccountDefinationID)
        //{

        //    bool varRetValue;
        //    SqlCommand SQL_MyCommand = new SqlCommand();
        //    try
        //    {
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = BL_Common.Login_Information_1.SQL_MyConnection;
        //        if (SQL_MyCommand.Connection.State != ConnectionState.Open)
        //            SQL_MyCommand.Connection.Open();

        //        SQL_MyCommand.CommandText = "select [dbo].[fn_check_onetimesupplier_exist](" + varSupplierCustomerAccountDefinationID + ")";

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

        //public int Update(short p, int varReferenceID, byte varSuppDirectInvoiceCategoryID, int varInvoiceTypeUserDefineTypeID, int varNumberingsystemID, string varTransactionnumber, DateTime varTransactiondate, string varReferenceEntryNumber, DateTime varEntryDate, int varSupplierID, int varPayTermID, byte varCurrencyID, Decimal varExchangeRate, byte varPaymentMethodID, byte varPaymentReceiptModeID, byte varPaymentReceiptRouteID, byte varRoundTypeID, bool varElectronicPayment, string varRemark, short objLogin_Information_1.LoginUserID, DataSet SQL_MyDataSet_Detail_Information)
        //{
        //    throw new NotImplementedException();
        //}   
    }
}