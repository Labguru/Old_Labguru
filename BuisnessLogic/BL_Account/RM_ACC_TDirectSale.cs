using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    public class RM_ACC_TDirectSale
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
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varAddressID,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                DateTime varPaymentDueDate,
                bool varAllowCompleteCredit,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Receipt,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                out string varDirectSaleTransactionNumber
                )
        {
            int returnVal = 0;
            int varDirectSaleID = 0;
            int varDirectSaleReferenceID = 0;

            short varSoftwareSubComponentID;
            //if (varOrganizationUnitID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale);
            //}
            //else if (varWarehouseID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale);
            //}
            //else
            //{
            varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
            //}

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomerName);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerName = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_RM_ACC_TDirectSale";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CommissionSalesPersonEmployeeID", varCommissionSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleReturnReferenceID", varDirectSaleReturnReferenceID);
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
                SQL_MyCommand.Parameters.AddWithValue("@AllowCompleteCredit", varAllowCompleteCredit);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@DirectSaleTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@DirectSaleTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@DirectSaleID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DirectSaleID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DirectSaleReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DirectSaleReferenceID"].Direction = ParameterDirection.Output;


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
                varDirectSaleTransactionNumber = SQL_MyCommand.Parameters["@DirectSaleTransactionNumber"].Value.ToString();
                varDirectSaleID = Convert.ToInt32(SQL_MyCommand.Parameters["@DirectSaleID"].Value);
                varDirectSaleReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@DirectSaleReferenceID"].Value);

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, varSoftwareSubComponentID, 0, varDirectSaleID, varDirectSaleReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varAddressID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, varSoftwareSubComponentID, 1.ToString(), varAddressID, varDirectSaleID, varDirectSaleReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varGroupTCDID != 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Receipt(Session, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, SQL_MyDataSet_Detail_Information_Receipt, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varDirectSaleID, varDirectSaleReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varDirectSaleTransactionNumber = "";
                varDirectSaleID = 0;
                varDirectSaleReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                varDirectSaleTransactionNumber = "";
                varDirectSaleID = 0;
                varDirectSaleReferenceID = 0;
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

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varDirectSaleID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varSalesTypeID,
                byte varCurrencyID,
                decimal varExchangeRate,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                int varAddressID,
                string varContactPerson,
                string varContactNumber,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                decimal varAmount,
                decimal varTCDAmount,
                decimal varTCDDiscountAmount,
                decimal varItemTCDAmount,
                decimal varItemTCDDiscountAmount,
                decimal varAdjustmentAmount,
                decimal varSuspenseAmount,
                decimal varOtherTCDAmount,
                DateTime varPaymentDueDate,
                bool varAllowCompleteCredit,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                decimal varPenaltyAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Receipt,
                DataSet SQL_MyDataSet_InvoiceTCDDetail_Information,
                DataSet SQL_MyDataSet_InvoiceOtherTCDDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_AddressDetail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            short varSoftwareSubComponentID;
            //if (varOrganizationUnitID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale);
            //}
            //else if (varWarehouseID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale);
            //}
            //else
            //{
            varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
            //}

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();

                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varDirectSaleID, varReferenceID,
                        varReferenceEntryNumber,
                        varRemark,
                        varCustomerName);

                    varReferenceEntryNumber = arr[0].ToString();
                    varRemark = arr[1].ToString();
                    varCustomerName = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_RM_ACC_TDirectSale";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CommissionSalesPersonEmployeeID", varCommissionSalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyCommand.Parameters.AddWithValue("@DirectSaleReturnReferenceID", varDirectSaleReturnReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDDiscountAmount", varTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDAmount", varItemTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTCDDiscountAmount", varItemTCDDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustmentAmount", varAdjustmentAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SuspenseAmount", varSuspenseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTCDAmount", varOtherTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentDueDate", varPaymentDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@AllowCompleteCredit", varAllowCompleteCredit);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltySalesPersonEmployeeID", varPenaltySalesPersonEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@PenaltyAmount", varPenaltyAmount);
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
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session, varSoftwareSubComponentID, 0, varDirectSaleID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0 && SQL_MyDataSet_AddressDetail_Information != null)
                {
                    if (returnVal == 0 && varOnetimeRegularID == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time && varAddressID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassInformation_Address(Session, varSoftwareSubComponentID, 1.ToString(), varAddressID, varDirectSaleID, varReferenceID, SQL_MyDataSet_AddressDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                {
                    BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, 0, 0, false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 0.ToString(), SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (varGroupTCDID != 0 && returnVal == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varGroupTCDID == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), SQL_MyCommand, SQL_MyTran);//sudhir , SQL_MyCommand.Connection
                }

                if (varOtherGroupTCDID != 0 && returnVal == 0 && SQL_MyDataSet_InvoiceOtherTCDDetail_Information != null)
                {
                    returnVal = BL_General.Common_TCD_Detail.Save_InvoiceLevel_TCD_Information_New(varSoftwareSubComponentID, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), 0, false, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales), SQL_MyDataSet_InvoiceOtherTCDDetail_Information, SQL_MyCommand, SQL_MyTran, SQL_MyCommand.Connection);
                }
                else if (varOtherGroupTCDID == 0)
                {
                    returnVal = BL_General.Common_TCD_Detail.Remove_InvoiceLevel_TCD_Information(varSoftwareSubComponentID, varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER), SQL_MyCommand, SQL_MyTran);//sudhir , SQL_MyCommand.Connection
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Receipt(Session, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, SQL_MyDataSet_Detail_Information_Receipt, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varDirectSaleID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                short varSoftwareSubComponentID,
                int varDirectSaleID,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStatusID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                string varReversalTransactionNumber,
                DateTime varReversalTransactionDate,
                int varSalesTypeID,
                byte varCurrencyID,
                int varGroupTCDID,
                int varOtherGroupTCDID,
                byte varRoundTypeID,
                byte varOnetimeRegularID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCustomerName,
                string varContactPerson,
                string varContactNumber,
                int varSalesPersonEmployeeID,
                int varCommissionSalesPersonEmployeeID,
                int varDirectSaleReturnID,
                int varDirectSaleReturnReferenceID,
                byte varPenaltyTypeID,
                int varPenaltySalesPersonEmployeeID,
                string varRemark,
                string varReversalRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            //  short varSoftwareSubComponentID;
            //if (varOrganizationUnitID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale);
            //}
            //else if (varWarehouseID != 0)
            //{
            //    varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TDirectSale);
            //}
            //else
            //{
            // varSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
            //}

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                returnDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TDirectSale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionNumber", varReversalTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalTransactionDate", varReversalTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherGroupTCDID", varOtherGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerName", varCustomerName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CommissionSalesPersonEmployeeID", varCommissionSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnReferenceID", varDirectSaleReturnReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltySalesPersonEmployeeID", varPenaltySalesPersonEmployeeID);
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


        public DataSet Search_Detail_Information
            (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varDirectSaleDetailID,
            int varReferenceID,
            int varDirectSaleID,
            int varDirectSaleReturnID,
            int varDirectSaleReturnReferenceID,
            bool varCalculateBalanceQuantity,
            byte varSituationID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TDirectSaledetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleDetailID", varDirectSaleDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnReferenceID", varDirectSaleReturnReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculateBalanceQuantity", varCalculateBalanceQuantity);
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
                int varDirectSaleID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            string varRemark = "";
            string varRemark1 = "";
            string varItem = "", varItem1 = "";
            //int varDirectSaleDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                    varItem = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"].ToString();
                    varItem1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                        varItem = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"].ToString();
                        varItem1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"].ToString();
                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_RM_ACC_TDirectSaledetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_RM_ACC_TDirectSaledetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleReturnDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleReturnReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleReturnReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseInvoiceNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseInvoiceNo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", varItem);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", varItem);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UomID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UomID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FreeUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FreeUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PenaltyAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PenaltyAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdhocRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdhocRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompareRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompareRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateInLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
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
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_RM_ACC_TDirectSaledetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DirectSaleDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseInvoiceNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseInvoiceNo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", varItem);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", varItem);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UomID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UomID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FreeUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FreeUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemTCDDiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTCDDiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SuspenseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SuspenseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PenaltyAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PenaltyAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdhocRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdhocRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompareRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompareRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Cost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Cost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnitsRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnitsRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseUOMUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseUOMUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateInLocal", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetSaleRateInLocal"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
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

        public DataSet Search_Detail_Information_Receipt
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varDirectSaleReceiptID,
                int varReferenceID,
                int varDirectSaleID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_acc_tdirectsale_receipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReceiptID", varDirectSaleReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);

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

        public int Save_Detail_Information_Receipt
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varDirectSaleID,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information_Receipt,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
        {
            int returnVal = 0;
            string varInstrumentNumber = "";
            string varInstrumentNumber1 = "";
            string varCardBankName = "";
            string varCardBankName1 = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows.Count; i++)
                {
                    varInstrumentNumber = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentNumber"].ToString();
                    varInstrumentNumber1 = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentNumber1"].ToString();

                    varCardBankName = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CardBankName"].ToString();
                    varCardBankName1 = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CardBankName1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varInstrumentNumber = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentNumber1"].ToString();
                        varInstrumentNumber1 = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentNumber"].ToString();

                        varCardBankName = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CardBankName1"].ToString();
                        varCardBankName1 = SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CardBankName"].ToString();
                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["DirectSaleReceiptID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_RM_acc_tdirectsale_receipt";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleReceiptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["DirectSaleReceiptID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["DirectSaleReceiptID"].ToString()) == 0))
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_RM_acc_tdirectsale_receipt";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptPaymentModeID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ReceiptPaymentModeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptPaymentTypeID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ReceiptPaymentTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankDetailID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["BankDetailID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CashDetailID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CashDetailID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["Amount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber1", varInstrumentNumber1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CardBankName", varCardBankName);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CardBankName1", varCardBankName1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryMonthID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ExpiryMonthID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryYear", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ExpiryYear"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["DirectSaleReceiptID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_RM_acc_tdirectsale_receipt";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DirectSaleReceiptID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["DirectSaleReceiptID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptPaymentModeID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ReceiptPaymentModeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptPaymentTypeID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ReceiptPaymentTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankDetailID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["BankDetailID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CashDetailID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["CashDetailID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["Amount"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber1", varInstrumentNumber1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["InstrumentDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CardBankName", varCardBankName);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CardBankName1", varCardBankName1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryMonthID", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ExpiryMonthID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryYear", SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["ExpiryYear"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetSaleRateExcludingOtherGroupTCD", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Receipt.Tables[0].Rows[i]["NetSaleRateExcludingOtherGroupTCD"]));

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
                    short varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varDirectSaleID,
                    int varReferenceID,
                    byte varStatusID,
                    string varTransactionnumber,
                    byte varSituationID,
                    int varGroupSupplierID,
                    int varCalanderID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RM_ACC_TDirectSale_quicksearch";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupSupplierID", varGroupSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalanderID);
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

        public byte Check_RM_Acc_TDirectSale
          (int varDirectSaleID,
            int varDirectSaleReferenceID,
            int varDirectSaleReturnID,
            int varDirectSaleReturnReferenceID,
            int varDirectSaleReturnDetailID,
            int varItemID,
            int varUOMID,
            decimal varDirectSaleUnits,
            int varSituationID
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
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_RM_acc_tdirectsale] (" + varDirectSaleID + "," + varDirectSaleReferenceID + "," + varDirectSaleReturnID + "," + varDirectSaleReturnReferenceID + "," + varDirectSaleReturnDetailID + "," + varItemID + "," + varUOMID + "," + varDirectSaleUnits + "," + varSituationID + ")";
                return Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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
