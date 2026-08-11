using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_TMiscellaneousPurchase
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        
        public int Insert
            (
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingSystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                string varRemark,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet Common_TCD_Detail_DataSet,
                out string varMiscellaneousPurchaseTransactionNumber,
                out int varMiscellaneousPurchaseID,
                out int varMiscellaneousPurchaseReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TMiscellaneousPurchase";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemDetailID", varNumberingSystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseTypeID", varPurchaseTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@MiscellaneousPurchaseTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@MiscellaneousPurchaseTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MiscellaneousPurchaseID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@MiscellaneousPurchaseID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MiscellaneousPurchaseReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@MiscellaneousPurchaseReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varMiscellaneousPurchaseTransactionNumber = SQL_MyCommand.Parameters["@MiscellaneousPurchaseTransactionNumber"].Value.ToString();
                varMiscellaneousPurchaseID = Convert.ToInt32(SQL_MyCommand.Parameters["@MiscellaneousPurchaseID"].Value);
                varMiscellaneousPurchaseReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@MiscellaneousPurchaseReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varMiscellaneousPurchaseID, varMiscellaneousPurchaseReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, varCurrencyID, varExchangeRate, Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales));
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
                varMiscellaneousPurchaseTransactionNumber = ""; 
                varMiscellaneousPurchaseID = 0;
                varMiscellaneousPurchaseReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varMiscellaneousPurchaseTransactionNumber = "";
                varMiscellaneousPurchaseID = 0;
                varMiscellaneousPurchaseReferenceID = 0;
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

        public int Update
            (
                short varSoftwareSubComponentID,
                int varMiscellaneousPurchaseID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varPayTermID,
                int varOldGroupTCDID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                string varRemark,
                int varModifyByID,
                DataSet Common_TCD_Detail_DataSet,
                bool varAutomaticNumberingSystem
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TMiscellaneousPurchase";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MiscellaneousPurchaseID", varMiscellaneousPurchaseID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseTypeID", varPurchaseTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0)
                {
                    if (varOldGroupTCDID != varGroupTCDID)
                    {
                        returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varMiscellaneousPurchaseID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran); 
                    }

                    if (varGroupTCDID != 0)
                    {
                        returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varMiscellaneousPurchaseID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, varCurrencyID, varExchangeRate, Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales));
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
            }
            return returnVal;
        }

        public int Delete
            (
                int varMiscellaneousPurchaseID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TMiscellaneousPurchase";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MiscellaneousPurchaseID", varMiscellaneousPurchaseID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varMiscellaneousPurchaseID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varPurchaseTypeID,
                byte varOneTimeRegularID,
                int varSupplierID,
                string varSupplierName,
                DateTime varDueDate,
                byte varCurrencyID,
                int varPayTermID,
                int varGroupTCDID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TMiscellaneousPurchase";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MiscellaneousPurchaseID", varMiscellaneousPurchaseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseTypeID", varPurchaseTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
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
            }
        }
    }
}
