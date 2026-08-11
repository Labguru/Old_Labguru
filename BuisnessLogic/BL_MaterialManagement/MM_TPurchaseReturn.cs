using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_TPurchaseReturn
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSuppliername,
                int varClassManagementID,
                string varContactPerson,
                byte varRoundTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varCarrierDetail,
                string varPackingDetail,
                int varSupplierDebitCreditNoteNumberingSystemID,
                string varSupplierDebitCreditNoteNumber,
                DateTime varSupplierDebitCreditNoteDate,
                decimal varSupplierDebitCreditNoteAmount,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varItemTCDAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDDiscountAmount,
                decimal varOtherTCDAmount,
                string varRemark,
                string varReversalRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
               out string varPurchaseReturnTransactionNumber,
               decimal GSTAmount
            )
        {

            int returnval = 0;
            int varPurchaseReturnID = 0;
            int varPurchaseReturnReferenceID = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, 0, 0, varReferenceEntryNo, varCarrierDetail, varPackingDetail, varRemark, varSuppliername, varContactPerson, varReversalRemark);
                    varReferenceEntryNo = arr[0].ToString();
                    varCarrierDetail = arr[1].ToString();
                    varPackingDetail = arr[2].ToString();
                    varRemark = arr[3].ToString();
                    varSuppliername = arr[4].ToString();
                    varContactPerson = arr[5].ToString();
                    //varReversalRemark = arr[6].ToString();                                        
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TPurchaseReturn";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", objLogin_Information.LoginPurchaseOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CarrierDetail", varCarrierDetail);
                SQL_MyCommand.Parameters.AddWithValue("@PackingDetail", varPackingDetail);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteNumberingSystemID", varSupplierDebitCreditNoteNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteNumber", varSupplierDebitCreditNoteNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteDate", varSupplierDebitCreditNoteDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteAmount", varSupplierDebitCreditNoteAmount);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", GSTAmount);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PurchaseReturnTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@PurchaseReturnTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@PurchaseReturnID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PurchaseReturnID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@PurchaseReturnReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PurchaseReturnReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varPurchaseReturnTransactionNumber = SQL_MyCommand.Parameters["@PurchaseReturnTransactionNumber"].Value.ToString();
                varPurchaseReturnID = Convert.ToInt32(SQL_MyCommand.Parameters["@PurchaseReturnID"].Value);
                varPurchaseReturnReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@PurchaseReturnReferenceID"].Value);


                if (SQL_MyDataSet_InvoiceTCDDetail_Information != null && returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varPurchaseReturnReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                //if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                //{
                //    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varPurchaseReturnReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varPurchaseReturnID, varPurchaseReturnReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varPurchaseReturnReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }
                }
                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, 1.ToString(), varClassManagementID, varPurchaseReturnID, varPurchaseReturnReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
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
                varPurchaseReturnTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varPurchaseReturnTransactionNumber = "";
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
                    int varPurchaseReturnID,
                    int varReferenceID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varReferenceEntryNo,
                    DateTime varEntryDate,
                    byte varOnetimeRegularID,
                    int varSupplierID,
                    int varSupplierBranchID,
                    string varSuppliername,
                    int varClassManagementID,
                    string varContactPerson,
                    byte varRoundTypeID,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    string varCarrierDetail,
                    string varPackingDetail,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varGroupTCDID,
                    int varOtherGroupTCDID,
                    decimal varAmount,
                    decimal varTCDAmount,
                    decimal varItemTCDAmount,
                    decimal varAdjustmentAmount,
                    decimal varSuspenseAmount,
                    decimal varTCDDiscountAmount,
                    decimal varItemTCDDiscountAmount,
                    decimal varOtherTCDAmount,
                    int varSupplierDebitCreditNoteNumberingSystemID,
                    DateTime varSupplierDebitCreditNoteDate,
                    decimal varSupplierDebitCreditNoteAmount,
                    string varRemark,
                    bool varAutomaticNumberingSystem,
                    bool varUpdateRefDocData,
                    bool varAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                    DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_AddressDetail_Information,
                    decimal GSTAmount
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varReferenceID);
                    }
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varReferenceID, varReferenceEntryNo, varCarrierDetail, varPackingDetail, varRemark, varSuppliername, varContactPerson);
                    varReferenceEntryNo = arr[0].ToString();
                    varCarrierDetail = arr[1].ToString();
                    varPackingDetail = arr[2].ToString();
                    varRemark = arr[3].ToString();
                    varSuppliername = arr[4].ToString();
                    varContactPerson = arr[5].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TPurchaseReturn";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CarrierDetail", varCarrierDetail);
                SQL_MyCommand.Parameters.AddWithValue("@PackingDetail", varPackingDetail);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteNumberingSystemID", varSupplierDebitCreditNoteNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteDate", varSupplierDebitCreditNoteDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteAmount", varSupplierDebitCreditNoteAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateRefDocData);
                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", GSTAmount);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();


                if (varGroupTCDID != 0 && SQL_MyDataSet_InvoiceTCDDetail_Information != null && returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varPurchaseReturnID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnval == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varClassManagementID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, 1.ToString(), varClassManagementID, varPurchaseReturnID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }

                if (returnval == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, varPurchaseReturnID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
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

        public int Delete
            (
                int varPurchaseReturnID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TPurchaseReturn";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varPurchaseReturnID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                byte varOnetimeRegularID,
                int varSupplierID,
                int varSupplierBranchID,
                string varSuppliername,
                byte varRoundTypeID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varCarrierDetail,
                string varPackingDetail,
                byte varCurrencyID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TPurchaseReturn";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", objLogin_Information.LoginPurchaseOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CarrierDetail", varCarrierDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PackingDetail", varPackingDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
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
                int varOrganizationUnitID,
                int varPurchaseReturnDetailID,
                int varReferenceID,
                int varPurchaseReturnID,
                bool varCalculateBalanceQuantity,
                byte varSituationID,
                int varOneTimeRegularID,
                int varSupplierID,
                string varSupplier,
                byte varCurrencyID,
                short varRefDocSoftwareSubcomponentID,
                string varFromRefDocNo,
                string varToRefDocNo,
                DateTime varFromRefDocDate,
                DateTime varToRefDocDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TPurchaseReturnDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnDetailID", varPurchaseReturnDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculateBalanceUnits", varCalculateBalanceQuantity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OneTimeRegularID", varOneTimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Supplier", varSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubcomponentID", varRefDocSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocNo", varFromRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocNo", varToRefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromRefDocDate", varFromRefDocDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToRefDocDate", varToRefDocDate);
                //if (varDataSet == null)
                //{
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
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
               int varPurchaseReturnID,
               int varReferenceID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection)
        {
            int returnval = 0;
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


                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_TPurchaseReturnDetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseReturnDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);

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
                            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseReturnDetailID"].ToString()) == 0)
                                    && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TPurchaseReturnDetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UomID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UomID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReturnUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitNoteUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitNoteUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutoAdjustedInvoiceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AutoAdjustedInvoiceAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitNoteAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitNoteAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeshelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeshelvesID"]));

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RevenueTypeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RevenueTypeAccountDefinationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeTCDID"]));

                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                            //$$$ Check case for update
                            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TPurchaseReturnDetail";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseReturnDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UomID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UomID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReturnUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReturnUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitNoteUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitNoteUnits"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutoAdjustedInvoiceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AutoAdjustedInvoiceAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitNoteAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitNoteAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeNo"]));

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeshelvesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarcodeshelvesID"]));

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RevenueTypeAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RevenueTypeAccountDefinationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTRate"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTAmount"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTSaleTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IGSTSaleTypeTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CGSTSaleTypeTCDID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SGSTSaleTypeTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SGSTSaleTypeTCDID"]));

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
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
         (
            System.Web.SessionState.HttpSessionState Session,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            int varPurchaseReturnID,
            byte varStatusID,
            string varTransactionnumber,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TPurchaseReturn_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", objLogin_Information.LoginPurchaseOrganizationID);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_MM_TPurchaseReturn(
            System.Web.SessionState.HttpSessionState Session,
            int varPurchasereturnID,
            int varReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varItemID,
            int varUOMID,
            decimal varPurchasePurchaseReturnUnits,
            byte varSituationID,
            out bool varValid,
            out byte varOutPutSituationID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();



            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_MM_tpurchasereturn";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@PurchasereturnID", varPurchasereturnID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseReturnUnits", varPurchasePurchaseReturnUnits);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt, 10));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value);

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

        public bool Check_MM_TPurchaseReturn_TotalPurchaseReturnQuantity(
                    int varReferenceDocumentID,
                    int varReferenceDocumentReferenceID,
                    string varTransactionNumber,
                    int varItemID,
                    decimal varPurchaseReturnUnits,
                    decimal varPurchaseReturnUnits_Old,
                    byte vartSituationID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand(); SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_Check_MM_TPurchaseReturn_units](" + varGoodReceiptID + "," + varGoodReceiptReferenceID + ",'" + varSalesReturnID + "'," + varItemID + "," + varReleaseSlipUnits + "," + varReleaseSlipUnits_Old + "," + vartSituationID + ")";
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_Check_MM_TPurchaseReturn_units](" + varReferenceDocumentID + "," + varReferenceDocumentReferenceID + "," + ",'" + varTransactionNumber + "'," + varItemID + "," + varPurchaseReturnUnits + "," + varPurchaseReturnUnits_Old + "," + vartSituationID + ")";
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



        public DataSet Search_Barcode_For_PurchaseReturn
             (
                short varRefDocTypeID,
                string varBarCode,
                int varOrganizationUnitID,
                int varSupplierID,
                int RefDocID,
                int RefDocReferenceID,
                int RefDocDetailID,
                string RefDocNo,
                int InvoiceCategoryID

            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemBarcode_For_PurchaseReturn";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocTypeID", varRefDocTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", RefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", RefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDetailID", RefDocDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNo", RefDocNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceCategoryID", InvoiceCategoryID);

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
    }
}
