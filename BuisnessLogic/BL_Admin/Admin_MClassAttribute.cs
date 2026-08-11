using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace BL_Admin
{
    public class Admin_MClassAttribute
    {
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        //Grid New Code
        public DataSet Search_Detail_Information
            (byte varLoginLanguageID,
                byte varInfoTypeID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mattribute";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);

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
        //Grid New Code


        //Grid New Code
        public DataSet Admin_MClassAttribute_Search_ValidRange_Information
            (byte varInfoTypeID,
                int varAttributeID,
                byte varLoginLanguageID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mattribute_validrange";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttributeID", varAttributeID);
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


        public int Save_Detail_Information
           (short varSoftwareSubComponentID,
               int varInfoTypeID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_Detail_Information_ValidRange)
        {
            int returnVal = 0;
            int varAttributeID = 0;
            bool varDeleted = false;
            short varSerialNo = 1;
            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();

                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                // <<<<<$$$ Check case for delete 
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mattribute";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"]));

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        varDeleted = true;
                    }
                }
                //????????>>>>>>>>>
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for insert 
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {

                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"].ToString()) == 0)
                                && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            // SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mattribute";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Code", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MultiSite", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Multipage", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Multipage"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ConsiderRecordInfo", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderRecordInfo"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidRange", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ValidRange"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", varSerialNo);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                            //Output Parameter 
                            SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@AttributeID", SqlDbType.SmallInt));
                            SQL_MyCommand_Detail_Information.Parameters["@AttributeID"].Direction = ParameterDirection.Output;

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                            //Grid New Code
                            varAttributeID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@AttributeID"].Value);

                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true || varDeleted == true))
                        {
                            // SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_Admin_mattribute";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Code", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Code"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Description1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"]);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MultiSite", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Multipage", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Multipage"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ConsiderRecordInfo", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderRecordInfo"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeFormatTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeFormatTypeID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ValidRange", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ValidRange"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", varSerialNo);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                            varAttributeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttributeID"]);

                            //Grid New Code   
                        }

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ValidRange"]) == true && varAttributeID != 0)
                        {
                            returnVal = Save_Detail_Information_ValidRange(varSoftwareSubComponentID, varAttributeID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), SQL_MyDataSet_Detail_Information_ValidRange, SQL_MyTran);
                        }
                        varSerialNo++;
                    }
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand_Detail_Information.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_Detail_Information.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        //public int Save_Detail_Information_ValidRange
        // (     short varSoftwareSubComponentID,
        //       int varAttributeID,
        //       short varLoginUserID,
        //       int varSerialNo,
        //       DataSet SQL_MyDataSet_Detail_Information_ValidRange,
        //       SqlTransaction SQL_MyTran)
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows.Count; i++)
        //        {   //$$$ Check case for delete 
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["AttributeValidRangeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["Delete"]) == true))
        //            {
        //                SQL_MyCommand_Detail_Information = new SqlCommand();
        //                SQL_MyCommand_Detail_Information.CommandText = "usp_delete_admin_mattribute_validrange";
        //                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeValidRangeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["AttributeValidRangeID"]));
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", varAttributeID);

        //                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_Detail_Information.Connection.Open();
        //                }

        //                SQL_MyCommand_Detail_Information.ExecuteNonQuery();

        //            }
        //            //$$$ Check case for insert 
        //            if (
        //                   (Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["AttributeValidRangeID"].ToString()) == 0)
        //               && (Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["SerialNo"]) != 0)
        //               )
        //            {
        //                SQL_MyCommand_Detail_Information = new SqlCommand();
        //                SQL_MyCommand_Detail_Information.CommandText = "usp_insert_admin_mattribute_validrange";
        //                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", varAttributeID);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["CharValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["DateValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["NumberValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BitValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["BitValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varLoginUserID);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varLoginUserID);

        //                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand_Detail_Information.Connection.Open();
        //                }

        //                SQL_MyCommand_Detail_Information.ExecuteNonQuery();
        //            }

        //            //$$$ Check case for update
        //            if (
        //                   (Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["AttributeValidRangeID"].ToString()) != 0) 
        //               && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["Edit"]) == true)
        //                )
        //            {
        //                SQL_MyCommand_Detail_Information = new SqlCommand();
        //                SQL_MyCommand_Detail_Information.CommandText = "usp_update_admin_mattribute_validrange";
        //                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeValidRangeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["AttributeValidRangeID"]));
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["CharValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["DateValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["NumberValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BitValue", SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Rows[i]["BitValue"]);
        //                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varLoginUserID);

        //                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Save_Detail_Information_ValidRange
          (short varSoftwareSubComponentID,
            int varAttributeID,
            int varLoginUserID,
            int varSerialNo,
            DataSet SQL_MyDataSet_Detail_Information_ValidRange,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] My_DataRow;
                My_DataRow = SQL_MyDataSet_Detail_Information_ValidRange.Tables[0].Select("AttributeSerialNo = " + varSerialNo);

                for (int i = 0; i < My_DataRow.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(My_DataRow[i]["AttributeValidRangeID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_admin_mattribute_validrange";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeValidRangeID", Convert.ToInt32(My_DataRow[i]["AttributeValidRangeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", varAttributeID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                    }
                    //$$$ Check case for insert 
                    if (
                           (Convert.ToInt32(My_DataRow[i]["AttributeValidRangeID"].ToString()) == 0)
                       && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == false)
                       )
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_admin_mattribute_validrange";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeID", varAttributeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue1", My_DataRow[i]["CharValue1"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateValue", My_DataRow[i]["DateValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberValue", My_DataRow[i]["NumberValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BitValue", My_DataRow[i]["BitValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varLoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varLoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if (
                           (Convert.ToInt32(My_DataRow[i]["AttributeValidRangeID"].ToString()) != 0)
                       && (Convert.ToBoolean(My_DataRow[i]["Edit"]) == true)
                        )
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_admin_mattribute_validrange";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AttributeValidRangeID", Convert.ToInt32(My_DataRow[i]["AttributeValidRangeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue", My_DataRow[i]["CharValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CharValue1", My_DataRow[i]["CharValue1"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateValue", My_DataRow[i]["DateValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberValue", My_DataRow[i]["NumberValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BitValue", My_DataRow[i]["BitValue"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", varLoginUserID);

                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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

        public bool Check_For_ClassAttribute_Mapping(int varClassManagementID, int varAttributeID, byte varInfotypeID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Admin_Class_Attribute_IsUsed] (" + varClassManagementID + "," + varAttributeID + "," + varInfotypeID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }

        public DataSet Search_attribute_quicksearch
            (
                int varClassManagementID,
                byte varInfotypeID,
                byte varLoginLanguageID,
                byte varOrganizationLanguageID,
                string varAttribute,
                bool varShowOnlyMultiPage,
                bool varShowOnlyMultiSite
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_admin_mclass_attribute_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfotypeID", varInfotypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Attribute", varAttribute);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOnlyMultiPage", varShowOnlyMultiPage);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOnlyMultiSite", varShowOnlyMultiSite);
                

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


    }
}
