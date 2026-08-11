//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_MaterialManagement
{
    public class MM_MSupplier_AccountingInformation
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
            System.Web.SessionState.HttpSessionState Session,
            int varSupplierID,
            int varCompanyID,
            bool varDeactivate,
            int varGeneralLedgerAccountID,
            int varAuthorizationGroupID,
            int varCashManagementGroupID,
            int varReleaseGroupID,
            int varDunningProcedureID,
            short varStatementFrequency,
            byte varStatementFrequencyDurationID,
            int varPaymentToleranceGroupID,
            bool varIndividualPayment,
            bool varBlockPayment,
            int varBlockReasonUserDefinedTypeID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_msupplier_account_info";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInformation);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@CashManagementGroupID", varCashManagementGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ReleaseGroupID", varReleaseGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@DunningProcedureID", varDunningProcedureID);
                SQL_MyCommand.Parameters.AddWithValue("@StatementFrequency", varStatementFrequency);
                SQL_MyCommand.Parameters.AddWithValue("@StatementFrequencyDurationID", varStatementFrequencyDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentToleranceGroupID", varPaymentToleranceGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@IndividualPayment", varIndividualPayment);
                SQL_MyCommand.Parameters.AddWithValue("@BlockPayment", varBlockPayment);
                SQL_MyCommand.Parameters.AddWithValue("@BlockReasonUserDefinedTypeID", varBlockReasonUserDefinedTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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

        public int Update
        (
            System.Web.SessionState.HttpSessionState Session,
           int varSupplierID,
            int varCompanyID,
            bool varDeactivate,
            int varGeneralLedgerAccountID,
            int varAuthorizationGroupID,
            int varCashManagementGroupID,
            int varReleaseGroupID,
            int varDunningProcedureID,
            short varStatementFrequency,
            byte varStatementFrequencyDurationID,
            int varPaymentToleranceGroupID,
            bool varIndividualPayment,
            bool varBlockPayment,
            int varBlockReasonUserDefinedTypeID
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_msupplier_account_info";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@CashManagementGroupID", varCashManagementGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ReleaseGroupID", varReleaseGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@DunningProcedureID", varDunningProcedureID);
                SQL_MyCommand.Parameters.AddWithValue("@StatementFrequency", varStatementFrequency);
                SQL_MyCommand.Parameters.AddWithValue("@StatementFrequencyDurationID", varStatementFrequencyDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentToleranceGroupID", varPaymentToleranceGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@IndividualPayment", varIndividualPayment);
                SQL_MyCommand.Parameters.AddWithValue("@BlockPayment", varBlockPayment);
                SQL_MyCommand.Parameters.AddWithValue("@BlockReasonUserDefinedTypeID", varBlockReasonUserDefinedTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
                int varSupplierID,
                int varCompanyID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_msupplier_account_info";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //New Added Code//

                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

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
                int varSupplierID,
                int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_msupplier_account_info";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_AccountingInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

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
    }
}
