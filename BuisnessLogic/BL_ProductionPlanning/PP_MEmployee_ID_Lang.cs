using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MEmployee_ID_Lang
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;

        const byte pconstDataSet_Table_pp_memployee_IdentificationDetail = 0;
        const byte pconstDataSet_Table_pp_memployee_LanguageKnownDetail = 1;

        public int Save
        (
            short varSoftwareSubComponentID,
            int varEmployeeID,
            int varCreatedByID,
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

                returnVal = Save_Detail_Information_IdentificationDetail(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Language(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                SQL_MyCommand.CommandText = "usp_delete_pp_memployee_id_lang";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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

        private int Save_Detail_Information_IdentificationDetail
            (short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran
               )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_pp_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);


                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_pp_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DocumentNumber"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DocumentNumber1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["PlaceOfIssue"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["PlaceOfIssue1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IssuingAuthority"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IssuingAuthority1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfIssue", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DateOfIssue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidFrom", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["ValidFrom"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidTill", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["ValidTill"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Remark1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_pp_memployee_identificationdetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DocumentNumber"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentNumber1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DocumentNumber1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["PlaceOfIssue"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PlaceOfIssue1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["PlaceOfIssue1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IssuingAuthority"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IssuingAuthority1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["IssuingAuthority1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfIssue", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["DateOfIssue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidFrom", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["ValidFrom"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidTill", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["ValidTill"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_IdentificationDetail].Rows[i]["Remark1"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);


                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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

        public int Save_Detail_Information_Language
            (short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_pp_memployee_language";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]) != 0) && (bool)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["Select_Old"] == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_pp_memployee_language";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_pp_memployee_LanguageKnownDetail].Rows[i]["LanguageID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varEmployeeID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_memployee_id_lang_detail";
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
    }
}
