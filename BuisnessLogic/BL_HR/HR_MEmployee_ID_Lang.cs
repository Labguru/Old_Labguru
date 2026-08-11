using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_MEmployee_ID_Lang
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;

        const byte pconstDataSet_Table_HR_memployee_IdentificationDetail = 0;
        const byte pconstDataSet_Table_HR_memployee_LanguageKnownDetail = 1;

        public int Save
        (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
        )
        {
            int returnVal = 0;
            
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                returnVal = Save_Detail_Information_IdentificationDetail(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Language(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    if (returnVal == 0)
                    {
                        SQL_MyCommand.Transaction.Commit();
                    }
                    else
                    {
                        SQL_MyCommand.Transaction.Rollback();
                    }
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
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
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
               int varEmployeeID
           )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_memployee_id_lang";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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

        private int Save_Detail_Information_IdentificationDetail
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,//Grid New Code
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection
               )
        {
            int returnVal = 0;
            string varDocumentNumber, varPlaceOfIssue, varIssuingAuthority, varRemark;
            int varIdentificationDetailID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows.Count; i++)
                {
                    varDocumentNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DocumentNumber"].ToString();
                    varPlaceOfIssue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PlaceOfIssue"].ToString();
                    varIssuingAuthority = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingAuthority"].ToString();
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"]), 0, (short)i, SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString(), null, null, null, null, null, null, null, null, null,varDocumentNumber,varPlaceOfIssue,varIssuingAuthority);
                        varDocumentNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DocumentNumber1"].ToString();
                        varPlaceOfIssue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PlaceOfIssue1"].ToString();
                        varIssuingAuthority = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssuingAuthority1"].ToString();
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    }
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);


                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber", varDocumentNumber);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue", varPlaceOfIssue);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority", varIssuingAuthority);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsHijari", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IsHijari"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfIssue", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["DateOfIssue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidFrom", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["ValidFrom"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidTill", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["ValidTill"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);


                        SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@IdentificationDetailID", SqlDbType.Int));
                        SQL_MyCommand_Detail_Information.Parameters["@IdentificationDetailID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        varIdentificationDetailID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@IdentificationDetailID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, varIdentificationDetailID, 0, (short)i, true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                        //}
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_HR_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber", varDocumentNumber);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue", varPlaceOfIssue);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority", varIssuingAuthority);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IsHijari", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["IsHijari"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfIssue", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["DateOfIssue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidFrom", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["ValidFrom"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidTill", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_IdentificationDetail].Rows[i]["ValidTill"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);


                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IdentificationDetailID"]), 0, (short)i, false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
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

        public int Save_Detail_Information_Language
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_memployee_language";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]) != 0) && (bool)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["Select_Old"] == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_memployee_language";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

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
            return returnVal;
        }

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_memployee_id_lang_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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


      
            public int Check_Employee_identificationdetail_DocumentNumber
           (    int varIdentificationUserDefineTypeID,
                string varDocumentNumber,
                string varDocumentNumber1,
                int varExcludeEmployeeID
            )
       {
           int varRetValue;
           SqlCommand SQL_MyCommand = new SqlCommand();
           SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
           try
           {
               SQL_MyCommand.CommandType = CommandType.Text;
               SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               if (SQL_MyCommand.Connection.State != ConnectionState.Open)
               SQL_MyCommand.Connection.Open();
               SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_HR_memployee_identificationdetail_DocumentNumber_Exists](" + varIdentificationUserDefineTypeID + ",'" + varDocumentNumber + "','" + varDocumentNumber1 + "'," + varExcludeEmployeeID + ")";

               return varRetValue = Convert.ToInt32(SQL_MyCommand.ExecuteScalar());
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
