using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MSalesZone
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;



        public DataSet MSalesZones_mapping
       (
          int SalesZoneID

       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSalesZoneDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesZoneID", SalesZoneID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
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
         (System.Web.SessionState.HttpSessionState Session,
              int SalesZoneID,
              int varCreatedByID, int varModifyByID,
             DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran
         )
        {
            int returnval = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_PP_MSalesZoneDetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesZoneDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesZoneID", SalesZoneID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {

                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_MSalesZoneDetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesZoneID", SalesZoneID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;


                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                    {

                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_PP_MSalesZoneDetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesZoneDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesZoneID", SalesZoneID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));


                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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
                returnval = ex.Number;
            }
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }


        public int Insert
           (System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,

               int varCreatedByID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varSalesZoneCode,
               out int varSalesZoneID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MSalesZone";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SalesZoneCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SalesZoneCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@SalesZoneID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@SalesZoneID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varSalesZoneCode = SQL_MyCommand.Parameters["@SalesZoneCode"].Value.ToString();
                varSalesZoneID = Convert.ToInt32(SQL_MyCommand.Parameters["@SalesZoneID"].Value.ToString());
                if (returnval == 0)
                {
                    Save_Detail_Information(Session, varSalesZoneID, varCreatedByID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varSalesZoneCode = "";
                varSalesZoneID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSalesZoneCode = "";
                varSalesZoneID = 0;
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
       (System.Web.SessionState.HttpSessionState Session,
            int varZoneID,
           string varCode,
           string varDescription,
           int varModifyByID,
           bool varAutomaticNumberingSystem,
          DataSet SQL_MyDataSet_Detail_Information,
          bool varIsDeactivate
           )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MSalesZone";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", varZoneID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);

                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                Save_Detail_Information(Session, varZoneID, varModifyByID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }



        public int Delete
            (int varSalesZoneID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MSalesZone";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", varSalesZoneID);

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
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSalesZone";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);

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
            catch (Exception ex)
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




        public string fn_check_SalesZoneExist(int varSalesZoneID, int varEmployeeID, int varSituationID, DateTime varEffectiveFrom, DateTime varEffectiveTo)
        {
            string varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", varSalesZoneID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_SalesZoneExist](@SalesZoneID,@EmployeeID,@SituationID,@EffectiveFrom,@EffectiveTo)";

                return varRetValue = SQL_MyCommand.ExecuteScalar().ToString();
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





        public DataSet Search_Detail_Information_target
  (
          System.Web.SessionState.HttpSessionState Session,
          int varEmployeeID,
          int varCalendarID,
          decimal varLastFinancialYearTarget,
          decimal varCurrentFinancialYearTarget,
          string varRemark, int varSituationID, int varPreviousCalendarID, decimal varGrowth, out decimal varLastYearSale
            , int varSalesTargetTypeID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSalesZone_Target";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LastFinancialYearTarget", varLastFinancialYearTarget);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrentFinancialYearTarget", varCurrentFinancialYearTarget);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreCalendarID", varPreviousCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Growth", varGrowth);
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LastYearSale", SqlDbType.Decimal, 20));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LastYearSale"].Direction = ParameterDirection.Output;
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTargetTypeID", varSalesTargetTypeID);

                SQL_MyDataAdapter.Fill(returnDataSet);

                varLastYearSale = Convert.ToDecimal(SQL_MyDataAdapter.SelectCommand.Parameters["@LastYearSale"].Value);
            }
            catch
            {
                varLastYearSale = 0;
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



        public int target_Save_Detail_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int varCalendarID, int varSalesTargetTypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            SQL_MyCommand = new SqlCommand();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();

                        SQL_MyCommand.CommandText = "usp_select_PP_MSalesZone_Target";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@TargetID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SaleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LastFinancialYearTarget", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LastFinancialYearTarget"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CurrentFinancialYearTarget", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrentFinancialYearTarget"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                        SQL_MyCommand.Parameters.AddWithValue("@SituationID", 2); //for update
                        SQL_MyCommand.Parameters.AddWithValue("@SalesTargetTypeID", varSalesTargetTypeID);
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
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
            finally
            {
                if (SQL_MyCommand.Connection != null && SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }



        public int Save_Information_MCustomer_Branch_ZoneMapping
        (
            System.Web.SessionState.HttpSessionState Session, int CustomerBranchID,
             int varCreatedByID, int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_Branch_ZoneMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", CustomerBranchID);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_Branch_ZoneMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", CustomerBranchID);
                        SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                        && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_Branch_ZoneMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", CustomerBranchID);
                        SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesZoneID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        //SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }






        public DataSet Search_Detail_Information_MCustomer_Branch_ZoneMapping
       (

               int varCustomerBranchID


       )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Branch_ZoneMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);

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





        public DataSet Search_Detail_Information_Cagetory_target
        (
            System.Web.SessionState.HttpSessionState Session,
            int varTargetID, int varMonth, int varYear, int varCalendarID,
            decimal varTarget, string varRemark, int varPCagetory_TargetID, int varSalePersonID, int varPreviousCalendarID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSalesZone_PCagetory_Target";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TargetID", varTargetID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Target", varTarget);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PCagetory_TargetID", varPCagetory_TargetID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleID", varSalePersonID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreviousCalendarID", varPreviousCalendarID);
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

        public int Cagetory_target_Save_Detail_Information
    (System.Web.SessionState.HttpSessionState Session,
       DataSet SQL_MyDataSet_Detail_Information, int varSalePersonID
    )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();               

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_select_PP_MSalesZone_PCagetory_Target";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@PCagetory_TargetID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PCagetory_TargetID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@TargetID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Month", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Month"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Year", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Year"]));
                    SQL_MyCommand.Parameters.AddWithValue("@CalendarID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CalendarID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Target", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Target"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                    SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                    SQL_MyCommand.Parameters.AddWithValue("@SaleID", varSalePersonID);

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
            finally
            {
                objLogin_Information = null;

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }

            }
            return returnVal;
        }


    }




}
