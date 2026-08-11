using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MSystemConfiguration_OU
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (int varOrganizationUnitID,
                byte varLoginLanguageID,
                int varTeethNumberSystem,
                string varBillingDetail,
                string varCustomerMessage,
                int varClassManagementID,
                int varClassAttributeID,
                string varOUReportTextInvoiceMessage,
                string varOUReportTextChallanMessage,
                bool varAllDeptsCompulsoryCheck,
                bool varChargeMTBTCases,
                bool varIsEnableVirtualAccount,
                string varBankAccountNumber
                )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MSystemConfiguration_OU";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberSystem);
                SQL_MyCommand.Parameters.AddWithValue("@BillingDetail", varBillingDetail);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerMessage", varCustomerMessage);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@OUReportTextInvoiceMessage", varOUReportTextInvoiceMessage);
                SQL_MyCommand.Parameters.AddWithValue("@OUReportTextChallanMessage", varOUReportTextChallanMessage);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeptCompulsory_Challan", varAllDeptsCompulsoryCheck);
                SQL_MyCommand.Parameters.AddWithValue("@ChargeMTBTCases", varChargeMTBTCases); 
                SQL_MyCommand.Parameters.AddWithValue("@IsEnableVirtualAccount", varIsEnableVirtualAccount);
                SQL_MyCommand.Parameters.AddWithValue("@BankAccountNumber", varBankAccountNumber);


                //Output Parameter                              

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

        public int Update
             (int varOrganizationUnitID,
              byte varLanguageID,
              int varTeethNumberSystem,
              string varBillingDetail,
              string varCustomerMessage,
              int varClassManagementID,
              int varClassAttributeID,
              string varEmailID,
              string varPassword,
              string varSenderName,
              string varHost,
              string varPortNo,
              bool varDeptINapp,
              bool varSkipProcess,
              bool varIssueReceiveAtOnce,
              string varOUReportTextInvoiceMessage,
              string varOUReportTextChallanMessage,
              bool varAllDeptsCompulsoryCheck,
              string varCC_EmailID,
              string varCC_PhoneNo,
              bool varQRCodeAVailable,
              bool varGeneratedCSIindividually,
              bool varCheckMTBTRedo,
              bool varCheckFOBRate,
              bool varAllowPastDateEntry,
              bool varAllowFutureDateEntry,
              int varDesignCategoryID,
              bool varGlaze,
              bool varRush,
              bool varAmount,
              bool varAllowCustomerChange,
              bool varAutoProcessOut,
              bool varUnknownReason, bool varCommunicationInvolved,
              string varEmailIDAligners,
              string varPasswordAligners,
              string varSenderNameAligners,
              string varHostAligners,
              string varPortAligners,
              bool varChargeMTBT,
              bool varIsEnableVirtualAccount,
              string varBankAccountNumber
              )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MSystemConfiguration_OU";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberSystem);
                SQL_MyCommand.Parameters.AddWithValue("@BillingDetail", varBillingDetail);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerMessage", varCustomerMessage);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@SenderName", varSenderName);
                SQL_MyCommand.Parameters.AddWithValue("@Host", varHost);
                SQL_MyCommand.Parameters.AddWithValue("@Port", varPortNo);
                SQL_MyCommand.Parameters.AddWithValue("@DeptINapp", varDeptINapp);
                SQL_MyCommand.Parameters.AddWithValue("@SkipProcess", varSkipProcess);
                SQL_MyCommand.Parameters.AddWithValue("@IssueReceiveAtOnce", varIssueReceiveAtOnce);
                SQL_MyCommand.Parameters.AddWithValue("@OUReportTextInvoiceMessage", varOUReportTextInvoiceMessage);
                SQL_MyCommand.Parameters.AddWithValue("@OUReportTextChallanMessage", varOUReportTextChallanMessage);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeptCompulsory_Challan", varAllDeptsCompulsoryCheck);
                SQL_MyCommand.Parameters.AddWithValue("@CC_EmailID", varCC_EmailID);
                SQL_MyCommand.Parameters.AddWithValue("@CC_PhoneNo", varCC_PhoneNo);
                SQL_MyCommand.Parameters.AddWithValue("@QRCodeAVailable", varQRCodeAVailable);
                SQL_MyCommand.Parameters.AddWithValue("@GeneratedCSIindividually", varGeneratedCSIindividually);
                SQL_MyCommand.Parameters.AddWithValue("@CheckMTBTRedo", varCheckMTBTRedo);
                SQL_MyCommand.Parameters.AddWithValue("@CheckFOBRate", varCheckFOBRate);
                SQL_MyCommand.Parameters.AddWithValue("@AllowPastDateEntry", varAllowPastDateEntry);
                SQL_MyCommand.Parameters.AddWithValue("@AllowFutureDateEntry", varAllowFutureDateEntry);
                SQL_MyCommand.Parameters.AddWithValue("@DesignCategoryID", varDesignCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Glaze", varGlaze);
                SQL_MyCommand.Parameters.AddWithValue("@Rush", varRush);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AllowCustomerChange", varAllowCustomerChange);
                SQL_MyCommand.Parameters.AddWithValue("@AutoProcessOut", varAutoProcessOut);
                SQL_MyCommand.Parameters.AddWithValue("@Unknown_Reason", varUnknownReason);
                SQL_MyCommand.Parameters.AddWithValue("@Communication_Involved", varCommunicationInvolved);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID_AL", varEmailIDAligners);
                SQL_MyCommand.Parameters.AddWithValue("@Password_AL", varPasswordAligners);
                SQL_MyCommand.Parameters.AddWithValue("@SenderName_AL", varSenderNameAligners);
                SQL_MyCommand.Parameters.AddWithValue("@Host_AL", varHostAligners);
                SQL_MyCommand.Parameters.AddWithValue("@Port_AL", varPortAligners);
                SQL_MyCommand.Parameters.AddWithValue("@ChargeMTBTCases", varChargeMTBT); 
                SQL_MyCommand.Parameters.AddWithValue("@IsEnableVirtualAccount", varIsEnableVirtualAccount);
                SQL_MyCommand.Parameters.AddWithValue("@BankAccountNumber", varBankAccountNumber);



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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubcomponentID,
                byte varLoginLanguageID,
                int varLoginOrganizationUnitID,
                int varTeethNumberSystem,
                string varBillingDetail,
                string varCustomerMessage,
                int varClassManagementID,
                int varClassAttributeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
             string varOUReportTextInvoiceMessage,
                string varOUReportTextChallanMessage
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSystemConfiguration_OU";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberSystem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BillingDetail", varBillingDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerMessage", varCustomerMessage);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);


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


        public int SystemConfigurationCompany_Update
            (System.Web.SessionState.HttpSessionState Session,
             string varReportTextInvoiceMessage,
             string varReportTextChallanMessage,
             int varTransactionNumberPhaseID,
             int varCustomerStatementPhaseID,
             string varCompanyEmailAddress,
             string varCompanyEmailPassword,
             bool varStopSMS
            )
        {
            int returnVal = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Systemconfiguration_company";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ReportTextInvoiceMessage", varReportTextInvoiceMessage);
                SQL_MyCommand.Parameters.AddWithValue("@ReportTextChallanMessage", varReportTextChallanMessage);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionPhaseID", varTransactionNumberPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerStatementPhaseID", varCustomerStatementPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyEmailAddress", varCompanyEmailAddress);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyEmailPassword", varCompanyEmailPassword);
                SQL_MyCommand.Parameters.AddWithValue("@StopSMS", varStopSMS);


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

        public int SystemConfiguration_Organization_Update
           (System.Web.SessionState.HttpSessionState Session,
            int varSessionTimeout,
             string varFeedbackContent,
            string varEmailAddress,
             string varPassword
           )
        {
            int returnVal = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_SystemConfiguration";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SessionTimeout", varSessionTimeout);
                SQL_MyCommand.Parameters.AddWithValue("@FeedBackEmailContents", varFeedbackContent);
                SQL_MyCommand.Parameters.AddWithValue("@EmailAddress", varEmailAddress);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);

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



        public DataSet SystemConfigurationCompany_Search_Detail_Information
              (
                 System.Web.SessionState.HttpSessionState Session
              )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_Company";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);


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


        public DataSet SystemConfiguration_Organization_Search_Detail_Information
              (
                 System.Web.SessionState.HttpSessionState Session
              )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);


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


    }
}
