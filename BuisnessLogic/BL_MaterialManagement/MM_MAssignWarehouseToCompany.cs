//Checked 24/07/2010
//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_MAssignWarehouseToCompany
    {
        // SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran; //Grid New Code

        public DataSet Search_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
           int varWarehouseID
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mwarehouse_company";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", objLogin_Information.LoginUserID);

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
                int varWarehouseID,
                DataSet SQL_MyDataSet_Detail_Information
            )
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                

                int returnVal = 0;

                try
                {
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {   //$$$ Check case for delete 
                        if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseCompanyID"] != 0))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mwarehouse_company";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            //SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseCompanyID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseCompanyID"]);

                            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        }

                        //$$$ Check case for insert 
                        if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseCompanyID"] == 0))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_MM_mwarehouse_company";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            //SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouseCompanyMapping);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                finally
                {
                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Dispose();
                    }
                    objLogin_Information = null;
                }
            return returnVal;
        }
    }
}
