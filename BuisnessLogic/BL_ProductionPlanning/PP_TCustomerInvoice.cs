using BL_Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_TCustomerInvoice
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        
        public int Insert
           (
             System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varCustomerBranchID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                int varCourierID,
                string varAirwayBillNumber,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varNetAmount,
                decimal varShippingCharges,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte varCompanyNatureID,

                decimal varCreditCasesAmount,
                decimal varLateFeeAmount,
                decimal varConvenienceFeeAmount,
                decimal varInboundShippingAmount,
                decimal varOutboundShippingAmount,
                decimal varDiscountAmount,
                decimal varPreviousBalance,
                decimal varArticulator,
                decimal varMillingCaseAmt,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet,
                string varOUName,
                byte varFormID, decimal varAdjustmentAmount,
                out string varCustomerInvoiceTransactionNumber,
                out int varCustomerInvoiceID,
                out int varCustomerInvoiceReferenceID,
                string varEmailIDPhoneNumber,
                bool Is3Shape,
                decimal varGSTAmount,
                 string varShippingBillNo,
               DateTime varShippingBillDate,
               decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST
          )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_pp_TCustomerInvoice";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@AirwayBillNumber", varAirwayBillNumber);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingCharges", varShippingCharges);

                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@CreditCasesAmount", varCreditCasesAmount);
                SQL_MyCommand.Parameters.AddWithValue("@LateFeeAmount", varLateFeeAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFeeAmount", varConvenienceFeeAmount);
                SQL_MyCommand.Parameters.AddWithValue("@InboundShippingAmount", varInboundShippingAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OutboundShippingAmount", varOutboundShippingAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PreviousBalance", varPreviousBalance);
                SQL_MyCommand.Parameters.AddWithValue("@Articulator", varArticulator);
                SQL_MyCommand.Parameters.AddWithValue("@MillingCaseAmt", varMillingCaseAmt);

                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBulk", false);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Is3Shape", Is3Shape);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);

                SQL_MyCommand.Parameters.AddWithValue("@ShippingBillNo", varShippingBillNo);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingBillDate", varShippingBillDate);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_CGST", varGSTAmount_SC_CGST);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_SGST", varGSTAmount_SC_SGST);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_IGST", varGSTAmount_SC_IGST);
                

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInvoiceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CustomerInvoiceTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInvoiceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CustomerInvoiceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerInvoiceReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CustomerInvoiceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varCustomerInvoiceTransactionNumber = SQL_MyCommand.Parameters["@CustomerInvoiceTransactionNumber"].Value.ToString();
                varCustomerInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerInvoiceID"].Value);
                varCustomerInvoiceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerInvoiceReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID,varCurrencyID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, varCreatedbyID, varCompanyNatureID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnval == 0)
                {
                    //  returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, varCurrencyID, varExchangeRate, Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales));
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, SQL_MyTran.Connection);
                }

                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnval == 0)
                {
                    if (objLogin_Information.LoginCompanyID == 4)
                    {
                        returnval = Save_Customer_Direct_Invoice(varCustomerID, varLoginOrganizationUnitID, varTransactiondate, varPreviousBalance, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnval == 0)
                {
                    //  not needed will be sent indivisual
                    //#region SMS Transaction Code - Vikash
                    ////Added by VIkash to save the details to SMS Transaction 
                    ////Find the message Text then replace the tags
                    ////string SMSMessageTemplate = "Dear Customer,We have generated your Invoice- <<INVOICE_NO>> on <<INVOICE_DATE>> with <<INVOICE_AMOUNT>> for month <<INVOICE_MONTH>>.Kindly revert back if you don't received it within 5 days.Thanks";
                    ////string SMSMessageTemplate = "Dear <<DOCTOR>>,Your invoice for <<INVOICE_MONTH>>-No.<<INVOICE_NO>> has been emailed to you. For any queries please contact us on <<CONTACT>>. Thank you for choosing <<OU_NAME>>";
                    //string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                    //if (!String.IsNullOrEmpty(SMSMessageTemplate))
                    //{
                    //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");

                    //    string monthName = varTransactiondate.ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                    //    string yearname = varTransactiondate.ToString("yyyy");
                    //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", monthName + "/" + yearname);
                    //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<EmailID>>", varEmailIDPhoneNumber);
                    //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmount * varExchangeRate, 2).ToString());
                    //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<OrganizationUnit>>", varOUName);

                    //    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                    //    objSMSTransactionDTO.TransactionNumber = varCustomerInvoiceTransactionNumber;
                    //    objSMSTransactionDTO.CustomerID = varCustomerID;
                    //    objSMSTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                    //    //objSMSTransactionDTO.MobileNumber = "7498479074";
                    //    objSMSTransactionDTO.SituationDescription = "Customer Invoice";
                    //    objSMSTransactionDTO.ScheduledOn = varTransactiondate;
                    //    //objSMSTransactionDTO.SentOn = DateTime.Now;
                    //    objSMSTransactionDTO.SMSTypeID = 1;
                    //    objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                    //    objSMSTransactionDTO.SentStatus = false;
                    //    objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    //    objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                    //    objSMSTransactionDTO.BranchID = varCustomerBranchID;
                    //    objSMSTransactionDTO.JobEntryNo = "";
                    //    objSMSTransactionDTO.DoctorID = 0;
                    //    BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                    //}
                    ////Vikash ends here
                    //#endregion

                    //#region Email Code - Vikash
                    ////  string EmailMessageTemplate = "Dear <<DOCTOR>>,Your invoice for <<INVOICE_MONTH>>-No.<<INVOICE_NO>> has been emailed to you. For any queries please contact us on <<CONTACT>>. Thank you for choosing <<OU_NAME>><br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                    //string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                    //if (!String.IsNullOrEmpty(EmailMessageTemplate))
                    //{
                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                    //    string monthName = varTransactiondate.ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                    //    string yearname = varTransactiondate.ToString("yyyy");

                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<mmm_year>>", monthName + "/" + yearname);
                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmount * varExchangeRate, 0).ToString());
                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OrganizationUnit>>", varOUName);

                    //    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                    //    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                    //    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                    //    objEmailTransactionDTO.EmailCC = "";
                    //    objEmailTransactionDTO.EmailBcc = "";
                    //    objEmailTransactionDTO.Subject = "Customer Invoice Email";
                    //    objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                    //    objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                    //    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    //    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                    //    objEmailTransactionDTO.EmailTypeID = 1;
                    //    objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                    //    objEmailTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                    //    objEmailTransactionDTO.SituationDescription = "Customer Invoice";
                    //    objEmailTransactionDTO.TransactionNumber = varCustomerInvoiceTransactionNumber;
                    //    objEmailTransactionDTO.CustomerID = varCustomerID;
                    //    objEmailTransactionDTO.BranchID = varCustomerBranchID;
                    //    objEmailTransactionDTO.JobEntryNo = "";
                    //    objEmailTransactionDTO.DoctorID = 0;
                    //    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                    //}
                    //#endregion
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
                varCustomerInvoiceTransactionNumber = "";
                varCustomerInvoiceID = 0;
                varCustomerInvoiceReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCustomerInvoiceTransactionNumber = "";
                varCustomerInvoiceID = 0;
                varCustomerInvoiceReferenceID = 0;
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


        
            public int InvoiceCharges_Insert
           (
             System.Web.SessionState.HttpSessionState Session,
                BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginReferenceID,
               byte varLoginLanguageID,
               int varNumberingsystemDetailID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               int varAccountDefinationUsageTypeID,
               int varCustomerInvoiceID,
               int varCustomerInvoiceReferenceID,
               decimal varCreditAmount,
               int varCustomerID,
               int varCurrencyID,
               decimal varExchangeRate,
               string varRemark,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               out string varInvoiceChargesTransactionNumber,
               out int varInvoiceChargesID,
               out int varInvoiceChargesReferenceID
          )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_RM_acc_tcustomerinvoice_invoicecharges";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceReferenceID", varCustomerInvoiceReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditAmount", varCreditAmount);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
               

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@InvoiceChargesTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@InvoiceChargesTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@InvoiceChargesID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@InvoiceChargesID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@InvoiceChargesReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@InvoiceChargesReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varInvoiceChargesTransactionNumber = SQL_MyCommand.Parameters["@InvoiceChargesTransactionNumber"].Value.ToString();
                varInvoiceChargesID = Convert.ToInt32(SQL_MyCommand.Parameters["@InvoiceChargesID"].Value);
                varInvoiceChargesReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@InvoiceChargesReferenceID"].Value);

                if (returnval == 0)
                {
                    //returnval = Save_Detail_Information(varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, varCreatedbyID, varCompanyNatureID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnval == 0)
                {
                    //  returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, varCurrencyID, varExchangeRate, Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales));
                   // returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varCustomerInvoiceID, varCustomerInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, SQL_MyTran.Connection);
                }

                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)varSoftwareSubComponentID, varInvoiceChargesID, varInvoiceChargesReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varInvoiceChargesTransactionNumber = "";
                varInvoiceChargesID = 0;
                varInvoiceChargesReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varInvoiceChargesTransactionNumber = "";
                varInvoiceChargesID = 0;
                varInvoiceChargesReferenceID = 0;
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
        public int Insert_bill
       (
            string varInvoiceNo,
            string serverPhysicalFilePath,
            string varPassword, short varSSCID , int FolderID
        )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TCustomerInvoice_bill";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@InvoiceNo", varInvoiceNo);
                SQL_MyCommand.Parameters.AddWithValue("@serverPhysicalFilePath", serverPhysicalFilePath);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@FolderId", FolderID);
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

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varCustomerInvoiceID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerBranchID,
                int varPayTermID,
                int varOldGroupTCDID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                int varCourierID,
                string varAirwayBillNumber,
                byte varCurrencyID,
                decimal varExchangeRate,
                DateTime varDueDate,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount,
                decimal varArticulator,
                decimal varMillingCaseAmt,
                decimal varShippingCharges,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                byte varCompanyNatureID,
                byte varFormID,decimal varAdjustmentAmount,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Common_TCD_Detail_DataSet,
                bool Is3Shape,
                decimal varGSTAmount,
                 string varShippingBillNo,
               DateTime varShippingBillDate,
               decimal varGSTAmount_SC_IGST,
                decimal varGSTAmount_SC_CGST,
                decimal varGSTAmount_SC_SGST
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TCustomerInvoice";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@AirwayBillNumber", varAirwayBillNumber);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingCharges", varShippingCharges);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Articulator", varArticulator);
                SQL_MyCommand.Parameters.AddWithValue("@MillingCaseAmt", varMillingCaseAmt);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Is3Shape", Is3Shape);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingBillNo", varShippingBillNo);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingBillDate", varShippingBillDate);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_CGST", varGSTAmount_SC_CGST);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_SGST", varGSTAmount_SC_SGST);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount_SC_IGST", varGSTAmount_SC_IGST);
                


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
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varCurrencyID, varCustomerInvoiceID, varReferenceID, varModifyByID, varCompanyNatureID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }

                if (returnVal == 0)
                {
                    if (varOldGroupTCDID != varGroupTCDID)
                    {
                        returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varCustomerInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);
                    }

                    //if (varGroupTCDID != 0)
                    //{
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varCustomerInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), Common_TCD_Detail_DataSet, SQL_MyCommand, SQL_MyTran, SQL_MyTran.Connection);
                    //}

                    if (returnVal == 0)
                    {
                        returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varCustomerInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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

        public int CridetNote_InvoiceCharges_Update
          (
              System.Web.SessionState.HttpSessionState Session,
              BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               int varInvoiceChargesID,
               int varReferenceID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               string varCreditAmount,
               string varRemark,
               int varModifyByID,
               bool varAutomaticNumberingSystem
          )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_RM_acc_tcustomerinvoice_invoicecharges";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@InvoiceChargesID", varInvoiceChargesID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber",varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CreditAmount", varCreditAmount);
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
                        returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)varSoftwareSubComponentID, varInvoiceChargesID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
        
        public string fn_check_exist
           (
            short varSoftwaresubcomponentID,
            int varCustomerInvoiceID,
            int varReferenceID,
            byte varSituationID
           )
        {

            string varRetValue = "";
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_check_referenceexist_New] (" + varSoftwaresubcomponentID + "," + varCustomerInvoiceID + "," + varReferenceID + "," + varSituationID + ")";
                varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = "";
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
        public int Delete
            (int varCustomerInvoiceID,
               int varReferenceID
             )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_pp_TCustomerInvoice";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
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

        public int Invoice_CreditNotCharges_Delete
            (
            int varInvoiceChargesID,
              int varReferenceID
             )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_RM_acc_tcustomerinvoice_invoicecharges";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@InvoiceChargesID", varInvoiceChargesID);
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
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerInvoiceID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varPayTermID,
                int varGroupTCDID,
                int varEmergencyGroupTCDID,
                byte varCurrencyID,
                DateTime varDueDate,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                byte varFormID,
                bool varExcludeInvoice
            )
        {
            try
            {


                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoice";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormID", varFormID); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeInvoice", varExcludeInvoice);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful InvoiceSearch
            (
              BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varInvoiceChargesID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varCustomerInvoiceID,
                int varCustomerInvoiceReferenceID,
                int varUsageTypeID,
                string varRemark,
                bool varConsiderFinancialYear,
                 DateTime varStartDate,
                DateTime varEndDate,
             //   bool IsGetCustomerInvoiceDetail,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_tcustomerinvoice_invoicecharges";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceChargesID", varInvoiceChargesID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceReferenceID", varCustomerInvoiceReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderFinancialYear", varConsiderFinancialYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", 0);
                // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGetCustomerInvoiceDetail", IsGetCustomerInvoiceDetail);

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

            public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful GetInvoiceData
            (
             int varCustomerInvoiceID,
             int varReferenceID,
             int varUsageTypeID,
             int varLoginOrganizationUnitID,
             string varTransactionnumber, 
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter

            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_PP_TCustomerInvoice_InvoiceChargesDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OpeningBalanceDocument_Quick_Search
    (
        BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageID,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        short varLoginUserid,
        int varReferenceID,
        string varTransactionnumber,
        int varPartyID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter,
        DateTime varStartDate,
        DateTime varEndDate,
        int varLoginReferenceID,
        int varSituationID
    )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_MM_topeningbalancedocument_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varPartyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Situation", varSituationID);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Quick_Search
  (
      BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
      byte varOrganizationLanguageID,
      byte varLoginLanguageID,
      byte varLoginRoleTypeID,
      int varLoginOrganizationUnitID,
      int varLoginUserid,
      int varReferenceID,
      string varTransactionnumber,
      int varPartyID,
      out DataSet returnDataSet,
      out SqlDataAdapter returnDataAdapter,
      DateTime varStartDate,
      DateTime varEndDate,
      int varLoginReferenceID,
      int varSituationID
  )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_PP_TCustomerInvoice_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varPartyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Situation", varSituationID);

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

        public DataSet Search_Detail_Information
        (short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varCustomerInvoiceDetailID,
            int varReferenceID,
            int varCustomerInvoiceID,
            bool varGetDetail,
            DateTime varJobEntryUpToDate,
            int varCustomerID,
            int varReferenceCustomerID,
            int varBranchID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            string varTrackingNo,
            byte varCurrencyID,
            bool varIncludeJobOfSisterConcern,
            DateTime varTransactionDate,
            int varLoginCompanyID,
            bool var3ShapeID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoiceDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceDetailID", varCustomerInvoiceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryUpToDate", varJobEntryUpToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TrackingNo", varTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeJobOfSisterConcern", varIncludeJobOfSisterConcern);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@3ShapeID", var3ShapeID);
                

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
            }
            return returnDataSet;
        }

        public int Save_Customer_Direct_Invoice(int varCustomerID,int varOrganizationUnitID,DateTime varTranctionDate,decimal varPreviousBalance,int varLoginReferenceID,int varLoginCompanyID, SqlTransaction SQL_MyTran, SqlConnection SQL_MyConnection)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "USp_Insert_CDI_FinanceCharge";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTranctionDate);
                SQL_MyCommand.Parameters.AddWithValue("@PreviousBalance", varPreviousBalance);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);

                if (SQL_MyTran != null)
                {
                    SQL_MyCommand.Transaction = SQL_MyTran;
                }
                if (SQL_MyConnection != null)
                {
                    SQL_MyCommand.Connection = SQL_MyConnection;
                }
                else
                {
                    SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                }

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                return returnval;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int Save_Detail_Information
        (
            short varSoftwareSubComponentID,
             byte varCurrencyID,
            int varCustomerInvoiceID,
            int varReferenceID,
            int varCreatedByID,
            byte varCompanyNatureID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran
        )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInvoiceDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TCustomerInvoiceDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInvoiceDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInvoiceDetailID"]) == 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)//&& (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]) != 0) && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceEntryNumber"].ToString() != ""
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TCustomerInvoiceDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Tooth", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Tooth"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Unit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Unit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UnitRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AlloyWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyWeight"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AlloyRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyNatureID", varCompanyNatureID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", Convert.ToInt16(varCurrencyID));
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CouponDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDiscountAmount"]));
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInvoiceDetailID"].ToString()) != 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TCustomerInvoiceDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerInvoiceDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Tooth", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Tooth"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Unit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Unit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UnitRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AlloyWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyWeight"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AlloyRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyNatureID", varCompanyNatureID);
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));

                        SQL_MyCommand.Parameters.AddWithValue("@IGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeTCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CouponDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponDiscountAmount"]));
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }


        #region Get_TInvoiceStatement_Portal
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_InvoiceStatement_Portal(System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            byte varRoleTypeID,
            int varOrganizationUnitID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varCustomerID,
            int varCustomerOfficeID,
            string varFromJobEntryNo,
            string varToJobEntryNo,
            DateTime varStartDate,
            DateTime varEndDate,
            bool varIncludeSisterConcern,
            string varDoctor,
            string varCustomer,
            string varCustomerOffice,
            byte varGroupByID,
            byte varOrderByID,
            int varDoctorID,
            byte varSituationID,
            out DataSet returnDataSet)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PP_TInvoiceStatement_Portal";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varCustomerOfficeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromJobEntryNo", varFromJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToJobEntryNo", varToJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeSisterConcern", varIncludeSisterConcern);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        #endregion

        public int Save_CallHistoryForPayment
