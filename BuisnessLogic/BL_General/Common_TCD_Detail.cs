using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Collections;

namespace BL_General
{
    public class Common_TCD_Detail
    {
        SqlDataAdapter SQL_MyDataAdapter;

        public static int Save_InvoiceLevel_TCD_Information
            (
                short varSoftwareSubComponentID,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                byte varTCDTypeID,
                byte varTCDLevelID,
                short varSerialNo,
                bool varFromAmend,
                byte varCurrencyID,
                decimal varExchangeRate,
                DataSet Common_TCD_Detail,
                SqlCommand SQL_MyCommand,
                SqlTransaction SQL_MyTran,
                int varAccountDefinationUsageTypeID
            )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < Common_TCD_Detail.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) == 0 || varFromAmend == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        //  SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);

                        //Output Parameter

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0 && varFromAmend == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        //////SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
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

        public static int Remove_InvoiceLevel_TCD_Information
            (
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                byte varTCDTypeID,
                SqlCommand SQL_MyCommand,
                SqlTransaction SQL_MyTran
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                //SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_common_tcddetail";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);

                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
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
            return returnval;
        }
        public DataSet Search
           (
                System.Web.SessionState.HttpSessionState Session,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varGroupTCDID,
                DateTime varTransactionDate,
                byte varTCDLevelID,
                byte varTCDTypeID,
                byte varSituationID)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_common_tcddetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet
           (
               DataSet Common_TCD_Detail,
               RadGrid grdInvoiceTCD,
               out DataSet Sql_MyDataSet
           )
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = Common_TCD_Detail;
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if (Common_TCD_Detail.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]) == Convert.ToInt32((grdInvoiceTCD.Items[i]["TCDID"].Controls[0] as RadNumericTextBox).Text))
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percentage"] = (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as RadNumericTextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as RadNumericTextBox).Text;
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as RadNumericTextBox).Text;
                                }
                                else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as RadNumericTextBox).Text;
                                }

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"] = (grdInvoiceTCD.Items[i]["CommonGroupTCDDetailID"].Controls[0] as RadNumericTextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"] = Convert.ToInt32((grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text);
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierCode"] = (grdInvoiceTCD.Items[i]["SupplierCode"].Controls[0] as TextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Supplier"] = (grdInvoiceTCD.Items[i]["Supplier"].Controls[0] as TextBox).Text;
                            }
                        }
                    }
                }
                SQL_MyDataSet_Detail_Information.Tables[0].AcceptChanges();
                Sql_MyDataSet = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                Sql_MyDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet
        //    (
        //        DataSet Common_TCD_Detail,
        //        RadGrid grdInvoiceTCD,
        //        out DataSet Sql_MyDataSet
        //    )
        //{
        //    try
        //    {
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        SQL_MyDataSet_Detail_Information = Common_TCD_Detail;
        //        for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
        //        {
        //            if (grdInvoiceTCD.Items[i].IsInEditMode == true)
        //            {
        //                if (Common_TCD_Detail.Tables[0].Rows.Count > 0)
        //                {
        //                    if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]) == Convert.ToInt32((grdInvoiceTCD.Items[i]["TCDID"].Controls[0] as RadNumericTextBox).Text))
        //                    {
        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percentage"] = (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as RadNumericTextBox).Text;
        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as RadNumericTextBox).Text;
        //                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
        //                        {
        //                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as RadNumericTextBox).Text;
        //                        }
        //                        else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
        //                        {
        //                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as RadNumericTextBox).Text;
        //                        }

        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"] = (grdInvoiceTCD.Items[i]["CommonGroupTCDDetailID"].Controls[0] as RadNumericTextBox).Text;
        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"] = Convert.ToInt32((grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text);
        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierCode"] = (grdInvoiceTCD.Items[i]["SupplierCode"].Controls[0] as TextBox).Text;
        //                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Supplier"] = (grdInvoiceTCD.Items[i]["Supplier"].Controls[0] as TextBox).Text;
        //                    }
        //                }
        //            }
        //        }
        //        SQL_MyDataSet_Detail_Information.Tables[0].AcceptChanges();
        //        Sql_MyDataSet = SQL_MyDataSet_Detail_Information;
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        Sql_MyDataSet = null;
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //}

        public decimal Compute_Net_Amount
                    (
                        DataTable SQL_MyDataTable_TCD_Information
                    )
        {
            return 0;
        }

        public decimal Compute_Net_Amount
            (
                decimal varAdjustmentamount,
                decimal varGrossamount,
                DataTable SQL_MyDataTable_TCD_Information
            )
        {
            decimal varNetAmount = varGrossamount;
            for (int i = 0; i < SQL_MyDataTable_TCD_Information.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_TCD_Information.Rows[i]["HasEffectOnNetRate"]) == true &&
                    Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                {
                    if (
                        Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax
                        || Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge
                        )
                    {
                        varNetAmount = varNetAmount + Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);
                    }
                    if (
                        Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount
                        )
                    {
                        varNetAmount = varNetAmount - Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);
                    }
                }
            }
            return varNetAmount + varAdjustmentamount;
        }

        public decimal Compute_Net_Amount_New
            (
                decimal varAdjustmentamount,
                decimal varGrossamount,
                DataTable SQL_MyDataTable_TCD_Information
            )
        {
            decimal varNetAmount = varGrossamount;
            for (int i = 0; i < SQL_MyDataTable_TCD_Information.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_TCD_Information.Rows[i]["Delete"]) == false)
                {
                    if (Convert.ToBoolean(SQL_MyDataTable_TCD_Information.Rows[i]["HasEffectOnNetRate"]) == true &&
                        Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                    {
                        if (
                            Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax
                            || Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge
                            )
                        {
                            varNetAmount = varNetAmount + Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);
                        }
                        if (
                            Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount
                            )
                        {
                            varNetAmount = varNetAmount - Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);
                        }
                    }
                }
            }
            return varNetAmount + varAdjustmentamount;
        }

        public decimal Compute_Discount_Amount
           (
               DataTable SQL_MyDataTable_TCD_Information
           )
        {
            decimal varDiscountAmount = 0;
            for (int i = 0; i < SQL_MyDataTable_TCD_Information.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_TCD_Information.Rows[i]["HasEffectOnNetRate"]) == true)
                {
                    if (
                        Convert.ToByte(SQL_MyDataTable_TCD_Information.Rows[i]["TCDTypeID"]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount
                         )
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);
                    }
                }
            }
            return varDiscountAmount;
        }

        public decimal Compute_Suspense_Amount
          (
              DataTable SQL_MyDataTable_TCD_Information
          )
        {
            decimal varSuspenseAmount = 0;
            for (int i = 0; i < SQL_MyDataTable_TCD_Information.Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataTable_TCD_Information.Rows[i]["HasEffectOnNetRate"]) == false)
                {
                    varSuspenseAmount = varSuspenseAmount + Convert.ToDecimal(SQL_MyDataTable_TCD_Information.Rows[i]["Amount"]);

                }
            }
            return varSuspenseAmount;
        }


        public decimal Calculate_TDS_Amount
            (
                decimal varNetAmount,
                bool varFromTextChange,
                DataTable SQL_DataTable_TCD
            )
        {

            //net amount
            decimal TDSAmount = 0;
            for (int varDiscount_Counter = 0; varDiscount_Counter < SQL_DataTable_TCD.Rows.Count; varDiscount_Counter++)
            {
                if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Delete"]) == false)
                {

                    //if tcd type is discount and slab based is false
                    if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varDiscount_Counter]["SlabBased"]) == false &&
                    Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) != (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                    {
                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount_With_TCD)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round((Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round((Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"])), 2);
                                    }
                                }
                                TDSAmount = TDSAmount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                            }

                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                    }
                                }
                                TDSAmount = TDSAmount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                            }
                        }
                        SQL_DataTable_TCD.AcceptChanges();
                    }
                }
            }
            return TDSAmount;
        }

        public void Calculate_Grid_Percentage_Amount
            (
                decimal varGrossAmount,
                decimal varNetAmount,
                DataTable SQL_DataTable_TCD,
                DataTable SQL_DataTable_Slab,
                DataTable SQL_DataTable_OtherTCD,
                bool varFromTextChange
            )
        {
            //net amount
            if (varNetAmount == 0)
            {
                decimal varTotalDiscount = 0;
                for (int varDiscount_Counter = 0; varDiscount_Counter < SQL_DataTable_TCD.Rows.Count; varDiscount_Counter++)
                {
                    //if tcd type is discount
                    if (Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        //if tcd type is discount and slab based is true
                        if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varDiscount_Counter]["SlabBased"]) == true)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                            {
                                for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                {
                                    if (
                                        Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                        && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"])
                                        )
                                    {
                                        if (
                                                (
                                                    varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    varGrossAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                )
                                                ||
                                                (
                                                    varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                )
                                            )
                                        {

                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDValue"]), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]), 2);
                                                    }
                                                }
                                                varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                                    }
                                                }
                                                varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                            {
                                            }
                                        }
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataRow[] MyDataRow_FilteredRows;
                                    DataRow[] drTCD;
                                    MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                    if (MyDataRow_FilteredRows.Length > 0)
                                    {
                                        DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                        dtTCD.TableName = "TCD";
                                        dtTCD.Rows.Clear();
                                        drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                        for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                        {
                                            drTCD[i] = dtTCD.NewRow();
                                            for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                            {
                                                drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                            }
                                            dtTCD.Rows.Add(drTCD[i]);
                                        }

                                        Calculate_Grid_Percentage_Amount(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);

                                        decimal varOtherTCDAmount = 0;
                                        for (int j = 0; j < dtTCD.Rows.Count; j++)
                                        {
                                            varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                        }

                                        for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                                && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"])
                                                )
                                            {
                                                if (
                                                        (
                                                            varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                            &&
                                                            varOtherTCDAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                        )
                                                        ||
                                                        (
                                                            varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                            &&
                                                            Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                        )
                                                    )
                                                {
                                                    if (varFromTextChange == false)
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]) / 100), 2);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                                        }
                                                    }
                                                    varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        //if tcd type is discount and slab based is false
                        else
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]), 2);
                                        }
                                    }
                                    varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                        }
                                    }
                                    varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataRow[] MyDataRow_FilteredRows;
                                    DataRow[] drTCD;
                                    MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                    if (MyDataRow_FilteredRows.Length > 0)
                                    {
                                        DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                        dtTCD.TableName = "TCD";
                                        dtTCD.Rows.Clear();
                                        drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                        for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                        {
                                            drTCD[i] = dtTCD.NewRow();
                                            for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                            {
                                                drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                            }
                                            dtTCD.Rows.Add(drTCD[i]);
                                        }

                                        Calculate_Grid_Percentage_Amount(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                        decimal varOtherTCDAmount = 0;
                                        for (int j = 0; j < dtTCD.Rows.Count; j++)
                                        {
                                            varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                        }
                                        if (varFromTextChange == false)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100;
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100), 2);
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                            }
                                        }
                                        varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                    }
                                }
                            }
                        }
                    }
                }
                varNetAmount = varGrossAmount - varTotalDiscount;
            }

            for (int varTaxCharge_Counter = 0; varTaxCharge_Counter < SQL_DataTable_TCD.Rows.Count; varTaxCharge_Counter++)
            {
                //if tcd is of type tax or charges
                if (
                    Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax
                    || Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge
                )
                {
                    //slab based true
                    if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["SlabBased"]) == true)
                    {
                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                        {
                            for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                            {
                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                    && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                    )
                                {
                                    if (
                                            (
                                                varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                &&
                                                varGrossAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                            )
                                            ||
                                            (
                                                varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                &&
                                                Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                            )

                                        )
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                        {
                                            if (varFromTextChange == false)
                                            {
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDValue"]), 2);
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                                }
                                            }
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                        {
                                            if (varFromTextChange == false)
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                }
                                            }
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                        {
                                        }
                                    }
                                }
                            }
                        }
                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Net_Amount)
                        {
                            for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                            {
                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                    && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                    )
                                {
                                    if (
                                            (
                                                varNetAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                &&
                                                varNetAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                            )
                                            ||
                                            (
                                                varNetAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                &&
                                                Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                            )

                                        )
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                        {
                                            if (varFromTextChange == false)
                                            {
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDValue"]), 2);
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                                }
                                            }
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                        {
                                            if (varFromTextChange == false)
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                }
                                            }
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                        {
                                        }
                                    }
                                }
                            }
                        }

                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                DataRow[] MyDataRow_FilteredRows;
                                DataRow[] drTCD;
                                MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                if (MyDataRow_FilteredRows.Length > 0)
                                {
                                    DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                    dtTCD.TableName = "TCD";
                                    dtTCD.Rows.Clear();
                                    drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                    {
                                        drTCD[i] = dtTCD.NewRow();
                                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                        {
                                            drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                        }
                                        dtTCD.Rows.Add(drTCD[i]);
                                    }

                                    Calculate_Grid_Percentage_Amount(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                    decimal varOtherTCDAmount = 0;
                                    for (int j = 0; j < dtTCD.Rows.Count; j++)
                                    {
                                        varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                    }

                                    for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                            && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                            )
                                        {
                                            if (
                                                    (
                                                        varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                        &&
                                                        varOtherTCDAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                    )
                                                    ||
                                                    (
                                                        varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                        &&
                                                        Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                    )

                                                )
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"];
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                            {
                            }
                        }
                        else if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Net_Amount)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"];
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                if (varFromTextChange == false)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                    }
                                }
                                else
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                    {
                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                            {
                            }
                        }
                        else if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                DataRow[] MyDataRow_FilteredRows;
                                DataRow[] drTCD;
                                MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                if (MyDataRow_FilteredRows.Length > 0)
                                {
                                    DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                    dtTCD.TableName = "TCD";
                                    dtTCD.Rows.Clear();
                                    drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                    {
                                        drTCD[i] = dtTCD.NewRow();
                                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                        {
                                            drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                        }
                                        dtTCD.Rows.Add(drTCD[i]);
                                    }

                                    Calculate_Grid_Percentage_Amount(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                    decimal varOtherTCDAmount = 0;
                                    for (int j = 0; j < dtTCD.Rows.Count; j++)
                                    {
                                        varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                    }
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                SQL_DataTable_TCD.AcceptChanges();
            }
        }

        public void Calculate_Grid_Percentage_Amount_New
           (
               decimal varGrossAmount,
               decimal varNetAmount,
               DataTable SQL_DataTable_TCD,
               DataTable SQL_DataTable_Slab,
               DataTable SQL_DataTable_OtherTCD,
               bool varFromTextChange
           )
        {
            //net amount
            if (varNetAmount == 0)
            {
                decimal varTotalDiscount = 0;
                for (int varDiscount_Counter = 0; varDiscount_Counter < SQL_DataTable_TCD.Rows.Count; varDiscount_Counter++)
                {
                    if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Delete"]) == false)
                    {
                        //if tcd type is discount
                        if (Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            //if tcd type is discount and slab based is true
                            if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varDiscount_Counter]["SlabBased"]) == true)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                                {
                                    for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                    {
                                        if (
                                            Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                            && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"])
                                            )
                                        {
                                            if (
                                                    (
                                                        varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                        &&
                                                        varGrossAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                    )
                                                    ||
                                                    (
                                                        varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                        &&
                                                        Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                    )
                                                )
                                            {

                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                {
                                                    if (varFromTextChange == false)
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDValue"]), 2);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"];
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]), 2);
                                                        }
                                                    }
                                                    varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                {
                                                    if (varFromTextChange == false)
                                                    {
                                                        SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                                        }
                                                    }
                                                    varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                                {
                                                }
                                            }
                                        }
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                    {
                                        DataRow[] MyDataRow_FilteredRows;
                                        DataRow[] drTCD;
                                        MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                        if (MyDataRow_FilteredRows.Length > 0)
                                        {
                                            DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                            dtTCD.TableName = "TCD";
                                            dtTCD.Rows.Clear();
                                            drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                            for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                            {
                                                drTCD[i] = dtTCD.NewRow();
                                                for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                                {
                                                    drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                                }
                                                dtTCD.Rows.Add(drTCD[i]);
                                            }

                                            Calculate_Grid_Percentage_Amount_New(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);

                                            decimal varOtherTCDAmount = 0;
                                            for (int j = 0; j < dtTCD.Rows.Count; j++)
                                            {
                                                varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                            }

                                            for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                            {
                                                if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                                    && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"])
                                                    )
                                                {
                                                    if (
                                                            (
                                                                varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                                &&
                                                                varOtherTCDAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                            )
                                                            ||
                                                            (
                                                                varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                                &&
                                                                Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                            )
                                                        )
                                                    {
                                                        if (varFromTextChange == false)
                                                        {
                                                            SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                            if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                            }
                                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                            {
                                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                                            }
                                                        }
                                                        varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            //if tcd type is discount and slab based is false
                            else
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                    {
                                        if (varFromTextChange == false)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]));
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"]), 2);
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]));
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]), 2);
                                            }
                                        }
                                        varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                    }
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                    {
                                        if (varFromTextChange == false)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100), 2);
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = ((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                            }
                                        }
                                        varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                                {
                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                    {
                                        DataRow[] MyDataRow_FilteredRows;
                                        DataRow[] drTCD;
                                        MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                        if (MyDataRow_FilteredRows.Length > 0)
                                        {
                                            DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                            dtTCD.TableName = "TCD";
                                            dtTCD.Rows.Clear();
                                            drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varDiscount_Counter]["TCDID"]) + "");

                                            for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                            {
                                                drTCD[i] = dtTCD.NewRow();
                                                for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                                {
                                                    drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                                }
                                                dtTCD.Rows.Add(drTCD[i]);
                                            }

                                            Calculate_Grid_Percentage_Amount_New(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                            decimal varOtherTCDAmount = 0;
                                            for (int j = 0; j < dtTCD.Rows.Count; j++)
                                            {
                                                varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                            }
                                            if (varFromTextChange == false)
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Value"])) / 100), 2);
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100;
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100);
                                                }
                                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varDiscount_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                {
                                                    SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Percentage"])) / 100), 2);
                                                }
                                            }
                                            varTotalDiscount = varTotalDiscount + Convert.ToDecimal(SQL_DataTable_TCD.Rows[varDiscount_Counter]["Amount"]);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                varNetAmount = varGrossAmount - varTotalDiscount;
            }

            for (int varTaxCharge_Counter = 0; varTaxCharge_Counter < SQL_DataTable_TCD.Rows.Count; varTaxCharge_Counter++)
            {
                if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Delete"]) == false)
                {
                    //if tcd is of type tax or charges
                    if (
                    Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Tax
                    || Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Charge
                    || Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDTypeID"]) == (int)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.TDS
                )
                    {
                        //slab based true
                        if (Convert.ToBoolean(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["SlabBased"]) == true)
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                            {
                                for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                {
                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                        && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                        )
                                    {
                                        if (
                                                (
                                                    varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    varGrossAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                )
                                                ||
                                                (
                                                    varGrossAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                )

                                            )
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDValue"]), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                                    }
                                                }
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                    }
                                                }
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                            {
                                            }
                                        }
                                    }
                                }
                            }
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Net_Amount)
                            {
                                for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                {
                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                        && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                        )
                                    {
                                        if (
                                                (
                                                    varNetAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    varNetAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                )
                                                ||
                                                (
                                                    varNetAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                    &&
                                                    Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                )

                                            )
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDValue"]), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                                    }
                                                }
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                            {
                                                if (varFromTextChange == false)
                                                {
                                                    SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"] = SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"];
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                    }
                                                    if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                    {
                                                        SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                    }
                                                }
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                            {
                                            }
                                        }
                                    }
                                }
                            }

                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataRow[] MyDataRow_FilteredRows;
                                    DataRow[] drTCD;
                                    MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                    if (MyDataRow_FilteredRows.Length > 0)
                                    {
                                        DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                        dtTCD.TableName = "TCD";
                                        dtTCD.Rows.Clear();
                                        drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                        for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                        {
                                            drTCD[i] = dtTCD.NewRow();
                                            for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                            {
                                                drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                            }
                                            dtTCD.Rows.Add(drTCD[i]);
                                        }

                                        Calculate_Grid_Percentage_Amount_New(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                        decimal varOtherTCDAmount = 0;
                                        for (int j = 0; j < dtTCD.Rows.Count; j++)
                                        {
                                            varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                        }

                                        for (int varSlab_counter = 0; varSlab_counter < SQL_DataTable_Slab.Rows.Count; varSlab_counter++)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["SlabBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_slabbasis.TotalValue
                                                && Convert.ToInt32(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDID"]) == Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"])
                                                )
                                            {
                                                if (
                                                        (
                                                            varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                            &&
                                                            varOtherTCDAmount <= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"])
                                                        )
                                                        ||
                                                        (
                                                            varOtherTCDAmount >= Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MinimumValue"])
                                                            &&
                                                            Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["MaximumValue"]) == 0
                                                        )

                                                    )
                                                {
                                                    if (varFromTextChange == false)
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_Slab.Rows[varSlab_counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_Slab.Rows[varSlab_counter]["TCDValue"])) / 100), 2);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                                        }
                                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                                        {
                                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Gross_Amount)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"];
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                        }
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varGrossAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                        }
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                {
                                }
                            }
                            else if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.Net_Amount)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"];
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"]), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"];
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]));
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"]), 2);
                                        }
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    if (varFromTextChange == false)
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                        }
                                        if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                        {
                                            SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varNetAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                        }
                                    }
                                }
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.UnitRate)
                                {
                                }
                            }
                            else if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDAppliedOnID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdappliedon.OtherTCD)
                            {
                                if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    DataRow[] MyDataRow_FilteredRows;
                                    DataRow[] drTCD;
                                    MyDataRow_FilteredRows = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                    if (MyDataRow_FilteredRows.Length > 0)
                                    {
                                        DataTable dtTCD = SQL_DataTable_OtherTCD.Copy();
                                        dtTCD.TableName = "TCD";
                                        dtTCD.Rows.Clear();
                                        drTCD = SQL_DataTable_OtherTCD.Select("TCDID_Parent = " + "" + Convert.ToInt32(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["TCDID"]) + "");

                                        for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                                        {
                                            drTCD[i] = dtTCD.NewRow();
                                            for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                                            {
                                                drTCD[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];

                                            }
                                            dtTCD.Rows.Add(drTCD[i]);
                                        }

                                        Calculate_Grid_Percentage_Amount_New(varGrossAmount, varNetAmount, dtTCD, SQL_DataTable_Slab, SQL_DataTable_OtherTCD, false);
                                        decimal varOtherTCDAmount = 0;
                                        for (int j = 0; j < dtTCD.Rows.Count; j++)
                                        {
                                            varOtherTCDAmount = varOtherTCDAmount + Convert.ToDecimal(dtTCD.Rows[j]["Amount"]);
                                        }
                                        if (varFromTextChange == false)
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100;
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Value"])) / 100), 2);
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Actual))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = (varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100;
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Floor))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Floor((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Ceiling))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Decimal.Ceiling((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100);
                                            }
                                            if (Convert.ToByte(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["RoundTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_roundtype.Nearest))
                                            {
                                                SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Amount"] = Math.Round(((varOtherTCDAmount * Convert.ToDecimal(SQL_DataTable_TCD.Rows[varTaxCharge_Counter]["Percentage"])) / 100), 2);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                SQL_DataTable_TCD.AcceptChanges();
            }
        }
        public static int Save_ItemLevel_TCD_Information
            (
                short varSoftwareSubComponentID,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                bool varIsDocumentLevel,
                short varSerialNo,
                bool varIsItemWise,
                DataSet Common_TCD_Detail,
                SqlCommand SQL_MyCommand,
                SqlTransaction SQL_MyTran
            )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["CommonGroupTCDDetailID"].ToString()) == 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        //  SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@IsDocumentLevel", varIsDocumentLevel);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsItemWise", varIsItemWise);

                        //Output Parameter

                        //SQL_MyCommand.Connection = SQL_MyTran.Connection;new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        // SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["CommonGroupTCDDetailID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@IsDocumentLevel", varIsDocumentLevel);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[varSerialNo.ToString()].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsItemWise", varIsItemWise);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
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

        public static int Save_InvoiceLevel_TCD_Information_New_Pattern
          (
              short varSoftwareSubComponentID,
              short varModuleSoftwareSubComponentID,
              int varModuleID,
              int varModuleReferenceID,
              byte varTCDTypeID,
              byte varTCDLevelID,
              short varSerialNo,
              bool varFromAmend,
              byte varAccountDefinationUsageTypeID,
              DataSet Common_TCD_Detail,
              SqlCommand SQL_MyCommand,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
          )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < Common_TCD_Detail.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(Common_TCD_Detail.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_delete_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);

                        SQL_MyCommand.Connection = SQL_MyConnection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        //}
                    }
                    else if (((Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) == 0))
                            && (Convert.ToBoolean(Common_TCD_Detail.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());

                        SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);

                        SQL_MyCommand.Connection = SQL_MyConnection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    else if ((Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(Common_TCD_Detail.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());

                        SQL_MyCommand.Connection = SQL_MyConnection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) == 0 || varFromAmend == true)
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandText = "usp_insert_FI_acc_common_tcddetail";
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand.Transaction = SQL_MyTran;

                    //    SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                    //    SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));

                    //    SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());

                    //    SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);

                    //    //Output Parameter

                    //    SQL_MyCommand.Connection = SQL_MyConnection;
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();
                    //}

                    //if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0 && varFromAmend == false)
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandText = "usp_update_FI_acc_common_tcddetail";
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand.Transaction = SQL_MyTran;

                    //    SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                    //    SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                    //    SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());


                    //    SQL_MyCommand.Connection = SQL_MyConnection;
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }
                    //    SQL_MyCommand.ExecuteNonQuery();
                    //}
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

        public static int Save_InvoiceLevel_TCD_Information_New
          (
              short varSoftwareSubComponentID,
              short varModuleSoftwareSubComponentID,
              int varModuleID,
              int varModuleReferenceID,
              byte varTCDTypeID,
              byte varTCDLevelID,
              short varSerialNo,
              bool varFromAmend,
              byte varAccountDefinationUsageTypeID,
              DataSet Common_TCD_Detail,
              SqlCommand SQL_MyCommand,
              SqlTransaction SQL_MyTran,
              SqlConnection SQL_MyConnection
          )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < Common_TCD_Detail.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) == 0 || varFromAmend == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_insert_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());

                        SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varAccountDefinationUsageTypeID);

                        //Output Parameter

                        SQL_MyCommand.Connection = SQL_MyConnection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()) != 0 && varFromAmend == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandText = "usp_update_FI_acc_common_tcddetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CommonGroupTCDDetailID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CommonGroupTCDDetailID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand.Parameters.AddWithValue("@TCDID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Percentage"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Amount", Convert.ToDecimal(Common_TCD_Detail.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["SupplierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", 143);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", 1);//Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Common_TCD_Detail.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Common_TCD_Detail.Tables[0].Rows[i]["Remark"].ToString());


                        SQL_MyCommand.Connection = SQL_MyConnection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet_New
        (
          System.Web.SessionState.HttpSessionState Session,
            DataSet Common_TCD_Detail,
            RadGrid grdInvoiceTCD,
            BL_Common.Common.Enum_SoftwareComponent varSoftwareComponent,
            BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRounding_UpTo,
            out DataSet Sql_MyDataSet
        )
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = Common_TCD_Detail;
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if (Common_TCD_Detail.Tables[0].Rows.Count > 0)
                        {
                            if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]) == Convert.ToInt32((grdInvoiceTCD.Items[i]["TCDID"].Controls[0] as RadNumericTextBox).Text))
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percentage"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text);
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text);
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text);
                                }
                                else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text);
                                }

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"] = (grdInvoiceTCD.Items[i]["CommonGroupTCDDetailID"].Controls[0] as RadNumericTextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"] = Convert.ToInt32((grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text);
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierCode"] = (grdInvoiceTCD.Items[i]["SupplierCode"].Controls[0] as TextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Supplier"] = (grdInvoiceTCD.Items[i]["Supplier"].Controls[0] as TextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"] = (grdInvoiceTCD.Items[i]["Remark"].Controls[0] as TextBox).Text;
                            }
                        }
                    }
                }
                SQL_MyDataSet_Detail_Information.Tables[0].AcceptChanges();
                Sql_MyDataSet = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                Sql_MyDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet_New1
       (
         System.Web.SessionState.HttpSessionState Session,
           DataSet Common_TCD_Detail,
           RadGrid grdInvoiceTCD,
           BL_Common.Common.Enum_SoftwareComponent varSoftwareComponent,
           BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRounding_UpTo,
           out DataSet Sql_MyDataSet
       )
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = Common_TCD_Detail;
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    //if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    //{
                    if (Common_TCD_Detail.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToBoolean(Common_TCD_Detail.Tables[0].Rows[i]["Delete"]) == false)
                        {
                            Common_TCD_Detail.Tables[0].Rows[i]["Edit"] = true;
                            //if (Convert.ToInt32(Common_TCD_Detail.Tables[0].Rows[i]["TCDID"]) == Convert.ToInt32((grdInvoiceTCD.Items[i]["TCDID"].Controls[0] as RadNumericTextBox).Text))
                            //{
                            // SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percentage"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Percentage"].Controls[0] as TextBox).Text);
                            // SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = BL_Common.Form_Common_Method.TranslateNumerals(varSoftwareComponent, varRounding_UpTo, Session, false, (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["Amount"].Controls[0] as TextBox).Text);
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percentage"];
                            }
                            else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDBasisID"]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Value"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"];
                            }

                            //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonGroupTCDDetailID"] = (grdInvoiceTCD.Items[i]["CommonGroupTCDDetailID"].Controls[0] as RadNumericTextBox).Text;
                            //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"] = Convert.ToInt32((grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i]["SupplierID"].Controls[0] as RadNumericTextBox).Text);
                            //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierCode"] = (grdInvoiceTCD.Items[i]["SupplierCode"].Controls[0] as TextBox).Text;
                            //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Supplier"] = (grdInvoiceTCD.Items[i]["Supplier"].Controls[0] as TextBox).Text;
                            //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"] = (grdInvoiceTCD.Items[i]["Remark"].Controls[0] as TextBox).Text;
                            // }
                        }
                    }
                    //}
                }
                SQL_MyDataSet_Detail_Information.Tables[0].AcceptChanges();
                Sql_MyDataSet = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                Sql_MyDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        public DataSet Archive_Search
           (
                System.Web.SessionState.HttpSessionState Session,
                short varModuleSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varGroupTCDID,
                DateTime varTransactionDate,
                byte varTCDLevelID,
                byte varTCDTypeID,
                byte varSituationID)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_common_tcddetail_Arc";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDLevelID", varTCDLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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
    }
}
