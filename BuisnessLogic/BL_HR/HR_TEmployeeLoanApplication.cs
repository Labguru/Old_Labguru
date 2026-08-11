using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_TEmployeeLoanApplication
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
             (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                byte varLanguageID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                decimal varInterestInstallmentAmount,
                decimal varNoOfInterestInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                decimal varInterestRate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                decimal varRecoveryInterestInstallmentAmount,
                decimal varRecoveryNoOfInterestInstallment,
                decimal varPanelInterestRate,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varFromAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varLoanApplicationTransactionNumber,
                out int varLoanApplicationID)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_tloanapplication";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@LoanSetupID", varLoanSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PrincipalInstallmentAmount", varPrincipalInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfPrincipalInstallment", varNoOfPrincipalInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@InterestInstallmentAmount", varInterestInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfInterestInstallment", varNoOfInterestInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SanctionDate", varSanctionDate);
                SQL_MyCommand.Parameters.AddWithValue("@SanctionAmount", varSanctionAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Exception", varException);
                SQL_MyCommand.Parameters.AddWithValue("@InterestRate", varInterestRate);
                SQL_MyCommand.Parameters.AddWithValue("@InterestCalculationID", varInterestCalculationID);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryEffectiveFrom", varRecoveryEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryEffectiveTo", varRecoveryEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryPrincipalInstallmentAmount", varRecoveryPrincipalInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryNoOfPrincipalInstallment", varRecoveryNoOfPrincipalInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryInterestInstallmentAmount", varRecoveryInterestInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryNoOfInterestInstallment", varRecoveryNoOfInterestInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestRate", varPanelInterestRate);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestEffectiveFrom", varPanelInterestEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestEffectiveTo", varPanelInterestEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LoanApplicationTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@LoanApplicationTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@LoanApplicationID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@LoanApplicationID"].Direction = ParameterDirection.Output;




                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varLoanApplicationTransactionNumber = SQL_MyCommand.Parameters["@LoanApplicationTransactionNumber"].Value.ToString();
                varLoanApplicationID = Convert.ToInt32(SQL_MyCommand.Parameters["@LoanApplicationID"].Value);

                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varReferenceID, varLoanApplicationID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

                if ( returnval == 0 && varFromAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varLoanApplicationID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varLoanApplicationTransactionNumber = "";
                varLoanApplicationID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varLoanApplicationTransactionNumber = "";
                varLoanApplicationID = 0;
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
                int varLoanApplicationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                decimal varAmount,
                byte varDurationID,
                decimal varPrincipalInstallmentAmount,
                decimal varNoOfPrincipalInstallment,
                decimal varInterestInstallmentAmount,
                decimal varNoOfInterestInstallment,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                decimal varSanctionAmount,
                bool varException,
                decimal varInterestRate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                decimal varRecoveryPrincipalInstallmentAmount,
                decimal varRecoveryNoOfPrincipalInstallment,
                decimal varRecoveryInterestInstallmentAmount,
                decimal varRecoveryNoOfInterestInstallment,
                decimal varPanelInterestRate,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                 bool varFromAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_Document_Detail_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_tloanapplication";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@LoanSetupID", varLoanSetupID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PrincipalInstallmentAmount", varPrincipalInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfPrincipalInstallment", varNoOfPrincipalInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@InterestInstallmentAmount", varInterestInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfInterestInstallment", varNoOfInterestInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SanctionDate", varSanctionDate);
                SQL_MyCommand.Parameters.AddWithValue("@SanctionAmount", varSanctionAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Exception", varException);
                SQL_MyCommand.Parameters.AddWithValue("@InterestRate", varInterestRate);
                SQL_MyCommand.Parameters.AddWithValue("@InterestCalculationID", varInterestCalculationID);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryEffectiveFrom", varRecoveryEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryEffectiveTo", varRecoveryEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryPrincipalInstallmentAmount", varRecoveryPrincipalInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryNoOfPrincipalInstallment", varRecoveryNoOfPrincipalInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryInterestInstallmentAmount", varRecoveryInterestInstallmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RecoveryNoOfInterestInstallment", varRecoveryNoOfInterestInstallment);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestRate", varPanelInterestRate);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestEffectiveFrom", varPanelInterestEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@PanelInterestEffectiveTo", varPanelInterestEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
              

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();


                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varReferenceID, varLoanApplicationID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                if ( returnVal == 0 && varFromAuthorize == true)
                {
                    returnVal = Save_Document_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLoanapplication_DocumentDetail, varSoftwareSubComponentID, varLoanApplicationID, varReferenceID, varModifyByID, varModifyByID, SQL_MyDataSet_Document_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnVal == 0)
                    {
                        returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varLoanApplicationID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                 int varLoanApplicationID,
                 int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_tloanapplication";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);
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
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varLoanApplicationID,
                int varReferenceID,
                int varNumberingsystemID,
                byte varStatusID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varLoanSetupID,
                int varEmployeeID,
                byte varDurationID,
                int varRejectionReasonUserDefineTypeID,
                DateTime varSanctionDate,
                byte varInterestCalculationID,
                DateTime varRecoveryEffectiveFrom,
                DateTime varRecoveryEffectiveTo,
                DateTime varPanelInterestEffectiveFrom,
                DateTime varPanelInterestEffectiveTo,
                string varComments,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tloanapplication";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanSetupID", varLoanSetupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DurationID", varDurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SanctionDate", varSanctionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InterestCalculationID", varInterestCalculationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecoveryEffectiveFrom", varRecoveryEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecoveryEffectiveTo", varRecoveryEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PanelInterestEffectiveFrom", varPanelInterestEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PanelInterestEffectiveTo", varPanelInterestEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varComments);


                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varLoginUserid,
                int varLoanApplicationDetailID,
                int varReferenceID,
                int varLoanApplicationID 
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tloanapplicationdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanApplicationDetailID", varLoanApplicationDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);
              
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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
              short varSoftwareSubComponentID,
              int varReferenceID,
              int varLoanApplicationID,
              short varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanApplicationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_tloanapplicationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanApplicationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanApplicationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanApplicationDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_tloanapplicationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanApplicationID", varLoanApplicationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Legacy", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Legacy"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Effected", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Effected"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VoucherNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["VoucherNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanApplicationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_tloanapplicationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanApplicationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanApplicationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisbursementAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisbursementAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Legacy", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Legacy"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Effected", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Effected"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VoucherNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["VoucherNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Save_Document_Detail_Information
          (
            short varSoftwareSubComponentID,
            short varLoanAdvanceApplicationSSCID,
            int varLoanAdvanceApplicationID,
            int varLoanAdvanceApplicationReferenceID,
           short varCreatedbyID,
           short varModifyByID,
          DataSet SQL_MyDataSet_Detail_Information,
          SqlTransaction SQL_MyTran,  
          SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAdvanceApplicationID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_tloanapplication_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanApplicationID", varLoanAdvanceApplicationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAdvanceApplicationID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_tloanandadvanceapplication_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanAdvanceApplicationSSCID", varLoanAdvanceApplicationSSCID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanAdvanceApplicationID", varLoanAdvanceApplicationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanAdvanceApplicationReferenceID", varLoanAdvanceApplicationReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OverWrite", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OverWrite"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Submitted", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Submitted"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SubmissionDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SubmissionDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanSetupID"]) != 0) && varAmend == false)
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mloansetup_documentdetail";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoanSetupID", varLoanSetupID);
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupportedDocumentUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupportedDocumentUserDefineTypeID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMandatory"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                    //    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

    }
}
