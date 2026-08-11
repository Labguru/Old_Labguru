//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_SalesDistribution
{
    public class SD_TSaleOrder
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
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAmend,
                bool varAuthorize,
                out string varSaleOrderTransactionNumber,
                out int varSalesOrderID,
                 int varSalesTypeID
                )
        {
            int returnval = 0;
            int varReferenceID = 0;
            varSalesOrderID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomer,
                        varContactPerson,
                        varCustomerRefDocNo,
                        varCustRefDocDetail,
                        varDelivery,
                        varPayment,
                        varPrice,
                        varValidity);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomer = arr[2].ToString();
                    varContactPerson = arr[3].ToString();
                    varCustomerRefDocNo = arr[3].ToString();
                    varCustRefDocDetail = arr[3].ToString();
                    varDelivery = arr[3].ToString();
                    varPayment = arr[3].ToString();
                    varPrice = arr[3].ToString();
                    varValidity = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SD_TSaleOrder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleCategoryID", varSaleCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocTypeID", varCustomerRefDocTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustRefDocDetail", varCustRefDocDetail);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocNo", varCustomerRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocDate", varCustomerRefDocDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PricingDate", varPricingDate);
                SQL_MyCommand.Parameters.AddWithValue("@OpportunityID", varOpportunityID);
                SQL_MyCommand.Parameters.AddWithValue("@OpportunityReferenceID", varOpportunityReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SaleOrderTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SaleOrderID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SaleOrderReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varSaleOrderTransactionNumber = SQL_MyCommand.Parameters["@SaleOrderTransactionNumber"].Value.ToString();
                varSalesOrderID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleOrderID"].Value);
                varReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleOrderReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0, varSalesOrderID, varReferenceID, varAmend, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 1.ToString(), varBillingAddressClassManagementID, varSalesOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varDeliveryAddClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varDeliveryAddSameAsBillAddress == true)
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 1.ToString(), varBillingAddressClassManagementID, varSalesOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    else
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 2.ToString(), varDeliveryAddClassManagementID, varSalesOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSalesOrderID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varAmend);

                    if (returnval == 0)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, varSalesOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, varAmend, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, varSalesOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }

                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, varSalesOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }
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
                varSaleOrderTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnval = -1;
                varSaleOrderTransactionNumber = "";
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

        //start saleorderdispatch

        public int SalesOrderDispatch_Update
         (
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
              int varInvoiceChargesID,
              int varReferenceID,
              string varTransactionnumber,
              DateTime varTransactiondate,
              DateTime varEntryDate,
              int varJobDeliveryModeID,
              int varCourierID,
              string varOutgoingCourierAWBNo,
              int varDeliveryPersonID,
              string varMobileNumber,
              int varModifyByID,
              bool varAutomaticNumberingSystem
         )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_sd_tsaleorderdispatch";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderDispatchID", varInvoiceChargesID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", varJobDeliveryModeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryPersonID", varDeliveryPersonID);
                SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", varMobileNumber);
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
                    //returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)varSoftwareSubComponentID, varInvoiceChargesID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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

        public int SalesOrderDispatch_Delete
           (
           int varInvoiceChargesID,
             int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_sd_tsaleorderdispatch";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderDispatchID", varInvoiceChargesID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesOrderDispatchSearch
          (
            
             BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                       byte varOrganizationLanguageID,
                       byte varLoginLanguageID,
                       byte varLoginRoleTypeID,
                       int varLoginOrganizationUnitID,
                       short varLoginUserid,
                       int varSalesPersonDispatchID,
                       int varReferenceID,
                       int varNumberingsystemDetailID,
                       string varTransactionnumber,
                       DateTime varTransactiondate,
                       DateTime varEntryDate,
                       int varRefDocID,
                       int varRefDocReferenceID,
                       int varJobDeliveryModeID,
                       int varCourierID,
                       string varOutgoingCourierAWBNo,
                       int varDeliveryPersonID,
                       string varMobileNumber,
                       bool varConsiderFinancialYear,
                        DateTime varStartDate,
                       DateTime varEndDate,
                       int varStatusID,
                       DateTime vardtpRefDocDate,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
          )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_sd_tsaleorderdispatch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderDispatchID", varSalesPersonDispatchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryModeID", varJobDeliveryModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeliveryPersonID", varDeliveryPersonID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MobileNumber", varMobileNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderFinancialYear", varConsiderFinancialYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDate", vardtpRefDocDate);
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

        public int SalesOrderDispatch_Insert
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
                      DateTime varEntryDate,
                     int varRefDocSSCID,
                    int varRefDocID,
                     int varRefDocReferenceID,
                     int varCustomerID,
                     int varSalePersonID,
                     string varSalesorderNo,
                     int varJobDeliveryModeID,
                     int varCourierID,
                     string varOutgoingCourierAWBNo,
                     int varDeliveryPersonID,
                     string varMobileNumber,
                     int varCreatedByID,
                      int varModifyByID,
                     bool varAutomaticNumberingSystem,
                   out string varSaleOrderDispatchTransactionNumber,
                  out int varSaleOrderDispatchID,
                  out int varSaleOrderDispatchReferenceID
        )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_sd_tsaleorderdispatch";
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
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSSCID", varRefDocSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SalePersonID", varSalePersonID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrderNo", varSalesorderNo);
                
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", varJobDeliveryModeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);

                SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryPersonID", varDeliveryPersonID);
                SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", varMobileNumber);
              

                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderDispatchTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SaleOrderDispatchTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderDispatchID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@SaleOrderDispatchID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleOrderDispatchReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@SaleOrderDispatchReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varSaleOrderDispatchTransactionNumber = SQL_MyCommand.Parameters["@SaleOrderDispatchTransactionNumber"].Value.ToString();
                varSaleOrderDispatchID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleOrderDispatchID"].Value);
                varSaleOrderDispatchReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleOrderDispatchReferenceID"].Value);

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
                    //returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)varSoftwareSubComponentID, varSaleOrderDispatchID, varSaleOrderDispatchReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varSaleOrderDispatchTransactionNumber = "";
                varSaleOrderDispatchID = 0;
                varSaleOrderDispatchReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSaleOrderDispatchTransactionNumber = "";
                varSaleOrderDispatchID = 0;
                varSaleOrderDispatchReferenceID = 0;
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
                int varSaleOrderID,
                int varReferenceID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varEmployeeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize,
                int varSalesTypeID)
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomer,
                        varContactPerson,
                        varCustomerRefDocNo,
                        varCustRefDocDetail,
                        varDelivery,
                        varPayment,
                        varPrice,
                        varValidity);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomer = arr[2].ToString();
                    varContactPerson = arr[3].ToString();
                    varCustomerRefDocNo = arr[3].ToString();
                    varCustRefDocDetail = arr[3].ToString();
                    varDelivery = arr[3].ToString();
                    varPayment = arr[3].ToString();
                    varPrice = arr[3].ToString();
                    varValidity = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SD_TSaleOrder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleCategoryID", varSaleCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocTypeID", varCustomerRefDocTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustRefDocDetail", varCustRefDocDetail);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocNo", varCustomerRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerRefDocDate", varCustomerRefDocDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@PricingDate", varPricingDate);
                SQL_MyCommand.Parameters.AddWithValue("@OpportunityID", varOpportunityID);
                SQL_MyCommand.Parameters.AddWithValue("@OpportunityReferenceID", varOpportunityReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);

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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0, varSaleOrderID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 1.ToString(), varBillingAddressClassManagementID, varSaleOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varDeliveryAddClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varDeliveryAddSameAsBillAddress == true)
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 1.ToString(), varBillingAddressClassManagementID, varSaleOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    else
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 2.ToString(), varDeliveryAddClassManagementID, varSaleOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSaleOrderID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, false);
                }

                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, varSaleOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }


                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, varSaleOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (int varSaleOrderID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_SD_TSaleOrder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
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
                int varSaleOrderID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varSaleCategoryID,
                string varTransactionNumber,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesPersonEmployeeID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                byte varCustomerRefDocTypeID,
                string varCustomerRefDocNo,
                string varCustRefDocDetail,
                DateTime varCustomerRefDocDate,
                byte varCurrencyID,
                int varGroupTCDID,
                int varPayTermID,
                DateTime varPricingDate,
                int varOpportunityID,
                int varOpportunityReferenceID,
                int varShortCloseReasonUserDefineTypeID,
                string varRemark,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter,
               int varSalesTypeID)
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TSaleOrder";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleCategoryID", varSaleCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerRefDocTypeID", varCustomerRefDocTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustRefDocDetail", varCustRefDocDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerRefDocNo", varCustomerRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerRefDocDate", varCustomerRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PricingDate", varPricingDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", varOpportunityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityReferenceID", varOpportunityReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);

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
            int varReferenceID,
            int varSaleOrderDetailID,
            int varSaleOrderID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TSaleOrderdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderDetailID", varSaleOrderDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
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
                int varSaleOrderID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                bool varAmend)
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
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    }

                    //$$$ Check case for Delete
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleOrderDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SD_TSaleOrderdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleOrderDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            //}
                        }
                        //$$$ Check case for insert 
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                        {
                            if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleOrderDetailID"].ToString()) == 0)
                                    && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)) || varAmend == true)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SD_TSaleOrderdetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShipmentTolerence", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShipmentTolerence"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PackingSize", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackingSize"]));

                                //SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SaleOrderDetailID", SqlDbType.Int));
                                //SQL_MyCommand_DetailInformation.Parameters["@SaleOrderDetailID"].Direction = ParameterDirection.Output;

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            }
                            //$$$ Check case for update
                            if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleOrderDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                                && varAmend != true)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_SD_TSaleOrderdetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleOrderDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleOrderUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShipmentTolerence", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShipmentTolerence"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PackingSize", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackingSize"]));
                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }
                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varSaleOrderID,
                byte varStatusID,
                string varTransactionnumber,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TSaleOrder_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOneTimeRegularID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_SD_TSaleOrder
            (
                int varSaleOrderID,
                int varSaleOrderReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendemtnNo,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRefDocNo,
                int varItemID,
                int varUOMID,
                decimal varSaleOrderUnits,
                byte varSituationID,
                out byte varOutPutSituationID,
                out bool varValid)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_SD_tsaleorder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderReferenceID", varSaleOrderReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@AmendemtnNo", varAmendemtnNo);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderUnits", varSaleOrderUnits);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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

        public string Check_Packing_Size
          (
            int varPackingSize,
            int varUnit

          )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_Packing_Size] (" + varPackingSize + "," + varUnit + ")";
                return Convert.ToString(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
            }
        }



        public string check(int varID, int varReferenceID)
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_check_reference_SD_tsaleorder] (" + varID + "," + varReferenceID + ")";
            return Convert.ToString(SQL_MyCommand.ExecuteScalar());
        }


        //public bool Check_SD_TSaleOrder
        //  (int varSaleOrderID,
        //    int varSaleOrderReferenceID,
        //    string varTransactionNumber,
        //    DateTime varTransactionDate,
        //    short varRefDocSoftwaresubcomponentID,
        //    int varRefDocID,
        //    int varRefDocReferenceID,
        //    string varRefDocNo,
        //    int varItemID,
        //    int varUOMID,
        //    decimal varSaleOrderUnits,
        //    byte varSituationID,
        //    out byte varOutPutSituationID,
        //    out bool varValid 
        //  )
        //{
        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }
        //        SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_SD_tsaleorder] (" + varSaleOrderID + "," + varSaleOrderReferenceID + "," + varTransactionNumber + "," + varTransactionDate + "," + varRefDocSoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + "," + varRefDocNo + "," + varItemID + "," + varUOMID + "," + varSaleOrderUnits + "," + varSituationID + ")";
        //        return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar()); 
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //}
    }
}