(
        int varCustomerID,
        string varTransactionNo,
        int varCreatedByID,
        DataSet SQL_MyDataSet_Detail_Information
)
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CallID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TPaymentCallHistory";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CallID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CallID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CallID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TPaymentCallHistory";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@CallID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CallID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Comments", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comments"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CallID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TPaymentCallHistory";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Comments", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comments"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNo);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

        public DataSet Search_CallHistoryForPayment
        (int varCallID,
        int varCustomerID,
        string varTransactionNo)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TPaymentCallHistory";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CallID", varCallID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
            }
            return returnDataSet;
        }
        /////
        public DataSet Search_Detail_Archive_Information
        (short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varCustomerInvoiceDetailID,
            int varReferenceID,
            int varCustomerInvoiceID,
            bool varGetDetail,
            DateTime varJobEntryUpToDate,
            int varCustomerID,
            int varReferenceCustomerID,
            int varBranchID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            string varTrackingNo,
            byte varCurrencyID,
            bool varIncludeJobOfSisterConcern,
            DateTime varTransactionDate,
            int varLoginCompanyID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoiceDetail_Arc";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceDetailID", varCustomerInvoiceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryUpToDate", varJobEntryUpToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TrackingNo", varTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeJobOfSisterConcern", varIncludeJobOfSisterConcern);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);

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
            }
            return returnDataSet;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Archive_Search
           (
               short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginUserid,
               int varCustomerInvoiceID,
               int varReferenceID,
               int varNumberingsystemDetailID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               int varCustomerID,
               int varReferenceCustomerID,
               int varPayTermID,
               int varGroupTCDID,
               int varEmergencyGroupTCDID,
               byte varCurrencyID,
               DateTime varDueDate,
               string varRemark,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter,
               DateTime varStartDate,
               DateTime varEndDate,
               byte varFormID
           )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoice_Arc";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DueDate", varDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormID", varFormID);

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

        public DataSet PP_TCustomerInvoice_OtherInfo_Search
            (
                int varCustomerInvoiceID,
                int varReferenceID,
                int varCustomerBranchID,
                int varSSCID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoice_OtherInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if(SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);

                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch(Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if(SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }

        public string PP_TCustomerInvoice_OtherInfo_Insert
            (
                int varInfoID,
                int varSSCID,
                int varCustomerInvoiceID,
                int varReferenceID,
                int varOriginCountryID,
                int varDestinationCountryID,
                string varDeliveryTerms,
                string varPaymentTerms,
                string varPortOfLoading,
                string varPortOfDischarge,
                string varMarksAndNos,
                string varLotNo,
                string varNetWeight,
                string varGrossWeight,
                string varExpiryDate,
                string varFinalDestination,
                string varTotalPkgs,
                string varIntWaybillNo,
                string varUOM,
                string varConsigneeName,
                string varConsigneeAddress,
                string varConsigneeContactNo,
                string varNotifyPartyName,
                string varNotifyPartyAddress,
                string varNotifyPartyContactNo,
                string varBeneficiaryBankName,
                string varBeneficiaryName,
                string varBeneficiaryAccountNo,
                string varBeneficiarySwiftCode,
                string varBankAddress,
                string varIntermediaryBankName,
                string varSwiftCode,
                int varCreatedbyID,
                int varModifyByID
            )
        {
            string returnval = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            SqlDateTime sqldatenull;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PP_TCustomerInvoice_OtherInfo";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                sqldatenull = SqlDateTime.Null;

                SQL_MyCommand.Parameters.AddWithValue("@InfoID", varInfoID);
                SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerInvoiceID", varCustomerInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);                
                SQL_MyCommand.Parameters.AddWithValue("@OriginCountryID", varOriginCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@DestinationCountryID", varDestinationCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryTerms", varDeliveryTerms);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentTerms", varPaymentTerms);
                SQL_MyCommand.Parameters.AddWithValue("@PortOfLoading", varPortOfLoading);
                SQL_MyCommand.Parameters.AddWithValue("@PortOfDischarge", varPortOfDischarge);                
                SQL_MyCommand.Parameters.AddWithValue("@MarksAndNos", varMarksAndNos);               
                SQL_MyCommand.Parameters.AddWithValue("@LotNo", varLotNo);
                SQL_MyCommand.Parameters.AddWithValue("@NetWeight", varNetWeight);
                SQL_MyCommand.Parameters.AddWithValue("@GrossWeight", varGrossWeight);
                SQL_MyCommand.Parameters.AddWithValue("@ExpiryDate", varExpiryDate);
                SQL_MyCommand.Parameters.AddWithValue("@FinalDestination", varFinalDestination);                
                SQL_MyCommand.Parameters.AddWithValue("@TotalPkgs", varTotalPkgs);                
                SQL_MyCommand.Parameters.AddWithValue("@IntWaybillNo", varIntWaybillNo);                
                SQL_MyCommand.Parameters.AddWithValue("@UOM", varUOM);
                SQL_MyCommand.Parameters.AddWithValue("@ConsigneeName", varConsigneeName);
                SQL_MyCommand.Parameters.AddWithValue("@ConsigneeAddress", varConsigneeAddress);
                SQL_MyCommand.Parameters.AddWithValue("@ConsigneeContactNo", varConsigneeContactNo);
                SQL_MyCommand.Parameters.AddWithValue("@NotifyPartyName", varNotifyPartyName);
                SQL_MyCommand.Parameters.AddWithValue("@NotifyPartyAddress", varNotifyPartyAddress);
                SQL_MyCommand.Parameters.AddWithValue("@NotifyPartyContactNo", varNotifyPartyContactNo);
                SQL_MyCommand.Parameters.AddWithValue("@BeneficiaryBankName", varBeneficiaryBankName);
                SQL_MyCommand.Parameters.AddWithValue("@BeneficiaryName", varBeneficiaryName);
                SQL_MyCommand.Parameters.AddWithValue("@BeneficiaryAccountNo", varBeneficiaryAccountNo);
                SQL_MyCommand.Parameters.AddWithValue("@BeneficiarySwiftCode", varBeneficiarySwiftCode);
                SQL_MyCommand.Parameters.AddWithValue("@BankAddress", varBankAddress);
                SQL_MyCommand.Parameters.AddWithValue("@IntermediaryBankName", varIntermediaryBankName);
                SQL_MyCommand.Parameters.AddWithValue("@SwiftCode", varSwiftCode);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
            }
            catch (Exception ex1)
            {
                returnval = "";
            }
            return returnval;
        }
    }
}

