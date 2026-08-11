using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Web;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MProcessPlan
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varProcessPlanCode
            )
        {
            int returnval = 0;
            int varProcessPlanID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MProcessPlan";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessPlanCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ProcessPlanCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessPlanID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@ProcessPlanID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varProcessPlanCode = SQL_MyCommand.Parameters["@ProcessPlanCode"].Value.ToString();
                varProcessPlanID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProcessPlanID"].Value);

                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varProcessPlanID,  varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varProcessPlanCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProcessPlanCode = "";
                SQL_MyCommand.Transaction.Rollback();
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

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,         
                int varProcessPlanID,
                int varReferenceID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MProcessPlan";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varProcessPlanID, varModifyByID , SQL_MyDataSet_Detail_Information, SQL_MyTran);

                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }

                
                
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public int Delete
            (
                int varProcessPlanID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MProcessPlan";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubcomponentID,
                int varReferenceID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varOrganizationUnitID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProcessPlan";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }

        public DataSet Search_Detail_Information
          (byte varOrganizationLanguageID,
            byte varLoginLanguageID,
            int varProcessPlanDetailID,
            int varProcessPlanID,
            bool varReferenceWise)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProcessPlanDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessPlanDetailID", varProcessPlanDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceWise", varReferenceWise);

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
            }
            return returnDataSet;
        }


        public int Save_Detail_Information
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varProcessPlanID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MProcessPlanDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                       

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))                        
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MProcessPlanDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);                            
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SequenceNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobStageID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Performance_BP_A", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Performance_BP_A"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Performance_BP_P", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Performance_BP_P"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMandatory"]));
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTime"].ToString() == DBNull.Value.ToString())
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTime", objLogin_Information.NullDate);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTime"]));

                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmergencyProcessTime"].ToString() == DBNull.Value.ToString())
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmergencyProcessTime", objLogin_Information.NullDate);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmergencyProcessTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmergencyProcessTime"]));
                            }

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformancePoints", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformancePoints"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageProcessTime", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageProcessTime"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MProcessPlanDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SequenceNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobStageID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Performance_BP_A", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Performance_BP_A"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Performance_BP_P", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Performance_BP_P"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsMandatory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsMandatory"]));
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTime"].ToString() == DBNull.Value.ToString())
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTime", objLogin_Information.NullDate);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessTime"]));
                                
                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmergencyProcessTime"].ToString()==DBNull.Value.ToString())
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmergencyProcessTime", objLogin_Information.NullDate);
                            }
                            else
                            {
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmergencyProcessTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmergencyProcessTime"]));
                            }

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PerformancePoints", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformancePoints"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks1"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageProcessTime", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageProcessTime"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
            return returnVal;
        }

        public bool Check_Process_Plan(int varProcessPlanID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_check_PP_MProcessPlan_Used](" + varProcessPlanID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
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

    }
}
