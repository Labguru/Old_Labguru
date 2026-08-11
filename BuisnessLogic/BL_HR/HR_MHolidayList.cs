using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_HR
{
   public class HR_MHolidayList
   {
       SqlCommand SQL_MyCommand;
       SqlDataAdapter SQL_MyDataAdapter;
       SqlCommand SQL_MyCommand_DetailInformation;
       SqlTransaction SQL_MyTran;

       public int Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               short varCreatedbyID,
               short varModifyByID,
               bool varAutomaticNumberingSystem,
               out string varGeneralHolidayCode,                
               out int varGeneralHolidayID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
           
           )
       {
           int returnval = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
               {
                   ArrayList arr = new ArrayList();
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varDescription);
                   varDescription = arr[0].ToString();
               }
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_insert_HR_mgeneralholiday";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
               SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
               SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
               SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

               //Output Parameter
               SQL_MyCommand.Parameters.Add(new SqlParameter("@GeneralHolidayCode", SqlDbType.NVarChar, 20));
               SQL_MyCommand.Parameters["@GeneralHolidayCode"].Direction = ParameterDirection.Output;

               SQL_MyCommand.Parameters.Add(new SqlParameter("@GeneralHolidayID", SqlDbType.Int));
               SQL_MyCommand.Parameters["@GeneralHolidayID"].Direction = ParameterDirection.Output;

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
               varGeneralHolidayCode = SQL_MyCommand.Parameters["@GeneralHolidayCode"].Value.ToString();
               varGeneralHolidayID = Convert.ToInt32(SQL_MyCommand.Parameters["@GeneralHolidayID"].Value);

               //New Added Code//
               returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varGeneralHolidayID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
               //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               //{
               //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varGeneralHolidayID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               //}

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
               varGeneralHolidayCode = "";
               varGeneralHolidayID= 0;
               SQL_MyCommand.Transaction.Rollback();
           }
           catch
           {
               returnval = -1;
               varGeneralHolidayCode = "";
               varGeneralHolidayID = 0;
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
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varGeneralHolidayID,
            string varCode,
            string varDescription,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information,
           DataSet SQL_MyDataSet_LanguageSetting_Information, 
           DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
            
           )
       {
           int returnVal = 0;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
               {
                   ArrayList arr = new ArrayList();
                   
                   arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varGeneralHolidayID, 0, varDescription);
                   varDescription = arr[0].ToString();
               }
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_update_HR_mgeneralholiday";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@GeneralHolidayID", varGeneralHolidayID);
               SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
               SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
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
               returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varGeneralHolidayID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
               //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
               //{
               //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varGeneralHolidayID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
               //}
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
                   SQL_MyCommand.Connection.Close();
               }
           }
           return returnVal;
       }

       public int Delete
           (int varHolidayListID)
       {
           int returnval = 0;

           try
           {
               SQL_MyCommand = new SqlCommand();
               SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyCommand.CommandText = "usp_delete_HR_mgeneralholiday";
               SQL_MyCommand.CommandType = CommandType.StoredProcedure;

               SQL_MyCommand.Parameters.AddWithValue("@GeneralHolidayID", varHolidayListID);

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

       public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
           (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varGeneralHolidayID,
            string varCode,
            string varDescription,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
           )
       {
           returnDataSet = new DataSet();
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mgeneralholiday";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralHolidayID", varGeneralHolidayID);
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


       public DataSet Search_Detail_Information
           (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varGeneralHolidayDetailID,
            int varGeneralHolidayID
           )
       {
           DataSet returnDataSet = new DataSet();

           try
           {
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mgeneralholidaydetail";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Open();
               }
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralHolidayDetailID", varGeneralHolidayDetailID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralHolidayID", varGeneralHolidayID);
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
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varGeneralHolidayID,
                short varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,              
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
            )
       {
           int returnVal = 0;
           int varGeneralHolidayDetailID;
           string varHolidaylist;
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
               {
                   varHolidaylist = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString();

                   //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                   //{
                   //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"]), 0, Convert.ToInt16(i + 1), SQL_MyTran,SQL_MyTran.Connection, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString());
                   //    varHolidaylist = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString();
                   //}

                   if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"].ToString() != "" && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                   {
                      
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mgeneralholidaydetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralHolidayDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralHolidayID", varGeneralHolidayID);

                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       //}
                   }
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                   {
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mgeneralholidaydetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralHolidayID", varGeneralHolidayID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NationalHoliday", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NationalHoliday"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID",objLogin_Information.LoginUserID);
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                       SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@GeneralHolidayDetailID", SqlDbType.Int));
                       SQL_MyCommand_DetailInformation.Parameters["@GeneralHolidayDetailID"].Direction = ParameterDirection.Output;

                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }

                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                       varGeneralHolidayDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@GeneralHolidayDetailID"].Value);

                       //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                       //{
                       //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)varSoftwareSubComponentID, 0, varGeneralHolidayDetailID, 0, Convert.ToInt16(i + 1), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                       //}
                   }

                   //$$$ Check case for update
                   if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                   {
                       SQL_MyCommand_DetailInformation = new SqlCommand();
                       SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                       SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mgeneralholidaydetail";
                       SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralHolidayDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString()));                       
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NationalHoliday", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NationalHoliday"]));
                       SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                       SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                       if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                       {
                           SQL_MyCommand_DetailInformation.Connection.Open();
                       }
                       SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                       
                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralHolidayDetailID"]), 0, Convert.ToInt16(i + 1), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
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
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            string varCodeDescription,
            byte varSituationID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
          )
       {

           returnDataSet = new DataSet();
           BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
           

           try
           {
               objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
               SQL_MyDataAdapter = new SqlDataAdapter();
               SQL_MyDataAdapter.SelectCommand = new SqlCommand();
               SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
               SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mgeneralholiday_quicksearch";
               SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
               SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

               if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
               {
                   SQL_MyDataAdapter.SelectCommand.Connection.Close();
               }
               SQL_MyDataAdapter.SelectCommand.Connection.Open();

               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
               SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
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
           }
       }






   }
}
