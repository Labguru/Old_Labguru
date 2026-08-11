using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_TYearEndProcess
    {

        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand;
        //SqlTransaction SQL_MyTran;

        //Grid New Code
        public DataSet Search_Detail_Information
            (
               System.Web.SessionState.HttpSessionState Session,
               int varFinancialYearID,
               int varCompanyID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_tyearendprocess";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        //Grid New Code
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOldFinancialYearID,
                int varNewFinancialYearID,
                int varNewPayrollCalendarID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;
            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YearEndProcessID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_FI_tyearendprocess";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FinancialYearID", varOldFinancialYearID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NewFinancialYearID", varNewFinancialYearID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NewPayrollCalendarID", varNewPayrollCalendarID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@YearEnd", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YearEnd"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ConfirmYearEnd", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountClose"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    else if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YearEndProcessID"].ToString()) != 0)
                        {
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_FI_tyearendprocess";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@YearEndProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YearEndProcessID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@YearEnd", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YearEnd"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ConfirmYearEnd", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountClose"]));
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
                    SQL_MyCommand_Detail_Information.Connection.Close();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_FI_TYearEndProcess
          (
              int varOldFinancialYearID,
              int varNewFinancialYearID,
              int varCompanyID,
              out bool varValid,
              out byte varOutPutSituationID,
              out string varReturnCurrencyISOCode)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.CommandText = "usp_check_Yearendprocess";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@OldFinancialYearID", varOldFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@NewFinancialYearID", varNewFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ReturnCurrencyISOCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ReturnCurrencyISOCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varReturnCurrencyISOCode = Convert.ToString(SQL_MyCommand.Parameters["@ReturnCurrencyISOCode"].Value == DBNull.Value ? "" : SQL_MyCommand.Parameters["@ReturnCurrencyISOCode"].Value);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
            }
        }

    }
}
