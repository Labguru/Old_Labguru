using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
   public class WM_TStockReturn
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
       SqlTransaction SQL_MyTran;

       public int Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               int varCompanyID,
               int varWarehouseID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               string varRemark,
               bool varAutomaticNumberingSystem,
               out string varStockReturnTransactionNumber,
               out int varStockReturnID,
               out int varStockReturnReferenceID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_ItemAttribute_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               bool varAuthorize
           )
       {
           int returnval = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID && SQL_MyDataSet_LanguageSetting_Information != null)
               {
                   ArrayList arr = new ArrayList();
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, null, varRemark, varReferenceEntryNumber, null);
                   varRemark = arr[0].ToString();
                   varReferenceEntryNumber = arr[1].ToString();
               }

               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_wm_tStockReturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
               SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               SQL_MyCommand.Parameters.Add(new SqlParameter("@StockReturnTransactionNumber", SqlDbType.NVarChar, 20));
               SQL_MyCommand.Parameters["@StockReturnTransactionNumber"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Parameters.Add(new SqlParameter("@StockReturnID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@StockReturnID"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Parameters.Add(new SqlParameter("@StockReturnReferenceID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@StockReturnReferenceID"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }

               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;

               SQL_MyCommand.ExecuteNonQuery();
               varStockReturnTransactionNumber = SQL_MyCommand.Parameters["@StockReturnTransactionNumber"].Value.ToString();
               varStockReturnID = Convert.ToInt32(SQL_MyCommand.Parameters["@StockReturnID"].Value);
               varStockReturnReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@StockReturnReferenceID"].Value);


               if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               {
                  // BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varStockReturnID, varStockReturnReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (returnval == 0)
               {
                   returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varStockReturnID, varStockReturnReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                   if (returnval == 0 && varAuthorize == true)
                   {
                       if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varStockReturnID, varStockReturnReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                       {
                           returnval = 0;
                       }
                       else
                       {
                           returnval = -1;
                       }
                   }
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
               varStockReturnTransactionNumber = "";
               varStockReturnID = 0;
               varStockReturnReferenceID = 0;

               SQL_MyCommand.Transaction.Rollback();
           }
           catch
           {
               returnval = -1;
               varStockReturnTransactionNumber = "";
               varStockReturnID = 0;
               varStockReturnReferenceID = 0;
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
               short varSoftwareSubComponentID,
               int varStockReturnID,
               int varReferenceID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               string varRemark,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_ItemAttribute_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               bool varAuthorize
           )
       {
           int returnVal = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
               {
                   ArrayList arr = new ArrayList();
                   
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varStockReturnID, varReferenceID, null, varRemark, varReferenceEntryNumber, null);
                   varRemark = arr[0].ToString();
                   varReferenceEntryNumber = arr[1].ToString();
               }

               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_wm_tStockReturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
               SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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


               if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               {
                   //BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varStockReturnID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (returnVal == 0)
               {
                   returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varStockReturnID, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
               }
               if (returnVal == 0 && varAuthorize == true)
               {
                   if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varSoftwareSubComponentID, varStockReturnID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                   {
                       returnVal = 0;
                   }
                   else
                   {
                       returnVal = -1;
                   }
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

       public int Delete
           (
               int varStockReturnID,
               int varReferenceID
           )
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_wm_tStockReturn";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varStockReturnID,
               byte varStatusID,
               int varNumberingsystemID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               int varCompanyID,
               int varWarehouseID,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID,
               string varRemark,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter
           )
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               returnDataSet = new DataSet();
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_wm_tStockReturn";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);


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
            (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varStockReturnDetailID,
               int varReferenceID,
               int varStockReturnID,
               int varCompanyID,
               int varWarehouseID,
               bool varGetDetail,
               short varRefDocSoftwareSubComponentID,
               int varRefDocID,
               int varRefDocReferenceID
           )
       {
           DataSet returnDataSet = new DataSet();
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_tStockReturndetail";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReturnDetailID", varStockReturnDetailID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);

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
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varStockReturnID,
               int varReferenceID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               SqlConnection SQL_MyConnection
           )
       {
           int returnVal = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {
                   //$$$ Check case for delete 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                       if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_delete_WM_tStockReturndetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnID", varStockReturnID);

                           SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                           if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                           {
                               SQL_MyCommand_DetailInformation.Connection.Open();
                           }

                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }
                   }
                   //$$$ Check case for insert 
                   if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                   {
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) == 0)
                           && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_insert_WM_tStockReturndetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StandardCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StandardCost"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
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
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandText = "usp_update_WM_tStockReturndetail";
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockReturnDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockReturnDetailID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemNatureID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Item1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Item1"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StandardCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StandardCost"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                           SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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

       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
        (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varCompanyID,
            int varWarehouseID,
            int varStockReturnID,
            byte varStatusID,
            string varTransactionnumber,
            short varRefDocSoftwaresubcomponentID,
            byte varSituationID, 
            out SqlDataAdapter returnDataAdapter,
            out DataSet returnDataSet
        )
       {
           returnDataSet = new DataSet();
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_WM_tstockreturn_quicksearch";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReturnID", varStockReturnID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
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