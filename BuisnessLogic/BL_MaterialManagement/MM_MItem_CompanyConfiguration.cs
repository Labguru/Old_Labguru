//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
   public class MM_MItem_CompanyConfiguration
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;

       public int Insert
            (
            int varItemID,
            int varCompanyID,
            bool varDeactivate,
            int varAuthorizationGroupID,
            int varPurchasingValueKeyID,
            decimal varStandardCost,
            decimal varCompanyWiseAverageCost,
            int varPurchaseUOMID,
            bool varAllowNegativeStock,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_MM_mitem_companyconfiguration";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
               SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
               SQL_MyCommand.Parameters.AddWithValue("@PurchasingValueKeyID", varPurchasingValueKeyID);
               SQL_MyCommand.Parameters.AddWithValue("@StandardCost", varStandardCost);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyWiseAverageCost", varCompanyWiseAverageCost);
               SQL_MyCommand.Parameters.AddWithValue("@PurchaseUOMID", varPurchaseUOMID);
               SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
               SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
               SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
               SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
              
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

       public int Update
       (
            int varItemID,
            int varCompanyID,
            bool varDeactivate,
            int varAuthorizationGroupID,
            int varPurchasingValueKeyID,
            decimal varStandardCost,
            decimal varCompanyWiseAverageCost,
            int varPurchaseUOMID,
            bool varAllowNegativeStock,
            byte varLotSerialControlID,
            int varLotNumberingSystemID,
            int varSerialNumberingSystemID
       )
       {
           int returnVal = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_MM_mitem_companyconfiguration";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
               SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
               SQL_MyCommand.Parameters.AddWithValue("@PurchasingValueKeyID", varPurchasingValueKeyID);
               SQL_MyCommand.Parameters.AddWithValue("@StandardCost", varStandardCost);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyWiseAverageCost", varCompanyWiseAverageCost);
               SQL_MyCommand.Parameters.AddWithValue("@PurchaseUOMID", varPurchaseUOMID);
               SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
               SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
               SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
               SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }

               SQL_MyCommand.ExecuteNonQuery();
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
           (int varItemID, int varCompanyID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_MM_mitem_companyconfiguration";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
               SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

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
           (
           System.Web.SessionState.HttpSessionState Session,
           int varItemID, 
           int varCompanyID, 
               out SqlDataAdapter returnDataAdapter)
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           DataSet returnDataSet = new DataSet();

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_companyconfiguration";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
              
               returnDataAdapter = SQL_MyDataAdapter;
               SQL_MyDataAdapter.Fill(returnDataSet);
           }
           catch
           {
               returnDataSet = null;
               returnDataAdapter = null;
           }
           finally
           {
               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               objLogin_Information = null;
           }
           return returnDataSet;
       }

       public bool Check_For_MM_MITEM_CompanyConfiguration_Deactivate(int varItemID,int varCompanyID)
       {
           bool varRetValue;
           SqlCommand SQL_MyCommand = new SqlCommand();
           try
           {
               SQL_MyCommand.CommandType = CommandType.Text;
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }
               SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_mitem_companyconfiguration_deactivate](" + varItemID + ","+ varCompanyID+ ")";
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
   }
}
