using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TJobProcess
    {
        SqlCommand SQL_MyCommand;
        SqlTransaction SQL_MyTran;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;

        public int Insert
           (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactionDate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varDepartmentID,
                int varProcessID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                int varLocationID,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJobProcessTransactionNumber,
                out int varJobProcessID,
                out int varJobProcessReferenceID
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_pp_tjobprocess";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessTransactionNumber", SqlDbType.NVarChar, 15));
                SQL_MyCommand.Parameters["@JobProcessTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobProcessID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobProcessReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                varJobProcessTransactionNumber = SQL_MyCommand.Parameters["@JobProcessTransactionNumber"].Value.ToString();
                varJobProcessID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobProcessID"].Value);
                varJobProcessReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobProcessReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varJobProcessReferenceID, varJobProcessID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, varLocationID, varProcessID);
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
                varJobProcessTransactionNumber = "";
                varJobProcessID = 0;
                varJobProcessReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobProcessTransactionNumber = "";
                varJobProcessID = 0;
                varJobProcessReferenceID = 0;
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
            int varJobProcessID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varDepartmentID,
            int varProcessID,
            string varRemark,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_pp_tjobprocess";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobProcessID", varJobProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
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

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varReferenceID, varJobProcessID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran,0, varProcessID);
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
            (int varJobProcessID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_pp_tjobprocess";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobProcessID", varJobProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobProcessID,
            int varReferenceID,
            int varNumberingsystemDetailID,
            string varTransactionnumber,
            DateTime varTransactionDate,
            string varReferenceEntryNo,
            DateTime varEntryDate,
            int varDepartmentID,
            int varProcessID,
            string varRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobProcess";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobProcessID", varJobProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_Product
        (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varReferenceID,
            int varDepartmentID,
            int varProcessID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            int varJobDesignID,
            short varRequiredForSSCID,
            string varJobEntryNo,
            string varCodeDescription,
            int varIssuedReceivedTypeID,
            bool varGetDetail,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
        )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_tjobprocessdetail_product";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequiredForSSCID", varRequiredForSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssuedReceivedTypeID", varIssuedReceivedTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);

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
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
                    //returnDataAdapter = SQL_MyDataAdapter;
                    //SQL_MyDataAdapter.Fill(returnDataSet);

                    //if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //}
                    //else
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }
            }
            catch (Exception)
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

        public DataSet Search_Detail_Information
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varJobProcessDetailID,
                int varReferenceID,
                int varJobProcessID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_tjobprocessdetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobProcessDetailID", varJobProcessDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobProcessID", varJobProcessID);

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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                int varJobProcessID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                int varLocationID,
                int varProcessID
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    //{
                    //    SQL_MyCommand_Detail_Information = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MEligibilityAndRecoveryRule_SalaryHead";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleID", varEligibilityAndRecoveryRuleID);
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EligibilityAndRecoveryRuleSalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EligibilityAndRecoveryRuleSalaryHeadID"]));

                    //    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobProcessDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsRecordToBeSaved"]) == true))
                    {
                        byte varIssuedReceivedTypeID = 0;
                        byte varProcessTimeID = 0;

                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuedReceivedTypeID"]) == 3)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"]) == true)
                            {
                                varIssuedReceivedTypeID = 1;
                                varProcessTimeID = 1;
                            }
                            else
                            {
                                varIssuedReceivedTypeID = 4;
                                varProcessTimeID = 2;
                            }
                        }
                        else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuedReceivedTypeID"]) == 1)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 2;
                                varProcessTimeID = 2;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 2)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1GivenTime"]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 4;
                                varProcessTimeID = 4;
                            }
                            else
                            {
                                varIssuedReceivedTypeID = 1;
                                varProcessTimeID = 3;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 3)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 2;
                                varProcessTimeID = 4;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 4)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2GivenTime"]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 4;
                                varProcessTimeID = 6;
                            }
                            else
                            {
                                varIssuedReceivedTypeID = 1;
                                varProcessTimeID = 5;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 5)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 2;
                                varProcessTimeID = 6;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 6)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3GivenTime"]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 4;
                                varProcessTimeID = 8;
                            }
                            else
                            {
                                varIssuedReceivedTypeID = 1;
                                varProcessTimeID = 7;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 7)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 2;
                                varProcessTimeID = 8;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 8)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4GivenTime"]) == false && Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 4;
                                varProcessTimeID = 10;
                            }
                            else
                            {
                                varIssuedReceivedTypeID = 1;
                                varProcessTimeID = 9;
                            }
                        }
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTimeID"]) == 9)
                        {
                            if (Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"]) == false)
                            {
                                varIssuedReceivedTypeID = 2;
                                varProcessTimeID = 10;
                            }
                        }

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_pp_tjobprocessdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobProcessID", varJobProcessID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsLast", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsLast"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework1GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework1ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework2GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework2ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework3GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework3ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework4GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework4ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssuedReceivedTypeID", varIssuedReceivedTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTimeID", varProcessTimeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LastProcessDoneByEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LastProcessDoneByEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LocationID", varLocationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", varProcessID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobProcessDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsRecordToBeSaved"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobProcessDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobProcessDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobProcessDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework1GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework1ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework1ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework2GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework2ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework2ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework3GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework3ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework3ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework4GivenTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4GivenTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4GivenTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rework4ReciveTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4ReciveTime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rework4ReciveTime"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public DateTime Get_JobProcess_ServerDateTime()
        {

            DateTime varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_Common_get_jobprocess_serverdate]()";

                return varRetValue = Convert.ToDateTime(SQL_MyCommand.ExecuteScalar());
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

        // new code for getting impression details for barcode

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful NextProcessForImpression_Search
        (
           short varSoftwareSubComponentID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageid,
           byte varLoginRoleTypeID,
           int varLoginOrganizationUnitID,
           short varLoginUserid,
           int varReferenceID,
           int varJobEntryID,
            int varJobEntryReferenceID,
            int varProductID,
            string varJobEntryNo,
            byte varIssuedReceivedTypeID,
            int varDepartmentID,
            int varProcessID,
            int varEmployeeID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobProcessDetail_Barcode";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssuedReceivedTypeID", varIssuedReceivedTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);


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
            }
        }

        
        public int Insert_BarCode
          (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginReferenceID,
               byte varLoginLanguageID,
               int varNumberingsystemDetailID,
               string varTransactionnumber,
               DateTime varTransactionDate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               int varDepartmentID,
               int varProcessID,
               string varRemark,
               int varCreatedbyID,
               int varModifyByID,
               string varJobProcessOldTransactionNumber,
               int varOldJobProcessID,
               int varOldJobProcessReferenceID,
               bool varAutomaticNumberingSystem,
               int varLocationID,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varJobProcessTransactionNumber,
               out int varJobProcessID,
               out int varJobProcessReferenceID
           )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_pp_tjobprocess";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessTransactionNumber", SqlDbType.NVarChar, 15));
                SQL_MyCommand.Parameters["@JobProcessTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobProcessID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobProcessReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobProcessReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                if (varJobProcessOldTransactionNumber == "")
                {
                    SQL_MyCommand.ExecuteNonQuery();

                    varJobProcessTransactionNumber = SQL_MyCommand.Parameters["@JobProcessTransactionNumber"].Value.ToString();
                    varJobProcessID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobProcessID"].Value);
                    varJobProcessReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobProcessReferenceID"].Value);
                }
                else
                {
                    varJobProcessTransactionNumber = varJobProcessOldTransactionNumber;
                    varJobProcessID = varOldJobProcessID;
                    varJobProcessReferenceID = varOldJobProcessReferenceID;
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varJobProcessReferenceID, varJobProcessID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, varLocationID, varProcessID);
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
                varJobProcessTransactionNumber = "";
                varJobProcessID = 0;
                varJobProcessReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobProcessTransactionNumber = "";
                varJobProcessID = 0;
                varJobProcessReferenceID = 0;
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

        public DataSet Search_Skipped_ProcessDetail
         (
             short varSoftwareSubComponentID,
             string varJobEntryNo,
             int varJobEntryID,
             int varReferenceID,
             int varDepartmentID,
             int varProcessID,
             int varProductID,
             string varExtra1,
             int varExtra2,
             byte varSituationID,
             byte varLoginRoleTypeID,
             int varLoginOrganizationUnitID,
             int varLoginUserID

         )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SkipProcess";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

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
