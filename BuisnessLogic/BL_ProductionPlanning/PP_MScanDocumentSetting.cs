using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MScanDocumentSetting
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varClassManagementID,
                short varApplicableToSoftwareSubComponentID,
                string varPath,
                int varCreatedByID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;
            int varScanDocumentSettingID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MScanDocumentSetting";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@ApplicableToSoftwareSubComponentID", varApplicableToSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@Path", varPath);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                SQL_MyCommand.Parameters.Add(new SqlParameter("@ScanDocumentSettingID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@ScanDocumentSettingID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varScanDocumentSettingID = Convert.ToInt32(SQL_MyCommand.Parameters["@ScanDocumentSettingID"].Value);
              

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varScanDocumentSettingID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                varScanDocumentSettingID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varScanDocumentSettingID = 0;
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
                short varSoftwareSubComponentID,
                int varScanDocumentSettingID,
                string varPath,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MScanDocumentSetting";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);
                SQL_MyCommand.Parameters.AddWithValue("@Path", varPath);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varScanDocumentSettingID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }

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

        public int Delete
            (int varScanDocumentSettingID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MScanDocumentSetting";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                //SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                //SQL_MyCommand.Transaction.Rollback();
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
                (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varScanDocumentSettingID,
                int varOrganizationUnitID,
                int varClassManagementID,
                short varApplicableToSoftwareSubComponentID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MScanDocumentSetting";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ApplicableToSoftwareSubComponentID", varApplicableToSoftwareSubComponentID);            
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

        public DataSet Search_Detail_Information
          (
             short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varScanDocumentSettingDetailID,
                int varScanDocumentSettingID,
                byte varInfoTypeID,
                int varClassManagementID,
                int varApplicableToSoftwareSubComponentID
          ) 
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MScanDocumentSettingDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScanDocumentSettingDetailID", varScanDocumentSettingDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ApplicableToSoftwareSubComponentID", varApplicableToSoftwareSubComponentID);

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

        public int Save_Detail_Information
           (
               short varSoftwareSubComponentID,
               int varScanDocumentSettingID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran
           )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MScanDocumentSettingdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanDocumentSettingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);



                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MScanDocumentSettingDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanDocumentSettingID", varScanDocumentSettingID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Prefix", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Prefix"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Suffix", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Suffix"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileTypeID"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MScanDocumentSettingDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanDocumentSettingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScanDocumentSettingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ScanDocumentSettingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageSideID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PageNumberID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Prefix", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Prefix"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConsiderFieldValueID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Suffix", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Suffix"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileTypeID"]));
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
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }
    
    }
}
