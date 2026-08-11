using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_HR
{
    public class HR_MHrInformation
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        const byte pconstDataSet_Table_HR_Language = 0;
        const byte pconstDataSet_Table_HR_WorkExp = 1;
        const byte pconstDataSet_Table_HR_Qualification = 2;
        const byte pconstDataSet_Table_HR_FamilyDetail = 3;
        const byte pconstDataSet_Table_HR_TrainingDetail = 4;
        const byte pconstDataSet_Table_HR_IdentificationDetail = 5;
        const byte pconstDataSet_Table_HR_disciplinaryactiondetail = 6;
        const byte pconstDataSet_Table_HR_specialdatedetail = 7;
        const byte pconstDataSet_Table_HR_accidentdetail = 8;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varEmployeeID,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_MHrInformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                //Output Parameter
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeID", SqlDbType.Int));
                //SQL_MyCommand.Parameters["@EmployeeID"].Direction = ParameterDirection.Output;
                //New Added Code//              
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
                returnval = Save_Detail_Information_Qualification(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran ,SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_WorkExp(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_Language(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_FamilyDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_TrainingDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_IdentificationDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_disciplinaryactiondetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_specialdatedetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnval = Save_Detail_Information_accidentdetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);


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
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

                returnval = ex.Number;
                

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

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
        public int Update
            (
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varEmployeeID,
                string varRemark,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information

             )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_MHrInformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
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
                returnVal = Save_Detail_Information_Qualification(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_WorkExp(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_Language(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_FamilyDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_TrainingDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_IdentificationDetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_disciplinaryactiondetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_specialdatedetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);

                returnVal = Save_Detail_Information_accidentdetail(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@EmployeeID"].Value, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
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
                SQL_MyCommand.CommandText = "usp_delete_HR_MHrInformation";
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

        public DataSet Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varEmployeeID,
                string varRemark,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MHrInformation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                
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
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet Search_Detail_Information_Detail
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                int varEmployeeID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mhrinformation_detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }


        public int Save_Detail_Information_Qualification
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_qualification";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Delete"]) == false))
                        //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_qualification";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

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

                            
                            //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_qualification";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_workexp";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_workexp";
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


                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_workexp";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WorkExperienceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["WorkExperienceID"]));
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
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["SerialNo"]));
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
            return returnVal;
        }


        public int Save_Detail_Information_Language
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["Select"] == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["LanguageID"]) != 0))
                        {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_language";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["LanguageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["Select"] == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["LanguageID"]) != 0) && (bool)SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["Select_Old"] == false )
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_language";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i]["LanguageID"]));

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
            return returnVal;
        }


        public int Save_Detail_Information_FamilyDetail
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MHrInformation_FamilyDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FamilyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MHrInformation_FamilyDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Name"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Name1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Name1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["RelationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GenderID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["GenderID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateOfBirth", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["DateOfBirth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dependent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Dependent"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Remark1"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MHrInformation_FamilyDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FamilyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["FamilyDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Name"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Name1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Name1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RelationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["RelationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GenderID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["GenderID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateOfBirth", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["DateOfBirth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dependent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Dependent"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[i]["Remark1"]));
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_MHrInformation_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_MHrInformation_TrainingDetail";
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


                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_MHrInformation_TrainingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrainingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["TrainingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["QualificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstitutionUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["InstitutionUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationNatureID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["QualificationNatureID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Percentage", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Percentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QualificationClassID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["QualificationClassID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["SerialNo"]));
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
            return returnVal;
        }

        public int Save_Detail_Information_IdentificationDetail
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_identificationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_identificationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DocumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DocumentNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DocumentNumber1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DocumentNumber1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PlaceOfIssue", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["PlaceOfIssue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PlaceOfIssue1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["PlaceOfIssue1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssuingAuthority", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IssuingAuthority"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssuingAuthority1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IssuingAuthority1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateOfIssue", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DateOfIssue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["ValidFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidTill", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["ValidTill"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Remark1"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_identificationdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IdentificationUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IdentificationUserDefineTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DocumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DocumentNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DocumentNumber1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DocumentNumber1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PlaceOfIssue", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["PlaceOfIssue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PlaceOfIssue1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["PlaceOfIssue1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssuingAuthority", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IssuingAuthority"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssuingAuthority1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["IssuingAuthority1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DateOfIssue", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["DateOfIssue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["ValidFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidTill", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["ValidTill"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[i]["Remark1"]));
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
            return returnVal;
        }



        public int Save_Detail_Information_disciplinaryactiondetail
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_disciplinaryactiondetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisciplinaryActionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_disciplinaryactiondetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID); 
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Memo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Memo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Memo1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Memo1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueByEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["IssueByEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["IssueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Comment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Comment1"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_disciplinaryactiondetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisciplinaryActionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["DisciplinaryActionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Memo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Memo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Memo1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Memo1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueByEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["IssueByEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IssueDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["IssueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Comment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Comment1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[i]["Comment1"]));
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
            return returnVal;
        }



        public int Save_Detail_Information_specialdatedetail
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_specialdatedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SpecialDateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_specialdatedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Description"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Description1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Date"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Yearly", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Yearly"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShowinPriviousMonth", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["ShowinPriviousMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Remark1"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_specialdatedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SpecialDateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["SpecialDateID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Description"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Description1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Date"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Yearly", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Yearly"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShowinPriviousMonth", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["ShowinPriviousMonth"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[i]["Remark1"]));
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
            return returnVal;
        }


        public int Save_Detail_Information_accidentdetail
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
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["AccidentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mhrinformation_accidentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccidentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["AccidentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["AccidentID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["accidentdetail"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mhrinformation_accidentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Accident", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Accident"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Accident1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Accident1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Location1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Compensation", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Compensation"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Date"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Remark1"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["AccidentID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mhrinformation_accidentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccidentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["AccidentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Accident", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Accident"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Accident1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Accident1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Location"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Location1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Location1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Compensation", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Compensation"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Date"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_accidentdetail].Rows[i]["Remark1"]));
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
            return returnVal;
        }
    }
}
