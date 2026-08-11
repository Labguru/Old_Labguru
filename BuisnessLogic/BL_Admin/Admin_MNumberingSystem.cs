using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Admin
{
    public class Admin_MNumberingSystem
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
                
        public int Insert
            (   short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCompanyID,
                int varOrganizationUnitID,
                short varModuleSoftwareSubComponentID,
                bool varManualNumberingtype,
                bool varManualNumberingtypeIsDefault,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Common_NumberingSystem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemSSCID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ManualNumberingtype", varManualNumberingtype);
                SQL_MyCommand.Parameters.AddWithValue("@ManualNumberingtypeIsDefault", varManualNumberingtypeIsDefault);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@NumberingsystemID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@NumberingsystemID"].Direction = ParameterDirection.Output;
                
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                
                SQL_MyCommand.ExecuteNonQuery();

                returnval = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@NumberingsystemID"].Value, varLoginLanguageID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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

        public int Update
            (
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varNumberingsystemID,
                bool varManualNumberingtype,
                bool varManualNumberingtypeIsDefault,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;
            
            try{
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Common_NumberingSystem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@ManualNumberingtype", varManualNumberingtype);
                SQL_MyCommand.Parameters.AddWithValue("@ManualNumberingtypeIsDefault", varManualNumberingtypeIsDefault);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@NumberingsystemID"].Value, varLoginLanguageID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
            (int varNumberingsystemID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Common_NumberingSystem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Scope
    (
        System.Web.SessionState.HttpSessionState Session,
        short varSoftwareComponentID,
        short varSoftwareSubComponentID,
        out DataSet returnDataSet)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_Auto_softwaresubcomponent";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareComponentID", varSoftwareComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayBlank", false);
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
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (   byte varLoginLanguageID,
                int varCompanyID,
                int varOrganizationUnitID,
                short varSoftwareSubComponentID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_NumberingSystem";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);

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

        public DataSet Search_Scope
            (   byte varLoginLanguageID,
                int varSoftwareComponentID,
                short varSoftwareSubComponentID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_Auto_softwaresubcomponent";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareComponentID", varSoftwareComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayBlank", false);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch(Exception ex) 
            {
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

        public DataSet Search_Detail_Information
           (    short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varLoginReferenceID,
                int varNumberingsystemDetailID,
                int varNumberingsystemID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_NumberingSystemDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);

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


        public int Save_Detail_Information
            (   short varSoftwareSubComponentID,
                int varNumberingsystemID,
                byte varLoginLanguageID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Common_NumberingSystemDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Common_NumberingSystemDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Code", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Prefix", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Prefix"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Suffix", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Suffix"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Startingfrom", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Startingfrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]));//added bY VivEk
                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutomaticNumberingsystemDetail", false);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Common_NumberingSystemDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Code", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Prefix", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Prefix"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Suffix", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Suffix"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Startingfrom", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Startingfrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"])); //added bY VivEk
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AutomaticNumberingsystemDetail", false);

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

         public DataSet SearchForDescription
            (   
               short varSoftwareSubComponentID,
                int varNumberingsystemDetailID,
               out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_NumberingSystemForDescription";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingtypeID", varNumberingsystemDetailID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch(Exception ex)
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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

         public bool Check_Numbering_System_Detail_Used(int varNumberingSystemDetailID)
         {

             bool varRetValue;
             SqlCommand SQL_MyCommand = new SqlCommand();
             try
             {
                 SQL_MyCommand.CommandType = CommandType.Text;
                 SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                 SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                 if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                 {
                     SQL_MyCommand.Connection.Open();
                 }
                 SQL_MyCommand.CommandText = "select [dbo].[fn_Common_NumberingSystemDetail_Used](" + varNumberingSystemDetailID + ")";

                 varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
             }

             catch (Exception)
             {
                 varRetValue = true;
             }
             finally
             {
                 if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                 {
                     SQL_MyCommand.Connection.Dispose();
                 }
             }
             return varRetValue;
         }

         public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful NumberingSystem_Quicksearch
             (
                 System.Web.SessionState.HttpSessionState Session,
                 int varCompanyID,
                 int varOrganizationUnitID,
                 int varWarehouseID,
                 int varPurchasingOrganizationID,
                 int varSalesOrganizationID,
                 short varModuleSoftwareSubComponentID,
                 int varParentNumberingsystemID,
                 int varNumberingSystemID,
                 string varCodeDescription,
                 byte varSituationID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
         {
             returnDataSet = new DataSet();
             BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
             objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

             try
             {
                 SQL_MyDataAdapter = new SqlDataAdapter();
                 SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                 SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                 SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_numberingsystem_quicksearch";
                 SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                 SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                 if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                 {
                     SQL_MyDataAdapter.SelectCommand.Connection.Close();
                 }
                 SQL_MyDataAdapter.SelectCommand.Connection.Open();

                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentNumberingsystemID", varParentNumberingsystemID);
                 SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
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
