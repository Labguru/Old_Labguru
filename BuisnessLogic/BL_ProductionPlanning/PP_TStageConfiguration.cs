using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TStageConfiguration
    {
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;


        public int Save_StageConfiguration_DesignDetail_Information
        (short varjobentrySoftwareSubComponentID,
         short varSoftwareSubComponentID,
        int varModuleID,
        int varModuleReferenceID,
        int varJobInDetailID,
        int varCreatedByID,
        DataSet SQL_MyDataSet_ProductDetail_Information,
        DataSet SQL_MyDataSet_ToothDetail_Information,
        DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
        DataSet SQL_MyDataSet_StageDetail_Information,
        DataSet SQL_MyDataSet_ToothPreferenceDetail_Information
       )
        {
            int returnVal = 0;
            int varJobEntryDesignDetailID = 0;
            int varJobEntryDetailID = 0;
            int varJobEntryDetailReferenceID = 0;
            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                for (int i = 0; i < SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDetailID"].ToString()) != 0 && (Convert.ToBoolean(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntryDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", Convert.ToBoolean(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Latest"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlloyID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["AlloyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Weight"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Weight"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Price", Convert.ToDecimal(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Price"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Price"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }//end of contains........ 
                for (int i = 0; i < SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDesignDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_DesignDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDesignDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfUnit", Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["NoOfUnit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    varJobEntryDesignDetailID = Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDesignDetailID"]);
                    varJobEntryDetailID = Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobEntryDetailID"]);
                    varJobEntryDetailReferenceID = Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ModuleReferenceID"]);
                    if (varModuleID == 0)
                    {
                        varModuleID = Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ModuleID"]);
                        varModuleReferenceID = Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ModuleReferenceID"]);
                    }

                    if (SQL_MyDataSet_ToothDetail_Information != null && returnVal == 0)
                    {
                        returnVal = Save_ToothDetail_Information(varjobentrySoftwareSubComponentID, varSoftwareSubComponentID, varModuleID, varJobEntryDesignDetailID, varJobEntryDetailReferenceID, Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobDesignID"]), varCreatedByID, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran);
                    }
                    if (SQL_MyDataSet_StageDetail_Information != null && returnVal == 0)
                    {
                        returnVal = SaveStageDetailInformation(varjobentrySoftwareSubComponentID, varSoftwareSubComponentID, varModuleID, varJobEntryDetailID, varModuleReferenceID, Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobDesignID"]), Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["ProcessPlanID"]), varCreatedByID, SQL_MyDataSet_StageDetail_Information, SQL_MyTran);
                    }

                    if (returnVal == 0)
                    {
                        returnVal = UpdatePreviousToothDetail(varJobEntryDesignDetailID, varModuleReferenceID, varSoftwareSubComponentID, varModuleID, false, SQL_MyTran);
                    }
                    if (returnVal == 0)
                    {
                        returnVal = UpdatePreviousStageDetail(varJobEntryDetailID, varModuleReferenceID, varJobEntryDetailReferenceID, Convert.ToInt32(SQL_MyDataSet_ProductDetail_Information.Tables[0].Rows[i]["JobDesignID"]), varSoftwareSubComponentID, varModuleID, false, SQL_MyTran);
                    }
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                }

            }
            catch (SqlException ex)
            {
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
                returnVal = ex.Number;
            }
            catch
            {
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
                returnVal = -1;
            }
            return returnVal;
        }

        public int Save_ToothDetail_Information
          (short varjobentrySoftwareSubComponentID,
            short varSoftwareSubComponentID,
              int varModuleID,
              int varJobEntryDesignDetailID,
              int varReferenceID,
              int varProductID,
              int varJobDesignID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_ToothDetail_Information,
              DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
              DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
              SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            int varToothDetailID = 0;
            try
            {
                DataRow[] dr = SQL_MyDataSet_ToothDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID);
                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(dr[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", Convert.ToInt32(dr[i]["ToothDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        }
                    }
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(dr[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varjobentrySoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", varJobEntryDesignDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothNumberSequenceID", Convert.ToByte(dr[i]["ToothNumberSequenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShortClose", Convert.ToBoolean(dr[i]["ShortClose"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", dr[i]["JobPreferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HasMultipalShade", Convert.ToBoolean(dr[i]["HasMultipalShade"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", true);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleSSCID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleReferenceID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ToothDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ToothDetailID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varToothDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ToothDetailID"].Value);

                        if (Convert.ToBoolean(dr[i]["HasMultipalShade"]) == true && SQL_MyDataSet_Tooth_MultipleShade_Detail_Information != null)
                        {
                            Save_ToothMultipleShadeDetail_Information(varjobentrySoftwareSubComponentID, varToothDetailID, varReferenceID, Convert.ToByte(dr[i]["ToothNumberSequenceID"]), varProductID, varJobDesignID, varCreatedByID, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyTran);
                        }
                        if (SQL_MyDataSet_ToothPreferenceDetail_Information != null)
                        {
                            SaveToothPreferenceDetail(varSoftwareSubComponentID, varReferenceID, varToothDetailID, varCreatedByID, SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + "and ToothNumberSequenceID=" + Convert.ToByte(dr[i]["ToothNumberSequenceID"])), SQL_MyTran);
                        }

                    }

                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", Convert.ToInt32(dr[i]["ToothDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothNumberSequenceID", Convert.ToByte(dr[i]["ToothNumberSequenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShortClose", Convert.ToBoolean(dr[i]["ShortClose"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", dr[i]["JobPreferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HasMultipalShade", Convert.ToBoolean(dr[i]["HasMultipalShade"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varToothDetailID = Convert.ToInt32(dr[i]["ToothDetailID"]);

                        if (Convert.ToBoolean(dr[i]["HasMultipalShade"]) == true && SQL_MyDataSet_Tooth_MultipleShade_Detail_Information != null)
                        {
                            Save_ToothMultipleShadeDetail_Information(varjobentrySoftwareSubComponentID, varToothDetailID, Convert.ToInt32(dr[i]["ModuleReferenceID"]), Convert.ToByte(dr[i]["ToothNumberSequenceID"]), varProductID, varJobDesignID, varCreatedByID, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyTran);
                        }
                        if (SQL_MyDataSet_ToothPreferenceDetail_Information != null)
                        {
                            SaveToothPreferenceDetail(varSoftwareSubComponentID, varReferenceID, varToothDetailID, varCreatedByID, SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + "and ToothNumberSequenceID=" + Convert.ToByte(dr[i]["ToothNumberSequenceID"])), SQL_MyTran);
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


        public int Save_ToothMultipleShadeDetail_Information
        (short varSoftwareSubComponentID,
            int varToothDetailID,
            int varReferenceID,
            byte varToothNumberSequenceID,
            int varProductID,
            int varJobDesignID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_ToothMultipleShadeDetail_Information,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] dr = SQL_MyDataSet_ToothMultipleShadeDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + " and ToothNumberSequenceID = " + varToothNumberSequenceID);
                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(dr[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothShadeDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothShadeDetailID", Convert.ToInt32(dr[i]["ToothShadeDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(dr[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothShadeDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothShadeDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothShadeDetailID", Convert.ToInt32(dr[i]["ToothShadeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
            return returnVal;
        }



        public int SaveStageDetailInformation
           (short varjobentrySoftwareSubComponentID,
                short varSoftwareSubComponentID,
               int varModuleID,
               int varJobEntryDetailID,
               int varReferenceID,
               int varProductID,
               int varJobDesignID,
               int varProcessPlanID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_StageDetail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProductID =" + varProductID + " and JobDesignID=" + varJobDesignID);

                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if (((bool)dr[i]["Select"] == false) && (Convert.ToInt32(dr[i]["JobStageID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(dr[i]["JobStageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(dr[i]["JobEntryDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)dr[i]["Select"] == true) && (Convert.ToInt32(dr[i]["JobStageID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varjobentrySoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", varJobEntryDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(dr[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanDetailID", Convert.ToInt32(dr[i]["ProcessPlanDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DueDate", Convert.ToDateTime(dr[i]["DueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SendDate", dr[i]["SendDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiveDate", dr[i]["ReceiveDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", dr[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", true);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();

                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if (((bool)dr[i]["Select"] == true) && (Convert.ToInt32(dr[i]["JobStageID"]) != 0) && (dr[i]["DueDate"] != dr[i]["DueDate_Old"] || dr[i]["SendDate"] != dr[i]["SendDate_Old"] || dr[i]["ReceiveDate"] != dr[i]["ReceiveDate_Old"] || dr[i]["Remark"] != dr[i]["Remark_Old"]))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(dr[i]["JobStageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DueDate", Convert.ToDateTime(dr[i]["DueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SendDate", dr[i]["SendDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiveDate", dr[i]["ReceiveDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", dr[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
            return returnVal;
        }

        public int UpdatePreviousToothDetail
          (int varJobEntryDesignDetailID,
           int varModuleReferenceID,
           short varSoftwareSubComponentID,
           int varModuleID,
           bool varBeforeDelete,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothDetail_Latest";
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", varJobEntryDesignDetailID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailReferenceID", varModuleReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BeforeDelete", varBeforeDelete);

                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();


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


        public int UpdatePreviousStageDetail
          (int varJobEntryDetailID,
           int varModuleReferenceID,
           int varJobEntryDetailReferenceID,
           int varJobDesignID,
            short varModuleSSCID,
            int varModuleID,
           bool varBeforeDelete,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_Stage_Latest";
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", varJobEntryDetailID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailReferenceID", varJobEntryDetailReferenceID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varModuleSSCID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BeforeDelete", varBeforeDelete);

                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();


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

        public int SaveToothPreferenceDetail
   (short varSoftwareSubComponentID,
       int varReferenceID,
       int varToothDetailID,
       int varCreatedByID,
       DataRow[] dr_ToothPreferenceDetail,
       SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < dr_ToothPreferenceDetail.Length; i++)
                {   //$$$ Check case for delete 
                    //if (((bool)dr_ToothPreferenceDetail[i]["Select"] == false) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) != 0))
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothPreferenceDetail";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothPreferenceDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleReferenceID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);

                    //    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) == 0) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothPreferenceDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["FeedBackDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["QuestionChoicesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(dr_ToothPreferenceDetail[i]["DescriptiveAnswer"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();

                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleID"]) != 0) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) != 0))
                    {
                        if ((dr_ToothPreferenceDetail[i]["DescriptiveAnswer"] != dr_ToothPreferenceDetail[i]["DescriptiveAnswer_Old"]) || (dr_ToothPreferenceDetail[i]["QuestionChoicesID"].ToString() != dr_ToothPreferenceDetail[i]["QuestionChoicesID_Old"].ToString()))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothPreferenceDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothPreferenceDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["QuestionChoicesID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(dr_ToothPreferenceDetail[i]["DescriptiveAnswer"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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

    }
}
