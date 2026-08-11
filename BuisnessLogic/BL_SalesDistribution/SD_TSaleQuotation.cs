using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace BL_SalesDistribution
{
    public class SD_TSaleQuotation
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
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAmend,
                bool varAuthorize,
                out string varSaleQuotationTransactionNumber,
                out int varSalesQuotationID
                )
        {
            int returnval = 0;
            int varReferenceID = 0;
            varSalesQuotationID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 0, 0, 
                        varReferenceEntryNumber,
                        varSubject,
                        varRemark,
                        varCustomer,
                        varContactPerson,
                        varDelivery,
                        varPayment,
                        varPrice,
                        varValidity);
                    varReferenceEntryNumber = arr[0].ToString();
                    varSubject = arr[1].ToString();
                    varRemark = arr[2].ToString();
                    varCustomer = arr[3].ToString();
                    varContactPerson = arr[4].ToString();
                    varDelivery = arr[5].ToString();
                    varPayment = arr[6].ToString();
                    varPrice = arr[7].ToString();
                    varValidity = arr[8].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SD_TSaleQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyCommand.Parameters.AddWithValue("@DirectOfSalesEmployeeID", varDirectOfSalesEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesManagerEmployeeID", varSalesManagerEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeManagerEmployeeID", varOfficeManagerEmployeeID);

                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleQuotationTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SaleQuotationTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleQuotationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SaleQuotationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SaleQuotationReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SaleQuotationReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varSaleQuotationTransactionNumber = SQL_MyCommand.Parameters["@SaleQuotationTransactionNumber"].Value.ToString();
                varSalesQuotationID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleQuotationID"].Value);
                varReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SaleQuotationReferenceID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 0, varSalesQuotationID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 1.ToString(), varBillingAddressClassManagementID, varSalesQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnval == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varDeliveryAddClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varDeliveryAddSameAsBillAddress == true)
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 1.ToString(), varBillingAddressClassManagementID, varSalesQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    else
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 1.ToString(), varDeliveryAddClassManagementID, varSalesQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSalesQuotationID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varAmend);

                    if (varGroupTCDID != 0 && returnval == 0)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSalesQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, varAmend, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }

                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSalesQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSalesQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                varSaleQuotationTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSaleQuotationTransactionNumber = "";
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
                int varSaleQuotationID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                int varBillingAddressClassManagementID,
                int varDeliveryAddClassManagementID,
                bool varDeliveryAddSameAsBillAddress,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                decimal varExchangeRate,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                string varRemark,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                bool varAuthorize,
                bool varUpdateReferenceData)
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSaleQuotationID, varReferenceID,
                        varReferenceEntryNumber,
                        varSubject,
                        varRemark,
                        varCustomer,
                        varContactPerson,
                        varDelivery,
                        varPayment,
                        varPrice,
                        varValidity);
                    varReferenceEntryNumber = arr[0].ToString();
                    varSubject = arr[1].ToString();
                    varRemark = arr[2].ToString();
                    varCustomer = arr[3].ToString();
                    varContactPerson = arr[4].ToString();
                    varDelivery = arr[5].ToString();
                    varPayment = arr[6].ToString();
                    varPrice = arr[7].ToString();
                    varValidity = arr[8].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SD_TSaleQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyCommand.Parameters.AddWithValue("@DirectOfSalesEmployeeID", varDirectOfSalesEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesManagerEmployeeID", varSalesManagerEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeManagerEmployeeID", varOfficeManagerEmployeeID);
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
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 0, varSaleQuotationID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
                //}

                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varBillingAddressClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 1.ToString(), varBillingAddressClassManagementID, varSaleQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnVal == 0 && varOneTimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varDeliveryAddClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && varDeliveryAddSameAsBillAddress == true)
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 1.ToString(), varBillingAddressClassManagementID, varSaleQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information.Tables[2].Rows.Count != 0)
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 2.ToString(), varDeliveryAddClassManagementID, varSaleQuotationID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSaleQuotationID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection, false);
                }

                if (varGroupTCDID != 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSaleQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSaleQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);
                }

                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, varSaleQuotationID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
            (int varSaleQuotationID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_SD_TSaleQuotation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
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
                int varSaleQuotationID,
                byte varStatusid,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                byte varAmendmentNo,
                bool varAmendmentWise,
                DateTime varEffectiveTo,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varEmployeeID,
                byte varOneTimeRegularID,
                int varCustomerID,
                string varCustomer,
                int varCustomerBranchID,
                string varContactPerson,
                int varPayTermID,
                int varGroupTCDID,
                byte varCurrencyID,
                int varShortCloseReasonUserDefineTypeID,
                string varParticulars,
                string varSubject,
                string varDelivery,
                string varPayment,
                string varPrice,
                string varValidity,
                int varDirectOfSalesEmployeeID,
                int varSalesManagerEmployeeID,
                int varOfficeManagerEmployeeID,
                out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_TSaleQuotation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Statusid", varStatusid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Delivery", varDelivery);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Payment", varPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Price", varPrice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Validity", varValidity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectOfSalesEmployeeID", varDirectOfSalesEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesManagerEmployeeID", varSalesManagerEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficeManagerEmployeeID", varOfficeManagerEmployeeID);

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
            int varSaleQuotationDetailID,
            int varSaleQuotationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_tsalequotationdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleQuotationDetailID", varSaleQuotationDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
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
                int varSaleQuotationID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                bool varAmend)
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            string varAdditionalDescription = "";
            string varAdditionalDescription1 = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    varAdditionalDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdditionalDescription"].ToString();
                    varAdditionalDescription1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdditionalDescription1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                        varAdditionalDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdditionalDescription1"].ToString();
                        varAdditionalDescription1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdditionalDescription"].ToString();
                    }

                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleQuotationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SD_tsalequotationdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleQuotationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleQuotationDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceId", varReferenceID);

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
                            if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleQuotationDetailID"].ToString()) == 0)
                                    && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)) || varAmend == true)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SD_tsalequotationdetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdditionalDescription", varAdditionalDescription);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdditionalDescription1", varAdditionalDescription1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuotationUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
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
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NA", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NA"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@SaleQuotationDetailID", SqlDbType.Int));
                                SQL_MyCommand_DetailInformation.Parameters["@SaleQuotationDetailID"].Direction = ParameterDirection.Output;

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            }
                            //$$$ Check case for update
                            if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleQuotationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                                && varAmend != true)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_SD_tsalequotationdetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleQuotationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleQuotationDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdditionalDescription", varAdditionalDescription);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdditionalDescription1", varAdditionalDescription1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuotationUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Units"]));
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
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NA", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NA"]));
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
                int varDistributionChannelID,
                int varSaleQuotationID,
                int varReferenceID,
                byte varStatusID,
                string varTransactionnumber,
                short varRefDosqftwaresubcomponentID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_sd_tsalequotation_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);//Changed by Vikash
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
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

        public bool Check_SD_TSaleQuotation_Valid
            (
                short varRefDocsoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                DateTime varTransactionDate,
                int varSituationID)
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
                
                SQL_MyCommand.Parameters.AddWithValue("@RefDocsoftwaresubcomponentID", varRefDocsoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_SD_tsalequotation]( @RefDocsoftwaresubcomponentID, @RefDocID, @RefDocReferenceID, @TransactionDate, @SituationID)";
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_SD_tsalequotation](" + varRefDocsoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + ",'" + varTransactionDate + "'," + varSituationID + ")";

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