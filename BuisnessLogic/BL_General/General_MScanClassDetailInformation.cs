using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_General
{
    public class General_MScanClassDetailInformation
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;

        public int Save_Detail_Information
           (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varClassManagementID,
                int varModuleID,
                int varModuleReferenceID,
                int varCreatedByID,
                string varDBCode,
                DataSet SQL_MyDataSet_Detail_Information
               )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) != 0)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]) == 0 &&
                             (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"].ToString()) == "" &&
                             Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]) == "" &&
                             Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]) == ""
                            )
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_MScanClassDetailInformation";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]));

                            //string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                            SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_MScanClassDetailInformation_New";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageAvailable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageAvailable"]));
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ScanImage", DBNull.Value));
                        SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].DbType = DbType.Binary;
                        SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"] : DBNull.Value;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleSoftwareSubComponentID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleSoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleReferenceID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileSize", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                       // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Transactionnumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImpressionNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileType", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhysicalFilePath", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"]));
                      //  SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmailAttachmentsID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailAttachmentsID"]));


                        //string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                //    //$$$ Check case for update
                //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"].ToString()) != 0)
                //    {
                //        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"]) != (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldScanImage"]) ||
                //         Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]) != Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldImageName"]) ||
                //         Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]) != Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldRemark"])
                //        )
                //        {
                //            SQL_MyCommand_DetailInformation = new SqlCommand();
                //            SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_MScanClassDetailInformation";
                //            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                //            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanClassDetailInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanClassDetailInformationID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageAvailable", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageAvailable"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImageName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                //            SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ScanImage", DBNull.Value));
                //            SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].DbType = DbType.Binary;
                //            SQL_MyCommand_DetailInformation.Parameters["@ScanImage"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanImage"] : DBNull.Value;
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleSoftwareSubComponentID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleSoftwareSubComponentID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleID"]));
                //            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CommonModuleReferenceID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CommonModuleReferenceID"]));

                //            string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last
                //            SQL_MyCommand_DetailInformation.Connection = new SqlConnection(varConnString);
                //            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                //            {
                //                SQL_MyCommand_DetailInformation.Connection.Open();
                //            }
                //            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                //        }
                //    }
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


        public DataSet Search_Detail_Information
           (
              byte varOrganizationLanguageID,
              byte varLoginLanguageID,
              int varScanClassDetailInformationID,
              short varSoftwaresubcomponentID, 
              int varClassManagementID,
              int varModuleID,
              int varModuleReferenceID,
              string varDBCode
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MScanClassDetailInformation_New";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
              //  string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScanClassDetailInformationID", varScanClassDetailInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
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

        public bool Has_Available_Class_Attribute
         (int varClassManagementID,
            int varOrganizationUnitID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_check_Attribute_Exists_In_SystemConfiguration_OU](" + varClassManagementID + "," + varOrganizationUnitID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                varRetValue =false;
                throw ex;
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

    }
}
