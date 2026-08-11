using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace BL_MaterialManagement
{
    public class MM_TGoodsReceipt
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
               (
                    System.Web.SessionState.HttpSessionState Session,
                    short varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    byte varStatusID,
                    int varNumberingsystemID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varSupplierDocumentNumber,
                    DateTime varSupplierDocumentDate,
                    string varBillOfEntryNumber,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    string varReversalTransactionnumber,
                    DateTime varReversalTransactiondate,
                    byte varOnetimeRegularID,
                    int varSupplierID,
                    int varSupplierBranchID,
                    string varSuppliername,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varGroupTCDID,
                    int varOtherGroupTCDID,
                    decimal varAmount,
                    decimal varTCDAmount,
                    decimal varItemTCDAmount,
                    decimal varTCDDiscountAmount,
                    decimal varItemTCDDiscountAmount,
                    decimal varAdjustmentAmount,
                    decimal varSuspenseAmount,
                    decimal varOtherTCDAmount,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    string varRemark,
                    string varReversalRemark,
                    bool varAutomaticNumberingSystem,
                    bool varIsAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_LotNumbr_Detail_Information,
                    DataSet SQL_MyDataSet_StorageLocation_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                    DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                    bool varSupplierOrderInvoice,
                    int varNumberingSystemsoiID,
                    string varSupplierinvno,
                    byte varFormID,
                    DataSet SQL_MyDataSet_CostCenterDetail_Information,
                    out string varTransactionCode,
                    out int varGoodsReceiptID,
                    out int varGoodsReceiptReferenceID,
                    decimal varStockTaxAmt,
                    bool varIsRCMinvoice,
                    decimal varGSTAmount
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            string varSupplierDirectInvoiceTransactionNumber;
            int varSupplierDirectInvoiceID;
            int varSupplierDirectInvoiceReferenceID;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varBillOfEntryNumber, varReferenceEntryNumber, varSupplierDocumentNumber, varRemark);
                    varBillOfEntryNumber = arr[0].ToString();
                    varReferenceEntryNumber = arr[1].ToString();
                    varSupplierDocumentNumber = arr[2].ToString();
                    varRemark = arr[3].ToString();

                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_MM_TGoodsReceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDocumentNumber", varSupplierDocumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDocumentDate", varSupplierDocumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BillOfEntryNumber", varBillOfEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@GenerateSupplierOrderInvoice", varSupplierOrderInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemsoiID", varNumberingSystemsoiID);
                SQL_MyCommand.Parameters.AddWithValue("@Supplierinvno", varSupplierinvno);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID); //AdDeD bY vIvEk
                SQL_MyCommand.Parameters.AddWithValue("@StockTaxAmt", varStockTaxAmt);
                SQL_MyCommand.Parameters.AddWithValue("@IsRCMinvoice", varIsRCMinvoice);
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@GoodsReceiptID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@GoodsReceiptID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@GoodsReceiptReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@GoodsReceiptReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                varTransactionCode = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
                varGoodsReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@GoodsReceiptID"].Value);
                varGoodsReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@GoodsReceiptReferenceID"].Value);

                if (varSupplierOrderInvoice == true)//Added by Sudhir for Supplier Invoice Order 
                {
                    varSupplierDirectInvoiceTransactionNumber = SQL_MyCommand.Parameters["@SupplierOrderInvoiceTransactionNumber"].Value.ToString();
                    varSupplierDirectInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Value);
                    varSupplierDirectInvoiceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierOrderInvoiceReferenceID"].Value);
                }
                else
                {
                    varSupplierDirectInvoiceTransactionNumber = "";
                    varSupplierDirectInvoiceID = 0;
                    varSupplierDirectInvoiceReferenceID = 0;
                }
                if (returnval == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, varGoodsReceiptID, varGoodsReceiptReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varGoodsReceiptID, varGoodsReceiptReferenceID, varOrganizationUnitID, 0, varStatusID, varTransactiondate, varSupplierDirectInvoiceTransactionNumber, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LotNumbr_Detail_Information, SQL_MyDataSet_StorageLocation_Information, SQL_MyTran, SQL_MyCommand.Connection, varSupplierOrderInvoice, SQL_MyDataSet_CostCenterDetail_Information);
                }
                if (returnval == 0)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varGoodsReceiptID, varGoodsReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varGoodsReceiptID, varGoodsReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnval == 0 && varIsAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varGoodsReceiptID, varGoodsReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varSupplierOrderInvoice == true)
                {
                    if (returnval == 0)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (varOtherGroupTCDID != 0 && returnval == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                    {
                        returnval = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnval == 0 && varIsAuthorize == true && varSupplierOrderInvoice == true)//Added by Sudhir for Supplier Invoice Order when Authorize Save
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierDirectInvoiceID, varSupplierDirectInvoiceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varGoodsReceiptID = 0;
                varGoodsReceiptReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTransactionCode = "";
                varGoodsReceiptID = 0;
                varGoodsReceiptReferenceID = 0;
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
                    short varSoftwareSubComponentID,
                    int varOrganizationUnitID,
                    byte varStatusID,
                    int varGoodsReceiptID,
                    int varReferenceID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varSupplierDocumentNumber,
                    DateTime varSupplierDocumentDate,
                    string varBillOfEntryNumber,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    byte varOnetimeRegularID,
                    int varSupplierID,
                    int varSupplierBranchID,
                    string varSuppliername,
                    byte varCurrencyID,
                    decimal varExchangeRate,
                    int varGroupTCDID,
                    int varOtherGroupTCDID,
                    decimal varAmount,
                    decimal varTCDAmount,
                    decimal varItemTCDAmount,
                    decimal varTCDDiscountAmount,
                    decimal varItemTCDDiscountAmount,
                    decimal varAdjustmentAmount,
                    decimal varSuspenseAmount,
                    decimal varOtherTCDAmount,
                    short varRefDocSoftwareSubComponentID,
                    int varRefDocID,
                    int varRefDocReferenceID,
                    string varRemark,
                    bool varGenerateSupplierOrderInvoice,
                    string varSupplierinvno,
                    int varNumberingSystemsoi,
                    int varSupplierOrderInvoiceID,
                    int varSoiReferenceID,
                    bool varAutomaticNumberingSystem,
                    bool varUpdateRefDocData,
                    bool varIsAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_LotNumbr_Detail_Information,
                    DataSet SQL_MyDataSet_StorageLocation_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                    DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                    byte varFormID,
                    DataSet SQL_MyDataSet_CostCenterDetail_Information,
                    decimal varStockTaxAmt,
                    bool varIsRCMinvoice,
                     decimal varGSTAmount
                )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //int varSupplierDirectInvoiceID;
            //int varSoiReferenceID;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();

                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, varBillOfEntryNumber, varReferenceEntryNumber, varSupplierDocumentNumber, varRemark);
                    varBillOfEntryNumber = arr[0].ToString();
                    varReferenceEntryNumber = arr[1].ToString();
                    varSupplierDocumentNumber = arr[2].ToString();
                    varRemark = arr[3].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_mm_tgoodsreceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDocumentNumber", varSupplierDocumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierDocumentDate", varSupplierDocumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@BillOfEntryNumber", varBillOfEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBranchID", varSupplierBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierName", varSuppliername);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateRefDocData);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierInvoiceNo", varSupplierinvno);
                SQL_MyCommand.Parameters.AddWithValue("@GenerateSupplierOrderInvoice", varGenerateSupplierOrderInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemsoi", varNumberingSystemsoi);
                SQL_MyCommand.Parameters.AddWithValue("@FormID", varFormID); //AdDeD bY vIvEk



                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyCommand.Parameters.AddWithValue("@SoiReferenceID", varSoiReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StockTaxAmt", varStockTaxAmt);
                SQL_MyCommand.Parameters.AddWithValue("@IsRCMinvoice", varIsRCMinvoice);

                //SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Direction = ParameterDirection.InputOutput;

                //SQL_MyCommand.Parameters.Add(new SqlParameter("@SoiReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SoiReferenceID"].Direction = ParameterDirection.InputOutput;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceTransactionNumber", SqlDbType.VarChar, 50));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierOrderInvoiceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierOrderInvoiceReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@GSTAmount", varGSTAmount);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //if (varSupplierOrderInvoice == true)//Added by Sudhir for Supplier Invoice Order
                //{
                //   varSupplierDirectInvoiceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierOrderInvoiceID"].Value);
                //   varSoiReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@SoiReferenceID"].Value);
                //}
                //else
                //{
                //    varSupplierDirectInvoiceID = 0;
                //    varSoiReferenceID = 0;
                //}
                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    returnVal = BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, varGoodsReceiptID, varReferenceID, 0, varAmount, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, "-1".ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, varOrganizationUnitID, 0, varStatusID, varTransactiondate, "", varSupplierOrderInvoiceID, varSoiReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LotNumbr_Detail_Information, SQL_MyDataSet_StorageLocation_Information, SQL_MyTran, SQL_MyCommand.Connection, varGenerateSupplierOrderInvoice, SQL_MyDataSet_CostCenterDetail_Information);
                }

                if (returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varOtherGroupTCDID == 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), SQL_MyCommand, SQL_MyTran);
                }
                if (returnVal == 0 && varIsAuthorize == true)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varGoodsReceiptID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varGenerateSupplierOrderInvoice == true)
                {
                    if (returnVal == 0)
                    {
                        returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSoiReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                    if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                    {
                        returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New((short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSoiReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnVal == 0 && varIsAuthorize == true && varGenerateSupplierOrderInvoice == true)//Added by Sudhir for Supplier Invoice Order when Authorize Save
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, varSupplierOrderInvoiceID, varSoiReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            (int varGoodsReceiptID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_mm_tgoodsreceipt";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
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
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varGoodsReceiptID,
                int varReferenceID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varSupplierDocumentNumber,
                DateTime varSupplierDocumentDate,
                string varBillOfEntryNumber,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionnumber,
                DateTime varReversalTransactiondate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSupplier,
                string varRefDocReferenceEntryNumber,
                string varRemark,
                string varReversalRemark,
                byte varFormID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_tgoodsreceipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDocumentNumber", varSupplierDocumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDocumentDate", varSupplierDocumentDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BillOfEntryNumber", varBillOfEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionnumber", varReversalTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactiondate", varReversalTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Supplier", varSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceEntryNumber", varRefDocReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalRemark", varReversalRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormID", varFormID); //AdDeD bY vIvEk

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
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varGoodsReceiptDetailID,
                int varGoodsReceiptID,
                int varReferenceID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TGoodsReceiptdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptDetailID", varGoodsReceiptDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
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
                short varSoftwareSubComponentID,
                int varGoodsReceiptID,
                int varReferenceID,
                int varOrganizationUnitID,
                int varWareHouseID,
                byte varStatusID,
                DateTime varTransactionDate,
                string varSupplierDirectInvoiceTransactionNumber,
                int varSupplierDirectInvoiceID,
                int varSupplierDirectInvoiceReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LotNumbr_Detail_Information,
                DataSet SQL_MyDataSet_StorageLocation_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                bool varGenerateSupplierOrderInvoice,
                DataSet SQL_MyDataSet_CostCenterDetail_Information
                )
        {
            int returnVal = 0;
            int varSerialNo = 1;
            int varGoodsReceiptDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_mm_tgoodsreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();


                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_mm_tgoodsreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptedStorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptedStorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectedStorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectedStorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectionReasonUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MfgDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MfgDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MfgDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceTransactionNumber", varSupplierDirectInvoiceTransactionNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierDirectInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceReferenceID", varSupplierDirectInvoiceReferenceID);

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTaxAmt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTaxAmount"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@GoodsReceiptDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@GoodsReceiptDetailID"].Direction = ParameterDirection.Output;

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

                        varGoodsReceiptDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@GoodsReceiptDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, varGoodsReceiptID, varReferenceID, varGoodsReceiptDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
                        }
                    }
                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_mm_tgoodsreceiptdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GoodsReceiptDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptedStorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptedStorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectedUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectedUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectedStorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectedStorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RejectionReasonUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RejectionReasonUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MfgDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MfgDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MfgDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GenerateSupplierOrderInvoice", varGenerateSupplierOrderInvoice);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierDirectInvoiceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoiReferenceID", varSupplierDirectInvoiceReferenceID);

                        if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTaxAmt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTaxAmount"]));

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

                        varGoodsReceiptDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GoodsReceiptDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, varGoodsReceiptID, varReferenceID, varGoodsReceiptDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyConnection);
                        }

                    }
                    varSerialNo++;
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
               int varGoodsReceiptID,
               byte varStatusID,
               string varTransactionnumber,
               byte varGetInformationForID,
               byte varSituationID,
               int varSupplierID,
               int varPOID,
               int varPORefID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tgoodsreceipt_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetInformationForID", varGetInformationForID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@POID", varPOID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PORefID", varPORefID);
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
        public byte Check_MM_TGoodsReceipt(
            int varGoodsReceiptID,
            int varGoodsReceiptReferenceID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            int varItemID,
            int varUOMID,
            decimal varGoodsReceiptUnits,
            byte varSituationID
          )
        {
            byte varRetValue;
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_tgoodsreceipt](" + varGoodsReceiptID + "," + varGoodsReceiptReferenceID + "," + varRefDocSoftwaresubcomponentID + "," + varRefDocID + "," + varRefDocReferenceID + "," + varRefDocDetailID + "," + varItemID + "," + varUOMID + "," + varGoodsReceiptUnits + "," + varSituationID + ")";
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

        //public DataSet Search_LotNumberDetail_Information
        //(
        //   short varSoftwareSubcomponentID,
        //   byte varOrganizationLanguageID,
        //   byte varLanguageID,
        //   short varLoginUserID,
        //   int varItemID,
        //   short varModuleSoftwareSubComponentID, 
        //   int varModuleID,
        //   int varModuleDetailID,
        //   int varModuleReferenceID

        //    )
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_lotnumber";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return returnDataSet;
        //}

        //public int Save_LotNumberDetail_Information
        //  (short varSoftwareSubComponentID,
        //      int varModuleID,
        //      int varGoodReceiptDetailID,
        //      int varReferenceID,
        //      int varItemID,
        //      short varBatchLevelID,
        //      int varNumberingsystemID,
        //      DateTime varTransactionDate,
        //      short varCreatedByID,
        //      short varSerialNo,
        //      DataSet SQL_MyDataSet_Detail_Information,
        //      bool varInsertMode,
        //      SqlTransaction SQL_MyTran
        //  )
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        DataRow[] My_DataRow;
        //        if (varInsertMode == true)
        //        {
        //            My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ModuleID= 0 and ModuleSerialNo = " + varSerialNo);
        //        }
        //        else
        //        {
        //            My_DataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("ModuleDetailID=" + varGoodReceiptDetailID);
        //        }               


        //        for (int i = 0; i < My_DataRow.Length; i++)
        //        {   //$$$ Check case for delete 
        //            if ((Convert.ToInt32(My_DataRow[i]["ModuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == true))
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Common_lotnumber";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", Convert.ToInt32(My_DataRow[i]["ModuleDetailID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(My_DataRow[i]["ModuleReferenceID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(My_DataRow[i]["ItemID"]));

        //                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }

        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //                //}
        //            }
        //            //$$$ Check case for insert 
        //            if ((Convert.ToBoolean(My_DataRow[i]["Delete"]) == false))// && My_DataRow[i]["ModuleID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //            {
        //                SQL_MyCommand_DetailInformation = new SqlCommand();
        //                SQL_MyCommand_DetailInformation.CommandText = "usp_save_Common_lotnumber";
        //                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StatusID", BL_Common.Common.Enum_Common_Status.Fresh);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberID", My_DataRow[i]["LotNumberID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);                        
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumber", My_DataRow[i]["LotNumber"]);                        
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNumberingSystemID", My_DataRow[i]["ItemNumberingSystemID"]);                        
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BatchLevelID", varBatchLevelID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", objLogin_Information.LoginOrganizationID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", objLogin_Information.LoginWarehouseID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", 0);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID",0);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID",0);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotQuantity", Convert.ToDecimal(My_DataRow[i]["LotQuantity"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OriginSoftwaresubcomponentID", varSoftwareSubComponentID);                         
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varGoodReceiptDetailID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(My_DataRow[i]["SupplierID"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierLotNumber", My_DataRow[i]["SupplierLotNumber"].ToString());
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OriginCountryID", My_DataRow[i]["OriginCountryID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptRejectID",My_DataRow[i]["AcceptRejectID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductionDate",My_DataRow[i]["ProductionDate"]); 
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SelfLifeExpiryDate",My_DataRow[i]["SelfLifeExpiryDate"]); 
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NextInspectionDate",My_DataRow[i]["NextInspectionDate"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsSplit", Convert.ToBoolean(My_DataRow[i]["IsSplit"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMerge", Convert.ToBoolean(My_DataRow[i]["IsMerge"]));
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentLotNumberID", My_DataRow[i]["ParentLotNumberID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentLotNumberReferenceID", My_DataRow[i]["ParentLotNumberReferenceID"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutomaticNumberingSystem", Convert.ToBoolean(My_DataRow[i]["AutomaticNumberingSystem"]));        
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", My_DataRow[i]["Remark"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", My_DataRow[i]["Remark1"]);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionDate", varTransactionDate);                        
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
        //                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

        //                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@OutPutLotNumber", SqlDbType.NVarChar,20));
        //                SQL_MyCommand_DetailInformation.Parameters["@OutPutLotNumber"].Direction = ParameterDirection.Output;

        //                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_DetailInformation.Connection.Open();
        //                }

        //                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //            }

        //            // Insert  and update operation are purformed in save procedure so no need to call update........
        //            //$$$ Check case for update
        //            //if ((Convert.ToInt32(My_DataRow[i]["ModuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Edit"]) == true))
        //            //{
        //            //    SQL_MyCommand_DetailInformation = new SqlCommand();
        //            //    SQL_MyCommand_DetailInformation.CommandText = "usp_update_Common_lotnumber";
        //            //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
        //            //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varGoodReceiptDetailID);
        //            //    //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberID", Convert.ToInt32(My_DataRow[i]["LotNumberID"]));
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StatusID", Convert.ToInt16(My_DataRow[i]["StatusID"]));
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumber", My_DataRow[i]["LotNumber"]);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BatchLevelID", varBatchLevelID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotQuantity", Convert.ToDecimal(My_DataRow[i]["LotQuantity"]));
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OriginSoftwaresubcomponentID", varSoftwareSubComponentID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varGoodReceiptDetailID);

        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductionDate", My_DataRow[i]["ProductionDate"]);
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SelfLifeExpiryDate", My_DataRow[i]["SelfLifeExpiryDate"]);
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NextInspectionDate", My_DataRow[i]["NextInspectionDate"]);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierID", My_DataRow[i]["SupplierID"]);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierLotNumber", My_DataRow[i]["SupplierLotNumber"].ToString());
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierLotNumber1", My_DataRow[i]["SupplierLotNumber1"].ToString());
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OriginCountryID", My_DataRow[i]["OriginCountryID"]);
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", My_DataRow[i]["Remark"]);
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", My_DataRow[i]["Remark1"]);
        //            //  //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
        //            //   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
        //            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

        //            //    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //            //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
        //            //    {
        //            //        SQL_MyCommand_DetailInformation.Connection.Open();
        //            //    }
        //            //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
        //            //}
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

        //public DataSet Search_LotNumber_Information
        //(
        //   short varSoftwareSubcomponentID,
        //   int varReferenceID,
        //   byte varStatusID,
        //   string varLotNumber,
        //   int varExcludeLotNumberID,
        //   int varExcludeLotNumberReferenceID,
        //   string varExcludeLotNumber
        //    )
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_lotnumber_quicksearch";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumber", varLotNumber);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberID", varExcludeLotNumberID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberReferenceID", varExcludeLotNumberReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeLotNumber", varExcludeLotNumber);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return returnDataSet;
        //}


        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
        //     (short varSoftwareSubComponentID,
        //         byte varOrganizationLanguageID,
        //         byte varLoginLanguageID,
        //         int varCompanyID,
        //         int varOrganizationUnitID,
        //         int varWarehouseID,
        //         byte varLoginRoleTypeID,
        //         short varLoginUserID,
        //         int varGoodsReceiptID,
        //         int varReferenceID,
        //         byte varStatusID,
        //         string varTransactionnumber,
        //         byte varSituationID,
        //         out SqlDataAdapter returnDataAdapter,
        //         out DataSet returnDataSet
        //     )
        //{
        //    returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tgoodsreceipt_quicksearch";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQTypeID", varRFQTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

        //        returnDataAdapter = SQL_MyDataAdapter;
        //        SQL_MyDataAdapter.Fill(returnDataSet);

        //        if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        else
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //        returnDataAdapter = null;
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //}

        public DataSet MM_TCommonValidation_Search
                    (
                   short SoftwareSubComponentID,
                   int varGoodsReceiptID,
                   int varReferenceID,
                   int varSituationID
                   )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TCommonValidation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", SoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleId", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return returnDataSet;
                }
                else
                {
                    return returnDataSet;
                }
            }
            catch
            {
                return returnDataSet;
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


    }

}