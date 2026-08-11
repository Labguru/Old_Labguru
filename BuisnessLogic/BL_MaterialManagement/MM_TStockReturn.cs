using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
   public class MM_TStockReturn
   {

       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
       SqlTransaction SQL_MyTran;

       public int Insert
              (short varSoftwareSubComponentID,
                   int varReferenceID,
                   byte varLanguageID,
                   byte varTransactionTypeID,
                   int varNumberingsystemID,
                   string varTransactionNo,
                   DateTime varTransactionDate,
                   string varReferenceEntryNo,
                   DateTime varEntryDate,
                   short varRefDocSoftwareSubComponentID,
                   string varRefDocNo,
                   int varWarehouseID,
                   int varReceivedFromOrganizationUnitID,
                   string varParticulars,
                   short varCreatedbyID,
                   short varModifyByID,
                   bool varAutomaticNumberingSystem,
                   DataSet SQL_MyDataSet_Detail_Information,
                   out string varTransactionCode,
                   out int varStockReturnID)
       {
           int returnval = 0;
           varStockReturnID = 0;
           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_MM_tstockreturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactionTypeID);
               SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNo);
               SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocnumber", varRefDocNo);
               SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyCommand.Parameters.AddWithValue("@ReceivedFromOrganizationUnitID", varReceivedFromOrganizationUnitID);
               SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedbyID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@TransactionCode", SqlDbType.NVarChar, 20));
               SQL_MyCommand.Parameters["@TransactionCode"].Direction = ParameterDirection.Output;

               //New Added Code//
               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@StockReturnID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@StockReturnID"].Direction = ParameterDirection.Output;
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
               varTransactionCode = SQL_MyCommand.Parameters["@TransactionCode"].Value.ToString();
               varStockReturnID =  Convert.ToInt32(SQL_MyCommand.Parameters["@StockReturnID"].Value);
               //New Added Code//
               returnval = Save_Detail_Information(varSoftwareSubComponentID, varStockReturnID, varReferenceID, varLanguageID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);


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
               returnval = ex.Number;
               varTransactionCode = "";
           }
           catch
           {
               returnval = -1;
               varTransactionCode = "";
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
               int varStockReturnID,
               int varReferenceID,
                byte varLoginLanguageID,
               byte varTransactionTypeID,
               string varTransactionNo,
               DateTime varTransactionDate,
               string varReferenceEntryNo,
               DateTime varEntryDate,
               int varWarehouseID,
               int varReceivedFromOrganizationUnitID,
               string varParticulars,
               short varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
       )
       {
           int returnVal = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_MM_tstockreturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactionTypeID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNo);
               SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyCommand.Parameters.AddWithValue("@ReceivedFromOrganizationUnitID", varReceivedFromOrganizationUnitID);
               SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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

               //New Added Code//
               returnVal = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@StockReturnID"].Value,varReferenceID,varLoginLanguageID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
           (int varStockReturnID, int varReferenceID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_MM_tstockreturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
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
           (   int varReferenceID,
               short varSoftwareSubcomponentID,
               byte varOrganizationLanguageID,
               byte varLanguageID,
               byte varTransactionTypeID,
               int varNumberingsystemID,
               string varTransactionNo,
               DateTime varTransactionDate,
               string varReferenceEntryNo,
               DateTime varReferenceEntryDate,
               Int16 varRefDocSoftwareSubComponentID,
               string varParticulars,
               out SqlDataAdapter returnDataAdapter)
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tstockreturn";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactiontypeID", varTransactionTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionNo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntrynumber", varReferenceEntryNo);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);

               returnDataAdapter = SQL_MyDataAdapter;
               SQL_MyDataAdapter.Fill(returnDataSet);
           }
           catch 
           {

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
               byte varOrganizationLanguageID,
               byte varLanguageID,
               int varStockReturnID,
               int varReferenceID
                )
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tstockreturndetail";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }
               
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
               int varStockReturnID,
               int varReferenceID,
               byte varLoginLanguageID,
               short varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran)
       {
           int returnVal = 0;

           try
           {
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                       //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                       //{
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_tstockreturndetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) == 0)
                           && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                       //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMGroupDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_tstockreturndetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Particulars", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Particulars"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Particulars1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Particulars1"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                           SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                           if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                           {
                               SQL_MyCommand_DetailInformation.Connection.Open();
                           }

                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }

                       //$$$ Check case for update
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_tstockreturndetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Particulars", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Particulars"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Particulars1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Particulars1"]);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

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