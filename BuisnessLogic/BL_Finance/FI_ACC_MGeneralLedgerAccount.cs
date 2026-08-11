using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_MGeneralLedgerAccount
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                bool varPreExist,
                string varParticulars,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varGeneralLedgerAccountCode,
                out int varGeneralLedgerAccountID,
                string  varGSTNumber,
                string varPANNumber, int varMISAccountGroupID,
                 string varSelectedReportNameList
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_ACC_mgeneralledgeraccount";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PostingAccountTypeID", varPostingAccountTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PreExist", varPreExist);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@MISAccountGroupID", varMISAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedReportList", varSelectedReportNameList);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@GeneralLedgerAccountCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@GeneralLedgerAccountCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@GeneralLedgerAccountID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@GeneralLedgerAccountID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.AddWithValue("@GSTNumber", varGSTNumber);
                SQL_MyCommand.Parameters.AddWithValue("@PANNumber", varPANNumber);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varGeneralLedgerAccountCode = SQL_MyCommand.Parameters["@GeneralLedgerAccountCode"].Value.ToString();
                varGeneralLedgerAccountID = Convert.ToInt32(SQL_MyCommand.Parameters["@GeneralLedgerAccountID"].Value);

                SQL_MyCommand.Transaction.Commit();

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varGeneralLedgerAccountCode = "";
                varGeneralLedgerAccountID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varGeneralLedgerAccountCode = "";
                varGeneralLedgerAccountID = 0;
                SQL_MyCommand.Transaction.Commit();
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
            (int varGeneralLedgerAccountID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGSTNumber,
                string varPANNumber,int varMISAccountGroupID,
                string varSelectedReportNameList)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_ACC_mgeneralledgeraccount";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PostingAccountTypeID", varPostingAccountTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@GSTNumber", varGSTNumber);
                SQL_MyCommand.Parameters.AddWithValue("@PANNumber", varPANNumber);
                SQL_MyCommand.Parameters.AddWithValue("@MISAccountGroupID", varMISAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedReportList", varSelectedReportNameList);
                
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
            (int varGeneralLedgerAccountID,
              string varSelectedReportNameList)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_FI_ACC_mgeneralledgeraccount";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedReportList", varSelectedReportNameList);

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
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varChartofaccountID,
                int varAccountGroupID,
                string varCode,
                string varDescription,
                string varLegacyCode,
                byte varControlAccountTypeID,
                byte varPostingAccountTypeID,
                string varParticulars,
                bool varForQuickSearch,
                byte varExcludeControlAccountTypeID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_ACC_mgeneralledgeraccount";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PostingAccountTypeID", varPostingAccountTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeControlAccountTypeID", varExcludeControlAccountTypeID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetMapping_GenrealLedgerAccount_search
         (
             int varGenrealLedgerAccountID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MGeneralLedgerAccount_ReportType_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

             
               
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenrealLedgerAccountID", varGenrealLedgerAccountID);
              
                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

               
               return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
              

            }
            catch (Exception ex)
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


        public DataSet QuickSearch
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCompanyID,
                string varCodeDescription,
                int varChartOfAccountID,
                byte varControlAccountTypeID,
                bool varParentWise,
                int varParentAccountGroup1ID,
                int varParentAccountGroup2ID,
                int varParentAccountGroup3ID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MGeneralLedgerAccount_QuickSearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentWise", varParentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroup1ID", varParentAccountGroup1ID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroup2ID", varParentAccountGroup2ID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroup3ID", varParentAccountGroup3ID);

                returnDataAdapter = SQL_MyDataAdapter;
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
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet QuickSearch_New
           (
               int varCompanyID,
               string varCodeDescription,
               int varChartOfAccountID,
               byte varControlAccountTypeID,
               int varSituationID   ,
               out SqlDataAdapter returnDataAdapter,
            int varOrganizationUnitID,
            int varLoginRoleID,
            int varLoginUserID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MGeneralLedgerAccount_QuickSearch_New";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleID", varLoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                



                returnDataAdapter = SQL_MyDataAdapter;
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
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet GetMapping_GenrealLedgerAccount(int varGenrealLedgerAccountID, out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MGeneralLedgerAccount_ReportMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenrealLedgerAccountID", varGenrealLedgerAccountID);


                returnDataAdapter = SQL_MyDataAdapter;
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
            }
            returnDataAdapter = SQL_MyDataAdapter;
             
            return returnDataSet;
        }



        public DataSet QuickSearch_Bank_Cash
    (
        short varSoftwareSubComponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageID,
        int varCompanyID,
        string varCodeDescription,
        int varChartOfAccountID,
        byte varControlAccountTypeID,
        bool varParentWise,
        int varAccountDefinationUsageTypeID,
        int varSituationID,        
        out SqlDataAdapter returnDataAdapter
    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_Select_FI_ACC_MGeneralLedgerAccount_Bank_Cash_QuickSearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ControlAccountTypeID", varControlAccountTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentWise", varParentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);                

                returnDataAdapter = SQL_MyDataAdapter;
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
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

      

        public bool Check_Parent_Child_Relation
            (int varAccountGroupID,
                int varChartOfAccountID,
                int varControlAccountTypeID
            )
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_FI_ACC_MAccountGroup_ControAccountType_Valid] (" + varAccountGroupID + "," + varChartOfAccountID + "," + varControlAccountTypeID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }

        public bool Check_GeneralLedgerAccount_Mapping(int varGeneralLedgerAccountID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_FI_ACC_MGeneralLedgerAccount_Mapped](" + varGeneralLedgerAccountID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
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



        public bool Check_Accountdefination_GL(
            System.Web.SessionState.HttpSessionState Session,
            int varReferenceID,
            byte varCurrencyID,
            short varSoftwaresubcomponentID,
            byte varOneTimeRegularID,
            int varModuleID,
            DateTime varTransactionDate,
            int varPageOrganizationUnitID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand.CommandType = CommandType.Text;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@PageOrganizationUnitID", varPageOrganizationUnitID);
                SQL_MyCommand.CommandText = "select [dbo].[fn_Common_GeneralLedgerAccount_Exists]( @ReferenceID, @CurrencyID, @SoftwaresubcomponentID, @OneTimeRegularID, @ModuleID, @TransactionDate,@PageOrganizationUnitID)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_accountdefination_GL](" + varGeneralLedgerAccountID + "," + varRefDocSoftwareSubComponentID + "," + varRefDocID + "," + varReferenceID + "," + varLoginFinancialYearID + "," + varLoginCompanyID + "," + varLoginWarehouseID + "," + varLoginOrganizationUnitID + "," + varCurrencyID + "," + varOneTimeRegularID + ",'" + varTransactionDate + "'," + varAccountDefinationUsageTypeID + "," + varCreditDebitID + "," + objLogin_Information.LoginUserID + "," + varSituationID + ")";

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

        public bool Check_UsageGeleralLedgerAccountExists(
           DateTime varTransactionDate,
            int varAccountDefinationUsageTypeID,
            int varOrganizationUnitID
            )
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {  
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                
                SQL_MyCommand.CommandText = "select [dbo].[fn_check_UsageGeleralLedgerAccountExists]( @TransactionDate, @AccountDefinationUsageTypeID, @OrganizationUnitID)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_accountdefination_GL](" + varGeneralLedgerAccountID + "," + varRefDocSoftwareSubComponentID + "," + varRefDocID + "," + varReferenceID + "," + varLoginFinancialYearID + "," + varLoginCompanyID + "," + varLoginWarehouseID + "," + varLoginOrganizationUnitID + "," + varCurrencyID + "," + varOneTimeRegularID + ",'" + varTransactionDate + "'," + varAccountDefinationUsageTypeID + "," + varCreditDebitID + "," + objLogin_Information.LoginUserID + "," + varSituationID + ")";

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
        
        public decimal Get_document_amount(
            System.Web.SessionState.HttpSessionState Session,
            int varModuleSoftwaresubcomponentID,
            int varModuleID,
            int varModuleReferenceID,
            int varModuleDetailID,
            decimal varModuleAmount,
            int varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            decimal varRefDocAmount,
            DateTime varAsOnDate)
        {

            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand.CommandType = CommandType.Text;

                SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleAmount", varModuleAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocAmount", varRefDocAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", 2);

                SQL_MyCommand.CommandText = "select [dbo].[fn_get_document_amount]( @ModuleSoftwaresubcomponentID, @ModuleID, @ModuleReferenceID, @ModuleDetailID, @ModuleAmount, @RefDocSoftwaresubcomponentID, @RefDocID, @RefDocReferenceID, @RefDocDetailID, @RefDocAmount, @AsOnDate, @SituationID)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_accountdefination_GL](" + varGeneralLedgerAccountID + "," + varRefDocSoftwareSubComponentID + "," + varRefDocID + "," + varReferenceID + "," + varLoginFinancialYearID + "," + varLoginCompanyID + "," + varLoginWarehouseID + "," + varLoginOrganizationUnitID + "," + varCurrencyID + "," + varOneTimeRegularID + ",'" + varTransactionDate + "'," + varAccountDefinationUsageTypeID + "," + varCreditDebitID + "," + objLogin_Information.LoginUserID + "," + varSituationID + ")";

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


        public bool Check_FI_ACC_ControlAccountType_GeneralLedger_Exists(
            byte varControlAccountTypeID,
            int varChartOfAccountID,
            int varExcludeGeneralLedgerAccountID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_FI_ACC_ControlAccountType_GeneralLedger_Exists](" + varControlAccountTypeID + " , " + varChartOfAccountID + ", " + varExcludeGeneralLedgerAccountID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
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

        public bool Check_ACC_MGeneralLedgerAccount_deactivate
         (
         int varCompanyID,
         int varGeneralLedgerAccountID
         )
        {
            bool varRetValue;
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_Acc_mgeneralledgeraccount_deactivate](" + varCompanyID + "," + varGeneralLedgerAccountID + ")";
                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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

        public byte Check_Accountdefination_GL_MM(
           System.Web.SessionState.HttpSessionState Session,
           int varGeneralLedgerAccountID,
           short varRefDocSoftwareSubComponentID,
           int varRefDocID,
           int varReferenceID,
           int varLoginFinancialYearID,
           int varLoginCompanyID,
           int varLoginWarehouseID,
           int varLoginOrganizationUnitID,
           byte varCurrencyID,
           byte varOneTimeRegularID,
           DateTime varTransactionDate,
           byte varAccountDefinationUsageTypeID,
           byte varCreditDebitID,
           byte varSituationID,
           int varPageOrganizationUnitID)
        {

            byte varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginFinancialYearID", varLoginFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginWarehouseID", varLoginWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", varCreditDebitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand.Parameters.AddWithValue("@PageOrganizationUnitID", varPageOrganizationUnitID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_accountdefination_GL]( @GeneralLedgerAccountID, @RefDocSoftwareSubComponentID, @RefDocID, @ReferenceID, @LoginFinancialYearID, @LoginCompanyID, @LoginWarehouseID, @LoginOrganizationUnitID, @CurrencyID, @OneTimeRegularID, @TransactionDate, @AccountDefinationUsageTypeID, @CreditDebitID, @LoginUserID, @SituationID,@PageOrganizationUnitID)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_accountdefination_GL](" + varGeneralLedgerAccountID + "," + varRefDocSoftwareSubComponentID + "," + varRefDocID + "," + varReferenceID + "," + varLoginFinancialYearID + "," + varLoginCompanyID + "," + varLoginWarehouseID + "," + varLoginOrganizationUnitID + "," + varCurrencyID + "," + varOneTimeRegularID + ",'" + varTransactionDate + "'," + varAccountDefinationUsageTypeID + "," + varCreditDebitID + "," + objLogin_Information.LoginUserID + "," + varSituationID + ")";

                varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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

        public decimal Reverify_Debit_Credit_Amount(
            int ModuleReferenceID,
            int ModuleID,
            int ModuleSoftwareSubComponentID,
            string RefDocNumber
            )
        {

            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {               
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", ModuleReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", ModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", ModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocNumber", RefDocNumber);        

                SQL_MyCommand.CommandText = "select [dbo].[fn_Reverify_Debit_Credit_Amount]( @ModuleReferenceID, @ModuleID, @ModuleSoftwareSubComponentID, @RefDocNumber)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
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
