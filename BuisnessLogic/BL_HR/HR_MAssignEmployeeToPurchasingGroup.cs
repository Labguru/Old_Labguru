using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_MAssignEmployeeToPurchasingGroup
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;



        public DataSet Search_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session, 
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_massignemployeetopurchasinggroup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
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
                SQL_MyCommand.CommandText = "usp_delete_hr_memployee_Assignemployeetopurchasinggroup";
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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                int varEmployeeID,
                DataSet SQL_MyDataSet_Detail_Information
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                //SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] != 0))
                    {
                        //SQL_MyCommand_Detail_Information = new SqlCommand();
                        //SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_massignemployeetopurchasinggroup";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingGroupID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchasingGroupID"]);

                        //SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_Detail_Information.Connection.Open();
                        //}

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"] == 0))
                    {
                        //SQL_MyCommand_Detail_Information = new SqlCommand();
                        //SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_massignemployeetopurchasinggroup";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingGroupID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchasingGroupID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);

                        //SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_Detail_Information.Connection.Open();
                        //}

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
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
                objLogin_Information = null;
            }
            return returnVal;
        }

    }
}
