using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace BL_General
{
    public class Common_CostCenterDetail
    {
        SqlDataAdapter SQL_MyDataAdapter;
        
        public DataSet Search_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
               int varCostCenterDetailID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               int varRefDocDetailID,
               bool VarCopyFrom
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_CTRL_common_costcenterdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterDetailID", varCostCenterDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CopyFrom", VarCopyFrom);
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

        public DataSet Search_Detail_Information_JVProvision
          (
               System.Web.SessionState.HttpSessionState Session,
              int varCostCenterDetailID,
              short varRefDocSoftwareSubComponentID,
              int varRefDocID,
              int varRefDocReferenceID,
              int varRefDocDetailID,
              bool VarCopyFrom,int varCopyFromVoucherType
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_tjvprovisiondetail_costcenter";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterDetailID", varCostCenterDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CopyFrom", VarCopyFrom); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@varCopyFromVoucherType", varCopyFromVoucherType);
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
        public static int SaveCostCenter_Detail_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            decimal varRefDocAmount,
            bool varIsAdvance,
            DateTime varFromDate,
            DateTime varToDate,
            DataSet SQL_MyDataSet_CostCenterDetail_Information,
            string varRowIndex,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (SQL_MyDataSet_CostCenterDetail_Information.Tables.Contains(varRowIndex))
                {

                    for (int i = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows.Count; i++)
                    {

                        if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Delete"]) == true))
                        {

                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_CTRL_common_costcenterdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterDetailID", Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID ", varRefDocID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID ", varRefDocDetailID);


                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            //}
                        }

                        if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) == 0)
                                && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_CTRL_common_costcenterdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", varRefDocID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID ", varRefDocReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocAmount ", varRefDocAmount);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAdvance ", varIsAdvance);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate ", varFromDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate ", varToDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID ", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["EmployeeID"]);
                            if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));                        
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));                         
                            }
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
                        if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_CTRL_common_costcenterdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterDetailID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                            //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToByte(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CreditDebitID"]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit) ? (Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1)) : Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocAmount ", varRefDocAmount);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAdvance ", varIsAdvance);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate ", varFromDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate ", varToDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID ", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["EmployeeID"]);
                            if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                            }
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


        public static int SaveCostCenter_Detail_Information_JVProvision
        (
           System.Web.SessionState.HttpSessionState Session,
           short varRefDocSoftwareSubComponentID,
           int varRefDocID,
           int varRefDocReferenceID,
           int varRefDocDetailID,
           decimal varRefDocAmount,
            int varDebitCreditID,
            decimal varExchangeRate,
             int varCurrencyID,
           int varAccrualID,
           int varGeneralLedgerAccountID,
           bool varIsAdvance,
           DateTime varFromDate,
           DateTime varToDate,
           DataSet SQL_MyDataSet_CostCenterDetail_Information,
           string varRowIndex,
           SqlTransaction SQL_MyTran,
           SqlConnection SQL_MyConnection,
           bool varchkReversalEntry )
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (SQL_MyDataSet_CostCenterDetail_Information.Tables.Contains(varRowIndex))
                {

                    for (int i = 0; i < SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows.Count; i++)
                    {
                        if (varchkReversalEntry == false)
                        {
                           
                            if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Delete"]) == true))
                            {

                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_fi_acc_tjvprovisiondetail_costcenter";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterLogID", Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID ", varRefDocID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID ", varRefDocDetailID);


                                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                //}
                            }

                            if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) == 0)
                                    && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Delete"]) == false))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_insert_fi_acc_tjvprovisiondetail_costcenter";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", varRefDocID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID ", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocAmount", varRefDocAmount);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAdvance", varIsAdvance);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", varFromDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", varToDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["EmployeeID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", varAccrualID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocID", varRefDocID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency", varRefDocAmount);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaintainBalanceInLocalCurrency", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PostingDate", varFromDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogReferenceID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingCostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsReversed", varchkReversalEntry);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogRefDocSoftwareSubComponentID", 0);
                                // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitCreditID", varDebitCreditID);

                                if (varDebitCreditID == 1)//credit 
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 1);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency", Math.Round(((Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1))* varExchangeRate),2));
                                    //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                }
                                else if (varDebitCreditID == 2)//debit
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 2);
                                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]) * (-1);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency",Math.Round(((Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]))* varExchangeRate),2));
                                }

                                if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                }
                                else
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                }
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
                            if ((Convert.ToInt32(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Edit"]) == true))
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_update_fi_acc_tjvprovisiondetail_costcenter";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterLogID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterDetailID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAdvance ", varIsAdvance);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate ", varFromDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate ", varToDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID ", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["EmployeeID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", varAccrualID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocID", varRefDocID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingRefDocReferenceID", varRefDocReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency", varRefDocAmount);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaintainBalanceInLocalCurrency", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PostingDate", varFromDate);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogReferenceID", 0);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectingCostCenterID", SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CostCenterID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsReversed", varchkReversalEntry);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LedgerLogRefDocSoftwareSubComponentID", 0);
                                if ((objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)) || objLogin_Information.MultiLanguageSupported == false)
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                }
                                else
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark1"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Remark"]));
                                }
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                                if (varDebitCreditID == 1)//credit 
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 1);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency", Math.Round(((Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1)) * varExchangeRate), 2));
                                    //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                }
                                else if (varDebitCreditID == 2)//debit
                                {
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 2);
                                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]) * (-1);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountInLocalCurrency", Math.Round(((Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"])) * varExchangeRate), 2));
                                }
                                //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DebitCreditID", varDebitCreditID);

                                // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                                // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", varRefDocID);
                                // //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocAmount ", varRefDocAmount);
                                // //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varRefDocReferenceID);

                                // //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToByte(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["CreditDebitID"]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit) ? (Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]) * (-1)) : Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));
                                //// SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_CostCenterDetail_Information.Tables[varRowIndex].Rows[i]["Amount"]));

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
            return returnVal;
        }



        public static int RemoveCostCenter_Detail_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;        
            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_CTRL_common_costcenterdetail";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterDetailID", 0);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID ", varRefDocID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID ", varRefDocDetailID);


                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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


    }
}
