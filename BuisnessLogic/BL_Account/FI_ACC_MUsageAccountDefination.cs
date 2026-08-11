//CHANGED BY HEMANT
using System;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public sealed class FI_ACC_MUsageAccountDefination
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran; //Grid New Code

        public DataSet Search_Detail_Information
        (
            System.Web.SessionState.HttpSessionState Session,
		    byte varUsageID  
            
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MUsageAccountDefination";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);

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
        (System.Web.SessionState.HttpSessionState Session,
            byte varUsageID,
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"].ToString()) != 0))
                        {

                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_ACC_MUsageAccountDefination";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UsageAccountDefinationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageID);
                                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartofaccountID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        // if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_ACC_MUsageAccountDefination";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                           // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MUsageAccountDefination);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartofaccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartofaccountID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);



                            SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_ACC_MUsageAccountDefination";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UsageAccountDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccountDefinationUsageTypeID", varUsageID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ChartofaccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChartofaccountID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CreditDebitID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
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
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Delete
           (               
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandText = "usp_delete_FI_acc_musageaccountdefination";
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@UsageAccountDefinationID",  Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UsageAccountDefinationID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@AccountDefinationUsageTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountDefinationUsageTypeID"]));

                    SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();
                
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
