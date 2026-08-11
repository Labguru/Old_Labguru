using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Data.OleDb;

namespace BL_MaterialManagement
{
    public class MM_TPurchaseOrder
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
            System.Web.SessionState.HttpSessionState Session,
             int varCompanyID,
             int varOrganizationUnitID,
             byte varStatusID,
             byte varOrderTypeID,
             int varPurchaseCategoryID,
             int varNumberingsystemID,
             string varTransactionnumber,
             byte varAmendmentno,
             DateTime varTransactiondate,
             string varReferenceEntryNo,
             DateTime varEntryDate,
             int varPurchasingOrganizationID,
             byte varOnetimeRegularID,
             int varSupplierID,
             int varSupplierBranchID,
             int varClassManagementID,
             string varSuppliername,
             byte varCurrencyID,
             decimal varExchangeRate,
             int varPayTermID,
             int varGroupTCDID,
             short varRefDocSoftwareSubComponentID,
             int varRefDocID,
             int varRefDocReferenceID,
             int varSaleOrderID,
             int varSaleOrderReferenceID,
             decimal varAmount,
             decimal varTCDAmount,
             decimal varItemTCDAmount,
             decimal varTCDDiscountAmount,
             decimal varItemTCDDiscountAmount,
             decimal varAdjustmentAmount,
             decimal varSuspenseAmount,
             string varRemark,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
             DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             DataSet SQL_MyDataSet_AddressDetail_Information,
             DataSet SQL_MyDataSet_AddressDetail_LanguageSetting_Information,
             bool varAuthorize,
             bool varAmmend,
             int varBillToID,
             int varShipToID,
             int varDurationID,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
             out string varTransactionCode,
             out int varPurchaseOrderID,
             out int varPurchaseOrderReferenceID,
            decimal varGSTAmount, string varShippingMode, string varShippingterm)
        {
            int returnval = 0;
            varPurchaseOrderID = 0;
            varPurchaseOrderReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varReferenceEntryNo, varRemark, varSuppliername);
                    varReferenceEntryNo = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSuppliername = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_tpurchaseorder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@OrderTypeID", varOrderTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Amendmentno", varAmendmentno);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@SaleOrderReferenceID", varSaleOrderReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", Math.Round(varAmount,2));
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", Math.Round(varTCDAmount, 2));
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", Math.Round(varItemTCDAmount, 2));
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", Math.Round(varAdjustmentAmount, 2));
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", Math.Round(varSuspenseAmount, 2));

                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", Math.Round(varTCDDiscountAmount, 2));
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", Math.Round(varItemTCDDiscountAmount, 2));

                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Parameters.AddWithValue("@BillToOUID", varBillToID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipToOUID", varShipToID);
                SQL_MyCommand.Parameters.AddWithValue("@PODurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@ProformaInvoiceNo", varProformaInvoiceNo);
                SQL_MyCommand.Parameters.AddWithValue("@ProformaInvoiceDate", varProformaInvoiceDate);

                SQL_MyCommand.Parameters.AddWithValue("@ShippingMode", varShippingMode);
                SQL_MyCommand.Parameters.AddWithValue("@Shippingterm", varShippingterm);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;
                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PurchaseOrderID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PurchaseOrderID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PurchaseOrderReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PurchaseOrderReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", Math.Round(varGSTAmount, 2));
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
                varTransactionCode = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
                varPurchaseOrderID = Convert.ToInt32(SQL_MyCommand.Parameters["@PurchaseOrderID"].Value);
                varPurchaseOrderReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@PurchaseOrderReferenceID"].Value);
                //New Added Code//

                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varPurchaseOrderID, varPurchaseOrderReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyTran, varAmmend, varTransactiondate, SQL_MyCommand.Connection);

                if (returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varPurchaseOrderID, varPurchaseOrderReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, varAmmend, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }


                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, varSoftwareSubComponentID, 1.ToString(), varClassManagementID, varPurchaseOrderID, varPurchaseOrderReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyTran.Connection);
                    }
                }
                if (returnval == 0 && varAmmend == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varPurchaseOrderID, varPurchaseOrderReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varPurchaseOrderID, varPurchaseOrderReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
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
                varTransactionCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTransactionCode = "";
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
             int varPurchaseOrderID,
             int varReferenceID,
             byte varOrderTypeID,
             int varPurchaseCategoryID,
             string varTransactionnumber,
             byte varAmendmentno,
             DateTime varTransactiondate,
             string varReferenceEntryNo,
             DateTime varEntryDate,
             int varPurchasingOrganizationID,
             byte varOnetimeRegularID,
             int varSupplierID,
             int varSupplierBranchID,
             int varClassManagementID,
             string varSuppliername,
             byte varCurrencyID,
             decimal varExchangeRate,
             int varPayTermID,
             int varGroupTCDID,
             short varRefDocSoftwareSubComponentID,
             int varRefDocID,
             int varRefDocReferenceID,
             int varSaleOrderID,
             int varSaleOrderReferenceID,
             decimal varAmount,
             decimal varTCDAmount,
             decimal varItemTCDAmount,
             decimal varTCDDiscountAmount,
             decimal varItemTCDDiscountAmount,
             decimal varAdjustmentAmount,
             decimal varSuspenseAmount,
             string varRemark,
             bool varAutomaticNumberingSystem,
             bool varUpdateRefDocData,
             int varBillToID,
             int varShipToID,
             int varDurationID,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
             DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             DataSet SQL_MyDataSet_AddressDetail_Information,
            DataSet SQL_MyDataSet_AddressDetail_LanguageSetting_Information,
             bool varAuthorize,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
            decimal varGSTAmount,
            string varShippingMode,
            string varShippingTerm
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varPurchaseOrderID, varReferenceID, varReferenceEntryNo, varRemark, varSuppliername);
                    varReferenceEntryNo = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varSuppliername = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_tpurchaseorder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@OrderTypeID", varOrderTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Amendmentno", varAmendmentno);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateRefDocData);
                SQL_MyCommand.Parameters.AddWithValue("@ProformaInvoiceNo", varProformaInvoiceNo);
                SQL_MyCommand.Parameters.AddWithValue("@BillToOUID", varBillToID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipToOUID", varShipToID);
                SQL_MyCommand.Parameters.AddWithValue("@PODurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@ProformaInvoiceDate", varProformaInvoiceDate);

                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingMode", varShippingMode);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingTerm", varShippingTerm);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varPurchaseOrderID, varReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyTran, false, varTransactiondate, SQL_MyCommand.Connection);


                if (returnVal == 0)
                {
                    if (returnVal == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) && SQL_MyDataSet_AddressDetail_Information != null)
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, varSoftwareSubComponentID, 1.ToString(), varClassManagementID, varPurchaseOrderID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    else
                    {
                        BL_Common.Common_Admin_ClassDetailInformation.Remove_Common_Admin_ClassInformation_Address(Session, varSoftwareSubComponentID, Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address), varPurchaseOrderID, varReferenceID, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New_Pattern(varSoftwareSubComponentID, varSoftwareSubComponentID, varPurchaseOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varPurchaseOrderID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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
            (int varPurchaseOrderID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_tpurchaseorder";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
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


        public int Delete_Detail_Information_ON_Customer_Chenge
    (int varPurchaseOrderID, int varReferenceID, int varPurchaseOrderDetailID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_tpurchaseorderdetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderDetailID", varPurchaseOrderDetailID);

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
            int varPurchaseOrderID,
             int varCompanyID,
             int varOrganizationUnitID,
            byte varStatusID,
            byte varOrderTypeID,
            int varPurchaseCategoryID,
            int varNumberingsystemID,
            string varTransactionnumber,
            byte varAmendmentno,
            DateTime varTransactiondate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varPurchasingOrganizationID,
            byte varOnetimeRegularID,
            int varSupplierID,
            int varSupplierBranchID,
            string varSupplierName,
            int varGroupTCDID,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varSaleOrderID,
            int varSaleOrderReferenceID,
            int varShortCloseReasonUserDefineTypeID,
            byte varCurrencyID,
            int varPayTermID,
            string varRemark,
            string varProformaInvoiceNo,
            DateTime varProformaInvoiceDate,
            bool varAmendmentNoWise,
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet)
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tpurchaseorder";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderTypeID", varOrderTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Amendmentno", varAmendmentno);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Suppliername", varSupplierName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentNoWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderReferenceID", varSaleOrderReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProformaInvoiceNo", varProformaInvoiceNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProformaInvoiceDate", varProformaInvoiceDate); 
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
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchaseOrderDetailID,
                int varPurchaseOrderID,
                int varReferenceID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varSupplierID,
                int varSaleOrderID,
                int varSaleOrderReferenceID,
                bool varCalculateReferenceUnits,
                int varOrderDurationID,
                string varExtra1,
                int varExtra2,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tpurchaseorderdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderDetailID", varPurchaseOrderDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderReferenceID", varSaleOrderReferenceID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculateReferenceUnits", varCalculateReferenceUnits);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderDurationID", varOrderDurationID);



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
                short varSoftwareSubComponentID,
                int varPurchaseOrderID,
                 int varReferenceID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ItemWiseTCDDetail_Information,
                SqlTransaction SQL_MyTran,
                bool varVersion,
                DateTime varTransactiondate,
                SqlConnection SQL_MyConnection
             )
        {
            int returnVal = 0;
            int varPurchaseOrderDetailID = 0;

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
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SundryReceiptDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varVersion == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_tpurchaseorderdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseOrderDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"].ToString()) == 0 || varVersion == true) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_tpurchaseorderdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrderUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrderUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]),2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]),2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]), 2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]), 2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]),2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]), 2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Math.Round(Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]), 2));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));

                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Maximum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Maximum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Minimum", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Minimum"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@PurchaseOrderDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@PurchaseOrderDetailID"].Direction = ParameterDirection.Output;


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
                        varPurchaseOrderDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@PurchaseOrderDetailID"].Value);

                        //if (SQL_MyDataSet_ItemAttribute_Information != null)
                        //{
                        //    returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), varSoftwareSubComponentID, varPurchaseOrderDetailID, varReferenceID, varCreatedByID, SQL_MyDataSet_ItemAttribute_Information, varTransactiondate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), true, SQL_MyTran);
                        //}

                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]) != 0 && SQL_MyDataSet_ItemWiseTCDDetail_Information != null)
                        {
                            returnVal = BL_General.Common_TCD_Detail.Save_ItemLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varPurchaseOrderDetailID, varReferenceID, false, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString()), true, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyCommand, SQL_MyTran);
                        }
                    }
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varVersion == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_tpurchaseorderdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseOrderDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseOrderDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrderUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrderUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));

                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);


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
                        varPurchaseOrderDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@PurchaseOrderDetailID"].Value);


                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]) != 0 && SQL_MyDataSet_ItemWiseTCDDetail_Information != null)
                        {
                            returnVal = BL_General.Common_TCD_Detail.Save_ItemLevel_TCD_Information(varSoftwareSubComponentID, varSoftwareSubComponentID, varPurchaseOrderDetailID, varReferenceID, false, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString()), true, SQL_MyDataSet_ItemWiseTCDDetail_Information, SQL_MyCommand, SQL_MyTran);
                        }

                        //if (SQL_MyDataSet_ItemAttribute_Information != null)
                        //{
                        //    returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), varSoftwareSubComponentID, varPurchaseOrderDetailID, varReferenceID, varCreatedByID, SQL_MyDataSet_ItemAttribute_Information, varTransactiondate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), true, SQL_MyTran);
                        //}
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch(Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public DataSet Search_CostCenter_Scheduling_GroupTCDDetail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
             short varSoftwareSubcomponentID,
              byte varOrganizationLanguageID,
              byte varLanguageID,
              int varModuleID,
              int varModuleReferenceID,
              bool varIncludeTCDDetail,
              int varGroupTCDID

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_costcenter_schedule_tcd_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeTCDDetail", varIncludeTCDDetail);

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

        public int Save_CostcenterDetail_Information
           (
                short varSoftwareSubComponentID,
               int varPurchaseOrderDetailID,
                int varReferenceID,
                short varSerialNo,
               DataSet SQL_MyDataSet_CostCenterDetail_Information,
               SqlTransaction SQL_MyTran,
                bool varInsertOnly)
        {
            int returnVal = 0;
            try
            {
                DataRow[] My_DataRow;

                My_DataRow = SQL_MyDataSet_CostCenterDetail_Information.Tables[0].Select("DetailSerialNo = " + varSerialNo);

                for (int j = 0; j < My_DataRow.Length; j++)
                {
                    if ((varInsertOnly == true) && (Convert.ToBoolean(My_DataRow[j]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_CTRL_common_costcenterdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varPurchaseOrderDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(My_DataRow[j]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", My_DataRow[j]["CostCenterID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DistributionAmount", Convert.ToDecimal(My_DataRow[j]["DistributionAmount"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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


        public int Save_SchedulingDetail_Information
          (short varSoftwareSubComponentID,
          int varPurchaseOrderDetailID,
          int varReferenceID,
          short varSerialNo,
          DataSet SQL_MyDataSet_SchedulingDetail_Information,
          SqlTransaction SQL_MyTran,
          bool varInsertOnly)
        {
            int returnVal = 0;
            try
            {
                DataRow[] My_DataRow;

                My_DataRow = SQL_MyDataSet_SchedulingDetail_Information.Tables[1].Select("DetailSerialNo = " + varSerialNo);

                for (int j = 0; j < My_DataRow.Length; j++)
                {
                    if ((varInsertOnly == true) && (Convert.ToBoolean(My_DataRow[j]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_Common_mscheduling";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varPurchaseOrderDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(My_DataRow[j]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", My_DataRow[j]["WarehouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", My_DataRow[j]["OrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(My_DataRow[j]["NetQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScheduleDate", Convert.ToDateTime(My_DataRow[j]["ScheduleDate"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Save_GroupTCDDetail_Information
          (short varSoftwareSubComponentID,
          int varPurchaseOrderDetailID,
          int varReferenceID,
          short varSerialNo,
          DataSet SQL_MyDataSet_GroupTCDDetail_Information,
          SqlTransaction SQL_MyTran,
          bool varInsertOnly)
        {
            int returnVal = 0;
            try
            {
                DataRow[] My_DataRow;

                My_DataRow = SQL_MyDataSet_GroupTCDDetail_Information.Tables[2].Select("DetailSerialNo = " + varSerialNo);

                for (int j = 0; j < My_DataRow.Length; j++)
                {
                    if ((varInsertOnly == true) && (Convert.ToBoolean(My_DataRow[j]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_common_grouptcddetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varPurchaseOrderDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(My_DataRow[j]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", My_DataRow[j]["TCDID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(My_DataRow[j]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(My_DataRow[j]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", My_DataRow[j]["SupplierID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", My_DataRow[j]["GeneralLedgerAccountID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SubLedgerAccountID", My_DataRow[j]["SubLedgerAccountID"]);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
        //public int Save_TCDInvoiceHeader_Information
        //    (
        //        System.Web.SessionState.HttpSessionState Session, 
        //        short varSoftwareSubComponentID,
        //        int varPurchaseOrderID,
        //         int varReferenceID,
        //        short varCreatedByID,
        //        DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        //        SqlTransaction SQL_MyTran
        //     )
        //{
        //    int returnVal = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows.Count; i++)
        //        {
        //            //$$$ Check case for insert 
        //            if ((Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"]) == 0))
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_common_tcddetail";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varPurchaseOrderID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDocumentLevel", Convert.ToBoolean(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["IsDocumentLevel"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["SerialNo"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["TCDID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["Percentage"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["Amount"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["SupplierID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsItemWise", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);

        //                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }

        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

        //            }
        //            if ((Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"]) != 0))
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_Update_FI_acc_common_tcddetail";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varPurchaseOrderID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDocumentLevel", Convert.ToBoolean(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["IsDocumentLevel"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["SerialNo"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["TCDID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["Percentage"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["Amount"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["SupplierID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);

        //                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }
        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    return returnVal;
        //}


        //public int Save_TCDInvoiceDetail_Information
        //   (
        //        System.Web.SessionState.HttpSessionState Session, 
        //        short varSoftwareSubComponentID,
        //       int varPurchaseOrderID,
        //       int varReferenceID,
        //       short varCreatedByID,
        //       string varSerialNo,
        //       DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
        //       SqlTransaction SQL_MyTran
        //    )
        //{
        //    int returnVal = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        if (SQL_MyDataSet_InvoiceTCDDetail_Information.Tables.Contains(varSerialNo) == true)
        //        {
        //            for (int i = 0; i < SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows.Count; i++)
        //            {
        //                //$$$ Check case for insert 
        //                if ((Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["CommonGroupTCDDetailID"]) == 0))
        //                {
        //                    SQL_MyCommand_DetailInformation = new SqlCommand();
        //                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_common_tcddetail";
        //                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varPurchaseOrderID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDocumentLevel", Convert.ToBoolean(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["IsDocumentLevel"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["SerialNo"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["TCDID"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["Percentage"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["Amount"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["SupplierID"]);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["GeneralLedgerAccountID"]);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsItemWise", 1);

        //                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                    {
        //                        SQL_MyCommand_DetailInformation.Connection.Open();
        //                    }
        //                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();

        //                }
        //                if ((Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["CommonGroupTCDDetailID"]) != 0))
        //                {
        //                    SQL_MyCommand_DetailInformation = new SqlCommand();
        //                    SQL_MyCommand_DetailInformation.CommandText = "usp_Update_FI_acc_common_tcddetail";
        //                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varPurchaseOrderID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDocumentLevel", Convert.ToBoolean(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["IsDocumentLevel"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["SerialNo"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["TCDID"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["Percentage"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["Amount"]));
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["SupplierID"]);
        //                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_InvoiceTCDDetail_Information.Tables[varSerialNo].Rows[i]["GeneralLedgerAccountID"]);

        //                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                    {
        //                        SQL_MyCommand_DetailInformation.Connection.Open();
        //                    }
        //                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //                }
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    return returnVal;
        //}


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
             (
                System.Web.SessionState.HttpSessionState Session,
                 int varCompanyID,
                 int varOrganizationUnitID,
                 int varWarehouseID,
                 int varPurchaseOrderID,
                 int varReferenceID,
                 int varPurchasingOrganizationID,
                 byte varStatusID,
                 string varTransactionnumber,
                 byte varOneTimeRegularID,
                 int varSupplierID,
                 string varSupplierName,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_tpurchaseorder_Quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierName", varSupplierName);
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

        public bool Check_MM_TPurchaseOrder(
            int varPurchaseOrderID,
            int varPurchaseOrderReferenceID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRefDocNo,
            int varItemID,
            int varUOMID,
            decimal varPurchaseOrderUnits,
            byte varSituationID
          )
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderReferenceID", varPurchaseOrderReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocNo", varRefDocNo);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseOrderUnits", varPurchaseOrderUnits);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);


                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_tpurchaseorder](@PurchaseOrderID, @PurchaseOrderReferenceID, @TransactionNumber, @TransactionDate, @RefDocSoftwaresubcomponentID, @RefDocID, @RefDocReferenceID, @RefDocNo, @ItemID, @UOMID, @PurchaseOrderUnits, @SituationID)";
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_tpurchaseorder](" + varPurchaseOrderID + "," + varPurchaseOrderReferenceID + ",'" + varTransactionnumber + "','" + varTransactionDate + "','" + varRefDocSoftwaresubcomponentID + "','" + varRefDocID + "','" + varRefDocReferenceID + "','" + varRefDocNo + "'," + varItemID + "," + varUOMID + "," + varPurchaseOrderUnits + "," + varSituationID + ")";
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

        //public DataSet Get_PP_MPricelist_Rate
        //   (
        //      int varItemID,
        //      int varPartyID,
        //      int varPriceListTypeID,
        //      int varQuantity,
        //      DateTime varTransactionDate
        //   )
        //{
        //    DataSet varReturnValue = null;
        //    int returnval = 0;
        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();

        //        SQL_MyCommand.CommandType = CommandType.Text;
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
        //        SQL_MyCommand.Parameters.AddWithValue("@PartyID", varPartyID);
        //        SQL_MyCommand.Parameters.AddWithValue("@Quantity", varQuantity);
        //        SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
        //        SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);

        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }
        //        SQL_MyCommand.CommandText = "select [dbo].[fn_get_PriceList_Rate_for_PurchaseandSale](@ItemID,@PartyID,@Quantity,@PriceListTypeID,@TransactionDate)";
        //        varReturnValue = SQL_MyCommand.ExecuteScalar();
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //        varReturnValue = null;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //        varReturnValue = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Dispose();
        //        }
        //    }
        //    return varReturnValue;
        //}





        public DataSet Get_PP_MPricelist_Rate
     (
              int varItemID,
              int varPartyID,
              int varPriceListTypeID,
              int varQuantity,
              DateTime varTransactionDate
     )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_get_PriceList_Rate_for_PurchaseandSale";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varPartyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Quantity", varQuantity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        public DataSet PurchaseOrder_Import(string varFileType, string varFilePath, int varLoginCompanyID, 
         int LoginOrganizationUnitID,int varLoginCurrencyID,int varSupplierID,int varLoginUserID,
         DateTime varTransactionDateDate,
       
        out string varMessage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {
                varMessage = "";
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);
                My_Excel_DataSet.Tables[0].Columns.Add(new DataColumn("RowNO"));

                if (My_Excel_DataSet.Tables[0].Rows.Count == 0)
                {
                    varMessage = "Please Fill Record in excel File.";
                }
                for (int i = 0; i <= My_Excel_DataSet.Tables[0].Rows.Count - 1; i++)
                {

                    My_Excel_DataSet.Tables[0].Rows[i]["RowNO"] = i;
                }
                    //}else
                    //if (My_Excel_DataSet.Tables[0].Rows.Count > 50)
                    //{
                    //    varMessage = "Cannot be uplod of more than 50 records.";
                    //}

                    if (varMessage == "")
                {
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_MM_tpurchaseorder_ImportData";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", LoginOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCurrencyID", varLoginCurrencyID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDateDate", varTransactionDateDate);
                   
                    SQL_MyDataAdapter.Fill(My_Return_DataSet);
                    varMessage = "";
                }

                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                varMessage = ex.Message;
                My_Return_DataSet = null;
                throw ex;
            }
        }

    }
}