using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_HR
{
    public class HR_MAssignHeadToSalaryStructure
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                byte varVersionNo,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                bool varMapToExitPayRoll,
                bool varCarryOver,
                bool varTaxable,
                bool varTaxProjection,
                decimal varNonTaxableUpTo,
                byte varNonTaxableUpToDurationID,
                byte varRoundTypeID,
                string varComments,
                out int varAssignHeadToSalaryStructureID,
                bool varFromAuthorized
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_hr_massignheadtosalarystructure";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure));
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@PrintName", varPrintName);
                SQL_MyCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
                SQL_MyCommand.Parameters.AddWithValue("@ValidTo", varValidTo);
                SQL_MyCommand.Parameters.AddWithValue("@CalculatorBasisID", varCalculatorBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@CalculatorTypeID", varCalculatorTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCalculatorID", varReferenceCalculatorID);
                SQL_MyCommand.Parameters.AddWithValue("@MapToExitPayRoll", varMapToExitPayRoll);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@Taxable", varTaxable);
                SQL_MyCommand.Parameters.AddWithValue("@TaxProjection", varTaxProjection);
                SQL_MyCommand.Parameters.AddWithValue("@NonTaxableUpTo", varNonTaxableUpTo);
                SQL_MyCommand.Parameters.AddWithValue("@NonTaxableUpToDurationID", varNonTaxableUpToDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssignHeadToSalaryStructureID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@AssignHeadToSalaryStructureID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                //New Added Code//
                SQL_MyCommand.ExecuteNonQuery();
                varAssignHeadToSalaryStructureID = Convert.ToInt32(SQL_MyCommand.Parameters["@AssignHeadToSalaryStructureID"].Value);

                if (varFromAuthorized == true && returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, varAssignHeadToSalaryStructureID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran,SQL_MyCommand.Connection);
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
            catch(SqlException ex)
            {
                returnval = ex.Number;
                varAssignHeadToSalaryStructureID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varAssignHeadToSalaryStructureID = 0;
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
                int varAssignHeadToSalaryStructureID,
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                bool varMapToExitPayRoll,
                bool varCarryOver,
                bool varTaxable,
                bool varTaxProjection,
                decimal varNonTaxableUpTo,
                byte varNonTaxableUpToDurationID,
                byte varRoundTypeID,
                string varComments,
                bool varFromAuthorized
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_hr_massignheadtosalarystructure";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PrintName", varPrintName);
                SQL_MyCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
                SQL_MyCommand.Parameters.AddWithValue("@ValidTo", varValidTo);
                SQL_MyCommand.Parameters.AddWithValue("@CalculatorBasisID", varCalculatorBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@CalculatorTypeID", varCalculatorTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCalculatorID", varReferenceCalculatorID);
                SQL_MyCommand.Parameters.AddWithValue("@MapToExitPayRoll", varMapToExitPayRoll);
                SQL_MyCommand.Parameters.AddWithValue("@CarryOver", varCarryOver);
                SQL_MyCommand.Parameters.AddWithValue("@Taxable", varTaxable);
                SQL_MyCommand.Parameters.AddWithValue("@TaxProjection", varTaxProjection);
                SQL_MyCommand.Parameters.AddWithValue("@NonTaxableUpTo", varNonTaxableUpTo);
                SQL_MyCommand.Parameters.AddWithValue("@NonTaxableUpToDurationID", varNonTaxableUpToDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (varFromAuthorized == true && returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure, varAssignHeadToSalaryStructureID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran,SQL_MyCommand.Connection);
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

        public int Delete
            (
                int varAssignHeadToSalaryStructureID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_hr_massignheadtosalarystructure";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);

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

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varAssignHeadToSalaryStructureID,
                int varSalaryStructureID,
                int varSalaryHeadID,
                byte varStatusID,
                byte varVersionNo,
                bool varVersionNoWise,
                string varPrintName,
                DateTime varValidFrom,
                DateTime varValidTo,
                byte varCalculatorBasisID,
                byte varCalculatorTypeID,
                int varReferenceCalculatorID,
                byte varRoundTypeID,
                string varComments,
                out SqlDataAdapter returnDataAdapter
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_massignheadtosalarystructure";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAssignHeadToSalaryStructure));
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssignHeadToSalaryStructureID", varAssignHeadToSalaryStructureID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryStructureID", varSalaryStructureID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNoWise", varVersionNoWise);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PrintName", varPrintName);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidTo", varValidTo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculatorBasisID", varCalculatorBasisID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculatorTypeID", varCalculatorTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCalculatorID", varReferenceCalculatorID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comments", varComments);
               returnDataAdapter = SQL_MyDataAdapter;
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
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               objLogin_Information = null;
           }
           returnDataAdapter = SQL_MyDataAdapter;
           return returnDataSet;
        }
    }
}
