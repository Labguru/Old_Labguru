using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace BL_SalesDistribution
{
    public class SD_MAssignCommissionGroupToSalesOrg
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran; //Grid New Code

        public DataSet Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                int varAssignCommissionGroupToSOID,
                int varCompanyID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_massigncommissiongrouptosalesorganization";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_SDConfig);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssignCommissionGroupToSalesOrganizationID", varAssignCommissionGroupToSOID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);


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

        public byte Check_SD_AssignCommissionGroupToSalesOrg
            (
                int varAssignCommissionGroupToSalesOrgID,
                DateTime varEffectiveTo,
                byte varSituationID
            )
        {
            byte varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyCommand.Parameters.AddWithValue("@AssignCommissionGroupToSalesOrganizationID", varAssignCommissionGroupToSalesOrgID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_SD_massigncommissiongrouptosalesorganization](@AssignCommissionGroupToSalesOrganizationID, @EffectiveTo, @SituationID)";

                varRetValue = Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;

        }

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0; 
            string varRemark = "";
            string varRemark1 = "";

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand.CommandText = "usp_delete_SD_massigncommissiongrouptosalesorganization";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@AssignCommissionGroupToSalesOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]);

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"].ToString()) == 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"].ToString()) != 0)
                          && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand.CommandText = "usp_insert_SD_massigncommissiongrouptosalesorganization";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MAssignCommissionGroupToSalesOrg);
                        SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                        SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DistributionChannelID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@ParentCommissionGroupID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentCommissionGroupID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"].ToString()) != 0))
                    {
                        SQL_MyCommand.CommandText = "usp_update_SD_massigncommissiongrouptosalesorganization";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@AssignCommissionGroupToSalesOrganizationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                        SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DistributionChannelID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@ParentCommissionGroupID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentCommissionGroupID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                        SQL_MyCommand.ExecuteNonQuery();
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
