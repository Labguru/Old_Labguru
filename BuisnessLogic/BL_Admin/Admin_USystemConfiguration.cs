using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Admin
{
    public class Admin_USystemConfiguration
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                int varCreditSalePriceListID,
                int varCreditSaleGroupTCDID

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;
            //int varApartmentTypeID = 0;

            try
            {
                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                //{
                //    ArrayList arr = new ArrayList();
                //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_MMaintainanceOffice, 0, 0, varDescription);
                //    varDescription = arr[0].ToString();
                //}
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SystemConfiguration_OU";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeID", varReceiptTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptModeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Isfixed", varIsfixed);
                SQL_MyCommand.Parameters.AddWithValue("@CreditSalePriceListID", varCreditSalePriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditSaleGroupTCDID", varCreditSaleGroupTCDID);


                //Output Parameter
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@ApartmentTypeCode", SqlDbType.NVarChar, 20));
                //SQL_MyCommand.Parameters["@ApartmentTypeCode"].Direction = ParameterDirection.Output;

                //SQL_MyCommand.Parameters.Add(new SqlParameter("@ApartmentTypeID", SqlDbType.Int));
                //SQL_MyCommand.Parameters["@ApartmentTypeID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //vaApartmentTypeCode = SQL_MyCommand.Parameters["@ApartmentTypeCode"].Value.ToString();
                //varApartmentTypeID = Convert.ToInt32(SQL_MyCommand.Parameters["@ApartmentTypeID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RE_MMaintainanceOffice, 0, varApartmentTypeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                //}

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


        public int Insert_WH
            (
                System.Web.SessionState.HttpSessionState Session,
                int varWarehouseID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;
            //int varApartmentTypeID = 0;

            try
            {
                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                //{
                //    ArrayList arr = new ArrayList();
                //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RE_MMaintainanceOffice, 0, 0, varDescription);
                //    varDescription = arr[0].ToString();
                //}
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SystemConfiguration_warehouse";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeID", varReceiptTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptModeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Isfixed", varIsfixed);

                //Output Parameter
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@ApartmentTypeCode", SqlDbType.NVarChar, 20));
                //SQL_MyCommand.Parameters["@ApartmentTypeCode"].Direction = ParameterDirection.Output;

                //SQL_MyCommand.Parameters.Add(new SqlParameter("@ApartmentTypeID", SqlDbType.Int));
                //SQL_MyCommand.Parameters["@ApartmentTypeID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //vaApartmentTypeCode = SQL_MyCommand.Parameters["@ApartmentTypeCode"].Value.ToString();
                //varApartmentTypeID = Convert.ToInt32(SQL_MyCommand.Parameters["@ApartmentTypeID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RE_MMaintainanceOffice, 0, varApartmentTypeID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                //}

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
            (System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                byte varPaymentReceiptInstrumentExpireInMonth,
                byte varNoOfDaysForCollecton,
                decimal varAdhocItemCommissionPercentage,
                bool varPrintReportHeader,
                bool varPrintCompanyInformation,
                decimal varZoomLevel,
                decimal varDeductionRate,
                decimal varOvertimeRate,
                decimal varAbsentDeduction,
                bool varIgnorezerocreditlimit,
                bool varIncludeDeactiveInformationInReport,
                int varResidentAttributeID,
                int varOfficeAttributeID,
                int varFaxAttributeID,
                bool varDeductPenaltyOnSaleReturn,
                int varAddressTemplateID,
                int varContactTemplateID,
                int varSaleOrganizationID,
                int varDistributionChannelID,
                int varDefaultWholeSalePriceListID,
                int varDefaultRetailPriceListID,
                bool varAllowPurchaseReturnWithouReference,
                bool varAllowSaleReturnWithouReference,
                bool varAllowSaleReturnInDifferentOU,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                string varInvoicePrint,
                bool varShowDateInOtherLanguage,
                int varTransactionPhaseID,
                int varSupplierStatementPhaseID,
                int varCustomerStatementPhaseID,
                int varEmployeeStatementPhaseID,
                int varConsiderMonthsSaleInformation,
                
                int varPositiveStockAdjustmentByValueAuthorizationGroupID,
                int varNegativeStockAdjustmentByValueAuthorizationGroupID,
                int varPositiveStockAdjustmentByUnitsAuthorizationGroupID,
                int varNegativeStockAdjustmentByUnitsAuthorizationGroupID,
                bool varAllowPositiveStockAdjustmentByValue,
                bool varAllowNegativeStockAdjustmentByValue,
                bool varAllowPositiveStockAdjustmentByUnits,
                bool varAllowNegativeStockAdjustmentByUnits,
                string varItemRelatedRemark,
                int varPackSlipSignatureAuthorityEmployeeID,
                int varWeightUOMID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Reminder_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_Systemconfiguration_company_New";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptInstrumentExpireInMonth", varPaymentReceiptInstrumentExpireInMonth);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfDaysForCollecton", varNoOfDaysForCollecton);
                SQL_MyCommand.Parameters.AddWithValue("@AdhocItemCommissionPercentage", varAdhocItemCommissionPercentage);
                SQL_MyCommand.Parameters.AddWithValue("@PrintReportHeaderOnEachPage", varPrintReportHeader);
                SQL_MyCommand.Parameters.AddWithValue("@PrintCompanyInformationOnEachPage", varPrintCompanyInformation);
                SQL_MyCommand.Parameters.AddWithValue("@ZoomLevel", varZoomLevel);
                SQL_MyCommand.Parameters.AddWithValue("@DeductionRate", varDeductionRate);
                SQL_MyCommand.Parameters.AddWithValue("@OvertimeRate", varOvertimeRate);
                SQL_MyCommand.Parameters.AddWithValue("@AbsentDeduction", varAbsentDeduction);
                SQL_MyCommand.Parameters.AddWithValue("@Ignorezerocreditlimit", varIgnorezerocreditlimit);
                SQL_MyCommand.Parameters.AddWithValue("@IncludeDeactiveInformationInReport", varIncludeDeactiveInformationInReport);
                SQL_MyCommand.Parameters.AddWithValue("@ResidentAttributeID", varResidentAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeAttributeID", varOfficeAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@DeductPenaltyOnSaleReturn", varDeductPenaltyOnSaleReturn);
                SQL_MyCommand.Parameters.AddWithValue("@AddressTemplateID", varAddressTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactTemplateID", varContactTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleOrganizationID", varSaleOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@DefaultWholeSalePriceListID", varDefaultWholeSalePriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@DefaultRetailPriceListID", varDefaultRetailPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowPurchaseReturnWithouReference", varAllowPurchaseReturnWithouReference);
                SQL_MyCommand.Parameters.AddWithValue("@AllowSaleReturnWithouReference", varAllowSaleReturnWithouReference);
                SQL_MyCommand.Parameters.AddWithValue("@AllowSaleReturnInDifferentOU", varAllowSaleReturnInDifferentOU);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValuePurchase", varAllowZeroValuePurchase);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValueSale", varAllowZeroValueSale);
                SQL_MyCommand.Parameters.AddWithValue("@InvoicePrint", varInvoicePrint);
                SQL_MyCommand.Parameters.AddWithValue("@FaxAttributeID", varFaxAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@ShowDateInArabicFormat", varShowDateInOtherLanguage);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionPhaseID", varTransactionPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierStatementPhaseID", varSupplierStatementPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerStatementPhaseID", varCustomerStatementPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeStatementPhaseID", varEmployeeStatementPhaseID);
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderMonthsSaleInformation", varConsiderMonthsSaleInformation);
                SQL_MyCommand.Parameters.AddWithValue("@PositiveStockAdjustmentByValueAuthorizationGroupID", varPositiveStockAdjustmentByValueAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeStockAdjustmentByValueAuthorizationGroupID", varNegativeStockAdjustmentByValueAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@PositiveStockAdjustmentByUnitsAuthorizationGroupID", varPositiveStockAdjustmentByUnitsAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeStockAdjustmentByUnitsAuthorizationGroupID", varNegativeStockAdjustmentByUnitsAuthorizationGroupID);

                SQL_MyCommand.Parameters.AddWithValue("@AllowPositiveStockAdjustmentByValue", varAllowPositiveStockAdjustmentByValue);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStockAdjustmentByValue", varAllowNegativeStockAdjustmentByValue);
                SQL_MyCommand.Parameters.AddWithValue("@AllowPositiveStockAdjustmentByUnits", varAllowPositiveStockAdjustmentByUnits);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStockAdjustmentByUnits", varAllowNegativeStockAdjustmentByUnits);

                SQL_MyCommand.Parameters.AddWithValue("@ItemRelatedRemark", varItemRelatedRemark);
                SQL_MyCommand.Parameters.AddWithValue("@PackSlipSignatureAuthorityEmployeeID", varPackSlipSignatureAuthorityEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@PackSlipShowWeightUOMID", varWeightUOMID);
                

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
                    returnVal = Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_ReminderConfiguration(Session, SQL_MyDataSet_Reminder_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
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


        public int Update_SystemConfiguration_OU
            (System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varBankID,
                int varCashID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                int varCreditSalePriceListID,
                int varCreditSaleGroupTCDID,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                int varPurchaseAuthorizationGroupID,
                int varSaleAuthorizationGroupID,
                DataSet SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SystemConfiguration_OU";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeID", varReceiptTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptModeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Isfixed", varIsfixed);
                SQL_MyCommand.Parameters.AddWithValue("@CreditSalePriceListID", varCreditSalePriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@CreditSaleGroupTCDID", varCreditSaleGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValuePurchase", varAllowZeroValuePurchase);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValueSale", varAllowZeroValueSale);
                SQL_MyCommand.Parameters.AddWithValue("@SaleAuthorizationGroupID", varSaleAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseAuthorizationGroupID", varPurchaseAuthorizationGroupID);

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
                    returnVal = Save_Detail_Information_SystemConfiguration_OUWise_SSCSalesType(Session, varOrganizationUnitID, SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType, SQL_MyTran, SQL_MyCommand.Connection);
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

        public int Update_SystemConfiguration_warehouse
            (System.Web.SessionState.HttpSessionState Session,
                int varWarehouseID,
                Int16 varReceiptTypeID,
                Int16 varReceiptModeID,
                int varBankID,
                int varCashID,
                int varPriceListID,
                int varGroupTCDID,
                bool varIsfixed,
                bool varAllowZeroValuePurchase,
                bool varAllowZeroValueSale,
                int varPurchaseAuthorizationGroupID,
                int varSaleAuthorizationGroupID,
                DataSet SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SystemConfiguration_warehouse";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptTypeID", varReceiptTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReceiptModeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Isfixed", varIsfixed);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValueSale", varAllowZeroValueSale);
                SQL_MyCommand.Parameters.AddWithValue("@AllowZeroValuePurchase", varAllowZeroValuePurchase);
                SQL_MyCommand.Parameters.AddWithValue("@SaleAuthorizationGroupID", varSaleAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseAuthorizationGroupID", varPurchaseAuthorizationGroupID);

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
                    returnVal = Save_Detail_Information_SystemConfiguration_WHWise_SSCSalesType(Session, varWarehouseID, SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType, SQL_MyTran, SQL_MyCommand.Connection);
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


        public DataSet Search_Detail_Information
              (
                System.Web.SessionState.HttpSessionState Session
              )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Systemconfiguration_phase";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Systemconfiguration_companywise_Search
            (int varCompanyID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                //Sudhir
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Systemconfiguration_company_New";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Systemconfiguration_OUWise_Search
            (System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                //sudhir
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_OU_New";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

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
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SystemConfiguration_OUWise_SSCSalesType_Search
            (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_OU_SSCSalesType";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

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
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SystemConfiguration_WHWise_SSCSalesType_Search
            (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varWarehouseID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_WH_SSCSalesType";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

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
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Systemconfiguration_WHWise_Search
            (System.Web.SessionState.HttpSessionState Session,
                int varWarehouseID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SystemConfiguration_warehouse";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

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
            }
        }


        public int Save_Detail_Information
          (System.Web.SessionState.HttpSessionState Session,
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhaseID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Systemconfiguration_phase";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhaseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhaseID"]));
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhaseID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Systemconfiguration_phase";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Fromphase", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Fromphase"]));
                        // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tophase", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Tophase"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhaseID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Systemconfiguration_phase";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhaseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhaseID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Fromphase", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Fromphase"]));
                        //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tophase", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Tophase"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Save_Detail_Information_SystemConfiguration_OUWise_SSCSalesType
          (System.Web.SessionState.HttpSessionState Session,
              int varOrganizationUnitID,
              DataSet SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == false)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SystemConfiguration_OU_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == true)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == false)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SystemConfiguration_OU_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["SalesTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsFixed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["IsFixed"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == true)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_SystemConfiguration_OU_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["SalesTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsFixed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OUWise_SSCSalesType.Tables[0].Rows[i]["IsFixed"]));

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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Save_Detail_Information_SystemConfiguration_WHWise_SSCSalesType
          (System.Web.SessionState.HttpSessionState Session,
              int varWarehouseID,
              DataSet SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == false)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SystemConfiguration_WH_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == true)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == false)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SystemConfiguration_WH_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["SalesTypeID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    if (
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select"]) == true)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["Select_Old"]) == true)
                        )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_SystemConfiguration_WH_SSCSalesType";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_WHWise_SSCSalesType.Tables[0].Rows[i]["SalesTypeID"]));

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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Save_Detail_Information_ReminderConfiguration
          (
              System.Web.SessionState.HttpSessionState Session,
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
             )
        {
            int returnVal = 0;
            int varIdentificationDetailID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReminderConfigID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Systemconfiguration_reminderconfig";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReminderConfigID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReminderConfigID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReminderConfigID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Systemconfiguration_reminderconfig";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_ReminderConfig);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlertDays", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlertDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderForValidation", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderForValidation"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ReminderConfigID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ReminderConfigID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varIdentificationDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ReminderConfigID"].Value);

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReminderConfigID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Systemconfiguration_reminderconfig";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReminderConfigID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReminderConfigID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlertDays", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlertDays"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderForValidation", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderForValidation"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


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

        public DataSet Search_Detail_Information_Alert_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varReminderConfigID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Systemconfiguration_reminderconfig";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_ReminderConfig);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReminderConfigID", varReminderConfigID);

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



        public byte Check_ZeroValue_Purchase_Sale(System.Web.SessionState.HttpSessionState Session, int varOrganizationUnitID, int varWareHouseID, byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            byte varRetValue;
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_ZeroValue_Purchase_Sale](" + varOrganizationUnitID + "," + varWareHouseID + "," + objLogin_Information.LoginUserID + "," + varSituationID + ")";
                return varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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


        public int Get_Admin_Phasedetail_FirstPhase(System.Web.SessionState.HttpSessionState Session, int varCompanyID, int varPhaseID, byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varRetValue;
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_get_Admin_mphase_detail_FirstPhase](" + varCompanyID + "," + varPhaseID + "," + varSituationID + ")";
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
    }
}
