using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.IO;

namespace BL_ProductionPlanning
{
    public class PP_TReceivingRowJob
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet ScanRxDataSet,
                DataSet SQL_MyDataSet_Detail_Information,

                out string varReceivingRowJobTransactionNumber
            )
        {
            int returnval = 0;
            int varReceivingRowJobID;
            int varReceivingRowJobReferenceID;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TReceivingRowJob";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReceivingRowJobTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ReceivingRowJobTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReceivingRowJobID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@ReceivingRowJobID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReceivingRowJobReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@ReceivingRowJobReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varReceivingRowJobID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReceivingRowJobID"].Value);
                varReceivingRowJobReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReceivingRowJobReferenceID"].Value);
                varReceivingRowJobTransactionNumber = SQL_MyCommand.Parameters["@ReceivingRowJobTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varReceivingRowJobID, varReceivingRowJobReferenceID, varCreatedbyID, ScanRxDataSet, SQL_MyDataSet_Detail_Information, SQL_MyTran, varTransactionDate);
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
                varReceivingRowJobID = 0;
                varReceivingRowJobReferenceID = 0;
                varReceivingRowJobTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varReceivingRowJobID = 0;
                varReceivingRowJobReferenceID = 0;
                varReceivingRowJobTransactionNumber = "";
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
                short varSoftwareSubComponentID,
                int varReceivingRowJobID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                string varRemark,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet ScanRxDataSet,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TReceivingRowJob";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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
                //SQL_MyCommand.Transaction.Commit();

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varReceivingRowJobID, varReferenceID, varModifyByID, ScanRxDataSet, SQL_MyDataSet_Detail_Information, SQL_MyTran, varTransactionDate);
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

        public int Delete
            (int varReceivingRowJobID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TReceivingRowJob";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                //SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                //SQL_MyCommand.Transaction.Rollback();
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
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varReceivingRowJobID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                string varRemark,
                int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate

            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TReceivingRowJob";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);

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

        public DataSet Search_Detail_Information
          (
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginUserid,
            int varReceivingRowJobDetailID,
            int varReferenceID,
            int varReceivingRowJobID,
            int varCustomerID
          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TReceivingRowJobDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingRowJobDetailID", varReceivingRowJobDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);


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

        public int
            Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varReceivingRowJobID,
               int varReferenceID,
               int varCreatedByID,
               DataSet ScanRxDataSet,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               DateTime varTransactionDate
           )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet returnDataSet;
            SqlDataAdapter returnDataAdapter;

            DataSet returnDataSet1;
            SqlDataAdapter returnDataAdapter1;

            int varReceivingRowJobDetailID;

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult1;
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult2;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TReceivingRowJobDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingRowJobDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TReceivingRowJobDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncomingCourierTrackingNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomingCourierTrackingNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfCases", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NoOfCases"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfCasesSent", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NoOfCasesSent"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShippingCharges", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShippingCharges"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionDate", varTransactionDate);

                        //Output Parameter
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ReceivingRowJobDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ReceivingRowJobDetailID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varReceivingRowJobDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ReceivingRowJobDetailID"].Value);

                        Save_Detail_Information_ScanRx(Session, varSoftwareSubComponentID, varReceivingRowJobID, varReferenceID, varReceivingRowJobDetailID, i, ScanRxDataSet, SQL_MyTran);

                        if (objLogin_Information.StopSMS == false)
                        {
                            SearchResult = BL_Common.Form_Common_Method.Send_Message_Attributes(varSoftwareSubComponentID,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]), false, out returnDataSet, out returnDataAdapter);

                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                SearchResult2 = BL_Common.Form_Common_Method.Get_Message_Text(varSoftwareSubComponentID, false, "", Convert.ToString(varTransactionDate), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]),
                                Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Courier"]), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomingCourierTrackingNo"]), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranch"]), 0, "", "",
                                out returnDataSet1, out returnDataAdapter1);

                                if (SearchResult2 == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                {
                                    if (objLogin_Information.CompanyEmailAddress != "" && objLogin_Information.CompanyEmailPassword != "")
                                    {
                                        for (int j = 0; j < returnDataSet.Tables[0].Rows.Count; j++)
                                        {
                                            SearchResult1 = BL_Common.Form_Common_Method.Send_Mail(Convert.ToString(returnDataSet1.Tables[0].Rows[0]["Subject"]), Convert.ToString(returnDataSet1.Tables[0].Rows[0]["Message"]), objLogin_Information.CompanyEmailAddress, objLogin_Information.CompanyEmailPassword,
                                                Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]));
                                        }
                                    }
                                }
                                returnDataSet1 = null;
                            }

                            SearchResult = BL_Common.Form_Common_Method.Send_Message_Attributes(varSoftwareSubComponentID,
                            Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]), true, out returnDataSet, out returnDataAdapter);

                            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                SearchResult2 = BL_Common.Form_Common_Method.Get_Message_Text(varSoftwareSubComponentID, true, "", Convert.ToString(varTransactionDate), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]),
                                Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Courier"]), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomingCourierTrackingNo"]), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranch"]), 0, "", "",
                                out returnDataSet1, out returnDataAdapter1);

                                if (SearchResult2 == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                {
                                    for (int j = 0; j < returnDataSet.Tables[0].Rows.Count; j++)
                                    {
                                        //string value1 = "COM1";
                                        //BL_Common.SMSCOMMS SMSEngine = new BL_Common.SMSCOMMS(ref value1);
                                        //SMSEngine.Open();
                                        //SMSEngine.SendSMS(Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]), Convert.ToString(returnDataSet1.Tables[0].Rows[0]["Message"]));
                                        //SMSEngine.Close();

                                        string varUristring = "http://www.unicel.in/SendSMS/sendmsg.php?uname=" + BL_Common.Common.Const_Unicel_UserName + "&pass=" + BL_Common.Common.Const_Unicel_PassWord + "&send=Unicel&dest=" + Convert.ToString(returnDataSet.Tables[0].Rows[j]["Description"]) + "&msg=" + Convert.ToString(returnDataSet1.Tables[0].Rows[0]["Message"]) + "&prty=3&vp=30";
                                        Uri varUri = new Uri(varUristring);
                                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(varUri);

                                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                                        // Assign the response version to the String variable. 
                                        String ver = response.ProtocolVersion.ToString();
                                        /* Create and assign the response stream to the StreamReader variable.*/
                                        StreamReader reader = new StreamReader(response.GetResponseStream());

                                        reader.Close();
                                        response.Close();
                                    }
                                }
                                returnDataSet1 = null;
                            }
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TReceivingRowJobDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingRowJobDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncomingCourierTrackingNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomingCourierTrackingNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfCases", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NoOfCases"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShippingCharges", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShippingCharges"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfCasesSent", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NoOfCasesSent"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        Save_Detail_Information_ScanRx(Session, varSoftwareSubComponentID, varReceivingRowJobID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceivingRowJobDetailID"]), i, ScanRxDataSet, SQL_MyTran);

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
        public int Save_Detail_Information_ScanRx
          (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varReceivingRowJobID,
            int varReferenceID,
            int varReceivingRowJobDetailID,
            int varRowIndex,
            DataSet ScanRxDataSet,
            SqlTransaction SQL_MyTran
          )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            try
            {
                if (ScanRxDataSet != null && ScanRxDataSet.Tables.Contains(varRowIndex.ToString()) == true)
                {
                    for (int i = 0; i < ScanRxDataSet.Tables[varRowIndex.ToString()].Rows.Count; i++)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TSupplyDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarcodeNo", Convert.ToString(ScanRxDataSet.Tables[varRowIndex.ToString()].Rows[i]["BarcodeNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingRowJobID", varReceivingRowJobID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceivingJobDetailID", varReceivingRowJobDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyById", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Delete", Convert.ToBoolean(ScanRxDataSet.Tables[varRowIndex.ToString()].Rows[i]["delete"]));


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }



    }
}
