using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_General
{
    public class General_Material_Info
    {

        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlCommand SQL_MyCommand;
        SqlTransaction SQL_MyTran;
        const byte pconstDataSet_Table_General_Material_Info_RecievedLabMaterial = 0;
        const byte pconstDataSet_Table_General_Material_Info_RecievedCustomerMaterial = 1;

        public int Save
        (
            short varSoftwareSubComponentID,
            short varModuleSoftwareSubComponentID,
            int varModuleReferenceID,
            int varModuleID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedByID,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                returnVal = Save_Detail_Information(varSoftwareSubComponentID, varModuleSoftwareSubComponentID, varModuleReferenceID, varModuleID,varJobEntryID,varJobEntryReferenceID, varCreatedByID,varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnVal = ex.Number;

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
          (
              int varMaterialInformationID,
              short varModuleSoftwareSubComponentID,
              int varModuleID ,
              int varModuleReferenceID
          )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_common_Material_Info";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@MaterialInformationID", varMaterialInformationID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);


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
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }


          public int Save_Detail_Information
            (
            short varSoftwareSubComponentID,
            short varModuleSoftwareSubComponentID,
            int varModuleReferenceID,
            int varModuleID,
            int varJobEntryID,
            int varJobEntryReferenceID,
            int varCreatedByID,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            int varMaterialInformationID = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_common_Material_Info";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"].ToString()) == 0)
                          && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_common_Material_Info";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MovementTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MovementTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@MaterialInformationID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@MaterialInformationID"].Direction = ParameterDirection.Output;
                        
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varMaterialInformationID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@MaterialInformationID"].Value);

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_common_Material_Info";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialTypeID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MovementTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MovementTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
                //if (returnVal == 0)
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                //}

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                //SQL_MyCommand_DetailInformation.Transaction.Rollback();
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
                   byte varLoginLanguageId,
                   short varLoginUserID,
                   int varMaterialInformationID,
                   int varModuleReferenceID,
                   short varModuleSoftwareSubComponentID,
                   int varModuleID,
                   byte varMaterialTypeID,
                   int varMaterialID,
                    byte varMovementTypeID
                  )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_Material_Info";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialInformationID", varMaterialInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialTypeID", varMaterialTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialID", varMaterialID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MovementTypeID", varMovementTypeID);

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



        public DataSet Search_Customer_Material_Summary 
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varReferenceID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                byte varMaterialTypeID,
                int varMaterialID,
                int varCustomerID,
                bool varIncludeAllImpression,
                bool varOnlyNonZeroQuantitiy
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_MaterialSummary_BalanceQuantity_Info";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialTypeID", varMaterialTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialID", varMaterialID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeAllImpression", varIncludeAllImpression);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnlyNonZeroQuantitiy", varOnlyNonZeroQuantitiy);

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

        
        
        public DataSet TransactionNumber_ModuleWise
                  (
                    int varModuleSoftwaresubComponentID,
                    int varModuleID,
                    int varModuleReferenceID,
                    string varJobEntryNo
                  )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_PP_TJobEntry_TransactionNumber_ModuleWise";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubComponentID", varModuleSoftwaresubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);                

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





