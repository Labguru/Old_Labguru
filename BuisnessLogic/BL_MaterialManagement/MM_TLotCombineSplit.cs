using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_TLotCombineSplit
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
               (
                    System.Web.SessionState.HttpSessionState Session, 
                    //short varSoftwareSubComponentID,
                    int varReferenceID,
                    byte varLoginLanguageID,
                    short varTransactionTypeID,
                    byte varStatusID,
                    int varNumberingsystemID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWareHouseID,
                    int varStorageLocationID,
                    int varStorageSectionID,
                    int varStorageBinID,
                    int varItemID,
                    int varItemNumberingSystemID,
                    int varUOMID,
                    short varBatchLevelID,
                    int varLotNumberID,
                    int varLotNumberReferenceID,
                    string varLotNumber,
                    decimal varLotQuantity,
                    byte varStockStatusID,                   
                    string varRemark,
                    short varCreatedbyID,
                    short varModifyByID,
                    bool varAutomaticNumberingSystem,
                    bool varIsAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
                    DataSet SQL_MyDataSet_LanguageSetting_Information,
                    out string varTransactionCode)
        {
            int returnval = 0;
            int varLotCombineSplitID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varTransactionTypeID, 0, 0, null, varRemark, varReferenceEntryNumber);
                    varRemark = arr[1].ToString();
                    varReferenceEntryNumber = arr[2].ToString();

                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_TLotCombineSplit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentUsageID", varTransactionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWareHouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemNumberingSystemID", varItemNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@BatchLevelID", varBatchLevelID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberID", varLotNumberID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberReferenceID", varLotNumberReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumber", varLotNumber);
                SQL_MyCommand.Parameters.AddWithValue("@LotQuantity", varLotQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@AcceptRejectID", varStockStatusID);              
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LotCombineSplitTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@LotCombineSplitTransactionNumber"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@LotCombineSplitID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@LotCombineSplitID"].Direction = ParameterDirection.Output;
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
                varTransactionCode = SQL_MyCommand.Parameters["@LotCombineSplitTransactionNumber"].Value.ToString();
                varLotCombineSplitID = Convert.ToInt32(SQL_MyCommand.Parameters["@LotCombineSplitID"].Value);
                //New Added Code//
                
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varTransactionTypeID, varLotCombineSplitID, varReferenceID, varCreatedbyID, varTransactiondate, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnval == 0 && varIsAuthorize == true)
                {
                   // returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, varLotCombineSplitID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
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
                returnval = ex.Number;
                varTransactionCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTransactionCode = "";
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
                    //short varSoftwareSubComponentID,
                    int varLotCombineSplitID,
                    int varReferenceID,
                    byte varLoginLanguageID,
                    short varTransactionTypeID,
                    string varTransactionnumber,
                    DateTime varTransactiondate,
                    string varReferenceEntryNumber,
                    DateTime varEntryDate,
                    int varCompanyID,
                    int varOrganizationUnitID,
                    int varWareHouseID,
                    int varStorageLocationID,
                    int varStorageSectionID,
                    int varStorageBinID,
                    int varItemID,
                    int varItemNumberingSystemID,
                    int varUOMID,
                    short varBatchLevelID,
                    int varLotNumberID,
                    int varLotNumberReferenceID,
                    string varLotNumber,
                    decimal varLotQuantity,
                    byte varStockStatusID,                   
                    string varRemark,
                    short varModifyByID,
                    bool varAutomaticNumberingSystem,
                    bool varIsAuthorize,
                    DataSet SQL_MyDataSet_Detail_Information,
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
                   
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, varTransactionTypeID, varLotCombineSplitID, varReferenceID, null, varRemark, varReferenceEntryNumber);
                    varRemark = arr[1].ToString();
                    varReferenceEntryNumber = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_TLotCombineSplit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentUsageID", varTransactionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWareHouseID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemNumberingSystemID", varItemNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@BatchLevelID", varBatchLevelID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberID", varLotNumberID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumberReferenceID", varLotNumberReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LotNumber", varLotNumber);
                SQL_MyCommand.Parameters.AddWithValue("@LotQuantity", varLotQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@AcceptRejectID", varStockStatusID);              
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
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

                
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varTransactionTypeID, Convert.ToInt32(SQL_MyCommand.Parameters["@LotCombineSplitID"].Value), varReferenceID, varModifyByID, varTransactiondate, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }

                if (returnVal == 0 && varIsAuthorize == true)
                {
                    //returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, varLotCombineSplitID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            (int varLotCombineSplitID, int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_TLotCombineSplit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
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

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session, 
               // short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varStatusID,
                int varLoginUserID,
                int varReferenceID,
                short varTransactionTypeID,
                int varNumberingsystemID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWareHouseID,
                int varStorageLocationID,
                int varStorageSectionID,
                int varStorageBinID,
                int varItemID,
                int varUOMID,
                int varLotNumberID,
                int varLotNumberReferenceID,
                string varLotNumber,
                byte varStockStatusID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TLotCombineSplit";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentUsageID", varTransactionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotCombineSplitID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWareHouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageLocationID", varStorageLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageSectionID", varStorageSectionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StorageBinID", varStorageBinID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberID", varLotNumberID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberReferenceID", varLotNumberReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AcceptRejectID", varStockStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumber", varLotNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);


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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }


        public DataSet Search_Detail_Information
             (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserID,
                int varLotCombineSplitDetailID,
                int varLotCombineSplitID,
                int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tlotCombineSplitdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotCombineSplitDetailID", varLotCombineSplitDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                int varLotCombineSplitID,
                int varReferenceID,
                short varCreatedByID,
                DateTime varTransactionDate,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            int varSerialNo = 1;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotCombineSplitDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_tlotCombineSplitdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotCombineSplitDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotCombineSplitDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();


                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotCombineSplitDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_TLotCombineSplitdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNumberID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberReferenceID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNumberReferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumber", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNumber"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptRejectID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptRejectID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                               
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotCombineSplitDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_TLotCombineSplitdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotCombineSplitDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotCombineSplitDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotCombineSplitID", varLotCombineSplitID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarehouseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarehouseID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageLocationID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageLocationID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageSectionID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageSectionID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StorageBinID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StorageBinID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNumberID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LotNumberReferenceID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNumberReferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Quantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AcceptRejectID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AcceptRejectID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", varSerialNo);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                               
                    }
                    varSerialNo++;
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

        public DataSet Search_LotNumber_Information
       (
          System.Web.SessionState.HttpSessionState Session, 
          short varSoftwareSubcomponentID,
          int varReferenceID,
          byte varStatusID,
          string varLotNumber,
          int varExcludeLotNumberID,
          int varExcludeLotNumberReferenceID,
          string varExcludeLotNumber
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_common_lotnumber_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumber", varLotNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberID", varExcludeLotNumberID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LotNumberReferenceID", varExcludeLotNumberReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeLotNumber", varExcludeLotNumber);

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

                
    }
}
