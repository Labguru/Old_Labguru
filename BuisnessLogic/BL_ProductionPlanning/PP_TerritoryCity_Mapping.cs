using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TerritoryCity_Mapping
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (  
                short varSoftwareSubcomponentID,
                int varStateID,
                int varCityID,
                int varStationID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Auto_pp_State_city_mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", varStateID);
                SQL_MyCommand.Parameters.AddWithValue("@CityID", varCityID);
                SQL_MyCommand.Parameters.AddWithValue("@StationID", varStationID);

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


        public void City_Station_IsExist
         (
                short varSoftwareSubcomponentID,
                string varCity,
                string varStation,
                out bool IsExist)
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Check_City_Station_Exist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@City", varCity);
                SQL_MyCommand.Parameters.AddWithValue("@Station", varStation);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@IsExist", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IsExist"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                IsExist = Convert.ToBoolean(SQL_MyCommand.Parameters["@IsExist"].Value);
                SQL_MyCommand.Transaction.Commit();
            }
            catch  
            {
                IsExist = false;
                SQL_MyCommand.Transaction.Rollback();
            }
            //catch
            //{
            //    IsExist = false;
            //    SQL_MyCommand.Transaction.Rollback();
            //}
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }

        public int Update
            (  
                int varMappingID,
                int varStateID,
                int varCityID,
                int varStationID)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Auto_pp_State_city_mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MappingID", varMappingID);
                SQL_MyCommand.Parameters.AddWithValue("@StateID", varStateID);
                SQL_MyCommand.Parameters.AddWithValue("@CityID", varCityID);
                SQL_MyCommand.Parameters.AddWithValue("@StationID", varStationID);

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
            (int varMappingID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Auto_pp_State_city_mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@MappingID", varMappingID);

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
            (
                short varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                int varMappingID,
                int varStateID,
                int varCityID,
                int varStationID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_pp_State_city_mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MappingID", varMappingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StateID", varStateID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityID", varCityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StationID", varStationID);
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
    }
}


