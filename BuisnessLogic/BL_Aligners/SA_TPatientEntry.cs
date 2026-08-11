using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace BL_Aligners
{
    public class SA_TPatientEntry
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;


        public int Update
            (
                int varPateintID, int varReferenceID, int varNumberingsystemDetailID,
                int varOrganizationUnitID, string varTransactionNumber, DateTime varTransactionDate,
                int varCustomerID, int varBranchID, int varDoctorID, string varPatient, string varFirstName, string varLastName, int varAge, string varRemark, string varGender,
                bool varAutomaticNumberingSystem, int varLoginUserID
            )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_SA_TPatientEntry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PatientID", varPateintID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                //SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyCommand.Parameters.AddWithValue("@FirstName", varFirstName);
                SQL_MyCommand.Parameters.AddWithValue("@LastName ", varLastName);
                SQL_MyCommand.Parameters.AddWithValue("@Age", varAge);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Gender", varGender.Trim());
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varLoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();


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


        public int Insert
           (
                int varLoginReferenceID,
                int varLoginRoleTypeID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNumber,

                DateTime varTransactionDate,
                string varRemark,
                int varCustomerID, int varBranchID,
                int varDoctorID, string varPatient, string varFirstName, string varLastName,
                int varAge, string varGender,
                bool varAutomaticNumberingSystem,
                int varLoginUserID,
                out string varContraNo

           )
        {
            int returnval = 0;

            int varPateintID = 0;
            int varReferenceID = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SA_TPatientEntry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry);

                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemdetailID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyCommand.Parameters.AddWithValue("@FirstName", varFirstName);
                SQL_MyCommand.Parameters.AddWithValue("@LastName ", varLastName);
                SQL_MyCommand.Parameters.AddWithValue("@Age", varAge);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Gender", varGender.Trim());
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varLoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varLoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PatientID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PatientID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@PatientNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@PatientNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ReferenceID"].Direction = ParameterDirection.Output;
                //Output Parameter

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varContraNo = SQL_MyCommand.Parameters["@PatientNo"].Value.ToString();
                varPateintID = Convert.ToInt32(SQL_MyCommand.Parameters["@PatientID"].Value);
                varReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@ReferenceID"].Value);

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
                varContraNo = "";
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
                varContraNo = "";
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
            int varPateintID,
            int varNumberingsystemID,
            int varOrganizationUnitID,
            int varLoginReferenceID,
            int varLoginUserID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varRemark,
            int varCustomerID, int varBranchID,
            int varDoctorID, string varPatient, string varFirstName, string varLastName,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
            )
        {
            returnDataSet = new DataSet();


            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SA_TPatientEntry";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientID", varPateintID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemDetailID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FirstName", varFirstName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LastName", varLastName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);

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
            catch (Exception e)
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
        public int Delete(int varPatientID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_SA_TPatientEntry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PatientID", varPatientID);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
                int varPateintID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varSituationID,
                int OUID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            returnDataSet = new DataSet();

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SA_TPatientEntry_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientID", varPateintID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", OUID);
                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {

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
            }
        }


        public string Check_Patient_Validation(int varPatientID, int varPatientReferenceID, int varSituationID)
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Patient_Validation] (" + varPatientID + "," + varPatientReferenceID + "," + varSituationID + ")";
            return Convert.ToString(SQL_MyCommand.ExecuteScalar());
        }

        public DataSet Get_Patient_EntryDetail
 (
     string varPatientEntryNo, int varSSCID
  )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_SA_TCaseStageDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varPatientEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public DataSet Get_Patient_CaseHistory
        (
            string varPatientEntryNo
        )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_SA_TCaseHistory";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varPatientEntryNo);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public int Save_Detail(DataSet SQL_MyDataSet_Detail_Information, int varModifyByID)
        {
            int returnval = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseStageDetailID"] == 0))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_SA_TJobEntryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@BankDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDate"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperRange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperRange"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerRange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerRange"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperATCH", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperATCH"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerATCH", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerATCH"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperIPR", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperIPR"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerIPR", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerIPR"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Comment", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comment"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CasePossibleOrNoteID", Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseStageDetailID"] != 0))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "Usp_Update_SA_TJobEntryDetail";

                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@CaseStageDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseStageDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@BankDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDate"].ToString() == "" ? null : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperRange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperRange"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerRange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerRange"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperATCH", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperATCH"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerATCH", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerATCH"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UpperIPR", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperIPR"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LowerIPR", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerIPR"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Comment", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Comment"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@LowerAligner", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CasePossibleOrNoteID", Convert.ToInt64(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CasePossibleOrNoteID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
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
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }



        public int Insert_PatientEntryPreferenceDetails(BL_Common.PatientEntry_PreferenceDetailsDTO varPatientEntryPreferenceDetails, int varSituationID)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_SA_TPatientEntry_PreferenceDetails";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@PatientID", varPatientEntryPreferenceDetails.PatientID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varPatientEntryPreferenceDetails.ReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ImpressionUL", varPatientEntryPreferenceDetails.ImpressionUL);
                SQL_MyCommand.Parameters.AddWithValue("@Bite", varPatientEntryPreferenceDetails.Bite);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleUL", varPatientEntryPreferenceDetails.ModuleUL);
                SQL_MyCommand.Parameters.AddWithValue("@ImpressionLower", varPatientEntryPreferenceDetails.ImpressionLower);
                SQL_MyCommand.Parameters.AddWithValue("@ModelsLower", varPatientEntryPreferenceDetails.ModelsLower);
                SQL_MyCommand.Parameters.AddWithValue("@FullArch", varPatientEntryPreferenceDetails.FullArch);
                SQL_MyCommand.Parameters.AddWithValue("@FullArch_Qty", varPatientEntryPreferenceDetails.FullArch_Qty);
                SQL_MyCommand.Parameters.AddWithValue("@FinalImpU", varPatientEntryPreferenceDetails.FinalImpU);
                SQL_MyCommand.Parameters.AddWithValue("@FinalImpL", varPatientEntryPreferenceDetails.FinalImpL);
                SQL_MyCommand.Parameters.AddWithValue("@FrontOcclusionView", varPatientEntryPreferenceDetails.FrontOcclusionView);
                SQL_MyCommand.Parameters.AddWithValue("@RightOcclusionView ", varPatientEntryPreferenceDetails.RightOcclusionView);
                SQL_MyCommand.Parameters.AddWithValue("@LeftOcclusionView", varPatientEntryPreferenceDetails.LeftOcclusionView);
                SQL_MyCommand.Parameters.AddWithValue("@UpperOcclusalView", varPatientEntryPreferenceDetails.UpperOcclusalView);
                SQL_MyCommand.Parameters.AddWithValue("@LowerOcclusalView", varPatientEntryPreferenceDetails.LowerOcclusalView);
                SQL_MyCommand.Parameters.AddWithValue("@FrontFaceNotSmiling", varPatientEntryPreferenceDetails.FrontFaceNotSmiling);
                SQL_MyCommand.Parameters.AddWithValue("@FrontFaceSmiling", varPatientEntryPreferenceDetails.FrontFaceSmiling);
                SQL_MyCommand.Parameters.AddWithValue("@ProfileNotSmiling", varPatientEntryPreferenceDetails.ProfileNotSmiling);
                SQL_MyCommand.Parameters.AddWithValue("@ProfileSmiling", varPatientEntryPreferenceDetails.ProfileSmiling);
                SQL_MyCommand.Parameters.AddWithValue("@threeFourthFaceSmiling", varPatientEntryPreferenceDetails.threeFourthFaceSmiling);
                SQL_MyCommand.Parameters.AddWithValue("@OPG", varPatientEntryPreferenceDetails.OPG);
                SQL_MyCommand.Parameters.AddWithValue("@LatCeph ", varPatientEntryPreferenceDetails.LatCeph);
                SQL_MyCommand.Parameters.AddWithValue("@CBCT", varPatientEntryPreferenceDetails.CBCT);
                SQL_MyCommand.Parameters.AddWithValue("@Anterior", varPatientEntryPreferenceDetails.Anterior);
                SQL_MyCommand.Parameters.AddWithValue("@FullArchother", varPatientEntryPreferenceDetails.FullArchOther);
                SQL_MyCommand.Parameters.AddWithValue("@LocalOutstation", varPatientEntryPreferenceDetails.LocalOutstation);
                SQL_MyCommand.Parameters.AddWithValue("@OutstationPatientDate", varPatientEntryPreferenceDetails.OutstationPatientDate);

                SQL_MyCommand.Parameters.AddWithValue("@TentativePlan", varPatientEntryPreferenceDetails.TentativePlan);
                SQL_MyCommand.Parameters.AddWithValue("@finalmodelupper ", varPatientEntryPreferenceDetails.finalmodelupper);
                SQL_MyCommand.Parameters.AddWithValue("@finalmodellower ", varPatientEntryPreferenceDetails.finalmodellower);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varPatientEntryPreferenceDetails.CreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", varPatientEntryPreferenceDetails.ModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@Age", varPatientEntryPreferenceDetails.Age);

                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_PatientEntryPreferenceDetails
            (BL_Common.PatientEntry_PreferenceDetailsDTO varPatientEntryPreferenceDetails,
             int varSituationID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter

            )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_SA_TPatientEntry_PreferenceDetails";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientID", varPatientEntryPreferenceDetails.PatientID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varPatientEntryPreferenceDetails.ReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpressionUL", varPatientEntryPreferenceDetails.ImpressionUL);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Bite", varPatientEntryPreferenceDetails.Bite);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleUL", varPatientEntryPreferenceDetails.ModuleUL);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpressionLower", varPatientEntryPreferenceDetails.ImpressionLower);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModelsLower", varPatientEntryPreferenceDetails.ModelsLower);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FullArch", varPatientEntryPreferenceDetails.FullArch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FullArch_Qty", varPatientEntryPreferenceDetails.FullArch_Qty);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinalImpU", varPatientEntryPreferenceDetails.FinalImpU);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinalImpL", varPatientEntryPreferenceDetails.FinalImpL);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FrontOcclusionView", varPatientEntryPreferenceDetails.FrontOcclusionView);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RightOcclusionView ", varPatientEntryPreferenceDetails.RightOcclusionView);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeftOcclusionView", varPatientEntryPreferenceDetails.LeftOcclusionView);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UpperOcclusalView", varPatientEntryPreferenceDetails.UpperOcclusalView);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LowerOcclusalView", varPatientEntryPreferenceDetails.LowerOcclusalView);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FrontFaceNotSmiling", varPatientEntryPreferenceDetails.FrontFaceNotSmiling);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FrontFaceSmiling", varPatientEntryPreferenceDetails.FrontFaceSmiling);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProfileNotSmiling", varPatientEntryPreferenceDetails.ProfileNotSmiling);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProfileSmiling", varPatientEntryPreferenceDetails.ProfileSmiling);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@threeFourthFaceSmiling", varPatientEntryPreferenceDetails.threeFourthFaceSmiling);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OPG", varPatientEntryPreferenceDetails.OPG);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LatCeph ", varPatientEntryPreferenceDetails.LatCeph);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CBCT", varPatientEntryPreferenceDetails.CBCT);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Anterior", varPatientEntryPreferenceDetails.Anterior);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FullArchother", varPatientEntryPreferenceDetails.FullArchOther);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocalOutstation", varPatientEntryPreferenceDetails.LocalOutstation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutstationPatientDate", varPatientEntryPreferenceDetails.OutstationPatientDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TentativePlan", varPatientEntryPreferenceDetails.TentativePlan);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@finalmodelupper ", varPatientEntryPreferenceDetails.finalmodelupper);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@finalmodellower ", varPatientEntryPreferenceDetails.finalmodellower);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", varPatientEntryPreferenceDetails.CreatedbyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModifybyID", varPatientEntryPreferenceDetails.ModifyByID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Age", varPatientEntryPreferenceDetails.Age);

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
            catch (Exception ex)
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



        public DataSet Get_Patient_ALIGNERDASHBOARD
        (
            string varPatientEntryNo,
            int varCustomerID,
            int varStageID,
            DateTime varFromDate,
            DateTime varToDate,
            int LoginUserID,
            int CaseActionID,
            string varPatientType
        )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_SA_Aligner_Dashboard";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varPatientEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StageID", varStageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CaseActionID", CaseActionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientType", varPatientType);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public DataSet Get_Patient_ALIGNERReport
       (
           string varPatientEntryNo,
           int varCustomerID,
           int varStageID,
           DateTime varFromDate,
           DateTime varToDate,
           int LoginUserID,
           int CompanyID, int varType
       )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_SA_Aligner_Report";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varPatientEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StageID", varStageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", CompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varType);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public DataSet Get_Patient_ALIGNERReport_JobOut
      (
          int varStatusID,
          DateTime varFromDate,
          DateTime varToDate, string varEntrySource, int varOrganizationUnitID
      )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_SA_TJobOut";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntrySource", varEntrySource);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public DataSet Search_Detail_Information
       (
           int varPatientDetailID,
           int varReferenceID,
           int varPatientID
       )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SA_TPatientEntry_ProductDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientDetailID", varPatientDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientID", varPatientID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        public int Save_MIS_Information(int varReferenceID, int varPatientID, DataSet SQL_MyDataSet_Detail_Information, int varCreatedByID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PatientDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SA_TPatientEntry_ProductDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PatientID", varPatientID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PatientDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PatientDetailID"]));


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PatientDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SA_TPatientEntry_ProductDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PatientID", varPatientID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PatientDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_SA_TPatientEntry_ProductDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PatientDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PatientDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Discount", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Discount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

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
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public int Update_Case_Review(int varJobEntryID, int varReferenceID, int varCaseReview,int varSituationID)
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_common_PP_TJobEntry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CaseActionID", varCaseReview);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();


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

    }
}
