using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TSupplierOrderInvoice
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
                byte varSuppOrderInvoiceCategoryID,
                int varPurchaseCategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varDRGRExchangeRate,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                DateTime varPaymentDueDate,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                out string varSupplierOrderInvoiceTransactionNumber
                )
        {
            int returnval = 0;
            int varSupplierOrderInvoiceID = 0;
            int varSupplierOrderInvoiceReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0, 0,
                        varReferenceEntryNumber,
                        varSupplierInvoiceNo,
                        varSupplierName,
                        varRemark);
                    varReferenceEntryNumber = arr[0].ToString();
                    varSupplierInvoiceNo = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                    varRemark = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PM_ACC_TSupplierOrderInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@SuppOrderInvoiceCategoryID", varSuppOrderInvoiceCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoiceNo", varSupplierInvoiceNo);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DRGRExchangeRate", varDRGRExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceReferenceID"].Direction = ParameterDirection.Output;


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
                varSupplierOrderInvoiceTransactionNumber = SQL_MyCommand.Parameters["@SupplierOrderInvoiceTransactionNumber"].Value.ToString();
                varSupplierOrderInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Value);
                varSupplierOrderInvoiceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierOrderInvoiceReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 1.ToString(), varBillingAddressClassManagementID, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

                    if (varGroupTCDID != 0 && returnval == 0)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }   
                }
                if (returnval == 0 && varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSupplierOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSupplierOrderInvoiceTransactionNumber = "";
                varSupplierOrderInvoiceID = 0;
                varSupplierOrderInvoiceReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSupplierOrderInvoiceTransactionNumber = "";
                varSupplierOrderInvoiceID = 0;
                varSupplierOrderInvoiceReferenceID = 0;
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
                int varSupplierOrderInvoiceID,
                int varReferenceID,
                int varPurchaseCategoryID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varBillingAddressClassManagementID,
                string varSupplierName,
                int varSupplierBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varDRGRExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information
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
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID,
                        varReferenceEntryNumber,
                        varSupplierInvoiceNo,
                        varSupplierName,
                        varRemark);
                    varReferenceEntryNumber = arr[0].ToString();
                    varSupplierInvoiceNo = arr[1].ToString();
                    varSupplierName = arr[2].ToString();
                    varRemark = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PM_ACC_TSupplierOrderInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoiceNo", varSupplierInvoiceNo);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@DRGRExchangeRate", varDRGRExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0, varSupplierOrderInvoiceID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 1.ToString(), varBillingAddressClassManagementID, varSupplierOrderInvoiceID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSupplierOrderInvoiceID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (varGroupTCDID != 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varGroupTCDID == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);//sudhir .., SQL_MyCommand.Connection
                }

                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varOtherGroupTCDID == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), SQL_MyCommand, SQL_MyTran);//sudhir .., SQL_MyCommand.Connection
                }
 
                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varSupplierOrderInvoiceID,
                byte varStatusID,
                byte varSuppOrderInvoiceCategoryID,
                int varPurchasecategoryID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varSupplierInvoiceNo,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplierName,
                int varSupplierBranchID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varCurrencyID,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varBankCreditDetailID,
                int varBankCreditDetailReferenceID,
                DateTime varPaymentDueDate,
                string varRemark,
                string varReversalRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierOrderInvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SuppOrderInvoiceCategoryID", varSuppOrderInvoiceCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasecategoryID", varPurchasecategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierInvoiceNo", varSupplierInvoiceNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);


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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierOrderInvoiceDetailID,
                int varReferenceID,
                int varSupplierOrderInvoiceID,
                byte varSuppOrderInvoiceCategoryID,
                int varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                short varRefDocSoftwareSubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varCurrencyID,
                short varDrGrSoftwareSubcomponentID,
                string varFromDrGrNo,
                string varToDrGrNo,
                byte varSituationID,
                DataSet varDataSet,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierOrderInvoicedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierOrderInvoiceDetailID", varSupplierOrderInvoiceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SuppOrderInvoiceCategoryID", varSuppOrderInvoiceCategoryID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Supplier", varSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
               // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DrGrSoftwareSubcomponentID", varDrGrSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDrGrNo", varFromDrGrNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDrGrNo", varToDrGrNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                //if (varDataSet == null)
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                //}
                //else
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", varDataSet.GetXml());
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSet.DataSetName);
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varDataSet.Tables[0].TableName);
                //}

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
                int varSupplierOrderInvoiceID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierOrderInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_ACC_TSupplierOrderInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierOrderInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierOrderInvoiceDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSupplierOrderInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNetRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNetRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNetRateExcludingOtherTCD", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNetRateExcludingOtherTCD"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        //SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceDetailID", SqlDbType.NVarChar, 20));
                        //SQL_MyCommand_DetailInformation.Parameters["@SupplierOrderInvoiceDetailID"].Orderion = ParameterOrderion.Output;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierOrderInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSupplierOrderInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierOrderInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                 (
                    System.Web.SessionState.HttpSessionState Session,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varSupplierOrderInvoiceID,
                    byte varStatusID,
                    byte varSuppOrderInvoiceCategoryID,
                    string varTransactionnumber,
                    int varOnetimeRegularID,
                    int varSupplierID,
                    string varSupplierName,
                    bool varBalanceAmountWise,
                    byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsupplierOrderinvoice_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SuppOrderInvoiceCategoryID", varSuppOrderInvoiceCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceAmountWise", varBalanceAmountWise);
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

        public bool check_PM_ACC_TSupplierOrderInvoice
       (
             int varSupplierOrderInvoiceID,
	         int varSupplierOrderInvoiceReferenceID,
	         short varRefDocSoftwaresubcomponentID,
	         int varRefDocID,
	         int varRefDocReferenceID,
	         int varRefDocDetailID,
	         int varItemID,
	         int varUOMID,
	         decimal varSupplierOrderInvoiceUnits,
             int varSituationID						
       )
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_PM_acc_tsupplierorderinvoice]('" + varSupplierOrderInvoiceID + "' ," + varSupplierOrderInvoiceReferenceID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varRefDocDetailID + " ," + varItemID + " ," + varUOMID + " ," + varSupplierOrderInvoiceUnits + " ," + varSituationID + ")";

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
    }
}