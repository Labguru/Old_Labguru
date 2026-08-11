using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MSupplier
    {

        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varParentSupplierID,
                bool varIsGroupSupplier,
                int varCompanyID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                string varParticulars,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                //DataSet SQL_MyDataSet_Address_Information,
                out string varSupplierCode,
                out int varSupplierID)
        {

            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MSupplier";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAccountGroupID", varSupplierAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);




                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierCode"].Direction = ParameterDirection.Output;

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//
                SQL_MyCommand.ExecuteNonQuery();


                //New Added Code//
                varSupplierCode = (SQL_MyCommand.Parameters["@SupplierCode"].Value.ToString()).ToString();
                varSupplierID = Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierID"].Value.ToString());
                //varRequiredFieldError = Convert.ToInt16(SQL_MyCommand.Parameters["@RequiredFieldError"].Value);

                //if (returnval == 0)
                //{
                //    returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, Convert.ToInt32(SQL_MyCommand.Parameters["@SupplierID"].Value), 0, varCreatedbyID, SQL_MyDataSet_Address_Information, true, SQL_MyTran);
                //}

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
                varSupplierCode = "";
                varSupplierID = 0;
            }
            catch
            {
                returnval = -1;
                varSupplierCode = "";
                varSupplierID = 0;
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
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varSupplierID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varParentSupplierID,
                bool varIsGroupSupplier,
                int varCompanyID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                string varParticulars,
                int varModifyByID,
                bool varAutomaticNumberingSystem
                //DataSet SQL_MyDataSet_Address_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MSupplier";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAccountGroupID", varSupplierAccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();


                //if (returnVal == 0)
                //{
                //    returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, varSupplierID, 0, varModifyByID, SQL_MyDataSet_Address_Information, true, SQL_MyTran);
                //}

                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//


            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                //varRequiredFieldError = 0;
            }
            catch
            {
                returnVal = -1;
                //varRequiredFieldError = 0;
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

        public int Delete(int varSupplierID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MSupplier";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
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
                int varSupplierID,
                int varSupplierAccountGroupID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varParentSupplierID,
                int varCompanyID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                string varParticulars,
                bool varForQuickSearch,
                int varExcludeSupplierID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MSupplier";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAccountGroupID", varSupplierAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeSupplierID", varExcludeSupplierID);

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
        
        public bool Check_GroupSupplier_Exists_ForCompany(int varCompanyID,
                                                          int varExcludeSupplierID
                                                          )
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_MGroupSupplier_Exists] (" + varCompanyID + "," + varExcludeSupplierID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }


        public DataSet QuickSearch
           (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                string varCodeDescription,
                bool varIsGroupSupplier,
                bool varShowAll,
                out SqlDataAdapter returnDataAdapter   
               )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MSupplier_QuickSearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);


                returnDataAdapter = SQL_MyDataAdapter;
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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

    }
}
