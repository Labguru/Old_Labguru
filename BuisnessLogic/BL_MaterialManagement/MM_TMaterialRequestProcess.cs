using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
   public class MM_TMaterialRequestProcess
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
       SqlTransaction SQL_MyTran;

       public int Insert
           (short varSoftwareSubComponentID,
            int varReferenceID,
            byte varLanguageID,
            int varNumberingsystemID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            short varCreatedbyID,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varTransactionnumberCode)
       {
           int returnval = 0;
           int varMaterialRequestProcessID = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_MM_tmaterialrequest_process";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
               SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;
               //New Added Code//
               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@MaterialRequestProcessID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@MaterialRequestProcessID"].Direction = ParameterDirection.Output;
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
               varTransactionnumberCode = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
               varMaterialRequestProcessID = Convert.ToInt32(SQL_MyCommand.Parameters["@MaterialRequestProcessID"].Value);
               //New Added Code//
               returnval = Save_Detail_Information(varSoftwareSubComponentID, varMaterialRequestProcessID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
               varTransactionnumberCode = "";
               SQL_MyCommand.Transaction.Rollback();

           }
           catch
           {
               returnval = -1;
               varTransactionnumberCode = "";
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
           (short varSoftwareSubComponentID,
            int varMaterialRequestProcessID,
            int varReferenceID,
            string varTransactionnumber,
            DateTime varTransactiondate,
            string varReferenceNumber,
            DateTime varEntryDate,
            string varRemark,
            short varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information
            
            )
       {
           int returnVal = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_MM_tmaterialrequest_process";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceNumber", varReferenceNumber);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }

               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               //New Added Code//

               SQL_MyCommand.ExecuteNonQuery();

               //New Added Code//
               returnVal = Save_Detail_Information(varSoftwareSubComponentID, varMaterialRequestProcessID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

               if (returnVal == 0)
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
           (int varMaterialRequestProcessID, int varReferenceID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_MM_tmaterialrequest_process";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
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

       public DataSet Search
           (short varSoftwareSubcomponentID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           short varLoginUserID,
           int varMaterialRequestProcessID,
           int varReferenceID,
           int varNumberingsystemID,
           string varTransactionnumber,
           DateTime varTransactiondate,
           string varEntryNumber,
           DateTime varEntryDate,
           string varRemark,
            out SqlDataAdapter returnDataAdapter)
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tmaterialrequest_process";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceNumber", varEntryNumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);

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
           }
           returnDataAdapter = SQL_MyDataAdapter;
           return returnDataSet;
       }

       public DataSet Search_Detail_Information
         (
         short varSoftwareSubcomponentID,
            byte varOrganizationLanguageID,
            byte varLanguageID,
            int varLoginUserID,
            int varMaterialRequestProcessID,
            int varReferenceID,
            int varPurchasingOrganizationID,
            int varPurchasingGroupID,
            string varFromItemCode,
           string varToItemCode	,
           DateTime varFromMRDate	,
           DateTime varToMRDate,
           DateTime varFromNeedDate,
           DateTime varToNeedDate,
           DataSet SQL_MyDataSet_OrganizationUnit_Information,
           DataSet SQL_MyDataSet_WareHouse_Information
             )
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tmaterialrequest_processdetail";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingGroupID", varPurchasingGroupID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromItemCode", varFromItemCode);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToItemCode", varToItemCode);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromMRDate", varFromMRDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToMRDate", varToMRDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromNeedDate", varFromNeedDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToNeedDate", varFromNeedDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlGo_OU", SQL_MyDataSet_OrganizationUnit_Information.GetXml());
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlGo_WH", SQL_MyDataSet_WareHouse_Information.GetXml());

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
               int varMaterialRequestProcessID,
               int varReferenceId,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran)
       {
           int returnVal = 0;

           try
           {
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestProcessDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_tmaterialrequest_processdetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestProcessDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestProcessDetailID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceId", varReferenceId);

                       SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       //}
                   }
                   //$$$ Check case for insert 
                   if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                   {
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestProcessDetailID"].ToString()) == 0)
                               && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_tmaterialrequest_processdetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceId);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestReferenceID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SourceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SourceID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MoveToUsageSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MoveToUsageSoftwareSubComponentID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MoveToTransferRequest", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MoveToTransferRequest"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceQuantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetQuantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupByNumber", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupByNumber"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAuthorize", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAuthorize"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsShortClose", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsShortClose"]));
                        


                           SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                           if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                           {
                               SQL_MyCommand_DetailInformation.Connection.Open();
                           }

                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }
                       //$$$ Check case for update
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestProcessDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_tmaterialrequest_processdetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestProcessDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestProcessDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceId);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestProcessID", varMaterialRequestProcessID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialRequestReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialRequestReferenceID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SourceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SourceID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MoveToUsageSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MoveToUsageSoftwareSubComponentID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MoveToTransferRequest", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MoveToTransferRequest"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BalanceQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceQuantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NetQuantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingsystemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupByNumber", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupByNumber"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAuthorize", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAuthorize"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsShortClose", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsShortClose"]));

                           SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                           if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                           {
                               SQL_MyCommand_DetailInformation.Connection.Open();
                           }
                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }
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

   }
}
