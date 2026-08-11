using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_HR
{
    public class HR_tTDS
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;

        //Search_Detail_Information
        public DataSet Search_Detail_Information_TDS
                    (                      
                       int varEmployeeID, int varmonth, int varyear, int varOrganizationUnitID, int varLoginUserID
            , int VarLoginCompanyID
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Ttds";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varmonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varyear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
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
        //Save
        public int Hr_tTDS_Save_EmployeeLoan_Information
           (
               System.Web.SessionState.HttpSessionState Session,
            int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_ID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_Delete_HR_Ttds";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@TDS_ID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_ID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_ID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_Ttds";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TDS_Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadId"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);                                            
                       
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_ID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_Ttds";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        // SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TDS_ID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_ID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TDS_Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDS_Amount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadId"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        
                      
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
            return returnval;
        }

        public void IsCodeExist
        (
              int varEmployeeID,
              int varMonth,
              int varYear,
              out bool varIsExist
        )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Check_Code_ExistFor_Ttds";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyCommand.Parameters.AddWithValue("@Year", varYear);
       
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@IsExist", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IsExist"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varIsExist = Convert.ToBoolean(SQL_MyCommand.Parameters["@IsExist"].Value);

            }
            catch
            {
                varIsExist = false;

            }

            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }


        public DataSet Import_Information
           (
               string varFileType,
               string varFilePath,
                int varSSCID,
                int varAccountdefinationusagetypeID,
                System.Web.SessionState.HttpSessionState Session,
            int varLoginUserId, int varLoginCompanyId, int varOrganizationUnitId
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_HR_TEmployeeTDS";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", objLogin_Information.LocalCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinitionUsageTypeID", varAccountdefinationusagetypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", varLoginUserId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyId", varLoginCompanyId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganisaztionId", varOrganizationUnitId);

                SQL_MyDataAdapter.Fill(My_Return_DataSet);

                conn.Close();
                return My_Return_DataSet;
            }

            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                My_Return_DataSet = null;
                throw ex;
            }
        }
    }
}
