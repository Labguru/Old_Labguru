//Checked
//Remove code from insert, update, delete , select
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_MBankCashAccountDefinition
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand_DetailInformation;
        //SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartOfAccountID,
                int varBankCashAccountID,
                bool varIsCashAccount,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                //DataSet SQL_MyDataSet_Detail_Information,
                out string varBankCashAccountDefinitionCode,
                out int varBankCashAccountDefinitionID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_ACC_MBankCashAccountDefinition";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountID", varBankCashAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@IsCashAccount", varIsCashAccount);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@BankCashAccountDefinitionCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@BankCashAccountDefinitionCode"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@BankCashAccountDefinitionID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@BankCashAccountDefinitionID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varBankCashAccountDefinitionCode = SQL_MyCommand.Parameters["@BankCashAccountDefinitionCode"].Value.ToString();
                varBankCashAccountDefinitionID = Convert.ToInt32(SQL_MyCommand.Parameters["@BankCashAccountDefinitionID"].Value);

                //New Added Code//
                //returnval = Save_Detail_Information(varSoftwareSubComponentID, varBankCashAccountDefinitionID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                //if (returnval == 0)
                //{
                //    SQL_MyCommand.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand.Transaction.Rollback();
                //}
                //New Added Code//
            }
            catch (SqlException ex)
            {
                //SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varBankCashAccountDefinitionCode = "";
                varBankCashAccountDefinitionID = 0;
                throw ex;
            }
            catch
            {
                //SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varBankCashAccountDefinitionCode = "";
                varBankCashAccountDefinitionID = 0;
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
            (short varSoftwareSubComponentID,
                int varBankCashAccountDefinitionID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartOfAccountID,
                int varBankCashAccountID,
                bool varIsCashAccount,
                int varModifyByID,
                bool varAutomaticNumberingSystem
                //DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_ACC_MBankCashAccountDefinition";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountID", varBankCashAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@IsCashAccount", varIsCashAccount);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                //returnVal = Save_Detail_Information(varSoftwareSubComponentID, varBankCashAccountDefinitionID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                //if (returnVal == 0)
                //{
                //    SQL_MyCommand.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand.Transaction.Rollback();
                //}
                ////New Added Code//
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                throw ex;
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

        public int Delete
            (int varBankCashAccountDefinitionID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_FI_ACC_MBankCashAccountDefinition";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);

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
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varCurrencyID,
                int varChartOfAccountID,
                int varBankCashAccountID,
                bool varIsCashAccount,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MBankCashAccountDefinition";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCashAccountID", varBankCashAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsCashAccount", varIsCashAccount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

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
                byte varLoginLanguageID,
                int varBankCashAccountDefinitionID
          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_mbankcashaccountdefinitiondetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);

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
            (short varSoftwareSubComponentID,
                int varBankCashAccountDefinitionID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
            //    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //    {   //$$$ Check case for delete 
            //        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
            //        {
            //            //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
            //            //{
            //            SQL_MyCommand_DetailInformation = new SqlCommand();
            //            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_fi_acc_mBankcashaccountdefinitiondetail";
            //            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
            //            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCashAccountDefinitionDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);

            //            SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            //            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
            //            {
            //                SQL_MyCommand_DetailInformation.Connection.Open();
            //            }

            //            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
            //            //}
            //        }
            //        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"].ToString()) == 0)
            //            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
            //        //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
            //        {
            //            SQL_MyCommand_DetailInformation = new SqlCommand();
            //            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_fi_acc_mBankcashaccountdefinitiondetail";
            //            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
            //            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCashAccountDefinitionID", varBankCashAccountDefinitionID);
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankChargeTypeUserDefineTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankChargeTypeUserDefineTypeID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

            //            SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            //            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
            //            {
            //                SQL_MyCommand_DetailInformation.Connection.Open();
            //            }

            //            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
            //        }

            //        //$$$ Check case for update
            //        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
            //        {
            //            SQL_MyCommand_DetailInformation = new SqlCommand();
            //            SQL_MyCommand_DetailInformation.CommandText = "usp_update_fi_acc_mBankcashaccountdefinitiondetail";
            //            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
            //            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankCashAccountDefinitionDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankCashAccountDefinitionDetailID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankChargeTypeUserDefineTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankChargeTypeUserDefineTypeID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
            //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

            //            SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            //            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
            //            {
            //                SQL_MyCommand_DetailInformation.Connection.Open();
            //            }
            //            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
            //        }
            //    }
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
    }
}