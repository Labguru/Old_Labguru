using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace BL_HR
{
    public class hr_TEmployeeAdvance
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public DataSet Search_Detail_Information_EmployeeDetail
                    (

                       int varEmployeeID,
                       DateTime varFromDate,
                       DateTime varToDate,
                       int varAuthorize,
                       decimal varMaxAmount,
                       decimal varMinAmount
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeAdvance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AuthorizeByID", varAuthorize);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MinAmount", varMinAmount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaxAmount", varMaxAmount);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TEmployeeAdvance
             (System.Web.SessionState.HttpSessionState Session, int VarAdvanceID,
              int varReferenceID,//string varvoucherNo,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeAdvanceDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdvanceID", VarAdvanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherNo", varvoucherNo);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_TEmployeeAdvance_Header
              (
                System.Web.SessionState.HttpSessionState Session,

                string varProcessNumber,
                string varReferenceEntryNumber,
                DateTime varTransactionDate,
                DateTime varEntryDate,
                int varBankID,
                int varCashID,
                byte varPaymentReceiptRouteID,
                 byte varReceiptModeID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeAdvance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherNo", varProcessNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankID", varBankID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashID", varCashID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentRoute", varPaymentReceiptRouteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaymentMode", varReceiptModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);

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
        public int Update
           (System.Web.SessionState.HttpSessionState Session, int varAdvanceID, int varReferenceID,
               int varLoginUserID,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,

            int varBankDetailID,
            int varCashDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate, decimal varAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDataBaseName,
            string varTableName
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {

                }
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_TEmployeeAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentTypeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentRoute", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceID", varAdvanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varAdvanceID, varReferenceID, SQL_MyTran, SQL_MyCommand.Connection);
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varAdvanceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
        public int Insert
          (
               System.Web.SessionState.HttpSessionState Session,

              int varLoginUserID,
            string varProcessNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            string varRemark,
            bool varAutomaticNumberingSystem,
            byte varPaymentReceiptRouteID,
            byte varReceiptModeID,
            int varCashDetailID,
            int varBankDetailID,
            string varInstrumentNumber,
            DateTime varInstrumentDate, decimal varAmount,
            DataSet SQL_MyDataSet_Detail_Information,
            string varDataBaseName,
            string varTableName,
            out string varTransactionNumber, out int varProcessAttendanceID, out int varReferenceID
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TEmployeeAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);

                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", 1);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentTypeID", varReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentRoute", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@BankID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@VoucherNo", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@VoucherNo"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@AdvanceID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@AdvanceID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReferenceID", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();
                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varTransactionNumber = SQL_MyCommand.Parameters["@VoucherNo"].Value.ToString();
                varProcessAttendanceID = Convert.ToInt32(SQL_MyCommand.Parameters["@AdvanceID"].Value);
                varReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, SQL_MyDataSet_Detail_Information, varDataBaseName, varTableName, varLoginUserID, varProcessAttendanceID, varReferenceID, SQL_MyTran, SQL_MyCommand.Connection);
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, varProcessAttendanceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varTransactionNumber = "";
                varProcessAttendanceID = 0;
                varReferenceID = 0;

                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTransactionNumber = "";
                varProcessAttendanceID = 0;
                varReferenceID = 0;

                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                DataSet SQL_MyDataSet_Detail_Information,
                string varDataBaseName,
                string varTableName,
                int varLoginUserID,
                 int varAdanceID, int varReferenceID,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int returnVal = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.CommandText = "usp_insert_HR_TEmployeeAdvancedetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@DataSetName", varDataBaseName);
                SQL_MyCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyCommand.Parameters.AddWithValue("@xmltext", (SQL_MyDataSet_Detail_Information == null ? "" : SQL_MyDataSet_Detail_Information.GetXml()));

                SQL_MyCommand.Parameters.AddWithValue("@AdvanceID", varAdanceID);
                SQL_MyCommand.Parameters.AddWithValue("@LogingReferenceID", varReferenceID);
                SQL_MyCommand.Connection = SQL_MyConnection;

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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


        public DataSet View_EmployeeAdvance_DeductionDetails
         (
           int employeeID,
           DateTime dtIssueDate,
           out DataSet returnDataSet
         )
        {
            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeAdvance_DeductionDetails";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", employeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssueDate", dtIssueDate);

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
            }
            return returnDataSet;
        }


        #region Get_EligibilityAdvanceAmount

        public decimal Get_EligibilityAdvanceAmount(int varEmployeeID, DateTime dtIssueDate)
        {

            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].fn_check_EmployeeEligibility_ForAdvanceAmount(" + varEmployeeID + ",'" + Convert.ToDateTime(dtIssueDate).ToString("yyyy-MM-dd") + "')";

                varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
        #endregion

        #region Check_AdvanceAmount

        public byte Check_AdvanceAmount(int varEmployeeID, decimal varTransferAmount)
        {

            byte varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].fn_check_AdvanceAmount(" + varEmployeeID + "," + varTransferAmount + ")";

                varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
        #endregion


        public int Delete_TEmployeeAdvance(
           int varProcessAttendanceID, int varReferenceID
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_TEmployeeAdvance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@AdvanceID", varProcessAttendanceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();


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
            }
            return returnval;
        }


        public DataSet Search_Detail_Information_EmployeeAdvance_Portal(int varEmployeeID)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeeAdvance_Portal";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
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



        //Start...Srinivas
        public DataSet Import_Information
           (
               string varFileType,
               string varFilePath,
                int varSSCID,
                int varAccountdefinationusagetypeID,
                System.Web.SessionState.HttpSessionState Session,
                int varPageOrganizationUnitID
            , int varLoginCompanyId, int  varLoginUserId
           )
       {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            //OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(varFileType, varFilePath));
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_HR_TEmployeeAdvance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", objLogin_Information.LocalCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinitionUsageTypeID", varAccountdefinationusagetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PageOrganizationUnitID", varPageOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", varLoginUserId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyId", varLoginCompanyId);


                SQL_MyDataAdapter.Fill(My_Return_DataSet);

                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                My_Return_DataSet = null;
                throw ex;
            }
        }
        //End...Srinivas





        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_TEmployeebenefits_Search
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int JVProvisionID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TEmployeebenefits";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JVProvisionID", JVProvisionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varJournalVoucherNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varJournalVoucherDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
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
            }
        }



        public int HR_TEmployeebenefits_Update
           (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varJVProvisionID,
               int varReferenceID,
               string varJournalVoucherNo,
               DateTime varJournalVoucherDate,
               string varReferenceEntryNo,
               DateTime varReferenceEntryDate,
               string varParticulars,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               short varVoucherTypeSoftwareSubComponentID,
               string Month,
               int Year,
               decimal Amount)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_HR_TEmployeebenefits";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeebenefitsID", varJVProvisionID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);

                SQL_MyCommand.Parameters.AddWithValue("@Month", Month);
                SQL_MyCommand.Parameters.AddWithValue("@Year", Year);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", Amount);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (int)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, varJVProvisionID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            }
            catch
            {
                returnVal = -1;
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


        public int HR_TEmployeebenefits_Insert
            (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginReferenceID,
               byte varLoginLanguageID,
               short varVoucherTypeSoftwareSubComponentID,
               int varNumberingsystemDetailID,
               string varVoucherNo,
               DateTime varJournalVoucherDate,
               string varReferenceEntryNo,
               DateTime varReferenceEntryDate,
               string varParticulars,
                 int varCreatedByID,
                 int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varJournalVoucherNo,
               out int varJVProvisionID,
               out int varJournalvoucherReferenceID,
               string Month,
               int Year,
               decimal Amount)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_HR_TEmployeebenefits";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@TypeID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varVoucherNo);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varJournalVoucherDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                SQL_MyCommand.Parameters.AddWithValue("@Month", Month);
                SQL_MyCommand.Parameters.AddWithValue("@Year", Year);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", Amount);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TransactionNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeebenefitsID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeebenefitsID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeebenefitsReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@EmployeebenefitsReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varJournalVoucherNo = SQL_MyCommand.Parameters["@TransactionNo"].Value.ToString();
                varJVProvisionID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeebenefitsID"].Value);
                varJournalvoucherReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeebenefitsReferenceID"].Value);
                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (int)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeebenefits, varJVProvisionID, varJournalvoucherReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                returnval = ex.Number;
                varJournalVoucherNo = "";
                varJVProvisionID = 0;
                varJournalvoucherReferenceID = 0;
            }
            catch
            {
                returnval = -1;
                varJournalVoucherNo = "";
                varJVProvisionID = 0;
                varJournalvoucherReferenceID = 0;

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


        public decimal Get_HR_TGratuity_Amount(int TypeID, string Month, int Year)
        {

            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].Get_HR_TGratuity_Amount(" + TypeID + ",'" + Month + "'," + Year + ")";

                varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }


        public int HR_TEmployeebenefits_Delete
            (int varJVProvisionID,
             int varJournalvoucherReferenceID,
             int SSCID)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_HR_TEmployeebenefits";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                SQL_MyCommand.Parameters.AddWithValue("@JournalvoucherReferenceID", varJournalvoucherReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionSoftwareSubComponentID", SSCID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();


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
    }
}
