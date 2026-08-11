using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace BL_HR
{
    public class HR_MAttendanceRule
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        DataSet SQL_ReportDataSet;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Select_HR_MAttendanceRule_Data
              (
                System.Web.SessionState.HttpSessionState Session,
                string vartype,
                string varrule,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_HR_MAttendanceRule";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Type", vartype);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Rule", varrule);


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
                objLogin_Information = null;
            }
        }

        public DataSet SelectfunctionProcess_Sequence(

                  int varLoginOrganizationUnitID,


                  DateTime varFromDate,
                  DateTime varToDate,
                  int varTransactionTypeID,
                  int varItemID,
                  int varItemGroupID,
                  int varItemTypeID,
                  int varItemCategoryID,
                  string varBarcodeNo, int varsituationid, int varShalvesID, string varTransactionNumber
                  )
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Manage_Shelves_inventory";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionTypeID", varTransactionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarcodeNo", varBarcodeNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varsituationid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShelvesID", varShalvesID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_InwardOutwardReport");

            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                //  SQL_ReportDataSet = null;
            }
            return SQL_ReportDataSet;
        }





        public DataSet Select_PP_MProcess_Process_Sequence(
              System.Web.SessionState.HttpSessionState Session,
              int varDepartmentID,
              int varSituationID,
              int varProcessID,
              int varProductionSequence
          )
        {
            DataSet returnDataSet = new DataSet();
            try
            {               
          
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MProcess_Process_Sequence";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductionSequence", varProductionSequence);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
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







        public int Department_Process_Sequence_Update
(
  System.Web.SessionState.HttpSessionState Session,
              int varDepartmentID,
              int varSituationID,
              int varProcessID,
              int varProductionSequence,
              DataSet SQL_MyDataSet_Detail_Information
 )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_Select_PP_MProcess_Process_Sequence";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                    SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                    SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@ProductionSequence", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductionSequence"]));

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();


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
            finally
            {
                if (SQL_MyCommand != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }









        public int Department_Process_Sequence_Update
            (
               System.Web.SessionState.HttpSessionState Session,
              int varDepartmentID,
              int varSituationID,
              int varProcessID,
              int varProductionSequence,
              DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                    SQL_MyCommand.CommandText = "usp_Select_PP_MProcess_Process_Sequence";
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Transaction = SQL_MyTran;


                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                    SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@ProductionSequence", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductionSequence"]));
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }
                    SQL_MyCommand.ExecuteNonQuery();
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

    

        public int Save_Detail_Information
         (System.Web.SessionState.HttpSessionState Session,
            string varruletype,
             DataSet SQL_MyDataSet_Detail_Information

         )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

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
                {   //$$$ Check case for delete 
                    SQL_MyCommand_DetailInformation.Parameters.Clear();


                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MAttendanceRule";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RuleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))

                    {

                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MAttendanceRule";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RuleID", Convert.ToString(varruletype));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAllowanceApplicable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAllowanceApplicable"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MalePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MalePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FemalePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FemalePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeIn", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeOut", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Duration", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MAttendanceRule";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RuleDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RuleID ", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RuleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsAllowanceApplicable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsAllowanceApplicable"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MalePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MalePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FemalePercentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FemalePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeIn", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeIn"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TimeOut", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TimeOut"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Duration", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Duration"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));



                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();


            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }




    }
}
