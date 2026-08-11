using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_TQuality_Assurance
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                DateTime varFeedbackDate,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varQualityAssuranceID)
        {
            int returnval = 0;

            try
            {                
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TQualityAssurance";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@FeedbackDate", varFeedbackDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@QualityAssuranceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@QualityAssuranceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varQualityAssuranceID = Convert.ToInt32(SQL_MyCommand.Parameters["@QualityAssuranceID"].Value);
                
                if (returnval == 0)
                {                    
                    Save_Detail_Information(varSoftwareSubComponentID, varJobEntryReferenceID, varQualityAssuranceID, varCreatedbyID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
                varQualityAssuranceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varQualityAssuranceID = 0;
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
            (short varSoftwareSubComponentID, 
                int varQualityAssuranceID,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                DateTime varFeedbackDate,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TQualityAssurance";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@FeedbackDate", varFeedbackDate);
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
                    Save_Detail_Information( varSoftwareSubComponentID, varJobEntryReferenceID, varQualityAssuranceID, varModifyByID, true, SQL_MyDataSet_Detail_Information, SQL_MyTran);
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
            (int varQualityAssuranceID,
                int varJobEntryReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TQualityAssurance";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);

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
                int varQualityAssuranceID,
                int varJobEntryReferenceID,
                int varJobEntryID,
                int varProductID,
                int varCustomerID,
                short varModuleSoftwaresubComponentID,
                string varJobEntryNo,
                string varProduct,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TQualityAssurance";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubComponentID", varModuleSoftwaresubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Product", varProduct);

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
                (byte varOrganizationLanguageID,
                    byte varLoginLanguageID,
                    int varLoginUserID,
                    int varQualityAssuranceID,
                    int varJobEntryReferenceID,
                    int varJobEntryID,
                    int varProductID,
                    int varCustomerID
                )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TQualityAssuranceDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
           (short varSoftwareSubComponentID,
               int varReferenceID,
               int varQualityAssuranceID,
               int varCreatedByID,
               bool varUpdate,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran
               )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QualityAssuranceID"].ToString()) != 0 && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))
                    if ((varUpdate == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QualityAssuranceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))                    
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TQualityAssuranceDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualityAssuranceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QualityAssuranceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]));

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
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QualityAssuranceID"].ToString()) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.Clear();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TQualityAssuranceDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionChoicesID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DescriptiveAnswer"]));                            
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
                    }

                    // $$$ Check case for update
                    if (varUpdate == true && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TQualityAssuranceDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualityAssuranceID", varQualityAssuranceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionChoicesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DescriptiveAnswer"]));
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

    }
}
