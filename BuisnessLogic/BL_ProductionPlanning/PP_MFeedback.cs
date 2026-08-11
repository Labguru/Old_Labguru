using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace BL_ProductionPlanning
{
    public class PP_MFeedback
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_QuestionChoices,
                DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct,
                out string varFeedBackCode,
                out int varFeedBackID                
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MFeedBack";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@FeedbackTypeID", varFeedbackTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                
                //Output Parameter                
                SQL_MyCommand.Parameters.Add(new SqlParameter("@FeedBackCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@FeedBackCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@FeedBackID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@FeedBackID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varFeedBackCode = SQL_MyCommand.Parameters["@FeedBackCode"].Value.ToString();
                varFeedBackID = Convert.ToInt32(SQL_MyCommand.Parameters["@FeedBackID"].Value);                

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varFeedBackID, varCreatedbyID, SQL_MyDataSet_Detail_Information,SQL_MyDataSet_Detail_QuestionChoices,SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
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
                varFeedBackCode = "";
                varFeedBackID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varFeedBackCode = "";
                varFeedBackID = 0;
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
                int varFeedBackID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                short varModifyByID,
                bool varAutomaticNumberingSystem,                
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_QuestionChoices,
                DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MFeedBack";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                SQL_MyCommand.Parameters.AddWithValue("@FeedbackTypeID", varFeedbackTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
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
                //SQL_MyCommand.Transaction.Commit();

                if (returnVal == 0)
                {
                     returnVal = Save_Detail_Information(varSoftwareSubComponentID, varFeedBackID, varModifyByID, SQL_MyDataSet_Detail_Information,SQL_MyDataSet_Detail_QuestionChoices,SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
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
            (int varFeedBackID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MFeedBack";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);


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
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFeedBackID,
                byte varFeedbackTypeID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter

            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MFeedBack";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedbackTypeID", varFeedbackTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);                 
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
          (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFeedBackDetailID,
                int varFeedBackID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MFeedBackDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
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

        public DataSet Search_Question_Choices
           (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varQuestionChoicesID,
                int varFeedBackID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MFeedBackDetail_QuestionChoices";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QuestionChoicesID", varQuestionChoicesID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                                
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

        public DataSet Search_Applicable_Product
          (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFeedBackDetailID,
                int varFeedbackID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MFeedBackDetail_ApplicableProduct";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedbackID", varFeedbackID);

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
           (
               short varSoftwareSubComponentID,
               int varFeedBackID,               
               short varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_Detail_Information_QuestionChoices,
               DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct,
               SqlTransaction SQL_MyTran
           )
        {
            int returnval = 0;
            int returnval_Product = 0;
            int varFeedbackDetailID = 0;
            bool varDeleted = false;
            short varSerialNo = 1;
            int varChoiceID = 2;
            try
            {
                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                
                //******************
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        
                        SQL_MyCommand.CommandText = "usp_delete_PP_MFeedBackDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]));

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        varDeleted = true;
                        //}
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        //SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MFeedBackDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SequenceNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Questions",SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Questions"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@QuestionTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Compulsory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Compulsory"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //output parameter
                        SQL_MyCommand.Parameters.Add(new SqlParameter("@FeedBackDetailID", SqlDbType.Int));
                        SQL_MyCommand.Parameters["@FeedBackDetailID"].Direction = ParameterDirection.Output;                        

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        varFeedbackDetailID = Convert.ToInt32(SQL_MyCommand.Parameters["@FeedBackDetailID"].Value); ;

                        if (Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionTypeID"]) == 2 && varFeedbackDetailID != 0)
                        {
                            returnval = Save_Detail_Information_QuestionChoices(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), false, true, SQL_MyDataSet_Detail_Information_QuestionChoices, SQL_MyTran);
                            returnval_Product = Save_Detail_Information_ApplicableProduct(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), false, true, SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
                        }
                        else
                        {
                            returnval = Save_Detail_Information_QuestionChoices(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), true, true, SQL_MyDataSet_Detail_Information_QuestionChoices, SQL_MyTran);
                            returnval_Product = Save_Detail_Information_ApplicableProduct(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), true, true, SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))//(Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        //SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MFeedBackDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.Clear();
                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@SequenceNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Questions", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Questions"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@QuestionTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Compulsory", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Compulsory"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        
                        SQL_MyCommand.ExecuteNonQuery();
                        varFeedbackDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FeedBackDetailID"]);

                        if (Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionTypeID"]) == varChoiceID && varFeedbackDetailID != 0)
                        {
                            returnval = Save_Detail_Information_QuestionChoices(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), false, false, SQL_MyDataSet_Detail_Information_QuestionChoices, SQL_MyTran);
                            returnval_Product = Save_Detail_Information_ApplicableProduct(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), false, false, SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
                        }
                        else
                        {
                            returnval = Save_Detail_Information_QuestionChoices(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), true, false, SQL_MyDataSet_Detail_Information_QuestionChoices, SQL_MyTran);
                            returnval_Product = Save_Detail_Information_ApplicableProduct(varSoftwareSubComponentID, varFeedbackDetailID, varCreatedByID, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), true, false, SQL_MyDataSet_Detail_Information_ApplicableProduct, SQL_MyTran);
                        }
                    }
                    

                    varSerialNo++;
                }
                if (returnval == 0)
                {
                   
                }
                else
                {
                   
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


        public int Save_Detail_Information_QuestionChoices
          (short varSoftwareSubComponentID,
            int varFeedBackDetailID,
            short varLoginUserID,
            int varSerialNo,
            bool varDeleteAnyway,
            bool varInsertMode,
            DataSet SQL_MyDataSet_Detail_Information_QuestionChoices,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] My_DataRow;
                if (varInsertMode == true)
                {
                    My_DataRow = SQL_MyDataSet_Detail_Information_QuestionChoices.Tables[0].Select("FeedBackDetailID= 0 and FeedbackSerialNo = " + varSerialNo);
                }
                else
                {
                    My_DataRow = SQL_MyDataSet_Detail_Information_QuestionChoices.Tables[0].Select("FeedBackDetailID=" + varFeedBackDetailID);
                }                
                
                for (int i = 0; i < My_DataRow.Length; i++)
                {   
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MFeedBackDetail_QuestionChoices";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"]));

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == false) && (varDeleteAnyway==true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MFeedBackDetail_QuestionChoices";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"]));

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                   
                    //$$$ Check case for insert 
                    if (
                           (Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"].ToString()) == 0)
                       && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == false)
                       )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MFeedBackDetail_QuestionChoices";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@Choices", My_DataRow[i]["Choices"]);
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", My_DataRow[i]["IsDefault"]);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varLoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varLoginUserID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if (
                           (Convert.ToInt32(My_DataRow[i]["QuestionChoicesID"].ToString()) != 0)
                       && (Convert.ToBoolean(My_DataRow[i]["Edit"]) == true)
                        )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MFeedBackDetail_QuestionChoices";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@QuestionChoicesID", My_DataRow[i]["QuestionChoicesID"]);
                        SQL_MyCommand.Parameters.AddWithValue("@Choices", My_DataRow[i]["Choices"]);
                        SQL_MyCommand.Parameters.AddWithValue("@IsDefault", My_DataRow[i]["IsDefault"]);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varLoginUserID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public int Save_Detail_Information_ApplicableProduct
        (short varSoftwareSubComponentID,
          int varFeedBackDetailID,
          short varLoginUserID,
          int varSerialNo,
          bool varDeleteAnyway,
          bool varInsertMode,
          DataSet SQL_MyDataSet_Detail_Information_ApplicableProduct,
          SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] My_DataRow;
                
                My_DataRow = SQL_MyDataSet_Detail_Information_ApplicableProduct.Tables[0].Select("FeedBackSerialNo=" + varSerialNo);
                //My_DataRow = SQL_MyDataSet_Detail_Information_QuestionChoices.Tables[0].Select("FeedBackDetailID = " + varFeedBackDetailID);

                for (int i = 0; i < My_DataRow.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(My_DataRow[i]["FeedBackDetailID"].ToString()) != 0) && (Convert.ToInt32(My_DataRow[i]["ProductID"].ToString()) != 0) && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MFeedBackDetail_ApplicableProduct";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(My_DataRow[i]["ProductID"]));
                        

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert
                    //(Convert.ToInt32(My_DataRow[i]["FeedBackDetailID"].ToString()) == 0) && 
                    if (
                           (Convert.ToInt32(My_DataRow[i]["ProductID"].ToString()) != Convert.ToInt32(My_DataRow[i]["OldProductID"].ToString()))
                       && (Convert.ToBoolean(My_DataRow[i]["Delete"]) == false)
                       )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MFeedBackDetail_ApplicableProduct";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@FeedBackDetailID", varFeedBackDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(My_DataRow[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varLoginUserID);


                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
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
