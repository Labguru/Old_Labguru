using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
   public class HR_MEmployeeSeparation
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
      // SqlCommand SQL_MyCommand_Detail_Information;
       SqlCommand SQL_MyCommand_RelatedDetail_Information;//New Code
       SqlTransaction SQL_MyTran;
       public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varEmployeeID,
                int varNumberingsystemID,
                string varTransactionNo,
                byte varStatusID,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                int varEmpSepReasonUserDefineTypeID,
                DateTime varSeprationDate,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                bool varEligibleForRehire,
                bool varAbsconding,
                string varComments,
                decimal varBasicSalaryPerMonth,
                decimal varTotalSalaryPerMonth,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExitReentryVisaDate,
                DateTime varExitStartBefore,
                DateTime varExpectedExitStartDate,
                decimal varVacationAllowance,
                decimal varAirTicketAllowance,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                DateTime varBankDate,
                decimal varEarningAmount,
                decimal varDeductionAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varNoOfDaysEmployed,
                decimal varNoOfDaysOfExtraLeave,
                bool varIsAuthorize,
                bool varAutomaticNumberingSystem,
                int varNumberingsystemForProcessID,
                int varCalendarID,
                int varCalendarDetailID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetAmount,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information,
                out string varTransactionNumber,
                out int varEmployeeSeparationID,
                out int varEmployeeSeparationReferenceID,
                 out string varprocessTransactionNumber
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
                  
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeID, 0, null, varComments);
                   varComments = arr[0].ToString();
               }

               string varOut = "";
               int varProcessID = 0;
               int varProcessReferenceID = 0;
               byte varPaymentReceiptID = 0;
               SqlConnection varConnection;
               SqlTransaction varTransaction;
               if (varNetAmount < 0)
               {
                   varPaymentReceiptID = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Receipt);
               }
               else
               {
                   varPaymentReceiptID = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Payment);
               }

               Process_EmployeePaymentReceipt_Insert(Session, varOrganizationUnitID, varStatusID, varNumberingsystemForProcessID,
               varTransactionNo, varSeprationDate, varReferenceEntryNo, varReferenceEntryDate, varCalendarID, varCalendarDetailID,
               varPaymentReceiptID, objLogin_Information.NullDate, "", true, varEmployeeID, varPresentDays, varAbsentDays, varSalaryOfPresentMonthTillExpectedLeaveDate, varShiftOT, varShiftDeduction,
               varEarningAmount, varDeductionAmount, varSaleCommission, varPenalty, (varSalaryOfPresentMonthTillExpectedLeaveDate + varShiftOT - varShiftDeduction), (varSalaryOfPresentMonthTillExpectedLeaveDate + varShiftOT - varShiftDeduction + varSaleCommission - varPenalty + varShiftOT - varShiftDeduction),
               varVacationAllowance, varAirTicketAllowance, varExtraEarning, varExtraDeduction, 0, 0,
                SQL_MyDataSet_EarningRelated_Information,
                SQL_MyDataSet_DeductionRelated_Information,
                SQL_MyDataSet_ShiftOTRelated_Information,
                SQL_MyDataSet_ShiftDeductionRelated_Information,
                SQL_MyDataSet_CommissionRelated_Information,
                SQL_MyDataSet_PenaltyRelated_Information, null, varIsAuthorize, out varOut, out varProcessID, out varProcessReferenceID, out varConnection, out varTransaction);
               varprocessTransactionNumber = varOut;

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_hr_temployeeseparation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNo);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessInitiatedByEmployeeID", varProcessInitiatedByEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@RequestDate", varRequestDate);
                SQL_MyCommand.Parameters.AddWithValue("@LastAvailableDate", varLastAvailableDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmpSepReasonUserDefineTypeID", varEmpSepReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SeprationDate", varSeprationDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployerReasonUserDefineTypeID", varEmployerReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@EligibleForRehire", varEligibleForRehire);
                SQL_MyCommand.Parameters.AddWithValue("@Absconding", varAbsconding);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);

                SQL_MyCommand.Parameters.AddWithValue("@BasicSalaryPerMonth", varBasicSalaryPerMonth);
                SQL_MyCommand.Parameters.AddWithValue("@TotalSalaryPerMonth", varTotalSalaryPerMonth);
                SQL_MyCommand.Parameters.AddWithValue("@LastDateOfReentryAfterVacation", varLastDateOfReentryAfterVacation);
                SQL_MyCommand.Parameters.AddWithValue("@ExitReentryVisaDate", varExitReentryVisaDate);
                SQL_MyCommand.Parameters.AddWithValue("@ExitStartBefore", varExitStartBefore);
                SQL_MyCommand.Parameters.AddWithValue("@ExpectedExitStartDate", varExpectedExitStartDate);
                SQL_MyCommand.Parameters.AddWithValue("@VacationAllowance", varVacationAllowance);
                SQL_MyCommand.Parameters.AddWithValue("@AirTicketAllowance", varAirTicketAllowance);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryOfPresentMonthTillExpectedLeaveDate", varSalaryOfPresentMonthTillExpectedLeaveDate);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@EarningAmount", varEarningAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DeductionAmount", varDeductionAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ExtraEarning", varExtraEarning);
                SQL_MyCommand.Parameters.AddWithValue("@ExtraDeduction", varExtraDeduction);
                SQL_MyCommand.Parameters.AddWithValue("@SeperationAmount", varSeperationAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfDaysEmployed", varNoOfDaysEmployed);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfDaysOfExtraLeave", varNoOfDaysOfExtraLeave); 
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varProcessReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PresentDays", varPresentDays);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentDays", varAbsentDays);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftOT", varShiftOT);
                SQL_MyCommand.Parameters.AddWithValue("@ShiftDeduction", varShiftDeduction);
                SQL_MyCommand.Parameters.AddWithValue("@SaleCommission", varSaleCommission);
                SQL_MyCommand.Parameters.AddWithValue("@Penalty", varPenalty);



                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeSeparationTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EmployeeSeparationTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeSeparationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeeSeparationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeSeparationReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@EmployeeSeparationReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = varConnection;// new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyCommand.Connection.Open();
                //}

                //New Added Code//
               // SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = varTransaction;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varTransactionNumber = SQL_MyCommand.Parameters["@EmployeeSeparationTransactionNumber"].Value.ToString();
                varEmployeeSeparationID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeSeparationID"].Value);
                varEmployeeSeparationReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeSeparationReferenceID"].Value);

                //New Added Code//
               if (returnval == 0)
               {
                   returnval = Save_Separation_Detail_Information(Session, varEmployeeSeparationID, varEmployeeSeparationReferenceID, varEmployeeID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
               }
               //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               //{
               //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, varEmployeeSeparationID, varEmployeeSeparationReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);               
               //}
               if (returnval == 0 && varIsAuthorize == true)
               {
                   returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeSeparationID, varEmployeeSeparationReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
               }

               if (returnval == 0)
               {
                   SQL_MyCommand.Transaction.Commit();
               }
               else
               {
                   SQL_MyCommand.Transaction.Rollback();
               }
               //New Added Code//  
           }
           catch (SqlException ex)
           {
               returnval = ex.Number;
               varTransactionNumber = "";
               varEmployeeSeparationID = 0;
               varEmployeeSeparationReferenceID = 0;
               varprocessTransactionNumber = "";
               SQL_MyCommand.Transaction.Rollback();
           }
           catch
           {
               returnval = -1;
               varTransactionNumber = "";
               varEmployeeSeparationID = 0;
               varEmployeeSeparationReferenceID = 0;
               varprocessTransactionNumber = "";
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
                int varEmployeeSeparationID,
                int varReferenceID,
                string varTransactionNumber,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                int varEmpSepReasonUserDefineTypeID,
                DateTime varSeprationDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                bool varEligibleForRehire,
                bool varAbsconding,
                string varComments,
                decimal varBasicSalaryPerMonth,
                decimal varTotalSalaryPerMonth,
                DateTime varLastDateOfReentryAfterVacation,
                DateTime varExitReentryVisaDate,
                DateTime varExitStartBefore,
                DateTime varExpectedExitStartDate,
                decimal varVacationAllowance,
                decimal varAirTicketAllowance,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varSalaryOfPresentMonthTillExpectedLeaveDate,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                byte varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                DateTime varBankDate,
                decimal varEarningAmount,
                decimal varDeductionAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varNoOfDaysEmployed,
                decimal varNoOfDaysOfExtraLeave,
                bool varIsAuthorize,
                bool varAutomaticNumberingSystem,
                int varCalendarID,
                int varCalendarDetailID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varSaleCommission,
                decimal varPenalty,

                int varRefDocID,
                int varRefDocReferenceID,
                decimal varNetAmount,
                int varEmployeeID,
                int varRefDocDetailID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                DataSet SQL_MyDataSet_EarningRelated_Information,
                DataSet SQL_MyDataSet_DeductionRelated_Information,
                DataSet SQL_MyDataSet_ShiftOTRelated_Information,
                DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
                DataSet SQL_MyDataSet_CommissionRelated_Information,
                DataSet SQL_MyDataSet_PenaltyRelated_Information
           )
       {
           int returnVal = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
               {
                   ArrayList arr = new ArrayList();
                  
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeSeparationID, 0, null, varComments);
                   varComments = arr[0].ToString();
               }

               byte varPaymentReceiptID = 0;
               SqlConnection varConnection;
               SqlTransaction varTransaction;
               if (varNetAmount < 0)
               {
                   varPaymentReceiptID = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Receipt);
               }
               else
               {
                   varPaymentReceiptID = Convert.ToByte(BL_Common.Common.Enum_Auto_RM_Acc_PaymentReceipt.Payment);
               }

               Process_EmployeePaymentReceipt_Update(Session, varRefDocID, varRefDocReferenceID, varTransactionNumber, varSeprationDate, varReferenceEntryNo, varReferenceEntryDate, varCalendarID, varCalendarDetailID,
               varPaymentReceiptID, varNetAmount, objLogin_Information.NullDate, "", "", true, varEmployeeID, varPresentDays, varAbsentDays, varSalaryOfPresentMonthTillExpectedLeaveDate, varShiftOT, varShiftDeduction,
               varEarningAmount, varDeductionAmount, varSaleCommission, varPenalty, (varSalaryOfPresentMonthTillExpectedLeaveDate + varShiftOT - varShiftDeduction), (varSalaryOfPresentMonthTillExpectedLeaveDate + varShiftOT - varShiftDeduction + varSaleCommission - varPenalty + varShiftOT - varShiftDeduction),varIsAuthorize, false,
               varVacationAllowance, varAirTicketAllowance, varExtraEarning, varExtraDeduction, 0, 0,varRefDocDetailID,
                SQL_MyDataSet_EarningRelated_Information,
                SQL_MyDataSet_DeductionRelated_Information,
                SQL_MyDataSet_ShiftOTRelated_Information,
                SQL_MyDataSet_ShiftDeductionRelated_Information,
                SQL_MyDataSet_CommissionRelated_Information,
                SQL_MyDataSet_PenaltyRelated_Information, null, out varConnection, out varTransaction);



               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_hr_temployeeseparation";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
               SQL_MyCommand.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@ProcessInitiatedByEmployeeID", varProcessInitiatedByEmployeeID);
               SQL_MyCommand.Parameters.AddWithValue("@RequestDate", varRequestDate);
               SQL_MyCommand.Parameters.AddWithValue("@LastAvailableDate", varLastAvailableDate);
               SQL_MyCommand.Parameters.AddWithValue("@EmpSepReasonUserDefineTypeID", varEmpSepReasonUserDefineTypeID);
               SQL_MyCommand.Parameters.AddWithValue("@SeprationDate", varSeprationDate);
               SQL_MyCommand.Parameters.AddWithValue("@EmployerReasonUserDefineTypeID", varEmployerReasonUserDefineTypeID);
               SQL_MyCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
               SQL_MyCommand.Parameters.AddWithValue("@EligibleForRehire", varEligibleForRehire);
               SQL_MyCommand.Parameters.AddWithValue("@Absconding", varAbsconding);
               SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);

               SQL_MyCommand.Parameters.AddWithValue("@BasicSalaryPerMonth", varBasicSalaryPerMonth);
               SQL_MyCommand.Parameters.AddWithValue("@TotalSalaryPerMonth", varTotalSalaryPerMonth);
               SQL_MyCommand.Parameters.AddWithValue("@LastDateOfReentryAfterVacation", varLastDateOfReentryAfterVacation);
               SQL_MyCommand.Parameters.AddWithValue("@ExitReentryVisaDate", varExitReentryVisaDate);
               SQL_MyCommand.Parameters.AddWithValue("@ExitStartBefore", varExitStartBefore);
               SQL_MyCommand.Parameters.AddWithValue("@ExpectedExitStartDate", varExpectedExitStartDate);
               SQL_MyCommand.Parameters.AddWithValue("@VacationAllowance", varVacationAllowance);
               SQL_MyCommand.Parameters.AddWithValue("@AirTicketAllowance", varAirTicketAllowance);
               SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
               SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
               SQL_MyCommand.Parameters.AddWithValue("@SalaryOfPresentMonthTillExpectedLeaveDate", varSalaryOfPresentMonthTillExpectedLeaveDate);
               SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
               SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
               SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
               SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
               SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
               SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
               SQL_MyCommand.Parameters.AddWithValue("@EarningAmount", varEarningAmount);
               SQL_MyCommand.Parameters.AddWithValue("@DeductionAmount", varDeductionAmount);
               SQL_MyCommand.Parameters.AddWithValue("@ExtraEarning", varExtraEarning);
               SQL_MyCommand.Parameters.AddWithValue("@ExtraDeduction", varExtraDeduction);
               SQL_MyCommand.Parameters.AddWithValue("@SeperationAmount", varSeperationAmount);
               SQL_MyCommand.Parameters.AddWithValue("@NoOfDaysEmployed", varNoOfDaysEmployed);
               SQL_MyCommand.Parameters.AddWithValue("@NoOfDaysOfExtraLeave", varNoOfDaysOfExtraLeave); 
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               SQL_MyCommand.Parameters.AddWithValue("@PresentDays", varPresentDays);
               SQL_MyCommand.Parameters.AddWithValue("@AbsentDays", varAbsentDays);
               SQL_MyCommand.Parameters.AddWithValue("@ShiftOT", varShiftOT);
               SQL_MyCommand.Parameters.AddWithValue("@ShiftDeduction", varShiftDeduction);
               SQL_MyCommand.Parameters.AddWithValue("@SaleCommission", varSaleCommission);
               SQL_MyCommand.Parameters.AddWithValue("@Penalty", varPenalty);

               SQL_MyCommand.Connection = varConnection;// new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               //if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               //{
               //    SQL_MyCommand.Connection.Open();
               //}
              // SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = varTransaction;


               SQL_MyCommand.ExecuteNonQuery();
            
               //New Added Code//
               if (returnVal == 0)
               {
                   returnVal = Save_Separation_Detail_Information(Session, varEmployeeSeparationID, varReferenceID, 0, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
               }
               //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               //{
               //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, varEmployeeSeparationID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               //}
               if (varIsAuthorize == true && returnVal == 0)
               {
                   returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeSeparationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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

       public int Delete(int varEmployeeID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_hr_temployeeseparation";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                int varEmployeeSeparationID,
                int varEmployeeID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNo,
                int varProcessInitiatedByEmployeeID,
                DateTime varRequestDate,
                DateTime varLastAvailableDate,
                DateTime varSeprationDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                int varEmpSepReasonUserDefineTypeID,
                int varEmployerReasonUserDefineTypeID,
                int varRejectionReasonUserDefineTypeID,
                string varComments,
                byte varCurrencyID,
                byte varPaymentReceiptRouteID,
                int varBankDetailID,
                int varCashDetailID,
                int varPaymentReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_temployeeseparation";

               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessInitiatedByEmployeeID", varProcessInitiatedByEmployeeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestDate", varRequestDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LastAvailableDate", varLastAvailableDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmpSepReasonUserDefineTypeID", varEmpSepReasonUserDefineTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SeprationDate", varSeprationDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varReferenceEntryDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployerReasonUserDefineTypeID", varEmployerReasonUserDefineTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", varRejectionReasonUserDefineTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varComments);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
               
               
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
                int varEmployeeSeparationID,
                int varReferenceID,
                int varEmployeeID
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_temployeeseparationdetail";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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


       public int Save_Separation_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeSeparationID,
               int varReferenceID, 
               int varEmployeeID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
               SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
           )
       {
           int returnVal = 0;
           string varRemark = "";
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 

                   varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                   //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                   //{
                   //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), 0, (short)i, SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString(), null, null, null);
                   //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                   //}


                   if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]) != 0)
                   {
                       //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                       //{
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_temployeeseparationdetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CheckListUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckListUserDefineTypeID"]));

                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       //}
                   }
                   if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true &&
                       (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSeparationID"]) == 0))
                   //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                   {

                       //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                       //{
                       //    ArrayList arr = new ArrayList();
                       //    if (SQL_MyDataSet_LanguageSetting_Information_Detail == null)
                       //    {
                       //        SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Search(Session, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeID, 0);
                       //    }
                       //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, varEmployeeID, 0, null, varComments, null, null, null, null, null, null, null, null, null, null, varRejectionReason);
                       //    varComments = arr[1].ToString();
                       //    varRejectionReason = arr[12].ToString();
                       //}

                       //varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                       //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                       //{
                       //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), 0, (short)i, SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString(), null, null, null);
                       //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                       //}


                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_temployeeseparationdetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CheckListUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckListUserDefineTypeID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Done", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Done"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark",varRemark );
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                     
                       //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Override", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Override"]));
                       //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Mandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mandatory"]));

                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                       //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                       //{
                       //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                       //}
                   }

                   //$$$ Check case for update
                   if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true &&
                        Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeSeparationID"]) != 0)
                   {
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_temployeeseparationdetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CheckListUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckListUserDefineTypeID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Done", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Done"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark",varRemark );
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                       
                       // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Override", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Override"]));
                       //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Mandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Mandatory"]));
                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }
                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                       //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                       //{
                       //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                       //}
                 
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

       public bool Check_HR_memployee_separationdate_valid(int varEmployeeID,DateTime varSeparationDate)
       {
           bool varRetValue;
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

               SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
               SQL_MyCommand.Parameters.AddWithValue("@SeparationDate", varSeparationDate);

               SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_memployee_separationdate_valid]( @EmployeeID,@SeparationDate )";
               //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_memployee_separationdate_valid](" + varEmployeeID + " " + varSeparationDate + ")";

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
       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                  (
                      System.Web.SessionState.HttpSessionState Session,
                      int varCompanyID,
                      int varOrganizationUnitID,
                      int varWarehouseID,
                      int varEmployeeSeparationID,
                      byte varStatusID,
                      int varEmployeeID,
                      DateTime varTransactionDate,  
                      string varTransactionnumber,
                      byte varSituationID,
                      out SqlDataAdapter returnDataAdapter,
                      out DataSet returnDataSet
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_temployeeseparation_quicksearch";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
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


       public int Process_EmployeePaymentReceipt_Insert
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
               DateTime varDueDate,
               string varRemark,
               bool varAutomaticNumberingSystem,
                int varEmployeeID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varSalary,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varEarning,
                decimal varDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetSalary,
                decimal varNetAmount,
                 decimal varVacationAllowenceAmount,
                decimal varAirTicketAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varEmployeeNetPayableAmount,
               DataSet SQL_MyDataSet_EarningRelated_Information,
               DataSet SQL_MyDataSet_DeductionRelated_Information,
               DataSet SQL_MyDataSet_ShiftOTRelated_Information,
               DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
               DataSet SQL_MyDataSet_CommissionRelated_Information,
               DataSet SQL_MyDataSet_PenaltyRelated_Information,
               DataSet SQL_MyDataSet_CostCenterDetail_Information,
               bool varAuthorize,
               out string varProcessEmployeePaymentReceiptTransactionNumber,
               out int varProcessEmployeePaymentReceiptID,
               out int varProcessEmployeePaymentReceiptReferenceID,
               out SqlConnection varConnection,
               out SqlTransaction varTransaction
            )
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


           int returnval = 0;
           varProcessEmployeePaymentReceiptID = 0;
           varProcessEmployeePaymentReceiptReferenceID = 0;
           varConnection = new SqlConnection();
           varTransaction = SQL_MyTran;
           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_PM_acc_tprocessemployeepaymentreceipt";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration);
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
               SQL_MyCommand.Parameters.AddWithValue("@Amount", varNetAmount);
               SQL_MyCommand.Parameters.AddWithValue("@DueDate", varDueDate);
               SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptTransactionNumber", SqlDbType.VarChar, 20));
               SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptID", SqlDbType.Int, 20));
               SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptID"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptReferenceID", SqlDbType.Int, 20));
               SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptReferenceID"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               varConnection = SQL_MyCommand.Connection;
               SQL_MyCommand.Connection.Open();

               //New Added Code//
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               varTransaction = SQL_MyCommand.Transaction;
               //New Added Code//


               SQL_MyCommand.ExecuteNonQuery();
               varProcessEmployeePaymentReceiptTransactionNumber = SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Value.ToString();
               varProcessEmployeePaymentReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptID"].Value);
               varProcessEmployeePaymentReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptReferenceID"].Value);

               if (returnval == 0)
               {
                   returnval = Save_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, varEmployeeID, varPresentDays, varAbsentDays, varSalary, varShiftOT, varShiftDeduction, varEarning, varDeduction, varSaleCommission, varPenalty, varNetSalary, varNetAmount,varVacationAllowenceAmount,varAirTicketAmount,varExtraEarning,varExtraDeduction,varSeperationAmount,varEmployeeNetPayableAmount, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                   if (varAuthorize == true && returnval == 0)
                   {
                       returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                   }
               }

           }
           catch (SqlException ex)
           {
               returnval = ex.Number;
               varProcessEmployeePaymentReceiptTransactionNumber = "";
               varProcessEmployeePaymentReceiptID = 0;
               varProcessEmployeePaymentReceiptReferenceID = 0;
           }
           catch
           {
               returnval = -1;
               varProcessEmployeePaymentReceiptTransactionNumber = "";
               varProcessEmployeePaymentReceiptID = 0;
               varProcessEmployeePaymentReceiptReferenceID = 0;
           }
           finally
           {

           }
           return returnval;
       }


       public int Process_EmployeePaymentReceipt_Update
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
                 int varEmployeeID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varSalary,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varEarning,
                decimal varDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetSalary,
                decimal varNetAmount,
            bool varAuthorize,
               bool varUpdateReferenceData,
             decimal varVacationAllowenceAmount,
                decimal varAirTicketAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal varEmployeeNetPayableAmount,
                int varRefDocDetailID,
               DataSet SQL_MyDataSet_EarningRelated_Information,
               DataSet SQL_MyDataSet_DeductionRelated_Information,
               DataSet SQL_MyDataSet_ShiftOTRelated_Information,
               DataSet SQL_MyDataSet_ShiftDeductionRelated_Information,
               DataSet SQL_MyDataSet_CommissionRelated_Information,
               DataSet SQL_MyDataSet_PenaltyRelated_Information,
               DataSet SQL_MyDataSet_CostCenterDetail_Information,
               out SqlConnection varConnection,
               out SqlTransaction varTransaction

            )
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           int returnVal = 0;
           varConnection = new SqlConnection();
           varTransaction = SQL_MyTran;
           try
           {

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

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               SQL_MyCommand.Connection.Open();
               varConnection = SQL_MyCommand.Connection;
               //New Added Code//
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               varTransaction = SQL_MyTran;
               //New Added Code//

               SQL_MyCommand.ExecuteNonQuery();


               if (returnVal == 0)
               {
                   returnVal = Update_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, varEmployeeID, varPresentDays, varAbsentDays, varSalary, varShiftOT, varShiftDeduction, varEarning, varDeduction, varSaleCommission, varPenalty, varNetSalary, varNetAmount, varVacationAllowenceAmount, varAirTicketAmount, varExtraEarning, varExtraDeduction, varSeperationAmount, varEmployeeNetPayableAmount,varRefDocDetailID, SQL_MyDataSet_EarningRelated_Information, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyDataSet_DeductionRelated_Information, SQL_MyDataSet_CommissionRelated_Information, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyDataSet_CostCenterDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (varAuthorize == true && returnVal == 0)
               {
                   returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
           finally
           {
               objLogin_Information = null;
           }
           return returnVal;
       }

       public int Save_Detail_Information
          (
               System.Web.SessionState.HttpSessionState Session,
              short varSoftwareSubComponentID,
              int varProcessEmployeePaymentReceiptID,
              int varReferenceID,
               int varEmployeeID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varSalary,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varEarning,
                decimal varDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetSalary,
                decimal varNetAmount,

                decimal varVacationAllowenceAmount,
                decimal varAirTicketAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                 decimal varEmployeeNetPayableAmount,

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

               SQL_MyCommand_DetailInformation = new SqlCommand();
               SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_acc_tprocessemployeepaymentreceiptdetail";
               SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
               SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PresentDays", varPresentDays);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDays", varAbsentDays);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", varSalary);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction", 0);


               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT_Original", varShiftOT);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction_Original", varShiftDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction_Original", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction_Original", 0);

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Earning", varEarning);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deduction", varDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleCommission", varSaleCommission);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Penalty", varPenalty);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSalary", varNetSalary);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Adjustment", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetPaymentReceipt", varNetAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncludeSalary", true);

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VacationAllowenceAmount", varVacationAllowenceAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AirTicketAmount", varAirTicketAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraEarning", varExtraEarning);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraDeduction", varExtraDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SeperationAmount", varSeperationAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeNetPayableAmount", varEmployeeNetPayableAmount);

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
                   returnVal = SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning), varEmployeeID, SQL_MyDataSet_EarningRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_DeductionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction), varEmployeeID, SQL_MyDataSet_DeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_ShiftOTRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics), varEmployeeID, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_ShiftDeductionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics), varEmployeeID, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_CommissionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission), varEmployeeID, SQL_MyDataSet_CommissionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_PenaltyRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty), varEmployeeID, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }

               //if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
               //{
               //    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, varProcessEmployeePaymentReceiptDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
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


       public int Update_Detail_Information
          (
               System.Web.SessionState.HttpSessionState Session,
              short varSoftwareSubComponentID,
              int varProcessEmployeePaymentReceiptID,
              int varReferenceID,
               int varEmployeeID,
                decimal varPresentDays,
                decimal varAbsentDays,
                decimal varSalary,
                decimal varShiftOT,
                decimal varShiftDeduction,
                decimal varEarning,
                decimal varDeduction,
                decimal varSaleCommission,
                decimal varPenalty,
                decimal varNetSalary,
                decimal varNetAmount,

                decimal varVacationAllowenceAmount,
                decimal varAirTicketAmount,
                decimal varExtraEarning,
                decimal varExtraDeduction,
                decimal varSeperationAmount,
                decimal EmployeeNetPayableAmount,
                int varRefDocDetailID,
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

               SQL_MyCommand_DetailInformation = new SqlCommand();
               SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_acc_tprocessemployeepaymentreceiptdetail";
               SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
               SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", varRefDocDetailID);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PresentDays", varPresentDays);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDays", varAbsentDays);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Salary", varSalary);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT", varShiftOT);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction", varShiftDeduction);


               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftOT_Original", varShiftOT);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShiftDeduction_Original", varShiftDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LateCommingDeduction_Original", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbsentDeduction_Original", 0);

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Earning", varEarning);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deduction", varDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleCommission", varSaleCommission);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Penalty", varPenalty);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSalary", varNetSalary);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Adjustment", 0);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetPaymentReceipt", varNetAmount);

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VacationAllowenceAmount", varVacationAllowenceAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AirTicketAmount", varAirTicketAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraEarning", varExtraEarning);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExtraDeduction", varExtraDeduction);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SeperationAmount", varSeperationAmount);
               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeNetPayableAmount", EmployeeNetPayableAmount);

               SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

               SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

               if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand_DetailInformation.Connection.Open();
               }

               SQL_MyCommand_DetailInformation.ExecuteNonQuery();

               varProcessEmployeePaymentReceiptDetailID = varRefDocDetailID;

               if (SQL_MyDataSet_EarningRelated_Information != null && returnVal == 0)
               {
                   returnVal = SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning), varEmployeeID, SQL_MyDataSet_EarningRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_DeductionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction), varEmployeeID, SQL_MyDataSet_DeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_ShiftOTRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics), varEmployeeID, SQL_MyDataSet_ShiftOTRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_ShiftDeductionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics), varEmployeeID, SQL_MyDataSet_ShiftDeductionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_CommissionRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission), varEmployeeID, SQL_MyDataSet_CommissionRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (SQL_MyDataSet_PenaltyRelated_Information != null && returnVal == 0)
               {
                   SaveRelatedDetailInformation(Session, 0.ToString(), varSoftwareSubComponentID, varProcessEmployeePaymentReceiptDetailID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty), varEmployeeID, SQL_MyDataSet_PenaltyRelated_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }

               //if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
               //{
               //    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, varProcessEmployeePaymentReceiptID, varReferenceID, varProcessEmployeePaymentReceiptDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Salary"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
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
   }
}
