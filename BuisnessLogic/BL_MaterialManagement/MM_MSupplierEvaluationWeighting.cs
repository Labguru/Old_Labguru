//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_MSupplierEvaluationWeighting
    {
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;

        //Grid New Code
        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varPurchasingOrganizationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_msupplierevaluationweighting";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);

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
        public int SaveDetailInformation
            (
                System.Web.SessionState.HttpSessionState Session,
                int varPurchasingOrganizationID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SqlTransaction SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_mm_msupplierevaluationweighting";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierEvaluationWeightageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromUnitOfMeasureID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                        {
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_mm_msupplierevaluationweighting";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierEvaluationWeighting);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MainEvaluationCriteriaID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MainEvaluationCriteriaID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WeightPercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightPercentage)"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_MM_MSupplierEvaluationWeighting";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierEvaluationWeightageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierEvaluationWeightageID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MainEvaluationCriteriaID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MainEvaluationCriteriaID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@WeightPercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WeightPercentage)"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }
                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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
    }
}