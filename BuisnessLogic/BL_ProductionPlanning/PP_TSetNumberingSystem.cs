using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace BL_ProductionPlanning
{
   public class PP_TSetNumberingSystem
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

       public int Save_Detail_Information
           (short varSoftwareSubComponentID,
               int varModuleID,
               short varModuleSoftwareSubComponentID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information
               )
       {
           int returnVal = 0;

           try
           {
               SQL_MyCommand_DetailInformation = new SqlCommand();

               SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand_DetailInformation.Connection.Open();
               }
               SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
               SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleNumberingSystemID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                       //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                       //{
                       //SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.Parameters.Clear();
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_Common_ModuleNumberingSystem";
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleNumberingSystemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleNumberingSystemID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                      

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       //}
                   }
                   //$$$ Check case for insert 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleNumberingSystemID"].ToString()) == 0)
                           && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                       {
                           //SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.Parameters.Clear();
                           SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_Common_ModuleNumberingSystem";
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingSystemDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]); 
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                          

                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }

                       //$$$ Check case for update
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleNumberingSystemID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                       {

                           //SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.Parameters.Clear();
                           SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_Common_ModuleNumberingSystem";
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleNumberingSystemID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleNumberingSystemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingSystemDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]); 
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                           
                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }
                   }
               if (returnVal == 0)
               {
                   SQL_MyCommand_DetailInformation.Transaction.Commit();
               }
               else
               {
                   SQL_MyCommand_DetailInformation.Transaction.Rollback();
               }
               
           }
           catch (SqlException ex)
           {
               returnVal = ex.Number;
               SQL_MyCommand_DetailInformation.Transaction.Rollback();
           }
           catch
           {
               returnVal = -1;
           }
           finally
           {
               if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
               {
                   SQL_MyCommand_DetailInformation.Connection.Dispose();
               }
           }
           return returnVal;
          
       }


       public DataSet Search_Detail_Information
                 (
                 byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                short varModuleSoftwareSubComponentID,
                int varModuleID
                 )
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_Common_ModuleNumberingSystem";
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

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
