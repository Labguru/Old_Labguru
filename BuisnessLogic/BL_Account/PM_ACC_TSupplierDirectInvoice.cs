using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class PM_ACC_TSupplierDirectInvoice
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
                short varSupplierInvoiceCategorySoftwareSubComponentID,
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
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                decimal varTDSAmount,//added by VivEk
                byte varFormID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varSupplierDirectInvoiceTransactionNumber,
                decimal varStockTaxAmt,
            DateTime varSupplierInvoicedate,
            bool IsRCMinvoice,//added by VivEk
            decimal varGSTAmount

                )
        {
            int returnval = 0;
            int varSupplierDirectInvoiceID = 0;
            int varSupplierDirectInvoiceReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 0, 0,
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
                SQL_MyCommand.CommandText = "usp_insert_PM_ACC_TSupplierDirectInvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoiceCategorySoftwareSubComponentID", varSupplierInvoiceCategorySoftwareSubComponentID);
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
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@TDSAmount", varTDSAmount);//added by VivEk
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);
                SQL_MyCommand.Parameters.AddWithValue("@StockTaxAmt", varStockTaxAmt);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoicedate", varSupplierInvoicedate);
                SQL_MyCommand.Parameters.AddWithValue("@IsRCMinvoice", IsRCMinvoice);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDirectInvoiceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierDirectInvoiceTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDirectInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierDirectInvoiceID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierDirectInvoiceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierDirectInvoiceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);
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
                varSupplierDirectInvoiceTransactionNumber = SQL_MyCommand.Parameters["@SupplierDirectInvoiceTransactionNumber"].Value.ToString();
                varSupplierDirectInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierDirectInvoiceID"].Value);
                varSupplierDirectInvoiceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierDirectInvoiceReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 0, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 1.ToString(), varBillingAddressClassManagementID, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, SQL_MyDataSet_CostCenterDetail_Information, varSupplierInvoiceCategorySoftwareSubComponentID);
                }
                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null && varSupplierInvoiceCategorySoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased))
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSupplierDirectInvoiceTransactionNumber = "";
                varSupplierDirectInvoiceID = 0;
                varSupplierDirectInvoiceReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSupplierDirectInvoiceTransactionNumber = "";
                varSupplierDirectInvoiceID = 0;
                varSupplierDirectInvoiceReferenceID = 0;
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
                int varSupplierDirectInvoiceID,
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
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                decimal varTDSAmount,//added by VivEk
                byte varFormID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                decimal varStockTaxAmt,
            DateTime varSupplierInvoicedate, bool IsRCMinvoice,
            int varSupplierInvoiceCategorySoftwareSubComponentID,
            decimal varGSTAmount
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
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID,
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
                SQL_MyCommand.CommandText = "usp_update_PM_acc_tsupplierdirectinvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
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
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", varBankCreditDetailReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);
                SQL_MyCommand.Parameters.AddWithValue("@TDSAmount", varTDSAmount);//added by VivEk
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID);
                SQL_MyCommand.Parameters.AddWithValue("@StockTaxAmt", varStockTaxAmt);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoicedate", varSupplierInvoicedate);
                SQL_MyCommand.Parameters.AddWithValue("@IsRCMinvoice", IsRCMinvoice);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);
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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 0, varSupplierDirectInvoiceID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 1.ToString(), varBillingAddressClassManagementID, varSupplierDirectInvoiceID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null && varSupplierInvoiceCategorySoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_ItemBased))
                {
                    returnVal = BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSupplierDirectInvoiceID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, SQL_MyDataSet_CostCenterDetail_Information, varSupplierInvoiceCategorySoftwareSubComponentID);
                }
                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                //else if(varGroupTCDID == 0)
                //{
                //    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);//sudhir , SQL_MyCommand.Connection
                //}

                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varOtherGroupTCDID == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), SQL_MyCommand, SQL_MyTran);//sudhir , SQL_MyCommand.Connection
                }

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                int varSupplierDirectInvoiceID,
                byte varStatusID,
                short varSupplierInvoiceCategorySoftwareSubComponentID,
                int varPurchaseCategoryID,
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
                byte varCurrencyID,
                int varBankCreditDetailID,
                int varPayTermID,
                DateTime varPaymentDueDate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                string varReversalRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierDirectInvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierInvoiceCategorySoftwareSubComponentID", varSupplierInvoiceCategorySoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailID", varBankCreditDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCreditDetailReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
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
                objLogin_Information = null;
            }
        }


        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierDirectInvoiceDetailID,
                int varReferenceID,
                int varSupplierDirectInvoiceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varSituationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TSupplierDirectInvoicedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceDetailID", varSupplierDirectInvoiceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierDirectInvoiceID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                // DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
            int varSupplierInvoiceCategorySoftwareSubComponentID
            )
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            int varSupplierDirectInvoiceDetailID = 0;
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
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryPaymentDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PM_ACC_TSupplierDirectInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDirectInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PM_ACC_TSupplierDirectInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpenseTypeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpenseTypeAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Maximum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Maximum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Minimum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Minimum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTaxAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTaxAmount"]));


                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SupplierDirectInvoiceDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@SupplierDirectInvoiceDetailID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();


                        varSupplierDirectInvoiceDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@SupplierDirectInvoiceDetailID"].Value);
                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null && varSupplierInvoiceCategorySoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, varSupplierDirectInvoiceDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
                        }
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PM_ACC_TSupplierDirectInvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierDirectInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpenseTypeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpenseTypeAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTaxAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTaxAmount"]));


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varSupplierDirectInvoiceDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierDirectInvoiceDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null && varSupplierInvoiceCategorySoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SupplierDirectInvoice_NonItemBased))
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, varSupplierDirectInvoiceID, varReferenceID, varSupplierDirectInvoiceDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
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

        public string check_PM_ACC_TSupplierDirectInvoice_RefDocNo_Validation
        (
            int varSupplierDirectInvoiceID,
            int varSupplierDirectInvoiceReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varItemID,
            int varUOMID,
            decimal varUnits,
            int varSituationID
        )
        {
            string varRetValue ="";
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_PM_acc_tsupplierdirectinvoice_New](" + varSupplierDirectInvoiceID + " ," + varSupplierDirectInvoiceReferenceID + " ," + varRefDocSoftwaresubcomponentID + " ," + varRefDocID + " ," + varRefDocReferenceID + " ," + varRefDocDetailID + " ," + varItemID + " ," + varUOMID + " ," + varUnits + " ," + varSituationID + ")";

                return varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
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
                    short varSoftwareSubComponent,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varSupplierDirectInvoiceID,
                    short varSupplierInvoiceCategorySoftwareSubComponentID,
                    byte varStatusID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_acc_tsupplierdirectinvoice_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponent);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierInvoiceCategorySoftwareSubComponentID", varSupplierInvoiceCategorySoftwareSubComponentID);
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
        public int Detail_Information_ON_Supplier_Chenge
        (
            int varReferenceID,
            int varSupplierDirectInvoiceID,
            int varSupplierDirectInvoiceDetailID
        )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_ACC_TSupplierDirectInvoicedetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDirectInvoiceDetailID", varSupplierDirectInvoiceDetailID);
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



        public int Delete
           (int varSupplierDebitCreditNoteID,
               int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PM_acc_tsupplierdirectinvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDebitCreditNoteID);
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
    }
}