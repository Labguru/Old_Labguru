using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace BL_HR
{
    public class hr_MLoanSetupNew
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        //Search_Detail_Information

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
        (
            string varTransactionNo,
            int varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
         )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TLoanSetupNew";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AuthorizeByID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MinAmount", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaxAmount", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNo", varTransactionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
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
        public DataSet Search_Detail_Information_EmployeeDetail
                    (
                       //System.Web.SessionState.HttpSessionState Session,
                       int varEmployeeID,
                       DateTime varFromDate,
                       DateTime varToDate,
                       int varAuthorize,
                       decimal varMaxAmount,
                       decimal varMinAmount,
                       string varTransactionNo
            , int varLoginUserID
            , int VarLoginCompanyID
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TLoanSetupNew";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNo", varTransactionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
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
    
        //Save
        public int Hr_MLoanSetupNew_Save_EmployeeLoan_Information
           (
               System.Web.SessionState.HttpSessionState Session,
            int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information,
               bool varAuthorize
           )
        {
            int returnval = 0;
            int varLoanID = 0;
            int varReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        //&& (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "0" ? "1" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString()) == 1))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_Delete_HR_TLoanSetupNew";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@LoanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        //&& (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "0" ? "1" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString()) == 1)
                        )
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TLoanSetupNew";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IssueDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LoanAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PaymentTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AuthorizeByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AuthorizeByID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                        SQL_MyCommand.Parameters.AddWithValue("@RequestDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDate"]);
                        SQL_MyCommand.Parameters.AddWithValue("@DeductingAmt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PaymentRoute", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentNumber"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]);
                       // if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"].ToString() == DBNull.Value.ToString())
                       // {
                           // SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", DBNull.Value.ToString());
                       // }
                        //else
                        //{
                           // SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]));
                        // }
                        SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHead", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadId"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InterestInPercent", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestInPercent"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CashID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BankID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoanDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanDate"]));


                        SQL_MyCommand.Parameters.Add(new SqlParameter("@LoanID", SqlDbType.Int, 15));
                        SQL_MyCommand.Parameters["@LoanID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        varLoanID = Convert.ToInt32(SQL_MyCommand.Parameters["@LoanID"].Value);
                        varReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReferenceID"].Value);
                        if (returnval == 0 && varAuthorize == true)
                        {
                            returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, varLoanID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        //&& (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString() == "0" ? "1" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString()) == 1)
                        )
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TLoanSetupNew";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IssueDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LoanAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAmount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PaymentTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AuthorizeByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AuthorizeByID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                        SQL_MyCommand.Parameters.AddWithValue("@RequestDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDate"]);
                        SQL_MyCommand.Parameters.AddWithValue("@DeductingAmt", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PaymentRoute", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentNumber"]));
                        // SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]);
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", DBNull.Value.ToString());
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHead", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadId"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LoanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@InterestInPercent", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InterestInPercent"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CashID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BankID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);                      
                        SQL_MyCommand.Parameters.AddWithValue("@LoanDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanDate"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        if (returnval == 0 && varAuthorize == true)
                        {
                            returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch(Exception e)
            {
                returnval = -1;
            }
            return returnval;
        }


      

        public DataSet SearchGuarantor
       (
           int varLoanID,
           int varEmployeeID
       )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MLoanSetUp_Guarantor";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanID", varLoanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
        public int Guarantor_Details_Insert
            (
                int varLoanID,
                 int varUserID,
                DataSet SQL_MyDataSet_Product_Information
             )
        {
            {
                int returnval = 0;
                try
                {

                    for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["LoanGuarantorID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_HR_MLoanSetUp_Guarantor";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@LoanGuarantorID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["LoanGuarantorID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["LoanGuarantorID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_HR_MLoanSetUp_Guarantor";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@LoanID", varLoanID);
                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["EmployeeID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["EmployeeID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@Remarks", ((SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remarks"]).ToString() == "" ? " " : (SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remarks"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["LoanGuarantorID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_Update_HR_MLoanSetUp_Guarantor";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@LoanID", varLoanID);
                            SQL_MyCommand.Parameters.AddWithValue("@Remarks", ((SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remarks"]).ToString() == "" ? " " : (SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remarks"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoanGuarantorID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["LoanGuarantorID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["EmployeeID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                finally
                {
                    if (SQL_MyCommand != null)
                    {
                        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        {
                            SQL_MyCommand.Connection.Dispose();
                        }
                    }

                }
                return returnval;
            }
        }


        public DataSet View_LoanSetupNew_DeductionDetails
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TLoanSetupNew_DeductionDetails";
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



        //Start...Srinivas
        public DataSet Import_Information
           (
               string varFileType,
               string varFilePath,
               int varEmployeeSSCID,
                int varBankCashAccountDefinitionSSCID,
                int varLoanAccountdefinationusagetypeID,
                int varBankAccountdefinationusagetypeID,
                int varCashAccountdefinationusagetypeID,
                System.Web.SessionState.HttpSessionState Session,
                int varPageOrganizationUnitID
            , int varLoginCompanyId, int varLoginUserId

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_HR_TEmployeeLoan";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSSCID", varEmployeeSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCashAccountDefinitionSSCID", varBankCashAccountDefinitionSSCID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", objLogin_Information.LocalCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoanAccountDefinitionUsageTypeID", varLoanAccountdefinationusagetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankAccountDefinitionUsageTypeID", varBankAccountdefinationusagetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashAccountDefinitionUsageTypeID", varCashAccountdefinationusagetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PageOrganizationUnitID", varPageOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyId);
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
    }
}
