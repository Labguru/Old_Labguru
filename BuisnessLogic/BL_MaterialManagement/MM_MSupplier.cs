//Checked 24/07/2010
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_MSupplier
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (   
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierAccountDefinationID,
                int varSupplierAccountDefinationNumberingSystemID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varCustomerID,
                int varParentSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                bool varIsGroupSupplier,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                bool varDeactivate,
                string varReason, int varStateID,
                DataSet SQL_MyDataSet_LanguageSetting_Information, int varTypeofBusinessID,
                 bool varIsISOCertified, string varCertificationNo,DateTime varEstablishedYear,
                out string varSupplierCode,
                out int varSupplierID)
        {
            
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, 0, 0, varDescription, varParticulars);
                    varDescription = arr[0].ToString();
                    varParticulars = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_mm_msupplier";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAccountDefinationID", varSupplierAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAccountDefinationNumberingSystemID", varSupplierAccountDefinationNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@Reason", varReason);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierTerritoryID", varStateID);
                SQL_MyCommand.Parameters.AddWithValue("@TypeofBusinessID", varTypeofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@IsISOCertified", varIsISOCertified);
                SQL_MyCommand.Parameters.AddWithValue("@CertificationNo", varCertificationNo);
                SQL_MyCommand.Parameters.AddWithValue("@EstablishedYear", varEstablishedYear); 
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@SupplierCode"].Direction = ParameterDirection.Output;
                
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@SupplierID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varSupplierCode = "";
                varSupplierID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Update
            (  
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                int varSupplierAccountDefinationID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varCustomerID,
                int varParentSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                bool varIsGroupSupplier,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varParticulars,
                bool varAutomaticNumberingSystem,
                bool varDeactivate,
                string varReason, int varStateID,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             int varTypeofBusinessID, bool varIsISOCertified, string varCertificationNo
            , DateTime varEstablishedYear
             )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    
                    //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, varSupplierID, 0);
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, varSupplierID, 0, varDescription, varParticulars);
                    varDescription = arr[0].ToString();
                    varParticulars = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_msupplier";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierAccountDefinationID", varSupplierAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@Reason", varReason);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierTerritoryID", varStateID);
                SQL_MyCommand.Parameters.AddWithValue("@TypeofBusinessID", varTypeofBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@EstablishedYear", varEstablishedYear);
                SQL_MyCommand.Parameters.AddWithValue("@IsISOCertified", varIsISOCertified);
                SQL_MyCommand.Parameters.AddWithValue("@CertificationNo", varCertificationNo);
                

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete(int varSupplierID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_msupplier";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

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
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                int varSupplierAccountDefinationID,
                string varLegacyCode,
                string varCode,
                string varDescription,
                byte varNatureofBusinessID,
                int varCustomerID,
                int varParentSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varCurrencyID,
                byte varSupplierLanguageID,
                bool varIsGroupSupplier,
                bool varShowAll,
                int varCompanyID,
                int varAssetLocationID,
                int varCostCenterID,
                string varParticulars,
                bool varDeactivate, 
                string varReason,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_msupplier";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAccountDefinationID", varSupplierAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureofBusinessID", varNatureofBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierLanguageID", varSupplierLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Reason", varReason);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                (
                    System.Web.SessionState.HttpSessionState Session,
                    int varLoginCompanyID,
                    int varLoginOrganizationUnitID,
                    string varCodeDescription,
                    bool varDeactivate,
                    bool varShowAll,
                    int varParentSupplierID,
                    int varExcludeSupplierID,
                    int varSupplierCategoryID,
                    int varSupplierGroupID,
                    byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_mm_msupplier_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupSupplier", varIsGroupSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSupplierID", varParentSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeSupplierID", varExcludeSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }



        public bool Check_MM_MSupplier_Deactivated(int varCompanyID,int varSupplierID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_MSupplier_account_info_deactivate](" + varSupplierID + "," + varCompanyID + ")";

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

        public bool Check_Supplier_IsMapped(int varSupplierID)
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

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_msupplier_IsMapped](" + varSupplierID + ")";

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

        public bool Check_GroupSupplier_Exists_ForCompany
            (int varCompanyID,
             int varExcludeSupplierID
            )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_MGroupSupplier_Exists] (" + varCompanyID + "," + varExcludeSupplierID + ")";
                return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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


        public bool Check_MM_TRequestForQuotation_CloseDate
            (
                int varRFQID,
                int varReferenceID,
                DateTime varTransactionDate,
                byte varSituationID
            )
        {
            bool varRetVal = false;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_mm_trequestforQuotation] (" + varRFQID + "," + varReferenceID + ",'" + varTransactionDate + "'," + varSituationID + ")";
                varRetVal = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                varRetVal = false;
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetVal;
        }

        public bool Check_Supplier_Group_Company_Valid
            (int varSupplierID,
             int varCompanyID
            )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_MM_msupplier_group_company_valid] (" + varSupplierID + "," + varCompanyID + ")";
                return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_MM_MSupplier_Valid
          (
              System.Web.SessionState.HttpSessionState Session,
              int varSupplierID,
              int varCompanyID,
              int varOrganizationUnitID,
              byte varSituationID,
              out bool varValid,
              out byte varOutPutSituationID,
              out bool varDeactivate,
              out bool varIndividualPayment,
              out bool varBlockPayment)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_mm_msupplier";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Deactivate", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Deactivate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IndividualPayment", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IndividualPayment"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@BlockPayment", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@BlockPayment"].Direction = ParameterDirection.Output;              

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varDeactivate = Convert.ToBoolean(SQL_MyCommand.Parameters["@Deactivate"].Value == DBNull.Value ? false : SQL_MyCommand.Parameters["@Deactivate"].Value);
                varIndividualPayment = Convert.ToBoolean(SQL_MyCommand.Parameters["@IndividualPayment"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@IndividualPayment"].Value);
                varBlockPayment = Convert.ToBoolean(SQL_MyCommand.Parameters["@BlockPayment"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@BlockPayment"].Value);
          
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
        public bool Check_MM_MSupplier_Deactivate(int varSupplierID)
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_MM_MSupplier_Deactivate] (" + varSupplierID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }
    }
}
