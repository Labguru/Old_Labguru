//Checked 24/07/2010
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_HR
{
    public class HR_MDependentSalaryHead
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varVersionNo,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                byte varDeducationFrequenceDurationID,
                short varMinimumEmploymentUnit,
                byte varEmploymentDurationID,
                byte varMinimumAgeLimit,
                byte varMaximumAgeLimit,
                short varCreatedbyID,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Slab,
                out int varDependantSalaryHeadID,
                bool varAmend
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MDependantSalaryHead";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@SlabAndAccumulator", varSlabAndAccumulator);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@RecorddetailID", varRecorddetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CountryID", varCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@PTUnitDurationID", varPTUnitDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@DeducationFrequenceDurationID", varDeducationFrequenceDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumEmploymentUnit", varMinimumEmploymentUnit);
                SQL_MyCommand.Parameters.AddWithValue("@EmploymentDurationID", varEmploymentDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAgeLimit", varMinimumAgeLimit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAgeLimit", varMaximumAgeLimit);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DependantSalaryHeadID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DependantSalaryHeadID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                varDependantSalaryHeadID = Convert.ToInt32(SQL_MyCommand.Parameters["@DependantSalaryHeadID"].Value);
                //New Added Code//
                returnval = Save_Detail_Information_Accumulator(Session, varSoftwareSubComponentID, varDependantSalaryHeadID, varCreatedbyID, varAmend, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information_Slab(Session, varSoftwareSubComponentID, varDependantSalaryHeadID, varCreatedbyID, varAmend, SQL_MyDataSet_Detail_Information_Slab, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true && returnval==0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDependantSalaryHead, varDependantSalaryHeadID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varDependantSalaryHeadID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varDependantSalaryHeadID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varDependantSalaryHeadID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                byte varDeducationFrequenceDurationID,
                short varMinimumEmploymentUnit,
                byte varEmploymentDurationID,
                byte varMinimumAgeLimit,
                byte varMaximumAgeLimit,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Detail_Information_Slab
            )
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MDependantSalaryHead";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@SlabAndAccumulator", varSlabAndAccumulator);
                SQL_MyCommand.Parameters.AddWithValue("@RecorddetailID", varRecorddetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CountryID", varCountryID);
                SQL_MyCommand.Parameters.AddWithValue("@PTUnitDurationID", varPTUnitDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@DeducationFrequenceDurationID", varDeducationFrequenceDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumEmploymentUnit", varMinimumEmploymentUnit);
                SQL_MyCommand.Parameters.AddWithValue("@EmploymentDurationID", varEmploymentDurationID);
                SQL_MyCommand.Parameters.AddWithValue("@MinimumAgeLimit", varMinimumAgeLimit);
                SQL_MyCommand.Parameters.AddWithValue("@MaximumAgeLimit", varMaximumAgeLimit);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                returnVal = Save_Detail_Information_Accumulator(Session, varSoftwareSubComponentID, varDependantSalaryHeadID, varModifyByID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information_Slab(Session, varSoftwareSubComponentID, varDependantSalaryHeadID, varModifyByID, false, SQL_MyDataSet_Detail_Information_Slab, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (varIsAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDependantSalaryHead, varDependantSalaryHeadID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran,SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        //public int Delete
        //    (int varDependantSalaryHeadID,
        //        int varReferenceID
        //    )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandText = "usp_delete_HR_MDependantSalaryHead";
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
        //        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

        //        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        SQL_MyCommand.ExecuteNonQuery();
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return returnval;
        //}

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadID,
                int varSalaryHeadID,
                byte varStatusID,
                DateTime varEffectiveFrom,
                bool varSlabAndAccumulator,
                byte varVersionNo,
                bool varVersionNoWise,
                byte varRecorddetailID,
                byte varCountryID,
                byte varPTUnitDurationID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MDependantSalaryHead";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SlabAndAccumulator", varSlabAndAccumulator);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNoWise", varVersionNoWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecorddetailID", varRecorddetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CountryID", varCountryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PTUnitDurationID", varPTUnitDurationID);

                returnDataAdapter = SQL_MyDataAdapter;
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet Search_Detail_Information_Accumulator
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadAccumulatorID,
                int varDependantSalaryHeadID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mdependantsalaryhead_accumulator";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DependantSalaryHeadAccumulatorID", varDependantSalaryHeadAccumulatorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public DataSet Search_Detail_Information_Slab
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDependantSalaryHeadSlabID,
                int varDependantSalaryHeadID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mdependantsalaryhead_slab";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DependantSalaryHeadSlabID", varDependantSalaryHeadSlabID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public int Save_Detail_Information_Accumulator
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varDependantSalaryHeadID,
                short varCreatedByID,
                bool varAmend, 
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection  SQL_MyConnection
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mdependantsalaryhead_accumulator";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadAccumulatorID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"].ToString()) == 0) || varAmend == true)
                             && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mdependantsalaryhead_accumulator";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationalOperationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationalOperationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageOfSalaryHeadValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageOfSalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mdependantsalaryhead_accumulator";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadAccumulatorID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadAccumulatorID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationalOperationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationalOperationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PercentageOfSalaryHeadValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PercentageOfSalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Save_Detail_Information_Slab
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varDependantSalaryHeadID,
                short varCreatedByID,
                bool varAmend, 
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection  SQL_MyConnection
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend == false)
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mdependantsalaryhead_slab";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadSlabID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"].ToString()) == 0) || varAmend == true)
                             && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mdependantsalaryhead_slab";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeValueFrom", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeValueFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeValueTo", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeValueTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionRates", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionRates"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mdependantsalaryhead_slab";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadSlabID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DependantSalaryHeadSlabID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DependantSalaryHeadID", varDependantSalaryHeadID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeValueFrom", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeValueFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeValueTo", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeValueTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalaryHeadValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalaryHeadValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionRates", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionRates"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExceptionValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExceptionValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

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
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }
    }
}
