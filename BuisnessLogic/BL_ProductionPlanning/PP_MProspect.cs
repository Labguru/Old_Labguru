using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MProspect
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public DataSet SearchProspectInformation
            (
                int varStatusID,
                string varSource,
                string varCustomerCode,
                 string varCityDescription

                )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProspectInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Status", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Source", varSource);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCode", varCustomerCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityDescription",  varCityDescription);
                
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
            }
            return returnDataSet;
        }


        public int PP_MProspect_UpdateInformation
            (
                short varOrganisationUnitID,
                short varCreatedbyID,
                string varSource,
                DataTable SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Rows.Count; i++)
                {

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ProspectID"]) == 0) &&
                       Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MProspect_Information";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@Status", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["Status"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["PriceListID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["CustomerCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Customer", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Customer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OfficeCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["OfficeCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Office", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Office"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ContactNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["ContactNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["EmailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FirstName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["FirstName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LastName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["LastName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@State", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["State"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Zip", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Zip"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Source", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Source"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@Area", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Area"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Station", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Station"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@OrgUnitID", varOrganisationUnitID);


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.ExecuteNonQuery();

                        if (returnVal == 0)
                        {
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ProspectID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MProspect_Information";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@Status", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["Status"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["PriceListID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProspectID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ProspectID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["CustomerCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Customer", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Customer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OfficeCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["OfficeCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Office", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Office"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ContactNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["ContactNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["EmailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FirstName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["FirstName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LastName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["LastName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@State", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["State"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Zip", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Zip"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Source", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Source"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@Area", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Area"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Station", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Station"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OrgUnitID", varOrganisationUnitID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.ExecuteNonQuery();

                        if (returnVal == 0)
                        {
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                    }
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
                if (SQL_MyCommand != null && SQL_MyCommand.Connection != null)//Added by Vikash
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }


        public int PP_MProspect_InsertInformation
            (
                short varOrganisationUnitID,
                short varCreatedbyID,
                DataTable SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ProspectID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MProspect_Information";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@Status", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["Status"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["PriceListID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["CustomerCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Customer", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Customer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OfficeCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["OfficeCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Office", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Office"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address1", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address1"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Address2", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Address2"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ContactNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["ContactNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmailID", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["EmailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FirstName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["FirstName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@LastName", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["LastName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@City", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["City"]));
                        SQL_MyCommand.Parameters.AddWithValue("@State", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["State"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Country", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Country"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Zip", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Zip"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Source", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Source"]));
                       
                        //SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["ModifyByID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OrgUnitID", varOrganisationUnitID);
                        

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.ExecuteNonQuery();

                        if (returnVal == 0)
                        {
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                    }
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
                if (SQL_MyCommand != null && SQL_MyCommand.Connection != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }

        public DataSet GetPriceList(bool DisplayBlank)
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_PP_MPriceList";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayBlank", DisplayBlank);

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
            }
            return returnDataSet;
        }


        public int Insert
        (
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varProspectCode,
                out int varProspectID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MProspect";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProspectCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ProspectCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProspectID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ProspectID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varProspectCode = SQL_MyCommand.Parameters["@ProspectCode"].Value.ToString();
                varProspectID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProspectID"].Value);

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
                varProspectCode = "";
                varProspectID = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProspectCode = "";
                varProspectID = -1;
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
            short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varProspectID,
            string varCode,
            string varDescription,
            string varRemark,
            int varModifyByID,
            bool varAutomaticNumberingSystem
         )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MProspect";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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
            (int varProspectID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MProspect";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);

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
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProspectID,
                string varCode,
                string varDescription,
                string varRemark,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProspect";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                    (
                        short varSoftwareSubComponentID,
                        byte varOrganizationLanguageID,
                        byte varLoginLanguageid,
                        string varCodeDescription,
                        out DataSet returnDataSet,
                        out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProspect_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public DataSet Search_Attempt_Detail_Information(int varProspectID, int varAttemptID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_ProspectAttempts";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttemptID", varAttemptID);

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

        public int Save_Prospect_Attempt_Information
         (
             short varSoftwareSubComponentID,
             int varProspectID,
             int varCreatedByID,
             DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_Prospect_Attempts";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttemptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]));


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_Prospect_Attempts";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@AttemptID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_Prospect_Attempts";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttemptedDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptedDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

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
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

    }
}
