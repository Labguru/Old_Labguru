using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MUploadScanDocument
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;

        public int Save_Detail_Information_New
        (short varSoftwareSubComponentID,
         byte varLoginLanguageID,
         int varClassManagementID,
         int varCreatedByID,
         string varTableName,
         DataSet SQL_MyDataSet_Detail_Information,
         out string varError,
         int varFolderId 
        )
        {
            int returnVal = 0;
            varError = "";

            using (SqlConnection con = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                try
                {
                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    //{
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) == 0))
                    //{

                    SQL_MyDataSet_Detail_Information.Tables[0].Columns.Remove("ReferenceEntryNo");
                    SQL_MyDataSet_Detail_Information.Tables[0].Columns.Remove("ScanImageNew");

                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    SQL_MyCommand_DetailInformation.Connection = con;
                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_MScanClassDetailInformation_Bulk_New";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DataSetName", SQL_MyDataSet_Detail_Information.DataSetName);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TableName", SQL_MyDataSet_Detail_Information.Tables[0].TableName);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@xmltext", (SQL_MyDataSet_Detail_Information == null ? "" : SQL_MyDataSet_Detail_Information.GetXml()));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FolderId", varFolderId);

                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    //else
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    //    SQL_MyCommand_DetailInformation.Connection = con;
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_Update_Document_Files_RX";
                    //    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImpressionNo"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileSize", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalFilePath", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"]));

                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}

                    //}                   
                }
                catch (SqlException ex)
                {
                    returnVal = -1;
                    varError = ex.Message;
                }
                catch (Exception ex)
                {
                    returnVal = -1;
                    varError = ex.Message;
                }

            }


            return 0;
        }

        public int Save_Detail_Information
            (short varSoftwareSubComponentID,
                 byte varLoginLanguageID,
                 int varClassManagementID,
                 short varCreatedByID,
                 string varDBCode,
                 DataSet SQL_MyDataSet_Detail_Information,
                 out string varError
                )
        {
            int returnVal = 0;
            varError = "";

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                //string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) == 0))
                        {
                            SQL_MyCommand_DetailInformation.Parameters.Clear();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_MScanClassDetailInformation_New";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageAvailable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageAvailableNew"]));
                            SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ScanImage", DBNull.Value));
                            SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].DbType = DbType.Binary;
                            SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImageNew"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImageNew"] : DBNull.Value;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleSoftwareSubComponentID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleSoftwareSubComponentID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleReferenceID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileSize", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                            //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Transactionnumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImpressionNo"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalFilePath", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"]));
                            //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmailAttachmentsID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailAttachmentsID"]));




                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            //{
                            //    SQL_MyCommand_DetailInformation.Connection.Open();
                            //}

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) != 0)
                        //{
                        //    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"]) != (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImageNew"]) ||
                        //     Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]) != Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageNameNew"]) 
                        //    )
                        //    {
                        //        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        //        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_MScanClassDetailInformation";
                        //        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        //        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageAvailable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageAvailable"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageNameNew"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                        //        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ScanImage", DBNull.Value));
                        //        SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].DbType = DbType.Binary;
                        //        SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImageNew"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImageNew"] : DBNull.Value;
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleSoftwareSubComponentID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleSoftwareSubComponentID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleID"]));
                        //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleReferenceID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleReferenceID"]));



                        //        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //        //{
                        //        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //        //}
                        //        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //    }
                        //}
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                varError = ex.Message;
            }
            catch (Exception ex)
            {
                varError = ex.Message;
                returnVal = -1;
            }
            return returnVal;
        }


        public DataSet Search_Detail_Information
         (
            int varOrganizationUnitID,
            int varCustomerID,
            DateTime varFromDate,
            DateTime varToDate,
            string varImpressionNo,
            string varAttribute
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MScanClassDetailInformation_Upload_New";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //  string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                
                
                
                
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpressionNo", varImpressionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Attribute", varAttribute);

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

    }
}
