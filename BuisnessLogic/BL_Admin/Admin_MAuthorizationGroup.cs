using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Admin
{
   public class Admin_MAuthorizationGroup
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_Detail_Information;
       SqlTransaction SQL_MyTran; //Grid New Code

       public int Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               string varCode,
               string varDescription,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information, //Grid New Code
               out string varAuthorizationCode,
               DataSet SQL_MyDataSet_LanguageSetting_Information
           )
       {

           int returnval = 0;
           int varauthorizationgroupID; //Grid New Code
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
               {
                   ArrayList arr = new ArrayList();
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, 0, 0, varDescription);
                   varDescription = arr[0].ToString();
               }

               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_Admin_mauthorizationgroup";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup);
               SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@AuthorizationGroupCode", SqlDbType.VarChar, 15));
               SQL_MyCommand.Parameters["@AuthorizationGroupCode"].Direction = ParameterDirection.Output;

               //Grid New Code
               //Output Parameter 
               SQL_MyCommand.Parameters.Add(new SqlParameter("@authorizationgroupID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@authorizationgroupID"].Direction = ParameterDirection.Output;
               //Grid New Code

               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }

               //Grid New Code
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               //Grid New Code
               SQL_MyCommand.ExecuteNonQuery();
               varAuthorizationCode = (SQL_MyCommand.Parameters["@AuthorizationGroupCode"].Value.ToString());
               varauthorizationgroupID = Convert.ToInt32(SQL_MyCommand.Parameters["@authorizationgroupID"].Value); //Grid New Code

               //Grid New Code
               returnval = Save_Detail_Information(Session, varauthorizationgroupID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
               if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               {
                   //BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, 0, varauthorizationgroupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               }

               if (returnval == 0)
               {
                   SQL_MyCommand.Transaction.Commit();
               }
               else
               {
                   SQL_MyCommand.Transaction.Rollback();
               }
               //Grid New Code
           }
           catch (SqlException ex)
           {
               returnval = ex.Number;
               varAuthorizationCode = "";
               SQL_MyCommand.Transaction.Rollback();
           }
           catch
           {
               returnval = -1;
               varAuthorizationCode = "";
               SQL_MyCommand.Transaction.Rollback();
           }
           finally
           {
               if (SQL_MyCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyCommand.Connection.Close();
               }
               objLogin_Information = null;
           }
           return returnval;
       }


       public int Update
           (
               System.Web.SessionState.HttpSessionState Session,
               int varauthorizationgroupID,
               string varCode,
               string varDescription,
               bool varAutomaticNumberingSystem, 
               DataSet SQL_MyDataSet_Detail_Information ,//Grid New Code
               DataSet SQL_MyDataSet_LanguageSetting_Information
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
                   if (SQL_MyDataSet_LanguageSetting_Information == null)
                   {
                       //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, varauthorizationgroupID, 0);
                   }
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, varauthorizationgroupID, 0, varDescription);
                   varDescription = arr[0].ToString();
               }

               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_Admin_mauthorizationgroup";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@authorizationgroupID", varauthorizationgroupID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
              
               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }
               //Grid New Code
               SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
               SQL_MyCommand.Transaction = SQL_MyTran;
               //Grid New Code

               SQL_MyCommand.ExecuteNonQuery();

               //Grid New Code
               returnVal = Save_Detail_Information(Session, varauthorizationgroupID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
               if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               {
                   //returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup,0, varauthorizationgroupID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran,SQL_MyCommand.Connection);
               }
               if (returnVal == 0)
               {
                   SQL_MyCommand.Transaction.Commit();
               }
               else
               {
                   SQL_MyCommand.Transaction.Rollback();
               }
               //Grid New Code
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
                   SQL_MyCommand.Connection.Close();
               }
               objLogin_Information = null;
           }
           return returnVal;
       }

       public int Delete(int varauthorizationgroupID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_Admin_mauthorizationgroup";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@authorizationgroupID", varauthorizationgroupID);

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
               SQL_MyCommand.Connection.Close();
           }
           return returnval;
       }

       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               returnDataSet = new DataSet();
               SQL_MyDataAdapter = new SqlDataAdapter();


               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mauthorizationgroup";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
               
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

       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
         (  
           System.Web.SessionState.HttpSessionState Session,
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
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MAuthorizationGroup_quicksearch";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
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
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               objLogin_Information = null;
           }
       }

       //Grid New Code
       public DataSet Search_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
                int varauthorizationgroupID)
       {
           DataSet returnDataSet = new DataSet();
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mauthorizationgroup_user_mapping";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@authorizationgroupID", varauthorizationgroupID);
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
               objLogin_Information = null;
           }
           return returnDataSet;
       }
       //Grid New Code

       //Grid New Code
       public int Save_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
                int varauthorizationgroupID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
       {
           int returnVal = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           try
           {
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {   //$$$ Check case for delete 
                   if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["authorizationgroupID"] != 0))
                   {
                       SQL_MyCommand_Detail_Information = new SqlCommand();
                       SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mauthorizationgroup_user_mapping";
                       SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                       SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@authorizationgroupID", varauthorizationgroupID);
                       SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", (short)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]);

                       SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_Detail_Information.Connection.Open();
                       }

                       SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                   }
                   //$$$ Check case for insert 
                   if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["authorizationgroupID"] == 0))
                   {
                       SQL_MyCommand_Detail_Information = new SqlCommand();
                       SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mauthorizationgroup_usermapping";
                       SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                       SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@authorizationgroupID", varauthorizationgroupID);
                       SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", (short)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]);
                       SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);

                       SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_Detail_Information.Connection.Open();
                       }

                       SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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
           //finally
           //{
           //    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
           //    {
           //        SQL_MyCommand_Detail_Information.Connection.Close();
           //    }
           //    objLogin_Information = null;
           //}
           return returnVal;
       }
       //Grid New Code

       public bool Check_Admin_MAuthorizationGroup_User_Mapped(System.Web.SessionState.HttpSessionState Session, int varAuthorizationGroupID, short varModuleSoftwaresubcomponentID, int varModuleID, int varModuleReferenceID, short varLoginUserID, byte varSituationID)
       {
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

           bool varRetValue;
           SqlCommand SQL_MyCommand = new SqlCommand();
           SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
           try
           {
               SQL_MyCommand.CommandType = CommandType.Text;
               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyCommand.Connection.Open();
               }
               SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_Admin_mauthorizationgroup_User_Mapped](" + varAuthorizationGroupID + "," + varModuleSoftwaresubcomponentID + "," + varModuleID + "," + varModuleReferenceID + "," + varLoginUserID + "," + varSituationID + ")";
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
                   SQL_MyCommand.Connection.Close();
               }
           }
       }

   }
}
