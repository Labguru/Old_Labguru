using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_MEmployee_Qual_Exp_Training
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        //SqlCommand SQL_MyCommand_DetailInformation;


        const byte pconstDataSet_Table_HR_Qualification = 0;
        const byte pconstDataSet_Table_HR_WorkExp = 1;
        const byte pconstDataSet_Table_HR_TrainingDetail = 2;
        //Grid New Code       

        public DataSet Search
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varQualificationID,
                int varWorkExperienceID,
                int varTrainingDetailID,
                int varEmployeeID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_memployee_Qual_Exp_Training";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualificationID", varQualificationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WorkExperienceID", varWorkExperienceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TrainingDetailID", varTrainingDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);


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
            }
            return returnDataSet;
        }
        //Grid New Code

        public int Save
            (
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyCommand.Connection.Open();
                //}

                //New Added Code//

                returnVal = Save_Detail_Information_Qualification(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation);
                //returnVal = Save_Detail_Information_WorkExp(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation, SQL_MyTran);
                //returnVal = Save_Detail_Information_TrainingDetail(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation, SQL_MyTran);

                //if (returnVal == 0)
                //{
                //    SQL_MyCommand.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand.Transaction.Rollback();
                //}

            }
            catch (SqlException ex)
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnVal = ex.Number;

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//
                returnVal = -1;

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
               int varEmployeeID
           )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_pp_memployee_Qual_Exp_Training";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }


        public int Save_Detail_Information_Qualification
             (short varSoftwareSubComponentID,
                 int varEmployeeID,
                 int varCreatedByID,
                 DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == true)
                        //{
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_pp_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_pp_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstitutionUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationClassID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationClassID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));


                        //  SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_pp_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstitutionUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationClassID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationClassID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);


                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        //SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                        // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();

                    }
                }
                returnVal = Save_Detail_Information_WorkExp(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);

                if (returnVal == 0)
                {
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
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


        public int Save_Detail_Information_WorkExp
            (short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;

            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyCommand_DetailInformation.Connection.Open();
                //}

                //SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();   

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == true)
                        //{
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_pp_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        //SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Edit"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_pp_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IndustryTypeUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossAnnualRemuneration", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["GrossAnnualRemuneration"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);


                        //  SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Edit"]) == true))
                    {
                        // SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_pp_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IndustryTypeUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossAnnualRemuneration", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["GrossAnnualRemuneration"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        // SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);


                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        //SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();

                    }
                }
                returnVal = Save_Detail_Information_TrainingDetail(varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);

                //if (returnVal == 0)
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                //}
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

        public int Save_Detail_Information_TrainingDetail
            (short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == true))
                    {

                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == true)
                        //{
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_pp_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Edit"]) == false))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_pp_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);


                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_pp_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        //if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_DetailInformation.Connection.Open();
                        //}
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

        //Grid New Code
    }
}
