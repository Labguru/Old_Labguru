using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Drawing;

namespace BL_ProductionPlanning
{
    public class PP_TJobReceivedForProcessing
    {
        SqlCommand SQL_MyCommand;
      //SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
        (
            System.Web.SessionState.HttpSessionState Session,  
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
            int varIncomingCourierID,
            string varIncomingTrackingNo,
            short varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRemark,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJobReceivedForProcessingTransactionNumber,
            out int varJobReceivedForProcessingID,
            out int varJobReceivedForProcessingReferenceID)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobReceivedForProcessing";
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
                SQL_MyCommand.Parameters.AddWithValue("@IncomingCourierID", varIncomingCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@IncomingTrackingNo", varIncomingTrackingNo);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);               
                                
                // output parameters

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobReceivedForProcessingTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@JobReceivedForProcessingTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobReceivedForProcessingID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobReceivedForProcessingID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobReceivedForProcessingReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobReceivedForProcessingReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varJobReceivedForProcessingID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobReceivedForProcessingID"].Value);
                varJobReceivedForProcessingReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobReceivedForProcessingReferenceID"].Value);
                varJobReceivedForProcessingTransactionNumber = SQL_MyCommand.Parameters["@JobReceivedForProcessingTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    //save detail information will be come here
                    returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varJobReceivedForProcessingID, varJobReceivedForProcessingReferenceID, varModifyByID, varRefDocSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                varJobReceivedForProcessingID = 0;
                varJobReceivedForProcessingReferenceID = 0;
                varJobReceivedForProcessingTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobReceivedForProcessingID = 0;
                varJobReceivedForProcessingReferenceID = 0;
                varJobReceivedForProcessingTransactionNumber = "";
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
                short varSoftwareSubComponentID,
               int varJobReceivedForProcessingID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobReceivedForProcessing";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobReceivedForProcessingID", varJobReceivedForProcessingID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IncomingCourierID", varIncomingCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@IncomingTrackingNo", varIncomingTrackingNo);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varJobReceivedForProcessingID, varReferenceID, varModifyByID,varRefDocSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
            (int varJobReceivedForProcessingID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobReceivedForProcessing";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobReceivedForProcessingID", varJobReceivedForProcessingID);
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
           (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobReceivedForProcessingID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                int varIncomingCourierID,
                string varIncomingTrackingNo,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                string varRemark,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobReceivedForProcessing";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobReceivedForProcessingID", varJobReceivedForProcessingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncomingCourierID", varIncomingCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncomingTrackingNo", varIncomingTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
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

        public DataSet Search_Detail_Information
         (
             short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            int varLoginOrganizationUnitID,
            int varLoginUserid,
            int varJobReceivedForProcessingDetailID,
            int varReferenceID,
            int varJobReceivedForProcessingID,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            bool varForQuickSearch,
            string varFileName)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobReceivedForProcessingDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobReceivedForProcessingDetailID", varJobReceivedForProcessingDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobReceivedForProcessingID", varJobReceivedForProcessingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FileName", varFileName);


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
              System.Web.SessionState.HttpSessionState Session,
              short varSoftwareSubComponentID,
              int varJobReceivedForProcessingID,
              int varReferenceID,
              int varCreatedByID,
              int varRefDocSoftwareSubComponentID,              
              DataSet SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran
          )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {  
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobReceivedForProcessingDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]) != 0))//&& SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceEntryNumber"].ToString() != ""
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobReceivedForProcessingDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobReceivedForProcessingID", varJobReceivedForProcessingID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceEntryNumber"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID",varRefDocSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();


                        if (returnval == 0)
                        {
                            returnval = Save_Image_Information(varSoftwareSubComponentID, objLogin_Information.LoginLanguageID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassAttributeID"]),
                            SQL_MyDataSet_Detail_Information, varCreatedByID, i, SQL_MyTran);                           
                        }
                        if (returnval == 0)
                        {
                            returnval = Common_ImageDetail_Delete(varRefDocSoftwareSubComponentID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]), SQL_MyTran);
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



        public int Save_Image_Information
          (short varSoftwareSubComponentID,
               byte varLoginLanguageID,
               int varClassManagementID,
               int varClassAttributeID, 
               DataSet SQL_MyDataSet_Detail_Information,
               int varCreatedByID,
               int i,
               SqlTransaction SQL_MyTran
              )
        {
            int returnVal = 0;

            try
            {
                //Telerik.Web.UI.RadBinaryImage image = new Telerik.Web.UI.RadBinaryImage();
                //image.DataValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"] as byte[];

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Admin_MScanClassDetailInformation";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                SQL_MyCommand.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                SQL_MyCommand.Parameters.AddWithValue("@PageSideID", "");
                SQL_MyCommand.Parameters.AddWithValue("@PageNumberID", "");
                SQL_MyCommand.Parameters.AddWithValue("@ConsiderFieldValueID", "");
                SQL_MyCommand.Parameters.AddWithValue("@ImageAvailable", true);
             
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ScanImage", DBNull.Value));
                SQL_MyCommand.Parameters["@ScanImage"].DbType = DbType.Binary;
                SQL_MyCommand.Parameters["@ScanImage"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"] : DBNull.Value;
                
                SQL_MyCommand.Parameters.AddWithValue("@ImageName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"].ToString());
                SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                SQL_MyCommand.Parameters.AddWithValue("@CommonModuleSoftwareSubComponentID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"]));
                SQL_MyCommand.Parameters.AddWithValue("@CommonModuleID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocDetailID"]));
                SQL_MyCommand.Parameters.AddWithValue("@CommonModuleReferenceID", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"]));
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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

        public int Common_ImageDetail_Delete
          (int varModuleSoftwareSubComponentID,
              int varModuleID,
              int varModuleReferenceID, SqlTransaction SQL_MyTran)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_Common_ImageDetail";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", varModuleSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

              //  SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Transaction = SQL_MyTran;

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

            }
            return returnval;
        }

    }
}
