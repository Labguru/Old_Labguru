using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Account
{
    class PM_ACC_TProcessEmployeeEarning
    {
        //SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_Detail_Information;//New Code
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran; //Grid New Code

        //Grid New Code
        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varEmployeeID,
                int varYearID,
                int varPeriodID
                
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PM_ACC_TProcessEmployeeEarningdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentEarning);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@YearID", varYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PeriodID", varPeriodID);
                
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }
        
        
        public int SaveDetailInformation
               (
                 System.Web.SessionState.HttpSessionState Session,
                 int varEmployeeID,
                 DataSet SQL_MyDataSet_Detail_Information,
                 SqlTransaction SQL_MyTran
                )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeEarningID"] != 0)))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PM_ACC_TProcessEmployeeEarningdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeEarningID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeEarningID"]));

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeEarningID"].ToString()) == 0)) &&
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PM_ACC_TProcessEmployeeEarningdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AssetInformationTagDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    //$$$ Check case for update 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeEarningID"].ToString()) != 0)) &&
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentAmount"].ToString()) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentAmount_Old"].ToString())))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_PM_ACC_TProcessEmployeeEarningdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AssetInformationTagDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
            return returnVal;
        }
    }
}
