using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class Fi_acc_TPageLockingSystem
    {
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Save_Detail_Information_UserMapping(
                DataSet SQL_MYDATA_SET,
                int varLoginUserID
        )
        {
            int returnVal = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                for (int i = 0; i < SQL_MYDATA_SET.Tables[0].Rows.Count; i++)
                {
                    if (((bool)SQL_MYDATA_SET.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MYDATA_SET.Tables[0].Rows[i]["PageLockSystemID"] != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Fi_acc_tPageLockingSystem";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubcomponentID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["SoftwareSubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsLock", Convert.ToByte(SQL_MYDATA_SET.Tables[0].Rows[i]["Select"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageLockSystemID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["PageLockSystemID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varLoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //if (((bool)SQL_MYDATA_SET.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MYDATA_SET.Tables[0].Rows[i]["PageLockSystemID"] != 0) && ((bool)SQL_MYDATA_SET.Tables[0].Rows[i]["IsLock"] == true))
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_update_Fi_acc_tPageLockingSystem";
                    //    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubcomponentID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["SoftwareSubcomponentID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsLock", Convert.ToByte(SQL_MYDATA_SET.Tables[0].Rows[i]["Select"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageLockSystemID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["PageLockSystemID"]));

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varLoginUserID);

                    //    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }
                    //    SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    if (returnVal == 0)
                    {
                        SQL_MyCommand_DetailInformation.Transaction.Commit();
                    }
                    else
                    {
                        SQL_MyCommand_DetailInformation.Transaction.Rollback();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnVal;
        }


        public DataSet Search
            (
            byte varOrganizationLanguageID, byte varLoginLanguageID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Fi_acc_tPageLockingSystem";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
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
            }
            return returnDataSet;
        }


        public DataSet Fi_acc_TPageLockingSystem_USer_Search()
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Fi_Acc_TPageLockingSystem_ExceptionalUserMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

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
            }
            return returnDataSet;
        }


        public int Save_Exceptionaluser_Information(DataSet SQL_MyDataSet_Detail_Information, int varCreatedByID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionalUserMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Fi_Acc_TPageLockingSystem_ExceptionalUserMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionalUserMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionalUserMappingID"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionalUserMappingID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Fi_Acc_TPageLockingSystem_ExceptionalUserMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionalUserMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Fi_Acc_TPageLockingSystem_ExceptionalUserMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionalUserMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionalUserMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }


        public int Save_Detail_Information_Select(DataSet SQL_MYDATA_SET, int varCreatedByID)
        {
            int returnVal = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                for (int i = 0; i < SQL_MYDATA_SET.Tables[0].Rows.Count; i++)
                {
                    if (((bool)SQL_MYDATA_SET.Tables[0].Rows[i]["Select"] != (bool)SQL_MYDATA_SET.Tables[0].Rows[i]["IsLock"]))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Fi_acc_tPageLockingSystem";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubcomponentID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["SoftwareSubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsLock", Convert.ToByte(SQL_MYDATA_SET.Tables[0].Rows[i]["Select"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageLockSystemID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["PageLockSystemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }


        public int Update_financialyear(System.Web.SessionState.HttpSessionState Session, int varFinancialyearID, bool varLockEntireLabguru, int varLoginUserID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_MCompanyFinancialYear";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinancialYearID", varFinancialyearID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@situationID", 0);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LockEntireLabguru", varLockEntireLabguru);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginUserID",varLoginUserID);
                
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                if (returnVal == 0)
                {
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        public DataSet FinancialYear_Search(int varFinancialyearID, bool varLockEntireLabguru,int varLoginUserID)
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_update_Admin_MCompanyFinancialYear";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinancialYearID", varFinancialyearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@situationID", 1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LockEntireLabguru", varLockEntireLabguru);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID",varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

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
            }
            return returnDataSet;
        }


        public DataSet ACCRUAL_SETUP_Search(System.Web.SessionState.HttpSessionState Session)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MIS_ACCRUAL_SETUP";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccrualID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", objLogin_Information.NullDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Amount", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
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
            }
            return returnDataSet;
        }


        public int Save_Accrual_setup_Select(DataSet SQL_MYDATA_SET, int varCreatedByID)
        {
            int returnVal = 0;

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                for (int i = 0; i < SQL_MYDATA_SET.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandText = "usp_select_FI_ACC_MIS_ACCRUAL_SETUP";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", Convert.ToInt32(SQL_MYDATA_SET.Tables[0].Rows[i]["AccrualID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SituationID", 1);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MYDATA_SET.Tables[0].Rows[i]["Date"] == System.DBNull.Value ? objLogin_Information.NullDate : SQL_MYDATA_SET.Tables[0].Rows[i]["Date"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MYDATA_SET.Tables[0].Rows[i]["Amount"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginUserID", varCreatedByID);
                    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }

    }
}

