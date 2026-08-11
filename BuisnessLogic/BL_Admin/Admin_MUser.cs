using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Configuration;
using RestSharp;

namespace BL_Admin
{
    public class Admin_MUser
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        const byte pconstDataSet_Table_User_OrganizationUnitMapping = 0;
        const byte pconstDataSet_Table_User_CompanyMapping = 1;
        const byte pconstDataSet_Table_User_Territory = 2;
        const byte pconstDataSet_Table_User_SalesOrganizationCompanyMapping = 3;
        const byte pconstDataSet_Table_User_PurchasingOrganizationMapping = 4;
        const byte pconstDataSet_Table_User_CustomerArea = 0;
        public int Insert
            (
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                string varPassword,
                bool varIsFixedUser,
                bool varDeactivate,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varTerritoryUser,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet Const_Admin_City_Mapping,
                DataSet Const_Admin_Station_Mapping,
                DataSet SQL_MyDataSet_CustomerArea,
                out string varUserCode,
                bool varOrganizationUser,
                bool varCompany_User,
                bool varChangePrice,
                string varEmailID,
                bool varIsGroupUser,
                string varLanguage, string varPhoneno,
                bool varAllowCaseDiscard, bool varIsNotEmployee, bool varIPAddress,
                int LoginTypeID
            )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Admin_MUser";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@IsFixedUser", varIsFixedUser);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ChangePrice", varChangePrice);
                SQL_MyCommand.Parameters.AddWithValue("@TerritoryUserAssign", varTerritoryUser);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@Language", varLanguage);
                SQL_MyCommand.Parameters.AddWithValue("@Phoneno", varPhoneno);
                SQL_MyCommand.Parameters.AddWithValue("@CanCaseDiscard", varAllowCaseDiscard);
                SQL_MyCommand.Parameters.AddWithValue("@IsNotEmployee", varIsNotEmployee);
                SQL_MyCommand.Parameters.AddWithValue("@IPADDRESS", varIPAddress);
                SQL_MyCommand.Parameters.AddWithValue("@LoginTypeID", LoginTypeID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@UserCode"].Direction = ParameterDirection.Output;

                //Output Parameter 
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@UserID", SqlDbType.SmallInt));
                SQL_MyCommand.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@UserID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@IsGroupUser", varIsGroupUser);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varUserCode = SQL_MyCommand.Parameters["@UserCode"].Value.ToString();

                returnVal = Save_UserRoleTypeMapping_Information(varOrganizationUser, varCompany_User, false, false, (int)SQL_MyCommand.Parameters["@UserID"].Value, SQL_MyTran);
                if (returnVal == 0)
                {
                    returnVal = Save_OU_Detail_Information((int)SQL_MyCommand.Parameters["@UserID"].Value, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Company_Detail_Information((int)SQL_MyCommand.Parameters["@UserID"].Value, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                //if (returnVal == 0)
                //{
                //    returnVal = Save_Territory_Detail_Information((short)SQL_MyCommand.Parameters["@UserID"].Value, varCreatedByID, varTerritoryUser, SQL_MyDataSet_Detail_Information, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyTran);
                //}

                if (returnVal == 0)
                {
                    returnVal = Save_SalesOrganization_Company_Detail_Information((int)SQL_MyCommand.Parameters["@UserID"].Value, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varCreatedByID);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_PurchasingOrganization_Detail_Information((int)SQL_MyCommand.Parameters["@UserID"].Value, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varCreatedByID);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_CustomerArea_Detail_Information((int)SQL_MyCommand.Parameters["@UserID"].Value, varModifyByID, SQL_MyDataSet_CustomerArea, SQL_MyTran);
                }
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
                SQL_MyCommand.Transaction.Rollback(); //Grid New Code
                returnVal = ex.Number;
                varUserCode = "";
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback(); //Grid New Code
                returnVal = -1;
                varUserCode = "";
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



        public int Update
            (
                int varUserID,
                string varCode,
                string varDescripiton,
                string varPassword,
                bool varDeactivate,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varOrganizationUser,
                bool varCompany_User,
                bool varOrganizationUser_Old,
                bool varCompanyUser_Old,
                bool varChangePrice,
                string varEmailID,
                bool varTerritoryUser,
                DataSet Const_Admin_City_Mapping,
                DataSet SQL_MyDataSet_CustomerArea,
                DataSet Const_Admin_Station_Mapping,
                bool varIsGroupUser,
                string varLanguage, string varPhoneno, bool varAllowCaseDiscard,
                bool varIsNotEmployee,
                bool varIPAddress,
                int LoginTypeID
            )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Admin_MUser";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescripiton);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", (int)varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ChangePrice", varChangePrice);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@TerritoryUserAssign", varTerritoryUser);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupUser", varIsGroupUser);
                SQL_MyCommand.Parameters.AddWithValue("@Language", varLanguage);
                SQL_MyCommand.Parameters.AddWithValue("@Phoneno", varPhoneno);
                SQL_MyCommand.Parameters.AddWithValue("@CanCaseDiscard", varAllowCaseDiscard);
                SQL_MyCommand.Parameters.AddWithValue("@IsNotEmployee", varIsNotEmployee);
                SQL_MyCommand.Parameters.AddWithValue("@IPADDRESS", varIPAddress);
                SQL_MyCommand.Parameters.AddWithValue("@LoginTypeID", LoginTypeID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //Grid New Code
                returnVal = Save_UserRoleTypeMapping_Information(varOrganizationUser, varCompany_User, varOrganizationUser_Old, varCompanyUser_Old, varUserID, SQL_MyTran);
                if (returnVal == 0)
                {
                    returnVal = Save_OU_Detail_Information(varUserID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Company_Detail_Information(varUserID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                //if (returnVal == 0)
                //{
                //    returnVal = Save_Territory_Detail_Information(varUserID, varModifyByID, varTerritoryUser, SQL_MyDataSet_Detail_Information, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyTran);
                //}
                if (returnVal == 0)
                {
                    returnVal = Save_SalesOrganization_Company_Detail_Information(varUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varModifyByID);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_PurchasingOrganization_Detail_Information(varUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection, varModifyByID);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_CustomerArea_Detail_Information(varUserID, varModifyByID, SQL_MyDataSet_CustomerArea, SQL_MyTran);
                }
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //Grid New Code
            }
            catch (SqlException ex)
            {
                SQL_MyCommand.Transaction.Rollback(); //Grid New Code
                returnVal = ex.Number;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback(); //Grid New Code
                returnVal = -1;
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
            (int varUserID)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Admin_MUser";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varDeactivate,
                bool varShowAll,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {


            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MUser";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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


        //Grid New Code
        public DataSet Search_Detail_Information
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varUserID,
                int varState,
                int varCity,
                int varStation,
                int varArea
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_musermapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StateID", varState);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityID", varCity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StationID", varStation);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AreaID", varArea);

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
        //Grid New Code



        public DataSet Search_Detail_Information_Customer
           (
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               int varUserID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_muser_Customer_RoleMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                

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

        public DataSet CustomerArea_Search_Detail_Information
    (
        byte varOrganizationLanguageID,
        byte varLoginLanguageID,
        int varUserID,
        int varState,
        int varCity,
        int varStation,
        int varSitutionID
    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MUser_CustomerArea_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StateID", varState);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityID", varCity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StationID", varStation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SitutionID", varSitutionID);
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

        //rupesh(checkuserAccess)
        public DataSet UserAccess_Detail_Information
   (

       int varAccessTypeID,
       int ModualID

   )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_SELECT_CHECK_USER_ACCESS";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccessID", varAccessTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", ModualID);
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










        public int Save_OU_Detail_Information
            (int varUserID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID_Old"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_companyorganizationunit_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID_Old"]);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID_Old"]) == 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["Select_Old"]) == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_companyorganizationunit_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID"]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID_Old"])) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["Select_Old"]) == true)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_Update_Admin_muser_companyorganizationunit_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_OrganizationUnitMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }


        public int Save_Company_Detail_Information
            (int varUserID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID_Old"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_company_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["CompanyID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID_Old"]);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID_Old"]) == 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["Select_Old"]) == false)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_company_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["CompanyID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID"]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID_Old"])) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["Select_Old"]) == true)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_Update_Admin_muser_company_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["CompanyID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_CompanyMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public int Save_Territory_Detail_Information
           (
               short varUserID,
               short varCreatedByID,
               bool varTerritoryUser,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet Const_Admin_City_Mapping,
               DataSet Const_Admin_Station_Mapping,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    int varTerritoryID = (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["TerritoryID"]));

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["MappingID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_Territory_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MappingID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["MappingID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", varTerritoryID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        if (returnVal == 0)
                        {
                            returnVal = Save_City_Detail_Information(i.ToString(), varUserID, varCreatedByID, varTerritoryID, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyTran);
                        }
                    }
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["MappingID"]) != 0))
                    {

                        if (returnVal == 0)
                        {
                            returnVal = Save_City_Detail_Information(i.ToString(), varUserID, varCreatedByID, varTerritoryID, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyTran);
                        }
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["Select"]) == true) &&
                        (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["MappingID"]) == 0)
                        )
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_Territory_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_Territory].Rows[i]["TerritoryID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        if (returnVal == 0)
                        {
                            returnVal = Save_City_Detail_Information(i.ToString(), varUserID, varCreatedByID, varTerritoryID, Const_Admin_City_Mapping, Const_Admin_Station_Mapping, SQL_MyTran);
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

        public int Save_CustomerArea_Detail_Information
      (
       int  varUserID,
       int varCreatedByID,
       DataSet SQL_MyDataSet_CustomerArea,
       SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    int varCustomerAreaID = (Convert.ToInt32(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["CustomerAreaID"]));

                    if ((Convert.ToBoolean(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["MappingID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_CustomerArea_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MappingID", (int)SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["MappingID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    if ((Convert.ToBoolean(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["MappingID"]) != 0))
                    {

                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["Select"]) == true) &&
                        (Convert.ToInt32(SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["MappingID"]) == 0)
                        )
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_CustomerArea_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerAreaID", (int)SQL_MyDataSet_CustomerArea.Tables[pconstDataSet_Table_User_CustomerArea].Rows[i]["CustomerAreaID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_User_Information
            (string varUserName,
                string varPassword,
                out bool varIsdeactivate,
                out bool varRoleNotMap,
                out bool varIncorrectLoginInformation,
                out int varUserID,
                out bool IsFirstTimeLogin,
                out string varMessage,
                string varIPADDRESS
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_check_Admin_userauthentication";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserCode", varUserName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IPADDRESS", varIPADDRESS);

                //Output Parameter
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Isdeactivate", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Isdeactivate"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@RoleNotMap", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@RoleNotMap"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@IncorrectLoginInformation", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@IncorrectLoginInformation"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@UserID"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@IsFirstTimeLogin", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@IsFirstTimeLogin"].Direction = ParameterDirection.Output;


                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 100));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Message"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.ExecuteNonQuery();

                varIsdeactivate = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@Isdeactivate"].Value.ToString());
                varRoleNotMap = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@RoleNotMap"].Value.ToString());
                varIncorrectLoginInformation = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@IncorrectLoginInformation"].Value.ToString());
                varUserID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@UserID"].Value.ToString());
                IsFirstTimeLogin = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@IsFirstTimeLogin"].Value.ToString());
                varMessage = Convert.ToString(SQL_MyDataAdapter.SelectCommand.Parameters["@Message"].Value.ToString());

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception e)
            {
                varIsdeactivate = false;
                varRoleNotMap = true;
                varIncorrectLoginInformation = false;
                varUserID = 0;
                IsFirstTimeLogin = false;
                returnDataSet = null;
                varMessage = "";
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Customer_Information
         (string varUserName,
             string varPassword,
             byte varLoginTypeID,
             out bool varIsdeactivate,
             out int varCustomerPortalID,
             out bool varIncorrectLoginInformation,
             out int varCustomerID,
             out string varCustomerCode,
             out string varCustomer,
             out int varPreferenceFeedBackID,
             out bool varNewlyCreated,
             out string varCompanyName,
             out bool varLoginAvailable,
            out string varEmailIDForQualityFeedBack,
             out int LoginCompanyID,
            out int LoginOUID,
            out string LoginCompany,
            out string LoginOU,
            out bool varParentCustomer
             )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_check_Admin_UserAuthentication_Customer";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserCode", varUserName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginTypeID", varLoginTypeID);

                //Output Parameter

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@IncorrectLoginInformation", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@IncorrectLoginInformation"].Direction = ParameterDirection.Output;


                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Isdeactivate", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Isdeactivate"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CustomerPortalID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerPortalID"].Direction = ParameterDirection.Output;


                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerID"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CustomerCode", SqlDbType.NVarChar, 20));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerCode"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CompanyName", SqlDbType.NVarChar, 50));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CompanyName"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Customer", SqlDbType.NVarChar, 200));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Customer"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@EmailIDForQualityFeedBack", SqlDbType.NVarChar, 200));
                SQL_MyDataAdapter.SelectCommand.Parameters["@EmailIDForQualityFeedBack"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@PreferenceFeedBackID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@PreferenceFeedBackID"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@NewlyCreated", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@NewlyCreated"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LoginAvailable", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LoginAvailable"].Direction = ParameterDirection.Output;


                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LoginCompanyID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LoginCompanyID"].Direction = ParameterDirection.Output;
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LoginOUID", SqlDbType.Int));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LoginOUID"].Direction = ParameterDirection.Output;
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LoginCompany", SqlDbType.NVarChar, 100));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LoginCompany"].Direction = ParameterDirection.Output;
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@LoginOU", SqlDbType.NVarChar, 100));
                SQL_MyDataAdapter.SelectCommand.Parameters["@LoginOU"].Direction = ParameterDirection.Output;
                //Added by VIkash on March 23,2015
                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@IsParentCustomer", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@IsParentCustomer"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.Fill(returnDataSet);

                varIsdeactivate = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@Isdeactivate"].Value);
                varCustomerPortalID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerPortalID"].Value);
                varIncorrectLoginInformation = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@IncorrectLoginInformation"].Value);
                varCustomerID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerID"].Value);
                varCustomerCode = SQL_MyDataAdapter.SelectCommand.Parameters["@CustomerCode"].Value.ToString();
                varCustomer = SQL_MyDataAdapter.SelectCommand.Parameters["@Customer"].Value.ToString();
                varPreferenceFeedBackID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@PreferenceFeedBackID"].Value);
                varNewlyCreated = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@NewlyCreated"].Value);
                varLoginAvailable = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@LoginAvailable"].Value);
                varCompanyName = SQL_MyDataAdapter.SelectCommand.Parameters["@CompanyName"].Value.ToString();
                varEmailIDForQualityFeedBack = SQL_MyDataAdapter.SelectCommand.Parameters["@EmailIDForQualityFeedBack"].Value.ToString();

                LoginCompanyID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@LoginCompanyID"].Value.ToString());
                LoginOUID = Convert.ToInt32(SQL_MyDataAdapter.SelectCommand.Parameters["@LoginOUID"].Value.ToString());
                LoginCompany = SQL_MyDataAdapter.SelectCommand.Parameters["@LoginCompany"].Value.ToString();
                LoginOU = SQL_MyDataAdapter.SelectCommand.Parameters["@LoginOU"].Value.ToString();
                varParentCustomer = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@IsParentCustomer"].Value);//VIkash

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                varIsdeactivate = false;
                varCustomerPortalID = 0;
                varIncorrectLoginInformation = false;
                varCustomerID = 0;
                varPreferenceFeedBackID = 0;
                returnDataSet = null;
                varCustomer = "";
                varCustomerCode = "";
                varNewlyCreated = true;
                varCompanyName = "";
                varLoginAvailable = false;
                varEmailIDForQualityFeedBack = "";
                LoginCompany = "";
                LoginCompanyID = 0;
                LoginOU = "";
                LoginOUID = 0;
                varParentCustomer = false;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Customer_Information_ChangePassWord
        (int varCustomerPortalID,
                int varCustomerID,
                string varPassword
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_PP_MCustomer_PortalInfo_ChangePassword";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);


                SQL_MyCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Password", varPassword);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                //Output Parameter               

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }

        public DataSet Admin_Company_Customer
        (byte varOrganizationLanguageID,
            int varParentCustomerID,
            bool varDisplayAll,
            bool varDisplayBlank)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_Admin_MCompany_Customer";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayAll", varDisplayAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayBlank", varDisplayBlank);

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
        //Grid New Code

        public int Save_UserRoleTypeMapping_Information
          (bool varOrganizationUser,
                bool varCompany_User,
                bool varOrganizationUser_Old,
                bool varCompanyUser_Old,
                int varUserID,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                //$$$ Check case for insert
                if (Convert.ToBoolean(varOrganizationUser == true) && Convert.ToBoolean(varOrganizationUser_Old == false))
                {
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muserroletype_mapping";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserRoleTypeID", BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User);

                    //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                }
                else if (Convert.ToBoolean(varOrganizationUser == false) && Convert.ToBoolean(varOrganizationUser_Old == true))
                {
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muserroletype_mapping";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserRoleTypeID", BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User);

                    //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                }

                if (Convert.ToBoolean(varCompany_User == true) && Convert.ToBoolean(varCompanyUser_Old == false))
                {
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muserroletype_mapping";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserRoleTypeID", BL_Common.Common.Enum_Auto_admin_userroletype.Company_User);

                    //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                }
                else if (Convert.ToBoolean(varCompany_User == false) && Convert.ToBoolean(varCompanyUser_Old == true))
                {
                    SQL_MyCommand_Detail_Information = new SqlCommand();
                    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muserroletype_mapping";
                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserRoleTypeID", BL_Common.Common.Enum_Auto_admin_userroletype.Company_User);

                    //SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_Detail_Information.Connection.Open();
                    }

                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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


        public int Deactivate_User
        (string varUsername,
            bool varDeactivate,
            short varApplicationCompanyID)
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_deactivate_user";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@Username", varUsername);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@ApplicationCompanyID", varApplicationCompanyID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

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
        public int MUser_BranchDoctor_Mapping
        (int varBranchMappingID,
            int varBranchID,
            string varDoctorIDs , int UserID)
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_MUser_BranchDoctor_Mapping";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@BranchMappingID", varBranchMappingID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorIDs", varDoctorIDs);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();


                if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                {
                    try
                    {

                        DataSet ds = new DataSet();
                        ds = new BL_Common.Form_Common_Method().CommoteChat_Activity(UserID, varBranchID,4);

                        string TransactionNumber = "", Code = "";

                        var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_AddMember");

                        for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                        {
                            TransactionNumber = ds.Tables[0].Rows[k]["TransactionNumber"].ToString();
                            Code = ds.Tables[0].Rows[k]["Code"].ToString();

                            client.Timeout = -1;
                            var request = new RestRequest(Method.POST);
                            request.AlwaysMultipartFormData = true;
                            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + TransactionNumber + "\",\"Code\":\"" + Code + "\"}");
                            IRestResponse response = client.Execute(request);
                            Console.WriteLine(response.Content);
                        }

                    }
                    catch
                    {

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authenticate_Login_Information
        (string varUserID,
            string varEmailID,
            string varNewPassword,
            out bool varCorrectInformation,
            out string varEmailAddress,
            out string varPassword
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_update_Admin_reset_user_password";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserCode", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NewPassword", varNewPassword);

                //Output Parameter

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CorrectInformation", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CorrectInformation"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.NVarChar, 50));
                SQL_MyDataAdapter.SelectCommand.Parameters["@EmailAddress"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Password", SqlDbType.NVarChar, 50));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Password"].Direction = ParameterDirection.Output;


                SQL_MyDataAdapter.Fill(returnDataSet);

                varCorrectInformation = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@CorrectInformation"].Value);
                varEmailAddress = Convert.ToString(SQL_MyDataAdapter.SelectCommand.Parameters["@EmailAddress"].Value);
                varPassword = Convert.ToString(SQL_MyDataAdapter.SelectCommand.Parameters["@Password"].Value);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                varCorrectInformation = false;
                varEmailAddress = "";
                varPassword = "";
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

        public int Save_SalesArea_Detail_Information
          (int varUserID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserD"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_SalesArea_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesAreaID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesAreaID"]);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true) && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]) == 0)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_SalesArea_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesAreaID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesAreaID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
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

        public DataSet Search_User_SalesAreaDetail_Information
           (short varSoftwareSubComponentID,
               int varUserID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MUser_SalesArea_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);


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
        //Grid New Code


        public bool Check_Admin_MUser_Deactivate(int varUserID)
        {
            return true;
        }

        public int Save_SalesOrganization_Company_Detail_Information
            (
                int varUserID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                int LoginUserID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_salesorganizationcompany_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["SalesOrganizationID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["Select"]) == true) && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]) != 0)
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_salesorganizationcompany_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["SalesOrganizationID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", LoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    //if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID_Old"])) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["Select_Old"]) == true)
                    //{
                    //    SQL_MyCommand_Detail_Information = new SqlCommand();
                    //    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_Detail_Information.CommandText = "usp_Update_Admin_muser_salesorganizationcompany_mapping";
                    //    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SalesOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["SalesOrganizationID"]);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_SalesOrganizationCompanyMapping].Rows[i]["RoleID"]);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", LoginUserID);

                    //    SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                    //    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_Detail_Information.Connection.Open();
                    //    }
                    //    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    //}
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

            }
            return returnVal;
        }

        public int Save_PurchasingOrganization_Detail_Information
            (
                int varUserID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection,
                int LoginUserID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_purchasingorganization_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["PurchasingOrganizationID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_purchasingorganization_mapping";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["PurchasingOrganizationID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", LoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    //if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["Select"]) == true) && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]) != 0)
                    //{
                    //    SQL_MyCommand_Detail_Information = new SqlCommand();
                    //    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_Detail_Information.CommandText = "usp_Update_Admin_muser_purchasingorganization_mapping";
                    //    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PurchasingOrganizationID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["PurchasingOrganizationID"]);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RoleID", (int)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_User_PurchasingOrganizationMapping].Rows[i]["RoleID"]);
                    //    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", LoginUserID);

                    //    SQL_MyCommand_Detail_Information.Connection = SQL_MyConnection;
                    //    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_Detail_Information.Connection.Open();
                    //    }
                    //    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    //}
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

            }
            return returnVal;
        }

        public int Save_City_Detail_Information
           (
           string varIndex,
           short varUserID,
           short varCreatedByID,
           int varTerritoryID,
           DataSet Const_Admin_City_Mapping,
           DataSet Const_Admin_Station_Mapping,
           SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                if (Const_Admin_City_Mapping != null && Const_Admin_City_Mapping.Tables.Contains(varIndex))
                {
                    for (int i = 0; i < Const_Admin_City_Mapping.Tables[varIndex].Rows.Count; i++)
                    {   //$$$ Check case for delete 
                        int varCityID = (Convert.ToInt32(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityID"]));

                        if ((Convert.ToBoolean(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["Select"]) == false) && (Convert.ToInt32(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityMappingID"]) != 0))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_City_mapping";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CityMappingID", (int)Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityMappingID"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", varTerritoryID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CityID", varCityID);

                            SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                            if (returnVal == 0)
                            {
                                returnVal = Save_Station_Detail_Information(varIndex + i.ToString(), varUserID, varCreatedByID, varCityID, varTerritoryID, Const_Admin_Station_Mapping, SQL_MyTran);
                            }
                        }
                        if ((Convert.ToBoolean(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["Select"]) == true) && (Convert.ToInt32(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityMappingID"]) != 0))
                        {
                            if (returnVal == 0)
                            {
                                returnVal = Save_Station_Detail_Information(varIndex + i, varUserID, varCreatedByID, varCityID, varTerritoryID, Const_Admin_Station_Mapping, SQL_MyTran);
                            }
                        }
                        //$$$ Check case for insert
                        if ((Convert.ToBoolean(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["Select"]) == true) &&
                            (Convert.ToInt32(Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityMappingID"]) == 0)
                            )
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_City_mapping";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", varTerritoryID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CityID", (int)Const_Admin_City_Mapping.Tables[varIndex].Rows[i]["CityID"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                            SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                            if (returnVal == 0)
                            {
                                returnVal = Save_Station_Detail_Information(varIndex + i, varUserID, varCreatedByID, varCityID, varTerritoryID, Const_Admin_Station_Mapping, SQL_MyTran);
                            }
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


        public int Save_Station_Detail_Information
        (
        string varRowIndex,
        short varUserID,
        short varCreatedByID,
        int varCityID,
        int varTerritoryID,
        DataSet Const_Admin_Station_Mapping,
        SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                if (Const_Admin_Station_Mapping != null && Const_Admin_Station_Mapping.Tables.Contains(varRowIndex))
                {
                    for (int i = 0; i < Const_Admin_Station_Mapping.Tables[varRowIndex].Rows.Count; i++)
                    {   //$$$ Check case for delete 
                        if ((Convert.ToBoolean(Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["Select"]) == false) && (Convert.ToInt32(Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["StationMappingID"]) != 0))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_muser_Station_mapping";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StationMappingID", (int)Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["StationMappingID"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", varTerritoryID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CityID", varCityID);
                            SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        }
                        //$$$ Check case for insert
                        if ((Convert.ToBoolean(Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["Select"]) == true) &&
                            (Convert.ToInt32(Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["StationMappingID"]) == 0)
                            )
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_muser_Station_mapping";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserID", varUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TerritoryID", varTerritoryID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CityID", varCityID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StationID", (int)Const_Admin_Station_Mapping.Tables[varRowIndex].Rows[i]["StationID"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                            SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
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
            return returnVal;
        }


        public bool Check_UserCodeInCustomerPortal(string varCode, int varSituationID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@UserCode", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_UserCodeInCustomer_PortalInfo](@UserCode,@SituationID)";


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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful UserQuickSearch
       (
              string varDescription,
              int varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter
        )
        {


            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MUser_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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

        //rupesh
        public int CheckUser_MUser_ForgotPassword
           (

               string varCode,
               out string varMessage

           )
        {
            int returnVal = 0;
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            try
            {


                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Admin_MUser_ForgotPassword";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.Parameters.AddWithValue("@UserCode", varCode);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 500));
                SQL_MyCommand.Parameters["@Message"].Direction = ParameterDirection.Output;

                SQL_MyCommand.ExecuteNonQuery();
                varMessage = SQL_MyCommand.Parameters["@Message"].Value.ToString();

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                varMessage = "";
            }
            catch (Exception ex)
            {
                returnVal = -1;
                varMessage = "";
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

        public int Save_Information_pg_pp_Admin_MUser_IPADDRESSMapping
           (int varUserID,
               System.Web.SessionState.HttpSessionState Session,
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_Admin_muser_IPADDRESSMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Admin_muser_IPADDRESSMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@IPADDRESS", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IPADDRESS"]));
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_Admin_muser_IPADDRESSMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UserID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IPADDRESS", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IPADDRESS"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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

        public DataSet Admin_MUser_IPADDRESSMapping
       (
           int varUserID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_muser_IPADDRESSMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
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

        public int Admin_MPageGroup_Delete
           (int varPageGroupID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Admin_MPageGroup";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PageGroupID", varPageGroupID);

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


        public int Admin_MPageGroup_Update
    (
        int varPageGroupID,
        string varCode,
        string varDescription,
        int varRoleTypeID,
        string Pages,
        bool varAutomaticNumberingSystem,
        int varModifyByID)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Admin_MPageGroup";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PageGroupID", varPageGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@RoleTypeID", varRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Pages", Pages);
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


        public int Admin_MPageGroup_Insert
    (
        short varSoftwareSubcomponentID,
        string varCode,
        string varDescription,
        int varRoleTypeID,
        string varPages,
        int varCreatedbyID,
        bool varAutomaticNumberingSystem,
        out string varCityCode)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Admin_MPageGroup";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@RoleTypeID", varRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Pages", varPages);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedbyID);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PageGroupCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@PageGroupCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCityCode = SQL_MyCommand.Parameters["@PageGroupCode"].Value.ToString();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varCityCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCityCode = "";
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_MPageGroup_Search
            (
                short varSoftwareSubcomponentID,
                int varOrganizationUnitID,
                string varCode,
                string varDescription,
                int varRoleTypeID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                bool varShowAll,
                int varExcludePageGroupID)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MPageGroup";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleTypeID", varRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludePageGroupID", varExcludePageGroupID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                //if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                //{
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                //}
                //else
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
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



        public DataSet Admin_MUser_ProcessMapping_Search_Detail_Information
    (
       
        int varUserID
    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MUser_ProcessMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);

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



        public int Admin_MUser_ProcessMapping_Save_Information
          (
              int UserID,
               int varCreatedByID, int varModifyByID,
              DataSet SQL_MyDataSet_Detail_Information
          )
        {
            int returnval = 0;
         
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) != 0) && 
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) )
                       
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_Admin_MUser_ProcessMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UserID", UserID);
                       

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]) == 0) && 
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                         
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Admin_MUser_ProcessMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@UserID", UserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]));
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

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) 
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_Admin_MUser_ProcessMapping";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@UserID", UserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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


    }


}


