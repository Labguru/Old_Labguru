//Checked
//Remove code from insert, update, delete , select
//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_Account
{
    public class RM_ACC_TCustomerOrderInvoice
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varStatusID,
                byte varCustOrderInvoiceCategoryID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSalesTypeID,
                DateTime varPaymentDueDate,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                 byte varRoundTypeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varRemark,
               string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                out string varCustomerOrderInvoiceTransactionNumber

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnval = 0;
            int varCustomerOrderInvoiceID = 0;
            int varCustomerOrderInvoiceReferenceID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomerName,
                        varModeOfShipment,
                        varPlaceOrPortOfLoading,
                        varPortOfDestination,
                        varFinalDestination,
                        varTypesOfGoods);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerName = arr[2].ToString();
                    varModeOfShipment = arr[3].ToString();
                    varPlaceOrPortOfLoading = arr[4].ToString();
                    varPortOfDestination = arr[5].ToString();
                    varFinalDestination = arr[6].ToString();
                    varTypesOfGoods = arr[7].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_RM_acc_tcustomerorderinvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@CustOrderInvoiceCategoryID", varCustOrderInvoiceCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@CustOrderInvoiceGenerationTypeID", varCustOrderInvoiceGenerationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                //  SQL_MyCommand.Parameters.AddWithValue("@SaleDate", varSaleDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltySalesPersonEmployeeID", varPenaltySalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyAmount", varPenaltyAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);

                SQL_MyCommand.Parameters.AddWithValue("@ModeOfShipment", varModeOfShipment);
                SQL_MyCommand.Parameters.AddWithValue("@PlaceOrPortOfLoading", varPlaceOrPortOfLoading);
                SQL_MyCommand.Parameters.AddWithValue("@PortOfDestination", varPortOfDestination);
                SQL_MyCommand.Parameters.AddWithValue("@FinalDestination", varFinalDestination);
                SQL_MyCommand.Parameters.AddWithValue("@TypesOfGoods", varTypesOfGoods);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@NetWeight", varNetWeight);
                SQL_MyCommand.Parameters.AddWithValue("@GrossWeight", varGrossWeight);

                SQL_MyCommand.Parameters.AddWithValue("@ManufacturerSupplierID", varManufacturerSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipperAsManufacturer", varShipperAsManufacturer);

                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerOrderInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerOrderInvoiceID"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerOrderInvoiceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerOrderInvoiceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerOrderInvoiceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CustomerOrderInvoiceTransactionNumber"].Direction = ParameterDirection.Output;
                //New Added Code//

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
                varCustomerOrderInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerOrderInvoiceID"].Value);
                varCustomerOrderInvoiceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerOrderInvoiceReferenceID"].Value);
                varCustomerOrderInvoiceTransactionNumber = SQL_MyCommand.Parameters["@CustomerOrderInvoiceTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varCustomerOrderInvoiceReferenceID, varCustomerOrderInvoiceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, 0, varCustomerOrderInvoiceID, varCustomerOrderInvoiceReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (varGroupTCDID != 0 && returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varCustomerOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varCustomerOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varCustomerOrderInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varCustomerOrderInvoiceTransactionNumber = "";
                varCustomerOrderInvoiceID = 0;
                varCustomerOrderInvoiceReferenceID = 0;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varCustomerOrderInvoiceTransactionNumber = "";
                varCustomerOrderInvoiceID = 0;
                varCustomerOrderInvoiceReferenceID = 0;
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
                int varCustomerOrderInvoiceID,
                int varReferenceID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSalesTypeID,
                DateTime varPaymentDueDate,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                decimal varExchangeRate,
                 byte varRoundTypeID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                decimal varNetWeight,
                decimal varGrossWeight,
                int varManufacturerSupplierID,
                bool varShipperAsManufacturer,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varReferenceID);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomerName,
                        varModeOfShipment,
                        varPlaceOrPortOfLoading,
                        varPortOfDestination,
                        varFinalDestination,
                        varTypesOfGoods);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerName = arr[2].ToString();
                    varModeOfShipment = arr[3].ToString();
                    varPlaceOrPortOfLoading = arr[4].ToString();
                    varPortOfDestination = arr[5].ToString();
                    varFinalDestination = arr[6].ToString();
                    varTypesOfGoods = arr[7].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_RM_acc_tcustomerorderinvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustOrderInvoiceGenerationTypeID", varCustOrderInvoiceGenerationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                //SQL_MyCommand.Parameters.AddWithValue("@SaleDate", varSaleDate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltySalesPersonEmployeeID", varPenaltySalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyAmount", varPenaltyAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@ModeOfShipment", varModeOfShipment);
                SQL_MyCommand.Parameters.AddWithValue("@PlaceOrPortOfLoading", varPlaceOrPortOfLoading);
                SQL_MyCommand.Parameters.AddWithValue("@PortOfDestination", varPortOfDestination);
                SQL_MyCommand.Parameters.AddWithValue("@FinalDestination", varFinalDestination);
                SQL_MyCommand.Parameters.AddWithValue("@TypesOfGoods", varTypesOfGoods);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@NetWeight", varNetWeight);
                SQL_MyCommand.Parameters.AddWithValue("@GrossWeight", varGrossWeight);
                SQL_MyCommand.Parameters.AddWithValue("@ManufacturerSupplierID", varManufacturerSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipperAsManufacturer", varShipperAsManufacturer);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);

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
                    returnVal = Save_Detail_Information(Session, varReferenceID, varCustomerOrderInvoiceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, 0, varCustomerOrderInvoiceID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (varGroupTCDID != 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, varCustomerOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);//sudhir .., SQL_MyCommand.Connection
                }
                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varOtherGroupTCDID == 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(((short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice ), varCustomerOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), SQL_MyCommand, SQL_MyTran);
                }
                if (varIsAuthorize == true)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, varCustomerOrderInvoiceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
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
                int varCustomerOrderInvoiceID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_RM_acc_tcustomerorderinvoice";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
            System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                 int varSalesOrganizationID,
                int varDistributionChannelID,
                int varCustomerOrderInvoiceID,
                byte varStatusID,
                byte varCustOrderInvoiceCategoryID,
                byte varCustOrderInvoiceGenerationTypeID,
                int varSalesTypeID,
                DateTime varPaymentDueDate,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                 string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesPersonEmployeeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                string varCustomerName,
                int varCustomerBranchID,
                byte varCurrencyID,
                byte varRoundTypeID,
                int varPayTermID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                string varModeOfShipment,
                string varPlaceOrPortOfLoading,
                string varPortOfDestination,
                string varFinalDestination,
                string varTypesOfGoods,
                int varBankDetailID,
                int varManufacturerSupplierID,
                string varReversalRemark,
                string varRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_tcustomerorderinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustOrderInvoiceCategoryID", varCustOrderInvoiceCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustOrderInvoiceGenerationTypeID", varCustOrderInvoiceGenerationTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleDate", varSaleDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltySalesPersonEmployeeID", varPenaltySalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModeOfShipment", varModeOfShipment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PlaceOrPortOfLoading", varPlaceOrPortOfLoading);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PortOfDestination", varPortOfDestination);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinalDestination", varFinalDestination);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypesOfGoods", varTypesOfGoods);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ManufacturerSupplierID", varManufacturerSupplierID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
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
                objLogin_Information = null;
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerOrderInvoiceDetailID,
                int varSalesOrganizationID,
                int varReferenceID,
                int varCustomerOrderInvoiceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                short varRefDocSoftwareSubcomponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
                byte varCurrencyID,
                short varSaleOrderSoftwareSubcomponentID,
                string varFromSaleOrderNo,
                string varToSaleOrderNo,
                bool varIncludeSalesPerson,
                int varSalesPersonEmployeeID,
                byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_tcustomerorderinvoicedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceDetailID", varCustomerOrderInvoiceDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderSoftwareSubcomponentID", varSaleOrderSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromSaleOrderNo", varFromSaleOrderNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToSaleOrderNo", varToSaleOrderNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeSalesPerson", varIncludeSalesPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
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
                objLogin_Information = null;
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                 (
                    System.Web.SessionState.HttpSessionState Session,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varCustomerOrderInvoiceID,
                    int varReferenceID,
                    byte varStatusID,
                    string varTransactionnumber,
                    byte varOneTimeRegularID,
                    int varCustomerID,
                    string varCustomer,
                    short varCustOrderInvoiceGenerationTypeID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rm_acc_tcustomerorderinvoice_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustOrderInvoiceGenerationTypeID", varCustOrderInvoiceGenerationTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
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


        public int Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varReferenceID,
               int varCustomerOrderInvoiceID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
           )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["select"]) == false)))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_RM_acc_tcustomerorderinvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerOrderInvoiceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["select"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_RM_acc_tcustomerorderinvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromPackSlip", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromPackSlip"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PenaltyAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PenaltyAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRate"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateInLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FreeUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FreeUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdhocRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdhocRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompareRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompareRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseInvoiceNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseInvoiceNo"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetWeight"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GrossWeight"]));
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo1"]);
                        
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo1"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo"]);
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateIncludingOtherGroupTCDExcludingTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateIncludingOtherGroupTCDExcludingTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["select"]) == true)))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_RM_acc_tcustomerorderinvoicedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerOrderInvoiceDetailID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerOrderInvoiceDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Units", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PenaltyAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PenaltyAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompareRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompareRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FreeUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FreeUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdhocRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdhocRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseInvoiceNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseInvoiceNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateInLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetWeight"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GrossWeight"]));

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo1"]);

                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo1"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPONo1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerPONo"]);
                        }

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateIncludingOtherGroupTCDExcludingTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateIncludingOtherGroupTCDExcludingTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateIncludingOtherGroupTCDExcludingTCDInLocal"]));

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

        public bool Check_For_RM_ACC_TCustomerOrderInvoice(System.Web.SessionState.HttpSessionState Session, int varCustomerOrderInvoiceID, int CustomerOrderInvoiceReferenceID, int varCompanyID, short RefDocSoftwaresubcomponentID, int RefDocID, int RefDocReferenceID, int RefDocDetailID, int varItemID, int UOMID, decimal varCustomerOrderInvoiceUnits, byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_acc_tcustomerorderinvoice](" + varCustomerOrderInvoiceID + "," + CustomerOrderInvoiceReferenceID + "," + RefDocSoftwaresubcomponentID + "," + RefDocID + "," + RefDocReferenceID + "," + RefDocDetailID + "," + varItemID + "," + UOMID + "," + varCustomerOrderInvoiceUnits + "," + varSituationID + ")";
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