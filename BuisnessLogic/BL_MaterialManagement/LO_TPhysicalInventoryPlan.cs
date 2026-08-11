using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class LO_TPhysicalInventoryPlan
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                byte varStatusID,
                int varNumberingSystemID,
                string varTransactionNumber,
                string varPIDescription,
                int varOrganizationUnitID,
                int varStorageLocationID,
                int varWarehouseID,
                int varStorageSectionID,
                DateTime varValidFrom,
                decimal varReorderTolerancePositive,
                decimal varReorderToleranceNegative,
                int varStockAdjustmentNumberingSystemID,
                DateTime varStockAdjustmentTransactionDate,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                out string varPhysicalInventoryTransactionNumber,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            int returnval = 0;
            int varPhysicalInventoryPlanID = 0;
            int varPhysicalInventoryReferenceID = 0;
            varPhysicalInventoryTransactionNumber = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, 0, 0, varPIDescription);
                    varPIDescription = arr[0].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_LO_tPhysicalinventoryplan";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@PIDescription", varPIDescription);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderTolerancePositive", varReorderTolerancePositive);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderToleranceNegative", varReorderToleranceNegative);
                SQL_MyCommand.Parameters.AddWithValue("@StockAdjustmentNumberingSystemID", varStockAdjustmentNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@StockAdjustmentTransactionDate", varStockAdjustmentTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PhysicalInventoryPlanID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PhysicalInventoryPlanID"].Direction = ParameterDirection.Output;
                //New Added Code//

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PhysicalInventoryTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@PhysicalInventoryTransactionNumber"].Direction = ParameterDirection.Output;
                //New Added Code//

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PhysicalInventoryReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PhysicalInventoryReferenceID"].Direction = ParameterDirection.Output;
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
                varPhysicalInventoryPlanID = Convert.ToInt32(SQL_MyCommand.Parameters["@PhysicalInventoryPlanID"].Value);
                varPhysicalInventoryTransactionNumber = SQL_MyCommand.Parameters["@PhysicalInventoryTransactionNumber"].Value.ToString();
                varPhysicalInventoryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@PhysicalInventoryReferenceID"].Value);
                if (returnval == 0)
                {
                    if (varAuthorize == true)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, varPhysicalInventoryPlanID, varPhysicalInventoryReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    ////returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, 0, varPhysicalInventoryPlanID, varPhysicalInventoryReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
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
                varPhysicalInventoryPlanID = 0;
            }
            catch
            {
                returnval = -1;
                varPhysicalInventoryPlanID = 0;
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
                int varPhysicalInventoryPlanID,
                int varReferenceID,
                string varTransactionNumber,
                string varPIDescription,
                int varOrganizationUnitID,
                int varStorageLocationID,
                int varWarehouseID,
                int varStorageSectionID,
                DateTime varValidFrom,
                DateTime varValidTo,
                decimal varReorderTolerancePositive,
                decimal varReorderToleranceNegative,
                int varStockAdjustmentNumberingSystemID,
                DateTime varStockAdjustmentTransactionDate,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();

                    //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, varPhysicalInventoryPlanID, 0);
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, varPhysicalInventoryPlanID, varReferenceID, varPIDescription);
                    varPIDescription = arr[0].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_LO_tPhysicalinventoryplan";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PILevelSoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@PIDescription", varPIDescription);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
                SQL_MyCommand.Parameters.AddWithValue("@ValidTo", varValidTo);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderTolerancePositive", varReorderTolerancePositive);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderToleranceNegative", varReorderToleranceNegative);
                SQL_MyCommand.Parameters.AddWithValue("@StockAdjustmentNumberingSystemID", varStockAdjustmentNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@StockAdjustmentTransactionDate", varStockAdjustmentTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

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

                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, varPhysicalInventoryPlanID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                {
                    ////returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, 0, varPhysicalInventoryPlanID, varReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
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
            }
            catch
            {
                returnVal = -1;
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

        public int Delete
            (short varSoftwareSubComponentID,
            int varPhysicalInventoryPlanID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_LO_tPhysicalinventoryplan";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful LO_TPhysicalInventoryPlan_Search
            (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            int varCompanyID,
            int varPhysicalInventoryPlanID,
            byte varStatusID,
            int varNumberingSystemID,
            string varTransactionNumber,
            string varPIDescription,
            int varOrganizationUnitID,
            int varStorageLocationID,
            int varWarehouseID,
            int varStorageSectionID,
            DateTime varValidFrom,
            int varShortCloseReasonUserDefineTypeID,
            int varStockAdjustmentNumberingSystemID,
            DateTime varStockAdjustmentTransactionDate,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_LO_tPhysicalinventoryplan";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PIDescription", varPIDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidFrom", varValidFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShortCloseReasonUserDefineTypeID", varShortCloseReasonUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockAdjustmentNumberingSystemID", varStockAdjustmentNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockAdjustmentTransactionDate", varStockAdjustmentTransactionDate);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
                (
                    System.Web.SessionState.HttpSessionState Session,
                    short varSoftwareSubComponentID,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWarehouseID,
                    int varPhysicalInventoryPlanID,
                    int varReferenceID,
                    byte varStatusID,
                    string varTransactionnumber,
                    byte varSituationID,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_LO_tphysicalinventoryplan_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_LO_tphysicalinventoryplan(
              System.Web.SessionState.HttpSessionState Session,
              int varPhysicalInventoryPlanID,
              int varReferenceID,
              byte varSituationID,
              out byte varOutPutSituationID,
              out bool varValid,
              out bool varAdjustmentExits
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_LO_tphysicalinventoryplan";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //Output Parameter

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt, 10));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@AdjustmentExits", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@AdjustmentExits"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varAdjustmentExits = Convert.ToBoolean(SQL_MyCommand.Parameters["@AdjustmentExits"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@AdjustmentExits"].Value);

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

        public void Check_LO_tphysicalinventoryplan_Account(
              System.Web.SessionState.HttpSessionState Session,
              int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                DateTime varTransactionDate,
                int varOrganizationUnitID,
                int varStorageLocationID,
                int varCompanyID,
                int varWarehouseID,
                int varStorageSectionID,
                out bool varValid,
                out int varOutputSituationID,
                out string varOutItemCode
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_account_LO_tphysicalinventoryplan";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanReferenceID", varPhysicalInventoryPlanReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);


                //Output Parameter

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt, 10));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ItemCode"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutputSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varOutItemCode = Convert.ToString(SQL_MyCommand.Parameters["@ItemCode"].Value);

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
    }
}
