//CHANGED BY HEMANT
using System;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_AA_MDepreciationRuleAssigment
    {

        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;


        public int Delete
            (
                int varAssetRuleAssignmentID,
                int varDepreciationCategoryID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_fi_aa_massetruleassignment";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetRuleAssignmentID", varAssetRuleAssignmentID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);


                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                if (returnval == 0)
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
                returnval = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnval = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnval;
        }

        public DataSet Search_Detail_Information
           (
                System.Web.SessionState.HttpSessionState Session,
                int varDepreciationCategoryID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_AA_MAssetRuleAssignment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);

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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varDepreciationCategoryID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            int varAssetRuleAssignmentID;
            string varRemark = "";
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    //sudhir
                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"]), 0, (short)i, SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString(), null, null, null);
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    //}

                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //{   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_AA_MAssetRuleAssignment";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetRuleAssignmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_AA_MAssetRuleAssignment";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationRulesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationRulesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveDate"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@AssetRuleAssignmentID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@AssetRuleAssignmentID"].Direction = ParameterDirection.Output;

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varAssetRuleAssignmentID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@AssetRuleAssignmentID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment, 0, varAssetRuleAssignmentID, 0, (short)i, true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_AA_MAssetRuleAssignment";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetRuleAssignmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationRulesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationRulesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveDate"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpiryDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpiryDate"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetRuleAssignmentID"]), 0, (short)i, false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }
                }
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

        public bool Check_DepreciationCategory_DepreciationRule_AssetClass_Valid(int varDepreciationCategoryID, int varDepreciationRulesID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_DepreciationCategory_DepreciationRule_AssetClass_Valid](" + varDepreciationCategoryID + "," + varDepreciationRulesID + ")";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }
    }
}
