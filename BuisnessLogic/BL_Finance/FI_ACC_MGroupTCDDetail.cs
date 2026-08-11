using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
   public class FI_ACC_MGroupTCDDetail
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
       SqlTransaction SQL_MyTran;


       public int Insert
           (short varSoftwareSubComponentID,
               byte varLanguageID,
               string varCode,
               string varDescription,
               bool varDeactivate,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varGroupTCDCode
           )
       {
           int returnval = 0;
           int varGroupTCDID = 0;
           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandText = "usp_insert_FI_acc_mgrouptcd";
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
               SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@GroupTCDCode", SqlDbType.NVarChar, 20));
               SQL_MyCommand.Parameters["@GroupTCDCode"].Direction = ParameterDirection.Output;

               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@GroupTCDID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@GroupTCDID"].Direction = ParameterDirection.Output;


               SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }
               //New Added Code//
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               //New Added Code//

               //New Added Code//
              


               SQL_MyCommand.ExecuteNonQuery();
               varGroupTCDCode = SQL_MyCommand.Parameters["@GroupTCDCode"].Value.ToString();
               varGroupTCDID = Convert.ToInt32(SQL_MyCommand.Parameters["@GroupTCDID"].Value);

               returnval = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@GroupTCDID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
               varGroupTCDCode = "";
               varGroupTCDID = 0;

           }
           catch
           {
               returnval = -1;
               varGroupTCDCode = "";
               varGroupTCDID = 0;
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
           ( short varSoftwareSubComponentID,
                int varGroupTCDID,
               string varCode,
               string varDescription,
               bool varDeactivate,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information
           )
       {
           int returnVal = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandText = "usp_update_FI_acc_mgrouptcd";
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
               SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
               SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();

               SQL_MyCommand.Transaction = SQL_MyTran;
               //New Added Code//

               SQL_MyCommand.ExecuteNonQuery();

               //New Added Code//
               returnVal = Save_Detail_Information(varSoftwareSubComponentID, varGroupTCDID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
           (
               int varGroupTCDCodeID
           )
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandText = "usp_delete_FI_acc_mgrouptcd";
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDCodeID);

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

       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
           (short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               bool varDeactivate,
               bool varShowall,
               bool varForQuickSearch,
               out DataSet returnDataSet,
               out SqlDataAdapter returnDataAdapter)
       {
           
           try
           {
               returnDataSet = new DataSet();
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mgrouptcd";
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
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
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Showall", varShowall);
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
                  (short varSoftwareSubComponentID,
                   byte varOrganizationLanguageID,
                   byte varLoginLanguageID,
                   int varGroupTCDID
                  )
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mgrouptcddetail";
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);

               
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
               int varGroupTCDID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran)
       {
           int returnVal = 0;

           try
           {
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                       //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                       //{
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mgrouptcddetail";
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDDetailID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);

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
                   if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"].ToString() != "")
                   {
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDDetailID"].ToString()) == 0)
                           && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_mgrouptcddetail";
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                           //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                           SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                           if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                           {
                               SQL_MyCommand_DetailInformation.Connection.Open();
                           }

                           SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       }

                       //$$$ Check case for update
                       if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                       {
                           SQL_MyCommand_DetailInformation = new SqlCommand();
                           SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_mgrouptcddetail";
                           SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                           SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GroupTCDDetailID"]));
                           //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"]));
                           SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                           //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                           SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
       public bool Check_FI_acc_mgrouptcd_Deactivated(int varGroupTCDID)
       {
           bool varRetValue;
           SqlCommand SQL_MyCommand = new SqlCommand();
           try
           {
               SQL_MyCommand.CommandType = CommandType.Text;
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                   SQL_MyCommand.Connection.Open();

               SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_acc_mgrouptcd_deactivate](" + varGroupTCDID + ")";

               varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
           return varRetValue;

       }
   }
}
