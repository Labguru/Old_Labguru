using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
   public class FI_ACC_MCreditNoteCategory
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
        public int Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varLoginLanguageID,
               string varCode,
               string varDescription,
               int varParentCategoryID,
               bool varIsPrimary,
               int varCreatedByID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_LanguageSetting_Information,
               string varSelectedSecondaryCategory,
               out int varCategoryID,
               out string varCategoryCode,
               bool varDeactivate)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, 0, 0, varDescription, null);
                    varDescription = arr[0].ToString();

                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_fi_acc_MCreditNoteCategory";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ParentCategoryID", varParentCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrimary", varIsPrimary);
                
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@SecondaryCategory", varSelectedSecondaryCategory);
                
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CategoryID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CategoryCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CategoryCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCategoryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CategoryID"].Value);
                varCategoryCode = SQL_MyCommand.Parameters["@CategoryCode"].Value.ToString();

                if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(varSoftwareSubComponentID, varParentCategoryID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                }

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
                varCategoryID = 0;
                varCategoryCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnval = -1;
                varCategoryID = 0;
                varCategoryCode = "";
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
                int varCategoryID,
                string varCode,
                string varDescription,
                int varParentCategoryID,
                bool varIsPrimary,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                string varSelectedSecondaryCategory,
                bool varDeactivate
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(varSoftwareSubComponentID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varCategoryID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varSoftwareSubComponentID, varCategoryID, 0, varDescription, null);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_fi_acc_MCreditNoteCategory";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ParentCategoryID", varParentCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrimary", varIsPrimary);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@SecondaryCategory", varSelectedSecondaryCategory);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(varSoftwareSubComponentID, varCategoryID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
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
            (int varCategoryID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_fi_acc_MCreditNoteCategory";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);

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
             (short varSoftwareSubComponentID,
                 byte varOrganizationLanguageID,
                 byte varLoginLanguageID,
                 string varCode,
                 string varDescription,
                 int varParentCategoryID,
                 bool varIsPrimary,
                 bool varIsLastNode,
                 bool varShowAll,
                 bool varForQuickSearch,
                 int varExcludeCategoryID,
                 bool varDeactivate,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter
                 )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_MCreditNoteCategory";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCategoryID", varParentCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsPrimary", varIsPrimary);
             
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLastNode", varIsLastNode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeCategoryID", varExcludeCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);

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
