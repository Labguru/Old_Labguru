using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TJobIssueForProcessing
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;
       

        public int Insert
           (
            short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginLanguageID,
            int varNumberingsystemDetailID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varSupplierID,
            byte varIssuingReceivingModeID,
            int varDeliveryBoyEmployeeID,
            int varCourierID,
            string varOutGogingTrackingNo,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            out string varJobIssueForProcessingTransactionNumber,
            out int varJobIssueForProcessingID,
            out int varJobIssueForProcessingReferenceID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobIssueForProcessing";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", varDeliveryBoyEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@OutGogingTrackingNo", varOutGogingTrackingNo);                
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);                
                
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobIssueForProcessingTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@JobIssueForProcessingTransactionNumber"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobIssueForProcessingID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobIssueForProcessingID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobIssueForProcessingReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobIssueForProcessingReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varJobIssueForProcessingTransactionNumber = SQL_MyCommand.Parameters["@JobIssueForProcessingTransactionNumber"].Value.ToString();
                varJobIssueForProcessingID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobIssueForProcessingID"].Value);
                varJobIssueForProcessingReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobIssueForProcessingReferenceID"].Value);

                // SQL_MyCommand.Transaction.Commit();
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varJobIssueForProcessingReferenceID, varJobIssueForProcessingID, 0, varCreatedbyID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                varJobIssueForProcessingTransactionNumber = "";
                varJobIssueForProcessingID = 0;
                varJobIssueForProcessingReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1; varJobIssueForProcessingTransactionNumber = "";
                varJobIssueForProcessingID = 0;
                varJobIssueForProcessingReferenceID = 0;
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
            int varJobIssueForProcessingID,
            int varReferenceID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varSupplierID,
            byte varIssuingReceivingModeID,
            int varDeliveryBoyEmployeeID,
            int varCourierID,
            string varOutGogingTrackingNo,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information
         )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobIssueForProcessing";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", varDeliveryBoyEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@OutGogingTrackingNo", varOutGogingTrackingNo);                
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                
                returnVal = Save_Detail_Information(varSoftwareSubComponentID, varReferenceID, varJobIssueForProcessingID, 0, varModifyByID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                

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
            (
                int varJobIssueForProcessingID,
                int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobIssueForProcessing";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varJobIssueForProcessingID,
            int varReferenceID,
            int varNumberingsystemDetailID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varReferenceEntryNumber,
            DateTime varEntryDate,
            int varSupplierID,
            byte varIssuingReceivingModeID,
            int varDeliveryBoyEmployeeID,
            int varCourierID,
            string varOutGogingTrackingNo,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter,
            DateTime varStartDate,
            DateTime varEndDate
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobIssueForProcessing";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", varDeliveryBoyEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutGogingTrackingNo", varOutGogingTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);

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




        public int Save_Detail_Information
                 (
                    short varSoftwareSubComponentID,                
                    int varReferenceID,
                    int varJobIssueForProcessingID,
                    int varJobIssueForProcessingDetailID,
                    int varCreatedbyID,
                    int varModifyByID,
                    DataSet SQL_MyDataSet_Detail_Information,
                    SqlTransaction SQL_MyTran
                 )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (returnval == 0)
                    {
                        //$$$ Check case for delete 
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"]) != 0) && 
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) &&
                             (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Received"]) == false)
                            )
                        {

                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobIssueForProcessingDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobIssueForProcessingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) &&
                            (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobIssueForProcessingDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobIssueForProcessingDetailID", Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileName", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"])));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CollectCourierID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CollectCourierID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CollectTrackingNo", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CollectTrackingNo"])));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileNameWithExtension", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileNameWithExtension"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                           

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                           

                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"]) != DBNull.Value)
                            {
                                returnval = Save_Image_Information(varSoftwareSubComponentID, varReferenceID, SQL_MyDataSet_Detail_Information,
                                   Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"])),
                                  i, true, SQL_MyTran);
                            }

                          
                        }

                        //$$$ Check case for insert
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobIssueForProcessingDetailID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {

                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobIssueForProcessingDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileName", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FileNameWithExtension", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileNameWithExtension"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CollectCourierID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CollectCourierID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CollectTrackingNo", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CollectTrackingNo"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                            SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JobIssueForProcessingDetailID", SqlDbType.Int));
                            SQL_MyCommand_DetailInformation.Parameters["@JobIssueForProcessingDetailID"].Direction = ParameterDirection.Output;

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                           

                            // TO STORE IMAGE
                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"]) != null)
                            {
                                returnval = Save_Image_Information(varSoftwareSubComponentID, varReferenceID, SQL_MyDataSet_Detail_Information,
                                    Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JobIssueForProcessingDetailID"].Value) ,
                                    i, false, SQL_MyTran);
                            }

                        }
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


        public DataSet Search_Detail_Information
                 (
                    short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varLoginUserid,
                    int varJobIssueForProcessingDetailID,
                    int varReferenceID,
                    int varJobIssueForProcessingID
                 )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobIssueForProcessingDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobIssueForProcessingDetailID", varJobIssueForProcessingDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobIssueForProcessingID", varJobIssueForProcessingID);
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

        public int Save_Image_Information
                (
                   short varSoftwareSubComponentID,
                   int varReferenceID,
                   DataSet SQL_MyDataSet_For_Image, 
                   int varJobIssueForProcessingDetailID, 
                   int varRowIndex, 
                   bool varFromUpdate,
                   SqlTransaction SQL_MyTran
                )
        {

            
            

            int returnval = 0;

            try
            {
                if (varFromUpdate == true)
                {
                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_Common_ImageDetail";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varJobIssueForProcessingDetailID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Image", SQL_MyDataSet_For_Image.Tables[0].Rows[varRowIndex]["ImageFile"]);
                    SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@Image", DBNull.Value));
                    SQL_MyCommand_DetailInformation.Parameters["@Image"].DbType = DbType.Binary;
                    SQL_MyCommand_DetailInformation.Parameters["@Image"].Value = SQL_MyDataSet_For_Image.Tables[0].Rows[varRowIndex]["ImageFile"] as byte[];


                    //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                }
                else
                {

                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_Common_ImageDetail";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varJobIssueForProcessingDetailID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                   // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Image", SQL_MyDataSet_For_Image.Tables[0].Rows[varRowIndex]["ImageFile"]);
                    SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@Image", DBNull.Value));
                    SQL_MyCommand_DetailInformation.Parameters["@Image"].DbType = DbType.Binary;
                    SQL_MyCommand_DetailInformation.Parameters["@Image"].Value = SQL_MyDataSet_For_Image.Tables[0].Rows[varRowIndex]["ImageFile"];

                    //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
