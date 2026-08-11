using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_TYearEndProcess
    {

        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
       
        //Grid New Code
        public DataSet Search_Detail_Information
            (
               System.Web.SessionState.HttpSessionState Session,
               int varFinancialYearID,
               int varCompanyID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_tyearendprocess";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinancialYearID", varFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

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


        //Grid New Code
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int returnVal = 0;
            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyCreditConfigurationID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_FI_mcompany_credit_configuration";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", varCompanyID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerCategoryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerCategoryID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerGroupID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerGroupID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreditLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditLimit"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CheckLimitAtTransaction", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CheckLimitAtTransaction"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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

        public DataSet FI_ACC_TYearEnd_Process
          (
            System.Web.SessionState.HttpSessionState Session,
            int varOldFinancialYearID,
            int varNewFinancialYearID,
            int varCompanyID,
            bool varYearclose,
            bool varConfirmYearend,
            int varModifyByID
          )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_PP_Account_Yearendprocess";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OldFinancialYearID", varOldFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NewFinancialYearID", varNewFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Yearclose", varYearclose);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConfirmYearend", varConfirmYearend);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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


    }
}
