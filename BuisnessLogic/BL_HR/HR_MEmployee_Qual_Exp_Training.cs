using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_MEmployee_Qual_Exp_Training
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
                System.Web.SessionState.HttpSessionState Session,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varQualificationID,
                int varWorkExperienceID,
                int varTrainingDetailID,
                int varEmployeeID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_memployee_Qual_Exp_Training";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }
        //Grid New Code

        public int Save
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,               
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Training
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
               
                returnVal = Save_Detail_Information_Qualification(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_DetailInformation, SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification,SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp,SQL_MyDataSet_LanguageSetting_Information_Detail_Training);
              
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
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_hr_memployee_Qual_Exp_Training";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
             (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                 int varEmployeeID,
                 int varCreatedByID,
                 DataSet SQL_MyDataSet_Detail_Information,
                 DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification,
                 DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp, 
                 DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Training
            )
        {
            int returnVal = 0;
            int varQualificationID;
            string varRemark = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]), 0, Convert.ToInt16(i), SQL_MyTran, SQL_MyTran.Connection, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"].ToString());
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark1"].ToString();
                        
                    //}
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_hr_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                      
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_hr_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstitutionUserDefineTypeID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationNatureID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationClassID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationClassID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                      
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@QualificationID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@QualificationID"].Direction = ParameterDirection.Output;
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varQualificationID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@QualificationID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification != null && returnVal == 0)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.One), varQualificationID, 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_hr_memployee_qualification";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstitutionUserDefineTypeID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationNatureID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationClassID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationClassID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                                               
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        
                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification != null && returnVal == 0)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]), 0, Convert.ToInt16(i), false, SQL_MyDataSet_LanguageSetting_Information_Detail_Qualification, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}

                        SQL_MyCommand_DetailInformation.Parameters.Clear();

                    }
                }
                returnVal = Save_Detail_Information_WorkExp(Session, varSoftwareSubComponentID,
                varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp, SQL_MyDataSet_LanguageSetting_Information_Detail_Training, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);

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
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            return returnVal;
        }


        public int Save_Detail_Information_WorkExp
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Training,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varWorkExperienceID;
            string varOrganization = "";
            string varReasonForChange = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count; i++)
                {
                    varOrganization = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"].ToString();
                    varReasonForChange = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]), 0, Convert.ToInt16(i), SQL_MyTran, SQL_MyTran.Connection,SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"].ToString(), SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"].ToString());
                    //    varOrganization = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization1"].ToString();
                    //    varReasonForChange = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange1"].ToString();
                    //}
                    
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_hr_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == false))
                     {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_hr_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IndustryTypeUserDefineTypeID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossAnnualRemuneration", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["GrossAnnualRemuneration"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@WorkExperienceID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@WorkExperienceID"].Direction = ParameterDirection.Output;
                        
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varWorkExperienceID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@WorkExperienceID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp != null && returnVal == 0)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two), varWorkExperienceID, 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_hr_memployee_workexp";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Organization", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Organization"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IndustryTypeUserDefineTypeID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GrossAnnualRemuneration", SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["GrossAnnualRemuneration"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReasonForChange", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ReasonForChange"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                                               
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp != null && returnVal == 0)
                        //{
                        //  returnVal=  BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID,  Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]), 0, Convert.ToInt16(i), false, SQL_MyDataSet_LanguageSetting_Information_Detail_WorkExp, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                        SQL_MyCommand_DetailInformation.Parameters.Clear();

                    }
                }
                returnVal = Save_Detail_Information_TrainingDetail(Session, varSoftwareSubComponentID,varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail_Training, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                              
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
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_Training,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varTrainingDetailID;
            string varTrainingName = "";
            string varLocation = "";
            string varComments = "";
            string varRemarks = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count; i++)
                {
                    varTrainingName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"].ToString();
                    varLocation = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"].ToString();
                    varComments = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"].ToString();
                    varRemarks = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"].ToString();
                   //sudhir
                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail_Training = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID,
                    //    Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]),
                    //    0, Convert.ToInt16(i), SQL_MyTran, SQL_MyTran.Connection,
                    //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"].ToString(), 
                    //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"].ToString(),
                    //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"].ToString(), 
                    //    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"].ToString());
                        
                    //    varTrainingName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName1"].ToString();
                    //    varLocation = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location1"].ToString();
                    //    varComments = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments1"].ToString();
                    //    varRemarks = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark1"].ToString();
                    //}
                    
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_hr_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);                  
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_hr_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"]));
                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@TrainingDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@TrainingDetailID"].Direction = ParameterDirection.Output;
                       

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();


                        varTrainingDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@TrainingDetailID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_Training != null && returnVal == 0)
                        //{
                        //   returnVal= BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three), varTrainingDetailID, 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail_Training, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_hr_memployee_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingName", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comments", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Comments"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                                               
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_Training != null && returnVal == 0)
                        //{
                        //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]), 0, Convert.ToInt16(i), false, SQL_MyDataSet_LanguageSetting_Information_Detail_Training, SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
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
