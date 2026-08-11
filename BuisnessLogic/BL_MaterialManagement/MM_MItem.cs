//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Data.OleDb;

namespace BL_MaterialManagement
{
    public class MM_MItem
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
               (
                    System.Web.SessionState.HttpSessionState Session,
                    int varItemTypeID,
                    int varNumberingSystemID,
                    string varCode,
                    string varLegacyCode,
                    string varDescription,
                    string varInvoiceDescription,
                    int varItemGroupID,
                    int varItemCategoryID,
                    int varBaseUOMID,
                    decimal varWeight,
                    int varWeightUOMID,
                    decimal varVolume,
                    int varVolumeUOMID,
                    int varUOMGroupID,
                    int varItemClassID,
                    string varPartNo,
                    string varPacking,
                    string varBrand,
                    string varRemark,
                    bool varHasAttributeDetail,
                    int varItemAccountDefinationID,
                    short varCostingLevelSSCID,
                    decimal varCompanyStandardCost,
                    short varBatchLevelSSCID,
                    byte varLotSerialControlID,
                    int varLotNumberingSystemID,
                    int varSerialNumberingSystemID,
                    int varItemMappingID,
                    int varArttribute,
                    bool varAutomaticNumberingSystem,
                    bool varIsAsset,
                    bool varAllowMultipleBarcode,
                    string varHSN,
                    bool varReorderLevelApplicable,                 
                   decimal varMRPPrice,
                   byte[] varItemImage,
                   int varItemSubGroupID,                  
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    out string varItemCode,
                    out int varItemID, decimal varSafetyStockandinDays,
                    bool varFIFOSystemApplicable,
                   string VarPurchaseType,
                   int VarSupplierID,
                   string VarItemSubCategory,
                   string VarOwnName,
                   bool varShowConsumptionTrend , string varItemStatus,int varMaterialTypeID
)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;
            varItemID = 0;
            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, 0, 0, varDescription, varInvoiceDescription, varPartNo, varBrand, varRemark);
                    varDescription = arr[0].ToString();
                    varInvoiceDescription = arr[1].ToString();
                    varPartNo = arr[2].ToString();
                    //varPacking = arr[3].ToString();
                    varBrand = arr[3].ToString();
                    varRemark = arr[4].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_mitem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@InvoiceDescription", varInvoiceDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseUOMID", varBaseUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@Weight", varWeight);
                SQL_MyCommand.Parameters.AddWithValue("@WeightUOMID", varWeightUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@Volume", varVolume);
                SQL_MyCommand.Parameters.AddWithValue("@VolumeUOMID", varVolumeUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentUOMGroupID", varUOMGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemClassID", varItemClassID);
                SQL_MyCommand.Parameters.AddWithValue("@PartNo", varPartNo);
                SQL_MyCommand.Parameters.AddWithValue("@Packing", varPacking);
                SQL_MyCommand.Parameters.AddWithValue("@Brand", varBrand);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@HasAttributeDetail", varHasAttributeDetail);
                SQL_MyCommand.Parameters.AddWithValue("@ItemAccountDefinationID", varItemAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostingLevelSSCID", varCostingLevelSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyStandardCost", varCompanyStandardCost);
                SQL_MyCommand.Parameters.AddWithValue("@BatchLevelSSCID", varBatchLevelSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@isAsset", varIsAsset);
                SQL_MyCommand.Parameters.AddWithValue("@ItemMapping", varItemMappingID);
                SQL_MyCommand.Parameters.AddWithValue("@ArttributeID", varArttribute);
                SQL_MyCommand.Parameters.AddWithValue("@HSN", varHSN);
                SQL_MyCommand.Parameters.AddWithValue("@AllowMultipleBarcode", varAllowMultipleBarcode);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderLevelApplicable", varReorderLevelApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@SafetyStockInDays", varSafetyStockandinDays);
                SQL_MyCommand.Parameters.AddWithValue("@MRPPrice", varMRPPrice);
                SQL_MyCommand.Parameters.AddWithValue("@ItemSubGroupID", varItemSubGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@FIFOSystemApplicable", varFIFOSystemApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseType ", VarPurchaseType);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", VarSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemSubCategory", VarItemSubCategory);
                SQL_MyCommand.Parameters.AddWithValue("@OwnName", VarOwnName);
                SQL_MyCommand.Parameters.AddWithValue("@Show_Consumption_Trend", varShowConsumptionTrend);
                SQL_MyCommand.Parameters.AddWithValue("@ItemStatus", varItemStatus);
                SQL_MyCommand.Parameters.AddWithValue("@MaterialTypeID", varMaterialTypeID);
                
                if (varItemImage == null)
                {
                    SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemImage", DBNull.Value));
                    SQL_MyCommand.Parameters["@ItemImage"].DbType = DbType.Binary;
                    SQL_MyCommand.Parameters["@ItemImage"].Value = DBNull.Value;
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@ItemImage", varItemImage);
                }

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ItemCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ItemID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varItemCode = SQL_MyCommand.Parameters["@ItemCode"].Value.ToString();
                varItemID = Convert.ToInt32(SQL_MyCommand.Parameters["@ItemID"].Value.ToString());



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
                varItemCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varItemCode = "";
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
        public string GetSelectedStorageLocationId(int ItemId)
        {
            var varRetValue = "";//fn_EmailId_PurchaseOrderInvoice
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_GetSelectedStorageLocationId](" + ItemId + ")";

                varRetValue = SQL_MyCommand.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {

                varRetValue = "";
            }
            return varRetValue;
        }
        public int MM_MItem_Configuration(int ItemId, string LocationValues,int LoginUserId,
             string varBasicUDIDI, string varUDIDI, int varProductTypeID, string varDescriptionOfGoods)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Insert_Update_MM_MItemConfiguration";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemId", ItemId);
                SQL_MyCommand.Parameters.AddWithValue("@LocationValues", LocationValues); 
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserId", LoginUserId);
                SQL_MyCommand.Parameters.AddWithValue("@BasicUDIDI", varBasicUDIDI);
                SQL_MyCommand.Parameters.AddWithValue("@UDIDI", varUDIDI);
                SQL_MyCommand.Parameters.AddWithValue("@ProductTypeID", varProductTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@DescriptionOfGoods", varDescriptionOfGoods);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                //throw ex;
            }
            return returnVal;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_MM_MItemConfiguration
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_MItemConfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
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
                throw ex;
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





        public int MM_MItem_Remove_ImagePath(string ItemCode)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_Update_MM_Mitem_ImagePath";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Code", ItemCode);
                SQL_MyCommand.Parameters.AddWithValue("@Virtualpath", null);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", null);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int MM_MItem_Update_ImagePath(string ItemCode, string VirtualPath, string PhysicalPath)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_Update_MM_Mitem_ImagePath";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Code", ItemCode);
                SQL_MyCommand.Parameters.AddWithValue("@Virtualpath", VirtualPath);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", PhysicalPath);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Update
        (
                System.Web.SessionState.HttpSessionState Session,
               int varItemID,
               int varItemCategoryID,
                string varCode,
                string varLegacyCode,
                string varDescription,
                string varInvoiceDescription,
                int varItemGroupID,
                int varBaseUOMID,
                decimal varWeight,
                int varWeightUOMID,
                decimal varVolume,
                int varVolumeUOMID,
                int varUOMGroupID,
                int varItemClassID,
                string varPartNo,
                string varPacking,
                string varBrand,
                string varRemark,
                bool varHasAttributeDetail,
                int varItemAccountDefinationID,
                short varCostingLevelSSCID,
                decimal varCompanyStandardCost,
                short varBatchLevelSSCID,
                byte varLotSerialControlID,
                int varLotNumberingSystemID,
                int varSerialNumberingSystemID,
                int varItemMappingID,
                int varArttribute,
                bool varAutomaticNumberingSystem,
                bool varIsAsset,
                bool varAllowMultipleBarcode, string varHSN,
                bool varReorderLevelApplicable,
                decimal varMRPPrice,               
                byte[] varItemImage, decimal varSaftyStockandinDays,
                int varItemSubGroupID,
                bool varFIFOSystemApplicable,
                string VarPurchaseType,
                int VarSupplierID,
                string VarItemSubCategory,
                string VarOwnName,
                bool varShowConsumptionTrend,
             string varFolderPath, string varVirtualPath,
                bool varDeactive,
                int varItemTypeID,
                DataSet SQL_MyDataSet_LanguageSetting_Information, string varItemStatus,
                int varMaterialTypeID

        )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, varItemID, 0, varDescription, varInvoiceDescription, varPartNo, varBrand, varRemark);
                    varDescription = arr[0].ToString();
                    varInvoiceDescription = arr[1].ToString();
                    varPartNo = arr[2].ToString();
                    //varPacking = arr[3].ToString();
                    varBrand = arr[3].ToString();
                    varRemark = arr[4].ToString();
                }
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_mitem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@itemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@InvoiceDescription", varInvoiceDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseUOMID", varBaseUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@Weight", varWeight);
                SQL_MyCommand.Parameters.AddWithValue("@WeightUOMID", varWeightUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@Volume", varVolume);
                SQL_MyCommand.Parameters.AddWithValue("@VolumeUOMID", varVolumeUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentUOMGroupID", varUOMGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemClassID", varItemClassID);
                SQL_MyCommand.Parameters.AddWithValue("@PartNo", varPartNo);
                SQL_MyCommand.Parameters.AddWithValue("@Packing", varPacking);
                SQL_MyCommand.Parameters.AddWithValue("@Brand", varBrand);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@HasAttributeDetail", varHasAttributeDetail);
                SQL_MyCommand.Parameters.AddWithValue("@ItemAccountDefinationID", varItemAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@CostingLevelSSCID", varCostingLevelSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyStandardCost", varCompanyStandardCost);
                SQL_MyCommand.Parameters.AddWithValue("@BatchLevelSSCID", varBatchLevelSSCID);
                SQL_MyCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@isAsset", varIsAsset);
                SQL_MyCommand.Parameters.AddWithValue("@AllowMultipleBarcode", varAllowMultipleBarcode);
                SQL_MyCommand.Parameters.AddWithValue("@ItemMapping", varItemMappingID);
                SQL_MyCommand.Parameters.AddWithValue("@ArttributeID", varArttribute);
                SQL_MyCommand.Parameters.AddWithValue("@HSN", varHSN);
                SQL_MyCommand.Parameters.AddWithValue("@ReorderLevelApplicable", varReorderLevelApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@SafetyStockInDays", varSaftyStockandinDays);
                SQL_MyCommand.Parameters.AddWithValue("@MRPPrice", varMRPPrice);
                SQL_MyCommand.Parameters.AddWithValue("@ItemSubGroupID", varItemSubGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@FIFOSystemApplicable ", varFIFOSystemApplicable);
                SQL_MyCommand.Parameters.AddWithValue("@PurchaseType ", VarPurchaseType);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", Convert.ToInt32(VarSupplierID));
                SQL_MyCommand.Parameters.AddWithValue("@ItemSubCategory", VarItemSubCategory);
                SQL_MyCommand.Parameters.AddWithValue("@OwnName", VarOwnName);
                SQL_MyCommand.Parameters.AddWithValue("@Show_Consumption_Trend ", varShowConsumptionTrend);
                SQL_MyCommand.Parameters.AddWithValue("@VirtualPath", varVirtualPath);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", varFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@Deactive", varDeactive);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemStatus", varItemStatus);
                SQL_MyCommand.Parameters.AddWithValue("@MaterialTypeID", varMaterialTypeID);
                
                if (varItemImage == null)
                {
                    SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemImage", DBNull.Value));
                    SQL_MyCommand.Parameters["@ItemImage"].DbType = DbType.Binary;
                    SQL_MyCommand.Parameters["@ItemImage"].Value = DBNull.Value;
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@ItemImage", varItemImage);
                }
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            (int varItemID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_mitem";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemTypeID,
                string varCode,
                string varLegacyCode,
                string varDescription,
                string varInvoiceDescription,
                int varItemGroupID,
                int varItemCategoryID,
                int varBaseUOMID,
                int varWeightUOMID,
                int varVolumeUOMID,
                int varUOMGroupID,
                int varClassManagementID,
                string varPartNo,
                string varPacking,
                string varBrand,
                string varRemark,
                int varItemAccountDefinationID,
                short varCostingLevelSSCID,
                short varBatchLevelSSCID,
                byte varLotSerialControlID,
                int varLotNumberingSystemID,
                int varSerialNumberingSystemID,             
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceDescription", varInvoiceDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BaseUOMID", varBaseUOMID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WeightUOMID", varWeightUOMID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VolumeUOMID", varVolumeUOMID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentUOMGroupID", varUOMGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartNo", varPartNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Packing", varPacking);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Brand", varBrand);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemAccountDefinationID", varItemAccountDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostingLevelSSCID", varCostingLevelSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BatchLevelSSCID", varBatchLevelSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotSerialControlID", varLotSerialControlID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberingSystemID", varLotNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SerialNumberingSystemID", varSerialNumberingSystemID);
                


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
                throw ex;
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
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                byte varStockStatusID,
                int varItemID,
                string varCodeDescription,
                bool varDeactivate,
                bool varShowAll,
                int varItemCategoryID,
                int varItemGroupID,
                int varItemTypeID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockStatusID", varStockStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Barcode
    (
        System.Web.SessionState.HttpSessionState Session,
        int varCompanyID,
        int varOrganizationUnitID,
        string varCodeDescription,
        byte varSituationID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_quicksearch_barcode";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Configuration_QuickSearch
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varSalesOrganizationID,
                int varDistributionChannelID,
                short varBusinessProcessSoftwaresubcomponentID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varStockStatusID,
                int varItemID,
                byte varSituationID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_configuration_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BusinessProcessSoftwaresubcomponentID", varBusinessProcessSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockStatusID", varStockStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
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

        public DataSet ItemList_Inherit
             (
                System.Web.SessionState.HttpSessionState Session,
                 int varLoginCompanyID,
                 int varLoginOrganizationUnitID,
                 byte varItemTypeID,
                 byte varSourceID,
                 byte varItemUsageID,
                 string varFromItemCode,
                 string varToItemCode,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_MM_mitem_Inherit";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SourceID", varSourceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemUsageID", varItemUsageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromItemCode", varFromItemCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToItemCode", varToItemCode);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            objLogin_Information = null;
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public bool Check_Item_IsMapped(int varItemID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_mitem_IsMapped](" + varItemID + ")";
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


        //rupesh
        public bool Check_Item_InStock(int varItemID)
        {
            bool varRetValue=true;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_mitem_IsMapped](" + varItemID + ")";
                //return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
                return varRetValue;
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

        //rupesh
        public bool Check_Item_Description_Uniquekey(string varDescription)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_MItemMaster_Uniquekey]('" + varDescription + "')";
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
        public bool Check_Item_IsDeactivated(int varItemID, int varCompanyID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_mitem_companyconfiguration_deactivate](" + varItemID + "," + varCompanyID + ")";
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

        public bool Check_For_MM_MItem(
            System.Web.SessionState.HttpSessionState Session,
            int varItemID,
            int varReferenceID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varWarehouseID,
            DateTime varTransactionDate,
            byte varItemTypeSituationID,
            byte varSituationID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ItemTypeSituationID", varItemTypeSituationID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_mm_mitem]( @ItemID, @ReferenceID, @CompanyID, @OrganizationUnitID, @WarehouseID, @LoginUserID, @TransactionDate, @ItemTypeSituationID, @SituationID)";
                //SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_mm_mitem](" + varItemID + "," + varReferenceID + "," + varCompanyID + "," + varOrganizationUnitID + "," + varWarehouseID + "," + objLogin_Information.LoginUserID + ",'" + varTransactionDate + "'," + varItemTypeSituationID + "," + varSituationID + ")";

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

        public decimal Get_BaseUOMUnits(int varItemID, int varUOMID)
        {
            decimal varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_get_baseuomunits](" + varItemID + "," + varUOMID + "," + 0 + ")";
                return varRetValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful getItemInformationAsPerSystem
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varUomID,
                byte varStockTypeID,
                byte varStockSubTypeID,
                byte varStockStatusID,
                out decimal varTotalStock,
                out decimal varCostPerItem
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_get_MM_titem_Inventory";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@UomID", varUomID);
                SQL_MyCommand.Parameters.AddWithValue("@StockTypeID", varStockTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@StockSubTypeID", varStockSubTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@StockStatusID", varStockStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", objLogin_Information.NullDate);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@TotalStock", SqlDbType.Money));
                SQL_MyCommand.Parameters["@TotalStock"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CostPerItem", SqlDbType.Money));
                SQL_MyCommand.Parameters["@CostPerItem"].Direction = ParameterDirection.Output;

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
                varTotalStock = Convert.ToDecimal(SQL_MyCommand.Parameters["@TotalStock"].Value);
                varCostPerItem = Convert.ToDecimal(SQL_MyCommand.Parameters["@CostPerItem"].Value);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_MM_TItem_Cost
             (
                 System.Web.SessionState.HttpSessionState Session,
                 int varReferenceID,
                 int varCompanyID,
                 int varItemID,
                 decimal varUnits,
                 decimal varNetUnitprice,
                 decimal varOldUnits,
                 decimal varOldNetUnitprice,
                 byte varSituationID,
                 out decimal varItemCost,
                 out int varCostingReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_get_mm_titem_cost";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@Units", varUnits);
                SQL_MyCommand.Parameters.AddWithValue("@NetUnitprice", varNetUnitprice);
                SQL_MyCommand.Parameters.AddWithValue("@OldUnits", varOldUnits);
                SQL_MyCommand.Parameters.AddWithValue("@OldNetUnitprice", varOldNetUnitprice);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemCost", SqlDbType.Money));
                SQL_MyCommand.Parameters["@ItemCost"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CostingReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CostingReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.ExecuteNonQuery();

                varItemCost = Convert.ToDecimal(SQL_MyCommand.Parameters["@ItemCost"].Value);
                varCostingReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CostingReferenceID"].Value);
                if (varItemCost == 0)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
            }
            //catch (SqlException ex)
            //{
            //    varItemCost = 0;
            //    varCostingReferenceID = 0;
            //    SQL_MyCommand.Transaction.Rollback();
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}
            catch
            {
                varItemCost = 0;
                varCostingReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

        //rupesh
        public int Get_MM_TItem_ClosingStock_ThirdParty
           (
               string varCode,
               int varItemID,
               int varSituationID,
               out int varStock)
        {
          
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_Get_ClosingStock_ThirdParty";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Stock", SqlDbType.Int));
                SQL_MyCommand.Parameters["@Stock"].Direction = ParameterDirection.Output;

                SQL_MyCommand.ExecuteNonQuery();

                varStock = Convert.ToInt32(SQL_MyCommand.Parameters["@Stock"].Value);
                return varStock;
                
            }
            catch(Exception ex)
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











        //Start...Srinivas
        public DataSet Import_Information
           (
               string varFileType,
               string varFilePath,
                int varSSCID,
                System.Web.SessionState.HttpSessionState Session,
                out string varMessage

           )
        {

          
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;

            DataSet My_Excel_DataSet_OU = new DataSet();
            DataTable My_Excel_DataTable_OU;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            //OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(varFileType, varFilePath));
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string sheet_ItemDetails = "ItemDetails$";
                string sheet_OUDetails = "OUDetails$"; ;
                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet_ItemDetails + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;
                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);
                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);
                oad.Fill(My_Excel_DataTable);


                OleDbCommand My_OleDbCommand1 = new OleDbCommand("SELECT * FROM [" + sheet_OUDetails + "]", conn);
                My_OleDbCommand1.CommandType = CommandType.Text;
                My_Excel_DataTable_OU = new DataTable();
                My_Excel_DataSet_OU.Tables.Add(My_Excel_DataTable_OU);
                OleDbDataAdapter oad1 = new OleDbDataAdapter();
                oad1.SelectCommand = My_OleDbCommand1;
                oad1.FillSchema(My_Excel_DataTable_OU, SchemaType.Mapped);
                oad1.Fill(My_Excel_DataTable_OU);



                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_MM_MItemMaster";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName_OU", My_Excel_DataSet_OU.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName_OU", My_Excel_DataSet_OU.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText_OU", My_Excel_DataSet_OU.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreatedByID", Convert.ToInt32(objLogin_Information.LoginUserID));



                SQL_MyDataAdapter.Fill(My_Return_DataSet);
                varMessage = "";
                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                varMessage = ex.Message;
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
             return   My_Return_DataSet = null;
                
            }
        }
        //End...Srinivas

        

  public DataSet MM_GoodReceipt_UpdateLotNumberFromExcelFile
            (string varFileType, string varFilePath, DataSet LotNumberdataset ,
                 System.Web.SessionState.HttpSessionState Session, out string varMessage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
           
            DataTable My_Excel_DataTable;
            string connstring = string.Empty;

            if (varFileType.CompareTo(".xls") == 0)
                connstring = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + varFilePath + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
            else
                connstring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties='Excel 12.0;HDR=YES';"; //for above excel 2007  
           // connstring = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";

            OleDbConnection conn = new OleDbConnection(connstring);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string sheet_UpdateLotNumber = "UpdateLotNumber$";
               
                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet_UpdateLotNumber + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;
                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);
                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);
                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_Bulk_UpdateLotNumber";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberDataSetName", LotNumberdataset.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberTableName", LotNumberdataset.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberxmlText", LotNumberdataset.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModifyByID", Convert.ToInt32(objLogin_Information.LoginUserID));



                SQL_MyDataAdapter.Fill(My_Return_DataSet);
                varMessage = "";
                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                varMessage = ex.Message;
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                return My_Return_DataSet = null;

            }
        }




    }
}