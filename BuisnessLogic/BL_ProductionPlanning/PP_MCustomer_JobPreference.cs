using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_JobPreference
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
               (
                short varSoftwareSubComponentID,
                int varLoginFinancialYearID,
                int varLoginReferenceID,
                int varCustomerID,
                int varProductID,
                int varJobDesignID,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                byte []ArrayTeethID
                )
        {
            int returnval = 0;

            try
            {
                int varTeethID;
                int varJobPreferenceID;
                int varJobPreferenceReferenceID;
                bool varUpdate;

                for (int i = 0; i < ArrayTeethID.Length; i++)
                {

                    varTeethID = ArrayTeethID[i];

                    if (varTeethID != 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_JobPreference";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginFinancialYearID", varLoginFinancialYearID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                        SQL_MyCommand.Parameters.AddWithValue("@TeethID", varTeethID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                        //Output Parameter
                        SQL_MyCommand.Parameters.Add(new SqlParameter("@JobPreferenceID", SqlDbType.Int));
                        SQL_MyCommand.Parameters["@JobPreferenceID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Parameters.Add(new SqlParameter("@JobPreferenceReferenceID", SqlDbType.Int));
                        SQL_MyCommand.Parameters["@JobPreferenceReferenceID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Parameters.Add(new SqlParameter("@Update", SqlDbType.Bit));
                        SQL_MyCommand.Parameters["@Update"].Direction = ParameterDirection.Output;

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.ExecuteNonQuery();

                        varJobPreferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobPreferenceID"].Value);
                        varJobPreferenceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobPreferenceReferenceID"].Value);
                        varUpdate = Convert.ToBoolean(SQL_MyCommand.Parameters["@Update"].Value);


                        if (returnval == 0)
                        {
                            Save_Detail_Information(varSoftwareSubComponentID, varJobPreferenceReferenceID, varJobPreferenceID, varCreatedbyID, varUpdate, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                        }

                        if (returnval == 0)
                        {
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                        varJobPreferenceID = 0;
                        varJobPreferenceReferenceID = 0;
                        varUpdate = true;

                    }
                    varJobPreferenceID = 0;
                    varJobPreferenceReferenceID = 0;
                    varUpdate = true;
                }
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

        public int Update
            (
            int varJobPreferenceID,
            int varReferenceID,
            int varCustomerID,
            int varProductID,
            int varJobDesignID,
            short varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_JobPreference";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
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
            int varJobPreferenceID,
            int varReferenceID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_JobPreference";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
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
                int varLoginFinancialYearID,
                int varJobPreferenceID,
                int varReferenceID,
                int varCustomerID,
                int varProductID,
                int varJobDesignID,
                byte varTeethID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_JobPreference";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginFinancialYearID", varLoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TeethID", varTeethID);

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
                int varLoginFinancialYearID,
                int varLoginUserid,
                int varReferenceID,
                int varJobPreferenceID,
                int varProductID,
                int varJobDesignID
                )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_JobPreferenceDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
               
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginFinancialYearID", varLoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);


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
               int varJobPreferenceID,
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

                    if ((varUpdate == true || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobPreferenceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_JobPreferenceDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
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
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                        {
                            SQL_MyCommand_DetailInformation.Parameters.Clear();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_JobPreferenceDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", varJobPreferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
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

                   //// $$$ Check case for update
                   // if (varUpdate == true && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true))
                   // {
                   //     SQL_MyCommand_DetailInformation = new SqlCommand();
                   //     SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MCustomer_JobPreferenceDetail";

                   //     SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                   //     SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                   //     SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobPreferenceDetailID"]));
                   //     SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                   //     SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuestionChoicesID"]));
                   //     SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DescriptiveAnswer"]));
                   //     SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                   //     SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                   //     if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                   //     {
                   //         SQL_MyCommand_DetailInformation.Connection.Open();
                   //     }

                   //     SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                   // }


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
