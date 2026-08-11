using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace BL_General
{
    public class MM_Common_ItemAttribute
    {
        SqlDataAdapter SQL_MyDataAdapter;        

        public DataSet Search_Detail_Information
           (short varSoftwareSubComponentID,
            int varClassmanagementID,
            int varModuleDetailID,
            int varModuleReferenceID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_common_itemattribute";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassmanagementID", varClassmanagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);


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
            }
            return returnDataSet;
        }

        public DataSet Search_ClassAttribute
                 (
                  int varClassmanagementID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_admin_classattribute";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassmanagementID", varClassmanagementID);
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
            }
            return returnDataSet;
        }

        public static int Save_Detail_Information
         (
            int varItemID,
            string varClassManangement,
            short varSoftwareSubComponentID,
            int varModuleDetailID,
            int varModuleReferenceID,
            DataSet SQL_MyDataSet_ItemAttributeDetail_Information,
            DateTime varTransactiondate,
            string varSerialNo,
            bool varInsertMode,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            try
            {
               // DataRow[] SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows;
                if (SQL_MyDataSet_ItemAttributeDetail_Information.Tables.Contains(varSerialNo))
                {
                    //if (varInsertMode == true)
                    //{
                    //    SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo] = SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Select("ModuleDetailID= 0 and ModuleSerialNo = " + varSerialNo);
                    //}
                    //else
                    //{
                    //    SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo] = SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Select("ModuleDetailID=" + varModuleDetailID);
                    //}

                    for (int i = 0; i < SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows.Count; i++)
                    {
                        if (SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["CombinationID"].ToString() != "")
                        {
                            if ((Convert.ToInt32(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["OldModuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Delete"]) == true))
                            {

                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_MM_common_itemattribute";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CombinationID", SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["CombinationID"]);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID ", varModuleReferenceID);

                                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                                //}
                            }
                            //$$$ Check case for insert 
                            if (SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["CombinationID"].ToString() != "")
                            {
                                if ((Convert.ToInt32(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["OldModuleDetailID"].ToString()) == 0)
                                        && (Convert.ToBoolean(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Delete"]) == false))
                                {
                                    SQL_MyCommand_DetailInformation = new SqlCommand();
                                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_MM_common_itemattribute";
                                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CombinationID", SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["CombinationID"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID ", varModuleReferenceID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["NetQuantity"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Remark"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Remark1"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["SerialNo"]));

                                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_DetailInformation.Connection.Open();
                                    }

                                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();


                                }
                                //$$$ Check case for update
                                if ((Convert.ToInt32(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["OldModuleDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Edit"]) == true))
                                {
                                    SQL_MyCommand_DetailInformation = new SqlCommand();
                                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand_DetailInformation.CommandText = "usp_update_MM_common_itemattribute";
                                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", varItemID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CombinationID", SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["CombinationID"]);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID ", varModuleReferenceID);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NetQuantity", Convert.ToDecimal(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["NetQuantity"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Remark"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["Remark1"]));
                                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_ItemAttributeDetail_Information.Tables[varSerialNo].Rows[i]["SerialNo"]));

                                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_DetailInformation.Connection.Open();
                                    }
                                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                                }
                            }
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
