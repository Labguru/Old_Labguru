using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_TDirectSaleInvoice
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varSalesPersonID,
                decimal varBaseAmount,
                decimal varTaxChargesAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                string varRemark,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                decimal varAdjustmentAmount,
                byte varFormID,
                out string varItemRequestTransactionNumber,
                out int varDirectSaleInvoiceID,
                out int varDirectSaleReferenceID,
                int varSaleTypeGroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                bool varAuthorize
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TItemDirectSaleInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                //SQL_MyCommand.Parameters.AddWithValue("@ConsumptionTypeID", varConsumptionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonID", varSalesPersonID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TaxChargesAmount", varTaxChargesAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);

                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SaleTypeGroupID", varSaleTypeGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);//Added bY VivEK
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DirectSaleInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DirectSaleInvoiceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DirectSaleReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DirectSaleReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();
                varItemRequestTransactionNumber = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
                varDirectSaleInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@DirectSaleInvoiceID"].Value);
                varDirectSaleReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@DirectSaleReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varOrganizationUnitID, varCustomerID, varAuthorize, Session, varDirectSaleReferenceID, varDirectSaleInvoiceID, varTransactiondate, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnval == 0)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleInvoiceID, varDirectSaleReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }

                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varDirectSaleInvoiceID, varDirectSaleReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varItemRequestTransactionNumber = "";
                varDirectSaleInvoiceID = 0;
                varDirectSaleReferenceID = 0;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varItemRequestTransactionNumber = "";
                varDirectSaleInvoiceID = 0;
                varDirectSaleReferenceID = 0;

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
            int varOrganizationUnitID,
            int varDirectSaleInvoiceID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            int varCustomerID,
            int varBranchID,
            int varPaytermID,
            int varGroupTCDID,
            int varOldGroupTCDID,
            byte varCurrencyID,
            decimal varExchangeRate,
            int varSalesPersonID,
            decimal varBaseAmount,
            decimal varTaxChargesAmount,
            decimal varDiscountAmount,
            decimal varNetAmount,
            string varRemark,
            int varSaleTypeGroupID,
            bool varAutomaticNumberingSystem,
            decimal varAdjustmentAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
            bool varAuthorize,
            byte varFormID
        )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TItemDirectSaleInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonID", varSalesPersonID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TaxChargesAmount", varTaxChargesAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SaleTypeGroupID", varSaleTypeGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);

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
                    returnVal = Save_Detail_Information(varOrganizationUnitID, varCustomerID, varAuthorize, Session, varReferenceID, varDirectSaleInvoiceID, varTransactiondate, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varOldGroupTCDID != varGroupTCDID)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varDirectSaleInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);
                }

                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varDirectSaleInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
                    }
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
            (
             int varDirectSaleInvoiceID,
             int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TItemDirectSaleInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varDirectSaleInvoiceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceNumber,
                DateTime varEntryDate,
                short varConsumptionTypeID,
                int varCustomerID,
                int varBranchID,
                int varPaytermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varSalesPersonID,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                string varReversalRemark,
                string varRemark,
                byte varFormID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemDirectSaleInvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsumptionTypeID", varConsumptionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonID", varSalesPersonID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormID", varFormID);//Added bY VivEK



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
                int varDirectSaleInvoicedetailID,
                int varReferenceID,
                int varDirectSaleInvoiceID,
                int varCustomerID,
                int varSituationID,
                string varRefDocNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemDirectSaleInvoicedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleInvoicedetailID", varDirectSaleInvoicedetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);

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
                int varOrganizationUnitID,
                int varCustomerID,
                bool varAuthorize,
                System.Web.SessionState.HttpSessionState Session,
                int varReferenceID,
                int varDirectSaleInvoiceID,
                DateTime varTransactionDate,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varDirectSaleInvoicedetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            BL_MaterialManagement.MM_TDirectStockTransfer dst = new MM_TDirectStockTransfer();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleInvoicedetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_TItemDirectSaleInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleInvoicedetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleInvoicedetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleInvoicedetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TItemDirectSaleInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", objLogin_Information.LocalCurrencyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCD"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Maximum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Maximum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Minimum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Minimum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleUOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleUOMID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaledetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaledetailID"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@DirectSaleInvoicedetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@DirectSaleInvoicedetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varDirectSaleInvoicedetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@DirectSaleInvoicedetailID"].Value);
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleInvoicedetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TItemDirectSaleInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleInvoicedetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleInvoicedetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleUOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleUOMID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }

                //For Asset Movement
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    dst.Save_Assets_Transferred(varOrganizationUnitID, varAuthorize, Session, varReferenceID, SQL_MyDataSet_Detail_Information,
                //       SQL_MyTran, SQL_MyConnection, Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]), varTransactionDate,
                //       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), 1, varCustomerID);
                //}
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

        public DataSet Search_Scheduling_Information
          (
            System.Web.SessionState.HttpSessionState Session,
             int varModuleID,
             int varModuleReferenceID,
             bool varIncludeTCDDetail,
             int varGroupTCDID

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_costcenter_schedule_tcd_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeTCDDetail", varIncludeTCDDetail);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
          (
            System.Web.SessionState.HttpSessionState Session,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varDirectSaleInvoiceID,
            int varLoginReferenceID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID,
            int varPartyID,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemDirectSaleInvoice_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSaleInvoice));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varPartyID);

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

        public int Check_PP_MProductStructure_Items_Available
          (
            System.Web.SessionState.HttpSessionState Session,
            int varOrganizationUnitID,
            int varParentProductStructureID,
            int varProductStructureID,
            out bool varAllItemsAvailable,
            out string varItemCode,
            out string varItem
       )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_PP_mproductstructure_items_available";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;



                SQL_MyCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentProductStructureID", varParentProductStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductStructureID", varProductStructureID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AllItemsAvailable", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@AllItemsAvailable"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ItemCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Item", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@Item"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();

                varAllItemsAvailable = Convert.ToBoolean(SQL_MyCommand.Parameters["@AllItemsAvailable"].Value);
                varItemCode = SQL_MyCommand.Parameters["@ItemCode"].Value.ToString();
                varItem = SQL_MyCommand.Parameters["@Item"].Value.ToString();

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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varAllItemsAvailable = false;
                varItemCode = "";
                varItem = "";

            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varAllItemsAvailable = false;
                varItemCode = "";
                varItem = "";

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

        public decimal Check_For_MM_TItemDirectSaleInvoice(int varDirectSaleInvoiceID, int varReferenceID, DateTime varTransactionDate,
            int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID)
        {
            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_TItemDirectSaleInvoice](" + varDirectSaleInvoiceID + "," + varReferenceID + "," + "'" + varTransactionDate + "', " + varBarcodeID + "," + varBarcodeDetailID + ",'" + varBarcodeNo + "', " + varItemID + "" + "," + varSituationID + ")";
                return varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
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

        public int Check_For_MM_TItemDirectSaleInvoice_Reve(int varDirectSaleInvoiceID, int varReferenceID, DateTime varTransactionDate,
                int varBarcodeID, int varBarcodeDetailID, string varBarcodeNo, int varItemID, byte varSituationID)
        {
            int varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_TItemDirectSaleInvoice_Reve](" + varDirectSaleInvoiceID + "," + varReferenceID + "," + "'" + varTransactionDate + "', " + varBarcodeID + "," + varBarcodeDetailID + ",'" + varBarcodeNo + "', " + varItemID + "" + "," + varSituationID + ")";
                return varRetValue = Convert.ToInt32(SQL_MyCommand.ExecuteScalar());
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

        public int Update_ReturnUnits
       (
           System.Web.SessionState.HttpSessionState Session,
           int varDirectSaleInvoicedetailID,
           int varReferenceID,
           int varDirectSaleInvoiceID,
           int varItemID,
           string varBarcodeNo,
           decimal varReturnUnits,
           string varReason,
           Int16 varReturnById
       )
        {
            int returnVal = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "MM_TDirectSaleInvoiceDetail_Return";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoicedetailID", varDirectSaleInvoicedetailID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReturnUnits", varReturnUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Reason", varReason);
                SQL_MyCommand.Parameters.AddWithValue("@ReturnById", varReturnById);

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

        public int Update_Rate
      (
          System.Web.SessionState.HttpSessionState Session,
            int varSSCID,
            int varReferenceID,
            int varModuleID,
            int varChangesDoneByID,
            decimal varAmount,
            decimal varTCDAmount,
            decimal varItemTCDAmount,
            decimal varTCDDiscountAmount,
            decimal varItemTCDDiscountAmount,
            decimal varAdjustmentAmount,
            DataSet dt,
            DataSet SQL_MyDataSet_InvoiceTCDDetail_Information
      )
        {
            int returnVal = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "MM_TUpdateDetails_AfterAuthorize";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleDetailID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ChangeDoneByID", varChangesDoneByID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Rate", 0);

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
                    returnVal = Update_Rate_Detail_Information(varSSCID, varReferenceID, varModuleID, varChangesDoneByID, dt, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)varSSCID, (short)varSSCID, varModuleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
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

        public int Update_Rate_Detail_Information
           (
               int varSSCID,
               int varReferenceID,
               int varModuleID,
               int varChangesDoneByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "MM_TUpdateDetails_AfterAuthorize";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SSCID", varSSCID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChangeDoneByID", varChangesDoneByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDDiscountAmount", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdjustmentAmount", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SituationID", 1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"].ToString()));
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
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


        public bool Check_SD_MCustomer_Credit_Block(int varCustomerID,
                                                          int varCompanyID
                                                          )
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_SD_MCustomer_Credit_Block] (" + varCustomerID + "," + varCompanyID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }

        public int Detail_Information_ON_Customer_Chenge
     (int varReferenceID,
      int varDirectSaleInvoiceID,
      int varDirectSaleInvoicedetailID
     )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TItemDirectSaleInvoiceDetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoiceID", varDirectSaleInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleInvoicedetailID", varDirectSaleInvoicedetailID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
    }
}
