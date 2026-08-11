using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Admin
{
    public class Admin_TProductCorrection
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;

        public DataSet Search_Detail_Information
        (short varSoftwareSubComponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        byte varLoginRoleTypeID,
        int varLoginUserid,
        int varLoginReferenceID,
        int varLoginOrganizationUnitID,
        int varCustomerID,
        int varBranchID,
        int varDoctorID,
        DateTime varFromDate,
        DateTime varToDate,
        string varFromImpressionNo,
        string varToImpressionNo,
        string varExtra
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_ProductCorrectionDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromImpressionNo", varFromImpressionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToImpressionNo", varToImpressionNo);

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
            short varSoftwareSubComponentID,
            int varLoginUserID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewProductID"].ToString()) != 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_Admin_ProductCorrectionDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;
                        //SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProcessPlanID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varLoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@NewProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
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
    }
}

