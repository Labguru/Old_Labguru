//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_MItem_OUConfiguration
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;


        public int Bulk_Insert
              (
            System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDetailDataSet
               )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;
            string varXmlData;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_mm_mitem_Inherit_bulk";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                varXmlData = SQL_MyDetailDataSet.GetXml();
                SQL_MyCommand.Parameters.AddWithValue("@xmltext", varXmlData);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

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
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Insert
               (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                int varOrganizationUnitID,
                int varStockUOMID,
                int varCostingMethodID,
                decimal varStandardCost,
                byte varSourceID,
                int varPurchasingOrganizationID,
                int varPurchasingGroupID,
                byte varItemUsageID,
                byte varAllocationMethodID,
                byte varLotSerialControlID,
                int varLotNumberingSystemID,
                int varSerialNumberingSystemID,
                byte varTrackingID,
                decimal varSelfLife,
                byte varDurationID,
                byte varPlanningTypeID,
                short varReorderActivityBySSCID,
                decimal varReorderLevel,
                decimal varReorderQuantity,
                decimal varMinimumQuatity,
                decimal varMaximumQuantity,
                bool varStorageAllocationMandatory,
                decimal varStandardUnitPurchasePrice,
                int varPurchaseUOMID,
                int varStandardSupplierID,
                decimal varMinimumRemainingSelfLife,
                byte varMinimumRemainingSelfLifeDurationID,
                decimal varStorageCondition,
                decimal varTemperatureCondition,
                bool varAllowNegativeStock,
                bool varIsStockAvailable,
             DataSet SQL_MyDataSet_Detail_Information
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_mitem_ouconfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StockUOMID", varStockUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@NoteID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@CostingMethodID", varCostingMethodID);
                SQL_MyCommand.Parameters.AddWithValue("@StandardCost", varStandardCost);
                SQL_MyCommand.Parameters.AddWithValue("@SourceID", varSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupID", varPurchasingGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemUsageID", varItemUsageID);
                SQL_MyCommand.Parameters.AddWithValue("@AllocationMethodID", varAllocationMethodID);
                SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TrackingID", varTrackingID);
                SQL_MyCommand.Parameters.AddWithValue("@SelfLife", varSelfLife);
                SQL_MyCommand.Parameters.AddWithValue("@SelfLifeDurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumRemainingSelfLife", varMinimumRemainingSelfLife);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumRemainingSelfLifeDurationID", varMinimumRemainingSelfLifeDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PlanningTypeID", varPlanningTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderActivityBySSCID", varReorderActivityBySSCID);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderLevel", varReorderLevel);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderQuantity", varReorderQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumQuatity", varMinimumQuatity);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumQuantity", varMaximumQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@StorageAllocationMandatory", varStorageAllocationMandatory);
                SQL_MyCommand.Parameters.AddWithValue("@StorageCondition", varStorageCondition);
                SQL_MyCommand.Parameters.AddWithValue("@TemperatureCondition", varTemperatureCondition);
                SQL_MyCommand.Parameters.AddWithValue("@StandardUnitPurchasePrice", varStandardUnitPurchasePrice);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseUOMID", varPurchaseUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@StandardSupplierID", varStandardSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@IsStockAvailable", varIsStockAvailable);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                returnval = Save_Detail_Information(Session, varItemID, varOrganizationUnitID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Update
        (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                int varOrganizationUnitID,
                int varStockUOMID,
                int varCostingMethodID,
                decimal varStandardCost,
                byte varSourceID,
                int varPurchasingOrganizationID,
                int varPurchasingGroupID,
                byte varItemUsageID,
                byte varAllocationMethodID,
                byte varLotSerialControlID,
                int varLotNumberingSystemID,
                int varSerialNumberingSystemID,
                byte varTrackingID,
                decimal varSelfLife,
                byte varDurationID,
                byte varPlanningTypeID,
                short varReorderActivityBySSCID,
                decimal varReorderLevel,
                decimal varReorderQuantity,
                decimal varMinimumQuatity,
                decimal varMaximumQuantity,
                bool varStorageAllocationMandatory,
                decimal varStandardUnitPurchasePrice,
                int varPurchaseUOMID,
                int varStandardSupplierID,
                decimal varMinimumRemainingSelfLife,
                byte varMinimumRemainingSelfLifeDurationID,
                decimal varStorageCondition,
                decimal varTemperatureCondition,
                bool varAllowNegativeStock,
                bool varIsStockAvailable,
                 DataSet SQL_MyDataSet_Detail_Information
        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_mitem_ouconfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@StockUOMID", varStockUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@CostingMethodID", varCostingMethodID);
                SQL_MyCommand.Parameters.AddWithValue("@StandardCost", varStandardCost);
                SQL_MyCommand.Parameters.AddWithValue("@SourceID", varSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@PurchasingGroupID", varPurchasingGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemUsageID", varItemUsageID);
                SQL_MyCommand.Parameters.AddWithValue("@AllocationMethodID", varAllocationMethodID);
                SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TrackingID", varTrackingID);
                SQL_MyCommand.Parameters.AddWithValue("@SelfLife", varSelfLife);
                SQL_MyCommand.Parameters.AddWithValue("@SelfLifeDurationID", varDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@PlanningTypeID", varPlanningTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderActivityBySSCID", varReorderActivityBySSCID);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderLevel", varReorderLevel);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderQuantity", varReorderQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumQuatity", varMinimumQuatity);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumQuantity", varMaximumQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@StorageAllocationMandatory", varStorageAllocationMandatory);
                SQL_MyCommand.Parameters.AddWithValue("@StandardUnitPurchasePrice", varStandardUnitPurchasePrice);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseUOMID", varPurchaseUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@StandardSupplierID", varStandardSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumRemainingSelfLife", varMinimumRemainingSelfLife);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumRemainingSelfLifeDurationID", varMinimumRemainingSelfLifeDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageCondition", varStorageCondition);
                SQL_MyCommand.Parameters.AddWithValue("@TemperatureCondition", varTemperatureCondition);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@IsStockAvailable", varIsStockAvailable);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_Detail_Information(Session, varItemID, varOrganizationUnitID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (int varItemID, int varOrganizationUnitID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_mitem_ouconfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);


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

        public DataSet Search
            (
            System.Web.SessionState.HttpSessionState Session,
            int varItemID, 
            int varOrganizationUnitID,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_ouconfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        //-------------------------------- grid related Coding -------------------------------------------

        public DataSet Search_OUConfiguratio_storage_location
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varItemID,
                int varOrganizationUnitID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_ouconfiguration_storagelocation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {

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



        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                int varOrganizationUnitID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"].ToString()) != 0)
                         && ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"]) == true))
                            && ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false)))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_mitem_ouconfiguration_storagelocation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));


                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    else if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"]) == false && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                            )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_mitem_ouconfiguration_storagelocation";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                        //$$$ Check case for update
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"].ToString()) != 0))
                        if (

                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"])) != Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_OLD"])
                            || (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"])) != (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity_OLD"]))
                            || (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"])) != (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity_OLD"]))
                            || (Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"])) != (Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo_OLD"]))
                            )
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_mitem_ouconfiguration_storagelocation";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                            SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


    }
}
