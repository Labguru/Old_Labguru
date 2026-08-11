//CHANGED BY HEMANT
using System;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_ACC_MCommissionAccountDefination
    {
        //SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;


        //public int Insert
        //    (System.Web.SessionState.HttpSessionState Session,
        //        string varCode,
        //        string varDescription,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information,
        //        out string varCommissionAccountDefinationCode
        //    )
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    int returnval = 0;
        //    int varCommissionAccountDefinationID = 0;
        //    try
        //    {
        //        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
        //        {
        //            ArrayList arr = new ArrayList();
        //            arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, 0, 0, varDescription);
        //            varDescription = arr[0].ToString();
        //        }

        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandText = "usp_insert_FI_ACC_MCommissionAccountDefination";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination);
        //        SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.RoleTypeID);
        //        SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
        //        SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
        //        SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
        //        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
        //        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

        //        //Output Parameter
        //        SQL_MyCommand.Parameters.Add(new SqlParameter("@CommissionAccountDefinationCode", SqlDbType.NVarChar, 20));
        //        SQL_MyCommand.Parameters["@CommissionAccountDefinationCode"].Direction = ParameterDirection.Output;


        //        //New Added Code//
        //        //Output Parameter
        //        SQL_MyCommand.Parameters.Add(new SqlParameter("@CommissionAccountDefinationID", SqlDbType.Int));
        //        SQL_MyCommand.Parameters["@CommissionAccountDefinationID"].Direction = ParameterDirection.Output;
        //        //New Added Code//

        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
        //        SQL_MyCommand.Transaction = SQL_MyTran;


        //        SQL_MyCommand.ExecuteNonQuery();
        //        varCommissionAccountDefinationCode = SQL_MyCommand.Parameters["@CommissionAccountDefinationCode"].Value.ToString();
        //        varCommissionAccountDefinationID = Convert.ToInt32(SQL_MyCommand.Parameters["@CommissionAccountDefinationID"].Value.ToString());

        //        if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
        //        {
        //            returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, 0, varCommissionAccountDefinationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
        //        }

        //        if (returnval == 0)
        //        {
        //            returnval = Save_Detail_Information(Session, varCommissionAccountDefinationID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
        //        }

        //        if (returnval == 0)
        //        {
        //            SQL_MyCommand.Transaction.Commit();
        //        }
        //        else
        //        {
        //            SQL_MyCommand.Transaction.Rollback();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //        varCommissionAccountDefinationCode = "";
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //        varCommissionAccountDefinationCode = "";
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Dispose();
        //        }
        //        objLogin_Information = null;
        //    }
        //    return returnval;
        //}


        //public int Update
        //    (System.Web.SessionState.HttpSessionState Session,
        //        int varCommissionAccountDefinationID,
        //        string varCode,
        //        string varDescripiton,
        //        bool varAutomaticNumberingSystem,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_LanguageSetting_Information
        //    )
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    int returnVal = 0;

        //    try
        //    {
        //        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
        //        {
        //            ArrayList arr = new ArrayList();
        //            if (SQL_MyDataSet_LanguageSetting_Information == null)
        //            {
        //                //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, varCommissionAccountDefinationID, 0);
        //            }
        //            arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, varCommissionAccountDefinationID, 0, varDescripiton);
        //            varDescripiton = arr[0].ToString();
        //        }


        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandText = "usp_update_FI_ACC_MCommissionAccountDefination";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@CommissionAccountDefinationID", varCommissionAccountDefinationID);
        //        SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
        //        SQL_MyCommand.Parameters.AddWithValue("@Description", varDescripiton);
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
        //        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
        //        SQL_MyCommand.Transaction = SQL_MyTran;

        //        SQL_MyCommand.ExecuteNonQuery();


        //        if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
        //        {
        //            BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, 0, varCommissionAccountDefinationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
        //        }

        //        if (returnVal == 0)
        //        {
        //            returnVal = Save_Detail_Information(Session, (int)SQL_MyCommand.Parameters["@CommissionAccountDefinationID"].Value, SQL_MyDataSet_Detail_Information, SQL_MyTran);
        //        }

        //        if (returnVal == 0)
        //        {
        //            SQL_MyCommand.Transaction.Commit();
        //        }
        //        else
        //        {
        //            SQL_MyCommand.Transaction.Rollback();
        //        }

        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //        objLogin_Information = null;
        //    }
        //    return returnVal;
        //}

        //public int Delete
        //    (
        //        int varCommissionAccountDefinationCodeID
        //    )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandText = "usp_delete_FI_ACC_MCommissionAccountDefination";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@CommissionAccountDefinationID", varCommissionAccountDefinationCodeID);

        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyCommand.ExecuteNonQuery();
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return returnval;
        //}

        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
        //    (System.Web.SessionState.HttpSessionState Session,
        //        int varCommissionAccountDefinationID,
        //        string varCode,
        //        string varDescription,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {

        //        returnDataSet = new DataSet();
        //        SQL_MyDataAdapter = new SqlDataAdapter();

        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MCommissionAccountDefination";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CommissionAccountDefinationID", varCommissionAccountDefinationID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);

        //        returnDataAdapter = SQL_MyDataAdapter;
        //        SQL_MyDataAdapter.Fill(returnDataSet);

        //        if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        else
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //        returnDataAdapter = null;
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        objLogin_Information = null;
        //    }
        //}



        #region NewCode

        public DataSet Search_Detail_Information
             (System.Web.SessionState.HttpSessionState Session,
                     int varCommissionAccountDefinationID,
                     int varParentCommissionGroupID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mcommissionaccountdefination";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CommissionAccountDefinationID", varCommissionAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCommissionGroupID", varParentCommissionGroupID);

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
                int varParentCommissionGroupID,
                DataSet SQL_MyDataSet_Detail_Information
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mcommissionaccountdefination";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommissionAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentCommissionGroupID", varParentCommissionGroupID);


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_mcommissionaccountdefination";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentCommissionGroupID", varParentCommissionGroupID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartofaccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartofaccountID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_mcommissionaccountdefination";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommissionAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartofaccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartofaccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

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

         public int Delete
            (
                int varParentCommissionGroupID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;

            try
            {
                 for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mcommissionaccountdefination";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommissionAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommissionAccountDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentCommissionGroupID", varParentCommissionGroupID);


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        SQL_MyCommand_DetailInformation.Transaction.Commit();
                 }
                
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnval;
        }



        #endregion

         public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
            (
             System.Web.SessionState.HttpSessionState Session,
             int varCommissionAccountDefinationID,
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
                 SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mcommissionaccountdefination_quicksearch";
                 SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                 SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                 if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                 {
                     SQL_MyDataAdapter.SelectCommand.Connection.Close();
                 }
                 SQL_MyDataAdapter.SelectCommand.Connection.Open();
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CommissionAccountDefinationID", varCommissionAccountDefinationID);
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
    }
}
