using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_ACC_MEmployeedeductionAccountDefination
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAgainstAdvancePayment,
                int varEmployeeEarningAccountDefinationID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varEmployeeDeductionAccountDefinationCode)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnval = 0;
            int varEmployeeDeductionAccountDefinationID = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, 0, 0, varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_FI_ACC_MEmployeeDeductionAccountDefination";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@AgainstAdvancePayment", varAgainstAdvancePayment);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningAccountDefinationID", varEmployeeEarningAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeDeductionAccountDefinationCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@EmployeeDeductionAccountDefinationCode"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeDeductionAccountDefinationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@EmployeeDeductionAccountDefinationID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varEmployeeDeductionAccountDefinationCode = SQL_MyCommand.Parameters["@EmployeeDeductionAccountDefinationCode"].Value.ToString();
                varEmployeeDeductionAccountDefinationID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeDeductionAccountDefinationID"].Value.ToString());
                //New Added Code//

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, 0, varEmployeeDeductionAccountDefinationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varEmployeeDeductionAccountDefinationID, SQL_MyDataSet_DetailInformation, SQL_MyTran, SQL_MyCommand.Connection);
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
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnval = ex.Number;
                varEmployeeDeductionAccountDefinationCode = "";
            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnval = -1;
                varEmployeeDeductionAccountDefinationCode = "";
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
                int varEmployeeDeductionAccountDefinationID,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                bool varAgainstAdvancePayment,
                int varEmployeeEarningAccountDefinationID,
                bool varAutomaticNumberingSystem,
                bool varUpdateRefDocData,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, varEmployeeDeductionAccountDefinationID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, varEmployeeDeductionAccountDefinationID, 0, varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_FI_ACC_MEmployeeDeductionAccountDefination";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@AgainstAdvancePayment", varAgainstAdvancePayment);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeEarningAccountDefinationID", varEmployeeEarningAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData", varUpdateRefDocData);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination, 0, varEmployeeDeductionAccountDefinationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                //New Added Code//
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, (int)SQL_MyCommand.Parameters["@EmployeeDeductionAccountDefinationID"].Value, SQL_MyDataSet_DetailInformation, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.Transaction.Rollback();
                returnVal = ex.Number;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnVal = -1;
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
            (
                int varEmployeeDeductionAccountDefinationID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_ACC_MEmployeeDeductionAccountDefination";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (System.Web.SessionState.HttpSessionState Session,
                int varEmployeeDeductionAccountDefinationID,
                string varCode,
                string varDescription,
                int varSalaryHeadID,
                int varEmployeeEarningAccountDefinationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MEmployeeDeductionAccountDefination";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeEarningAccountDefinationID", varEmployeeEarningAccountDefinationID);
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
        public DataSet Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                int varEmployeeDeductionAccountDefinationID,
                int varEmployeeDeductionAccountDefinationDetailID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MEmployeeDeductionAccountDefinationdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationDetailID", varEmployeeDeductionAccountDefinationDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);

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

        public int Save_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                int varSupplierGroupAccountID,
                DataSet SQL_MyDataSet_DetailInformation,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmployeeDeductionAccountDefinationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_ACC_MEmployeeDeductionAccountDefinationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmployeeDeductionAccountDefinationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varSupplierGroupAccountID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmployeeDeductionAccountDefinationDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SupplierGroupAccountDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_ACC_MEmployeeDeductionAccountDefinationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varSupplierGroupAccountID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ChartOfAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmployeeDeductionAccountDefinationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_ACC_MEmployeeDeductionAccountDefinationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmployeeDeductionAccountDefinationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ChartOfAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
         (
            System.Web.SessionState.HttpSessionState Session,
            int varEmployeeDeductionAccountDefinationID,
            string varCodeDescription,
            byte varSituationID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MEmployeeDeductionAccountDefination_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MEmployeeDeductionAccountDefination);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionAccountDefinationID", varEmployeeDeductionAccountDefinationID);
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

        public bool Check_HR_MSalaryHead_EmployeeDeduction_exist(
               System.Web.SessionState.HttpSessionState Session,
               int varSalaryHeadID,
               int varEmployeeDeductionAccountDefinationID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_msalaryhead_EmployeeDeduction_exist](" + varSalaryHeadID + "," + varEmployeeDeductionAccountDefinationID + ")";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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




        #region
        public int Miscellaneous_Account_Defination
           (
               System.Web.SessionState.HttpSessionState Session,
               short varCreatedbyID,
               short varModifyByID,
               DataSet SQL_MyDataSet_EmpAccount_Information
            )
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int returnval = 0;
                try
                {
                    for (int i = 0; i < SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["MiscellaneousAccountDefinationID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_fi_acc_Miscellaneous_Account_Defination";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand.Parameters.AddWithValue("@MiscellaneousAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["MiscellaneousAccountDefinationID"]));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["MiscellaneousAccountDefinationID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_fi_acc_Miscellaneous_Account_Defination";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                            SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CreditDebitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"]));
                            SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["MiscellaneousAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_fi_acc_Miscellaneous_Account_Defination";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            //SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                            SQL_MyCommand.Parameters.AddWithValue("@MiscellaneousAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["MiscellaneousAccountDefinationID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@TCDAccountDefinationDetailID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["TCDAccountDefinationDetailID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["ChartOfAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CreditDebitID", Convert.ToByte(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["CreditDebitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                            SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["EffectiveTo"]));
                            SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_EmpAccount_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", varCreatedbyID);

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


        public DataSet Search_Miscellaneous_Account_Defination(int varLoginUserId, int varLoginCompanyId,int varOrganizationUnitId)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_Miscellaneous_Account_Defination";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", varLoginUserId); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyId", varLoginCompanyId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitId", varOrganizationUnitId);
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

             
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open(); 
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
        #endregion
    }
}
