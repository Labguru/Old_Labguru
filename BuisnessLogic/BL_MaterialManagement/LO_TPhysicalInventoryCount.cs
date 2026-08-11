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
    public class LO_TPhysicalInventoryCount
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;


        public int Insert
         (
             System.Web.SessionState.HttpSessionState Session,
             int varCompanyID,
             byte varStatusID,
             int varPhysicalInventoryPlanID,
             int varPhysicalInventoryPlanReferenceID,
             short varPILevelSoftwareSubComponentID,
             int varStorageLocationID,
             int varStorageSectionID,
             int varStorageBinID,
              bool varAuthorize,
             DataSet SQL_MyDataSet_Detail_Information,
             out int varPhysicalInventoryCountID,
             out int varPhysicalInventoryCountReferenceID
          )
        {
            int returnval = 0;
            varPhysicalInventoryCountID = 0;
            varPhysicalInventoryCountReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                //{

                //    ArrayList arr = new ArrayList();
                //    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, varStockTransferNoteID, varStockTransferNoteReferenceID, "", varRemark, varReferenceEntryNumber);
                //    //arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, 0, 0, null, varRemark, varReferenceEntryNumber);
                //    varRemark = arr[0].ToString();
                //    varReferenceEntryNumber = arr[1].ToString();
                //}

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_LO_tphysicalinventorycount";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryPlanReferenceID", varPhysicalInventoryPlanReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@PILevelSoftwareSubComponentID", varPILevelSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PhysicalInventoryCountID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PhysicalInventoryCountID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PhysicalInventoryCountReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PhysicalInventoryCountReferenceID"].Direction = ParameterDirection.Output;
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

                varPhysicalInventoryCountID = Convert.ToInt32(SQL_MyCommand.Parameters["@PhysicalInventoryCountID"].Value);
                varPhysicalInventoryCountReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@PhysicalInventoryCountReferenceID"].Value);
                //New Added Code//

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, 0, varStockTransferNoteID, varStockTransferNoteReferenceID, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran);
                //}
                if (returnval == 0)
                {
                    SaveDetailInformation(Session, varPhysicalInventoryCountReferenceID, varPhysicalInventoryCountID, SQL_MyDataSet_Detail_Information, SQL_MyCommand.Connection);
                }
                if (returnval == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount, varPhysicalInventoryCountID, varPhysicalInventoryCountReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Freeze), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
                    }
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
                 int varPhysicalInventoryCountID,
                 int varPhysicalInventoryCountReferenceID,
                 bool varAuthorize,
                 DataSet SQL_MyDataSet_Detail_Information
              )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                returnVal = SaveDetailInformation(Session, varPhysicalInventoryCountReferenceID, varPhysicalInventoryCountID, SQL_MyDataSet_Detail_Information, SQL_MyCommand.Connection);

                //returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varRequestID, varReferenceID, varRefDocID, varTransactiondate, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ItemAttribute_Information);

                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount, varPhysicalInventoryCountID, varPhysicalInventoryCountReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Freeze), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCompanyID,
                int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                short varPILevelSoftwareSubComponentID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_LO_tphysicalinventorycount";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanReferenceID", varPhysicalInventoryPlanReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PILevelSoftwareSubComponentID", varPILevelSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);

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

        public byte Get_PIStatus(decimal varStockUnits, decimal varCalculatedUnits, decimal varMinTolerancePercentage, decimal varMaxTolerancePercentage)
        {
            if (varStockUnits == varCalculatedUnits)
            {
                return (byte)BL_Common.Common.Enum_PIStatus.No_Adjustment; //Return Enum For No Adjustment
            }
            else if (varMinTolerancePercentage!=0 || varMaxTolerancePercentage!=0)
            {
                if ((varStockUnits - (varStockUnits * (varMinTolerancePercentage / 100)) <= varCalculatedUnits) && (varCalculatedUnits <= varStockUnits + (varStockUnits * (varMaxTolerancePercentage / 100))))
                {
                    return (byte)BL_Common.Common.Enum_PIStatus.For_Adjustment; //return Enum For Adjustment
                }
                else
                {
                    return (byte)BL_Common.Common.Enum_PIStatus.Recount; // Return Enum For Recount
                }
            }
            else
            {
                if (varCalculatedUnits < varStockUnits || varCalculatedUnits > varStockUnits)
                {
                    return (byte)BL_Common.Common.Enum_PIStatus.For_Adjustment;
                }
                else
                {
                    return (byte)BL_Common.Common.Enum_PIStatus.Recount; 
                }
            }

        }

        public int SaveDetailInformation
         (
             System.Web.SessionState.HttpSessionState Session,
            int varReferenceID,
            int varPhysicalInventoryCountID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlConnection SQL_MyConnection
         )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varRemark = "";
            string varRemark1 = "";
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                        varRemark1 = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    }

                    //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalInventoryCountDetailID"] != 0))
                    {
                        SQL_MyCommand.CommandText = "usp_delete_LO_tphysicalinventorycountdetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@PhysicalInventoryCountDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalInventoryCountDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    // $$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalInventoryCountDetailID"] == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_LO_tphysicalinventorycountdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalInventoryCountID ", varPhysicalInventoryCountID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PIStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["New_PIStatus"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockSubTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockSubTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StockStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StockStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SystemUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SystemUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CountUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RecountUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RecountUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RecountProcess", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RecountProcess"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CountedDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountedDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    //$$$ Check case for update 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalInventoryCountDetailID"] != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_LO_tphysicalinventorycountdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalInventoryCountDetailID ", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalInventoryCountDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SystemUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SystemUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CountUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RecountUnits", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RecountUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PIStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["New_PIStatus"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RecountProcess", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RecountProcess"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CountedDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountedDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", varRemark1);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand.Transaction.Rollback();
            }


            return returnVal;
        }

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
            //int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                int varReferenceID,
                byte varStatusID,
                int varPhysicalInventoryCountID,
                int varPhysicalInventoryPlanID,
                int varPhysicalInventoryPlanReferenceID,
                short varPILevelSoftwareSubComponentID,
                short varPIStatusID,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varStockTypeID,
                byte varStockSubTypeID,
                byte varStockStatusID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID
                )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_LO_tphysicalinventorycountdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanID", varPhysicalInventoryPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PhysicalInventoryPlanReferenceID", varPhysicalInventoryPlanReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PILevelSoftwareSubComponentID", varPILevelSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PIStatusID", varPIStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTypeID", varStockTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockSubTypeID", varStockSubTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockStatusID", varStockStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);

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

    }
}
