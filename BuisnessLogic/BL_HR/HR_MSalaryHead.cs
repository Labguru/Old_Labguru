using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_MSalaryHead
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;

        public int Insert
       (
            System.Web.SessionState.HttpSessionState Session,
            string varCode,
            string varDescription,
            string varPrintName,
            byte varCashflowpostingID,
            bool varIsBasicSalary,
            bool varEndOfService,
            bool varIsOpen,
            bool varIsCalculation,
            bool varDependent,
            int varSalaryheadClassificationUserDefineTypeID,
            byte varBasisID,
            decimal varValue,
            string varComment,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varSalaryHeadCode,
            out int varSalaryHeadID

       )
        {
            int returnval = 0;
            int varSoftwareSubComponentID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, 0, 0, varDescription, varPrintName, varComment);
                    varDescription = arr[0].ToString();
                    varPrintName = arr[1].ToString();
                    varComment = arr[2].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MSalaryHead";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@PrintName", varPrintName);
                SQL_MyCommand.Parameters.AddWithValue("@CashflowpostingID", varCashflowpostingID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBasicSalary", varIsBasicSalary);
                SQL_MyCommand.Parameters.AddWithValue("@EndOfService", varEndOfService);
                SQL_MyCommand.Parameters.AddWithValue("@IsOpen", varIsOpen);
                SQL_MyCommand.Parameters.AddWithValue("@IsCalculation", varIsCalculation);
                SQL_MyCommand.Parameters.AddWithValue("@Dependent", varDependent);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryheadClassificationUserDefineTypeID", varSalaryheadClassificationUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BasisId", varBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@Value", varValue);
                SQL_MyCommand.Parameters.AddWithValue("@Comment", varComment);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SalaryHeadCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SalaryHeadCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SalaryHeadID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SalaryHeadID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varSalaryHeadCode = SQL_MyCommand.Parameters["@SalaryHeadCode"].Value.ToString();
                varSalaryHeadID = Convert.ToInt32(SQL_MyCommand.Parameters["@SalaryHeadID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, 0, varSalaryHeadID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead;
                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varSalaryHeadID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
                varSalaryHeadCode = "";
                varSalaryHeadID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSalaryHeadCode = "";
                varSalaryHeadID = 0;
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
                int varSalaryHeadID,
                string varCode,
                string varDescription,
                string varPrintName,
                byte varCashflowpostingID,
                bool varIsBasicSalary,
                bool varEndOfService,
                bool varIsOpen,
                bool varIsCalculation,
                bool varDependent,
                int varSalaryheadClassificationUserDefineTypeID,
                byte varBasisID,
                decimal varValue,
                string varComment,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAutomaticNumberingSystem,
                 DataSet SQL_MyDataSet_Detail_Information
             )
        {
            int returnVal = 0;
            int varSoftwareSubComponentID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, varSalaryHeadID, 0, varDescription, varPrintName, varComment);
                    varDescription = arr[0].ToString();
                    varPrintName = arr[1].ToString();
                    varComment = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MSalaryHead";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@PrintName", varPrintName);
                SQL_MyCommand.Parameters.AddWithValue("@CashflowpostingID", varCashflowpostingID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBasicSalary", varIsBasicSalary);
                SQL_MyCommand.Parameters.AddWithValue("@EndOfService", varEndOfService);
                SQL_MyCommand.Parameters.AddWithValue("@IsOpen", varIsOpen);
                SQL_MyCommand.Parameters.AddWithValue("@IsCalculation", varIsCalculation);
                SQL_MyCommand.Parameters.AddWithValue("@Dependent", varDependent);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryheadClassificationUserDefineTypeID", varSalaryheadClassificationUserDefineTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BasisID", varBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@Value", varValue);
                SQL_MyCommand.Parameters.AddWithValue("@Comment", varComment);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead;
                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varSalaryHeadID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);


                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, 0, varSalaryHeadID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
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

        public int Delete(
                            int varSalaryHeadID
                          )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_MSalaryHead";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
        (
            System.Web.SessionState.HttpSessionState Session,
                int varSalaryHeadID,
                string varCode,
                string varDescription,
                string varPrintName,
                byte varCashflowpostingID,
                bool varIsBasicSalary,
                bool varEndOfService,
                bool varIsOpen,
                bool varIsCalculation,
                bool varDependent,
                int varSalaryheadClassificationUserDefineTypeID,
                byte varBasisID,
                decimal varValue,
                string varComment,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MSalaryHead";
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PrintName", varPrintName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashflowpostingID", varCashflowpostingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsBasicSalary", varIsBasicSalary);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndOfService", varEndOfService);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsOpen", varIsOpen);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsCalculation", varIsCalculation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Dependent", varDependent);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryheadClassificationUserDefineTypeID", varSalaryheadClassificationUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BasisID", varBasisID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Value", varValue);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Comment", varComment);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_SalaryHead_QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCodeDescription,
                byte varCashflowpostingID,
                byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_msalaryhead_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CashflowpostingID", varCashflowpostingID);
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

        public int Save_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
            int varSoftwareSubComponentID,
            int varSalaryHeadID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran
        )
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mSalaryHead_GLMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadMappingID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleTypeDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mSalaryHead_GLMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mSalaryHead_GLMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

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


        public DataSet Search_Detail_Information
        (
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        int varSalaryHeadMappingID,
        int varSalaryHeadID,
        int varLogingChartOfAccountID
        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mSalaryHead_GLMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadMappingID", varSalaryHeadMappingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LogingChartOfAccountID", varLogingChartOfAccountID);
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

    


        public bool check_HR_MSalaryHead(int varSalaryHeadID,
           int varLoginUserID,
           int varSituationID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_MSalaryHead](" + varSalaryHeadID + "," + varLoginUserID + "," + varSituationID + ")";
                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                varRetValue = false;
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

        #region MSalaryHead_CalculationValues
        public int MSalaryHead_CalculationValues_Save_Detail_Information
        (
            short varSoftwareSubComponentID,
            bool varAutomaticNumberingSystem,
            int varSalaryHeadID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            out int varCalculationValueID
           )
        {
            int returnVal = 0;
            varCalculationValueID = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_HR_MSalaryHead_CalculationValues";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValueID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueID"]) == 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_MSalaryHead_CalculationValues";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationFieldID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationFieldNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValue"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValueInPer", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueInPer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        //Output Parameter
                        SQL_MyCommand.Parameters.Add(new SqlParameter("@CalculationValueID", SqlDbType.Int));
                        SQL_MyCommand.Parameters["@CalculationValueID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.ExecuteNonQuery();

                        varCalculationValueID = Convert.ToInt32(SQL_MyCommand.Parameters["@CalculationValueID"].Value);

                        if (returnVal == 0)
                        {
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueID"]) != 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_MSalaryHead_CalculationValues";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValueID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationFieldID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationFieldNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValue"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CalculationValueInPer", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalculationValueInPer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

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
                returnVal = ex.Number;
                varCalculationValueID = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                varCalculationValueID = -1;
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

        public DataSet MSalaryHead_CalculationValues_Search_Detail_Information
       (
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varLoginOrganizationUnitID,
           byte varLoginLanguageID,
           int varSalaryHeadID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_HR_MSalaryHead_CalculationValues";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);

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


        #endregion
    }
}