using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_General
{
    public class Common_ULanguageSettingForAddCont
    {
        //public static int Save_Other_Language_Information_AddressContact
        //    (   short varSoftwareSubComponentID,
        //        int varModuleID,
        //        int varModuleReferenceID,
        //        short varCreatedByID,
        //        short varModifyByID,
        //        DataTable SQL_MyDataTable,
        //        SqlTransaction SQL_MyTran)
        //{
        //    SqlCommand SQL_MyCommand;
          
        //    int returnVal = 0;

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
        //        {
        //            if ((Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) == 0) && SQL_MyDataTable.Rows[i]["Charvalue"].ToString() != "")
                        
        //                {
        //                    SQL_MyCommand = new SqlCommand();
        //                    SQL_MyCommand.CommandText = "usp_insert_Admin_mclassdetailInformation_I18N";
        //                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                    SQL_MyCommand.Transaction = SQL_MyTran;

        //                    SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@InfoTypeID", SQL_MyDataTable.Rows[i]["InfoTypeID"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
        //                    SQL_MyCommand.Parameters.AddWithValue("@ClassAttributeID", SQL_MyDataTable.Rows[i]["ClassAttributeID"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@CharValue", SQL_MyDataTable.Rows[i]["CharValue"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID",varCreatedByID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

        //                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                    {
        //                        SQL_MyCommand.Connection.Open();
        //                    }

        //                    SQL_MyCommand.ExecuteNonQuery();
        //                }
        //                else if (Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) != 0 && SQL_MyDataTable.Rows[i]["CharValue"].ToString() != SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString())
                             
        //                    {
        //                        SQL_MyCommand = new SqlCommand();
        //                        SQL_MyCommand.CommandText = "usp_update_Admin_mclassdetailInformation_I18N";
        //                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                        SQL_MyCommand.Transaction = SQL_MyTran;

        //                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
        //                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
        //                        SQL_MyCommand.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToByte(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()));
        //                        SQL_MyCommand.Parameters.AddWithValue("@CharValue", SQL_MyDataTable.Rows[i]["CharValue"].ToString());
        //                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
        //                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                        {
        //                            SQL_MyCommand.Connection.Open();
        //                        }

        //                        SQL_MyCommand.ExecuteNonQuery();
        //                    }

        //            else if (Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) != 0 && SQL_MyDataTable.Rows[i]["CharValue"].ToString() == "")
        //            {
        //                SQL_MyCommand = new SqlCommand();
        //                SQL_MyCommand.CommandText = "usp_delete_Admin_mclassdetailInformation_I18N";
        //                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand.Transaction = SQL_MyTran;

        //                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ClassDetailInformationID", Convert.ToByte(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()));
        //                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand.Connection.Open();
        //                }

        //                SQL_MyCommand.ExecuteNonQuery();
        //            }
        //            }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    return returnVal;
        //}

        //public DataSet Search
        //    (  
        //        byte varOrganizationlanguageID,
        //        byte varLoginLanguageID,
        //        short varLoginUserID,
        //        short varSoftwareSubcomponentID, 
        //        int varModuleID,
        //        int varModuleReferenceID)
        //{
        //    SqlDataAdapter SQL_MyDataAdapter;
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclassdetailInformation_I18N";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationlanguageID", varOrganizationlanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch(Exception ex)
        //    {
        //        returnDataSet = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        SQL_MyDataAdapter = null;
        //    }
        //    return returnDataSet;
        //}
    }
}
