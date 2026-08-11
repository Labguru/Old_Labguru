using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class pg_pp_MProduct_PricelstCategroy_Mapping
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;



        public int MProduct_PricelistCategory_Mapping
           (
                System.Web.SessionState.HttpSessionState Session,
                int StatusID,
                int varVersionNo,
                DateTime varEffectiveForm,
                DateTime varEffectiveTo,
                string varRemarks,
                DataSet SQL_MyDataSet_Product_Information,
                int varProductID,
                int varUserID,
                bool varAmend,
                bool varFromAuthorized,
                out int varProductPricelistCategory1ID
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MProduct_PricelstCategroy_Mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@StatusID", StatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Version", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveForm);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@Remarks", varRemarks);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProductPricelistCategory1ID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ProductPricelistCategory1ID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //varProductCode = SQL_MyCommand.Parameters["@ProductCode"].Value.ToString();
                varProductPricelistCategory1ID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProductPricelistCategory1ID"].Value.ToString() == "" ? "0" : SQL_MyCommand.Parameters["@ProductPricelistCategory1ID"].Value.ToString());
                //New Added Code//
                if (returnval == 0)
                {
                    returnval = MProduct_PricelistCategory_MappingDetail(SQL_MyDataSet_Product_Information, varProductID, varUserID, varProductPricelistCategory1ID, SQL_MyTran, varAmend);
                }
                if (returnval == 0 && varFromAuthorized == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, varProductPricelistCategory1ID, varProductID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
                    {
                        returnval = 0;
                    }
                    else
                    {
                        returnval = -1;
                    }
                }
                if (returnval == 0 && varAmend == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, varProductPricelistCategory1ID, varProductID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), false, SQL_MyTran, null) == 0)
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
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varProductPricelistCategory1ID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProductPricelistCategory1ID = 0;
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
        int varPriceListID,
        int varStatusID,
        DateTime varEffectiveFrom,
        DateTime varEffectiveTo,
        int varModifyByID,
        string varRemark,
        DataSet SQL_MyDataSet_LanguageSetting_Information,
        DataSet SQL_MyDataSet_Detail_Information,
        bool varAuthorize,
        int varProductID,
        int varVersionno
    )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MProduct_PricelstCategroy_Mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProductPricelistCategory1ID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Versionno", varVersionno);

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

                if (returnVal == 0)
                {
                    returnVal = MProduct_PricelistCategory_MappingDetail(SQL_MyDataSet_Detail_Information, varProductID, varModifyByID, varPriceListID, SQL_MyTran, false);
                }
                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, varPriceListID, varProductID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
                    }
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
            }
            return returnVal;
        }

        public int MProduct_PricelistCategory_MappingDetail
             (
                DataSet SQL_MyDataSet_Product_Information,
                int varProductID,
                int varUserID,
                int varProductPricelistCategory1ID,
                SqlTransaction SQL_MyTran,
                bool varAmend
              )
        {
            {
                int returnval = 0;
                try
                {

                    for (int i = 0; i < SQL_MyDataSet_Product_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductPricelistCategoryID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend == false)
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_PP_MProduct_PricelstCategroy_MappingDetail";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductPricelistCategoryID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductPricelistCategoryID"]));

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductPricelistCategoryID"]) == 0) || varAmend == true && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_PP_MProduct_PricelstCategroy_MappingDetail";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@PriceListCategoryID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["PriceListCategoryID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["JobDesignID"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Units", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Price", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Price"])));
                            SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["OrganizationUnitID"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", (Convert.ToString(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remark"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Isdefault", (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Isdefault"])));
                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@ProductPricelistCategory1ID", varProductPricelistCategory1ID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varUserID);

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductPricelistCategoryID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend == false)
                        {

                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_Update_PP_MProduct_PricelstCategroy_MappingDetail";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@ProductPricelistCategoryID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ProductPricelistCategoryID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@PriceListCategoryID", Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["PriceListCategoryID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString() == "" ? "0" : Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["ItemID"]).ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["JobDesignID"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Units", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Units"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Price", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Price"])));
                            SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", (Convert.ToInt32(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["OrganizationUnitID"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", (Convert.ToString(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Remark"])));
                            SQL_MyCommand.Parameters.AddWithValue("@Isdefault", (Convert.ToBoolean(SQL_MyDataSet_Product_Information.Tables[0].Rows[i]["Isdefault"])));
                            SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varUserID);

                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                    }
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
                    if (SQL_MyCommand != null)
                    {
                        //if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        //{
                        //    SQL_MyCommand.Connection.Dispose();
                        //}
                    }

                }
                return returnval;
            }
        }
        public DataSet Search
            (
            int varProductID,
            int varProductPricelistCategory1ID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_PricelstCategroy_MappingDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductPricelistCategory1ID", varProductPricelistCategory1ID);


                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Header
    (
        int varProductID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter,
        int varStatusID,
        int varVersionNo,
        DateTime varEffectiveFromDate,
        DateTime varEffectiveToDate,
        bool varVersionWise,
        int varProductPricelistCategory1ID
    )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_PricelstCategroy_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFromDate", varEffectiveFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveToDate", varEffectiveToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductPricelistCategory1ID", varProductPricelistCategory1ID);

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
