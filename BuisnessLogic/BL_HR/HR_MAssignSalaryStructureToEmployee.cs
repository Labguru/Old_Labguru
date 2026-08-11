using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_HR
{
    public class HR_MAssignSalaryStructureToEmployee
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                bool varVersion,
                bool varActive,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MAssignSalaryStructureToEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_Earning(Session, varEmployeeID, varVersionNo, SQL_MyDataSet_Detail_Earning_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, varVersion, true, varUpdateReferenceData, SQL_MyTran, SQL_MyCommand.Connection);

                    returnval = Save_Detail_Information_Deduction(Session, varEmployeeID, varVersionNo, SQL_MyDataSet_Detail_Deduction_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, varVersion, true, varUpdateReferenceData, SQL_MyTran, SQL_MyCommand.Connection);

                    if (returnval == 0 && varVersion == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, varEmployeeID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), 0, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }

                    if (returnval == 0 && varActive == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, varEmployeeID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }
                }
                if (returnval == 0)
                {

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

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varActive,
                bool varUpdateReferenceData,
                DataSet SQL_MyDataSet_Detail_Earning_Information,
                DataSet SQL_MyDataSet_Detail_Deduction_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MAssignSalaryStructureToEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateReferenceData);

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
                    returnVal = Save_Detail_Information_Earning(Session, varEmployeeID, varVersionNo, SQL_MyDataSet_Detail_Earning_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, false, false, varUpdateReferenceData, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Deduction(Session, varEmployeeID, varVersionNo, SQL_MyDataSet_Detail_Deduction_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, false, false, varUpdateReferenceData, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0 && varActive == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, varEmployeeID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, SQL_MyTran,SQL_MyCommand.Connection) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
                    }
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
            (int varAssignHeadToSalaryStructureID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MAssignSalaryStructureToEmployee";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MAssignSalaryStructureToEmployee_Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEmployeeID,
                int varSalaryStructureID,
                byte varStatusID,
                byte varVersionNo,
                bool varVersionWise,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MAssignSalaryStructureToEmployee";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);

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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                (
                    System.Web.SessionState.HttpSessionState Session,
                    string varCodeDescription,
                    Byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MAssignSalaryStructureToEmployee_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

        public int Save_Detail_Information_Earning
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeID,
               int varVersionNo,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
               bool varVersion,
               bool varFromInsert,
               bool varUpdateReferenceData,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
           )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   
                    //$$$ Check case for delete 
                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignHeadToSalaryStructure_EarningID"]) != 0 && varVersion == false)
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_massignsalarystructuretoemployee_Earning";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignHeadToSalaryStructure_EarningID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignHeadToSalaryStructure_EarningID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);

                    //    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}

                    if (varFromInsert == true || varVersion == true || varUpdateReferenceData == true)
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_massignsalarystructuretoemployee_Earning";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VersionNo", varVersionNo);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }
                    //$$$ Check case for update
                    else
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_massignsalarystructuretoemployee_Earning";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran,SQL_MyCommand_DetailInformation.Connection);
                        //}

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

        public DataSet Search_Earning_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeID,
               int varSalaryStructureID,
               byte varVersionNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_massignsalarystructuretoemployee_Earning";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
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


        public int Save_Detail_Information_Deduction
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeID,
               int varVersionNo,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
               bool varVersion,
               bool varFromInsert,
               bool varUpdateReferenceData,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
           )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignHeadToSalaryStructure_DeductionID"]) != 0)
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_massignsalarystructuretoemployee_Deduction";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignHeadToSalaryStructure_DeductionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignHeadToSalaryStructure_DeductionID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);

                    //    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    if ( varFromInsert == true || varVersion == true || varUpdateReferenceData == true )
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_massignsalarystructuretoemployee_Deduction";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VersionNo", varVersionNo);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }
                    else
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_massignsalarystructuretoemployee_Deduction";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee, 0, varEmployeeID, 0, Convert.ToInt16(i + 1), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran,SQL_MyCommand_DetailInformation.Connection);
                        //}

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

        public DataSet Search_Deduction_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               int varEmployeeID,
               int varSalaryStructureID,
               byte varVersionNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_massignsalarystructuretoemployee_Deduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignSalaryStructureToEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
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

    }
}
