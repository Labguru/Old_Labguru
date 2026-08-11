//CHANGED BY HEMANT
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
    public class MM_MItemType
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                bool varPreExists,
                int varReferenceItemTypeID,
                bool varBusinessItem,
                bool varScheduleLineAllowed,
                bool varIsReturns,
                bool varWithQuantityStructure,
                bool varWeightVolumeRelevant,
                bool varAutomaticBatchDetermination,
                bool varCreatePurchaseOrderAutomatically,
                bool varQuantityUpdating,
                bool varValueUpdating,
                int varAuthorizationGroupID,
                int varItemCategoryID,
                int varClassManagementID,
                bool varAllowNegativeStock,
                bool varAutomaticNumberingSystem,
            // DataSet SQL_MyDataSet_Detail_Information,
                out string varItemTypeCode,
                DataSet SQL_MyDataSet_LanguageSetting_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;
            int varItemTypeID = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, 0, 0, varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_mitemtype";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@PreExists", varPreExists);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceItemTypeID", varReferenceItemTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BusinessItem", varBusinessItem);
                SQL_MyCommand.Parameters.AddWithValue("@ScheduleLineAllowed", varScheduleLineAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@IsReturns", varIsReturns);
                SQL_MyCommand.Parameters.AddWithValue("@WithQuantityStructure", varWithQuantityStructure);
                SQL_MyCommand.Parameters.AddWithValue("@WeightVolumeRelevant", varWeightVolumeRelevant);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticBatchDetermination", varAutomaticBatchDetermination);
                SQL_MyCommand.Parameters.AddWithValue("@CreatePurchaseOrderAutomatically", varCreatePurchaseOrderAutomatically);
                SQL_MyCommand.Parameters.AddWithValue("@QuantityUpdating", varQuantityUpdating);
                SQL_MyCommand.Parameters.AddWithValue("@ValueUpdating", varValueUpdating);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemTypeCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ItemTypeCode"].Direction = ParameterDirection.Output;
                //Output Parameter 

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ItemTypeID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ItemTypeID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varItemTypeCode = SQL_MyCommand.Parameters["@ItemTypeCode"].Value.ToString();
                varItemTypeID = Convert.ToInt32(SQL_MyCommand.Parameters["@ItemTypeID"].Value);

                //   returnval = SaveDetailInformation(varItemTypeID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varItemTypeCode = "";
                varItemTypeID = 0;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
                returnval = -1;
                varItemTypeCode = "";
                varItemTypeID = 0;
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
                int varItemTypeID,
                string varCode,
                string varDescription,
                int varReferenceItemTypeID,
                bool varBusinessItem,
                bool varScheduleLineAllowed,
                bool varIsReturns,
                bool varWithQuantityStructure,
                bool varWeightVolumeRelevant,
                bool varAutomaticBatchDetermination,
                bool varCreatePurchaseOrderAutomatically,
                bool varQuantityUpdating,
                bool varValueUpdating,
                int varAuthorizationGroupID,
                int varItemCategoryID,
                int varClassManagementID,
                bool varAllowNegativeStock,
                bool varAutomaticNumberingSystem,
            //  DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();

                    //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, varItemTypeID, 0);
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, varItemTypeID, 0, varDescription);
                    varDescription = arr[0].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_mitemtype";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceItemTypeID", varReferenceItemTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BusinessItem", varBusinessItem);
                SQL_MyCommand.Parameters.AddWithValue("@ScheduleLineAllowed", varScheduleLineAllowed);
                SQL_MyCommand.Parameters.AddWithValue("@IsReturns", varIsReturns);
                SQL_MyCommand.Parameters.AddWithValue("@WithQuantityStructure", varWithQuantityStructure);
                SQL_MyCommand.Parameters.AddWithValue("@WeightVolumeRelevant", varWeightVolumeRelevant);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticBatchDetermination", varAutomaticBatchDetermination);
                SQL_MyCommand.Parameters.AddWithValue("@CreatePurchaseOrderAutomatically", varCreatePurchaseOrderAutomatically);
                SQL_MyCommand.Parameters.AddWithValue("@QuantityUpdating", varQuantityUpdating);
                SQL_MyCommand.Parameters.AddWithValue("@ValueUpdating", varValueUpdating);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@AllowNegativeStock", varAllowNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //  returnVal = SaveDetailInformation(varItemTypeID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (int varItemTypeID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_mitemtype";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);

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
                int varItemTypeID,
                string varCode,
                string varDescription,
                int varReferenceItemTypeID,
                int varAuthorizationGroupID,
                int varItemCategoryID,
                int varClassManagementID,
                bool varPreExists,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitemtype";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceItemTypeID", varReferenceItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AuthorizationGroupID", varAuthorizationGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreExists", varPreExists);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemType_Quicksearch
           (
                System.Web.SessionState.HttpSessionState Session,
               int varItemTypeID,
               string varCodeDescription,
               bool varPreExists,
               bool varShowAll,
               byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitemtype_Quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreExists", varPreExists);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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




        ////Grid New Code
        //public DataSet Search_Detail_Information
        //    (
        //        byte objLogin_Information.LoginLanguageID,
        //        int varItemTypeID
        //    )
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitemtypedetail";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return returnDataSet;
        //}
        ////Grid New Code


        ////Grid New Code
        //public int SaveDetailInformation
        //    (   int varItemTypeID,
        //        short objLogin_Information.LoginUserID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        SqlTransaction SQL_MyTran)
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {   //$$$ Check case for delete 
        //            if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"] != 0))
        //            {
        //                SQL_MyCommand_Detail_Information = new SqlCommand();
        //                SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mitemtypedetail";
        //                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserdepartmentID", (byte)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserdepartmentID"]);

        //                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_Detail_Information.Connection.Open();
        //                }

        //                SQL_MyCommand_Detail_Information.ExecuteNonQuery();
        //            }
        //            //$$$ Check case for insert 
        //            if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"] == 0))
        //            {
        //                SQL_MyCommand_Detail_Information = new SqlCommand();
        //                SQL_MyCommand_Detail_Information.CommandText = "usp_insert_MM_mitemtypedetail";
        //                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@UserdepartmentID", (byte)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserdepartmentID"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);

        //                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_Detail_Information.Connection.Open();
        //                }

        //                SQL_MyCommand_Detail_Information.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //    }
        //    return returnVal;
        //}
        //Grid New Code
        public bool Check_ItemType_Mapping(int varItemTypeID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_MM_MItemType_exists](" + varItemTypeID + ")";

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


        #region Check_For_ItemType_WeightVolumeRelevant

        public bool Check_For_ItemType_WeightVolumeRelevant(int varItemTypeID)
        {
            bool varReturnVal;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_MM_mitemtype_WeightVolumeRelevant](" + varItemTypeID + ")";
                return varReturnVal = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());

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

        #endregion


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemTypeNote_search
           (
            System.Web.SessionState.HttpSessionState Session,
            int varItemTypeID,
            out DataSet returnDataSet)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_mm_itemtypenote";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);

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

    }
}
