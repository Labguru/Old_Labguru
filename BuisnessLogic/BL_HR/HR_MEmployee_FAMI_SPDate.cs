using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
   public class HR_MEmployee_FAMI_SPDate
    {
        SqlCommand SQL_MyCommand;

        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_Detail_Information;
        //Grid New Code       

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varFamilyDetailID,
                int varSpecialDateID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_memployee_familydetail_specialdatedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FamilyDetailID", varFamilyDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SpecialDateID", varSpecialDateID);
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

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//


                returnVal = SaveDetailInformation_familydetail(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail,SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate);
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        //Grid New Code
        private int SaveDetailInformation_familydetail
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate
               )
        {
            int returnVal = 0;
            int varFamilyDetailID;
            string varName = "";
            string varRemark = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
                        
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   
                    varName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"].ToString();
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID,0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]), 0, Convert.ToInt16(i), SQL_MyTran, null, varRemark, null, null, null, null, null, null, null, null, null, null, null, null, varName);
                    //    varName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name1"].ToString();
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                    //}
                    
                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        //SQL_MyCommand_Detail_Information = new SqlCommand();

                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_memployee_familydetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FamilyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));


                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        //if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_Detail_Information.Connection.Open();
                        //}
                        //SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]) == 0) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]) == 0))
                    {
                        //SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_memployee_familydetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Name", varName);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RelationUserDefineTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationUserDefineTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GenderID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GenderID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfBirth", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DateOfBirth"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dependent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Dependent"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@FamilyDetailID", SqlDbType.Int));
                        SQL_MyCommand_Detail_Information.Parameters["@FamilyDetailID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        
                        varFamilyDetailID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@FamilyDetailID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, varFamilyDetailID, 0, (short)i, true, SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                        //}

                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"])))
                    {
                        //SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_HR_memployee_familydetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FamilyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Name", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Name"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@RelationUserDefineTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RelationUserDefineTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GenderID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GenderID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DateOfBirth", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DateOfBirth"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dependent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Dependent"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        //if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        //{
                        //    SQL_MyCommand_Detail_Information.Connection.Open();
                        //}

                        //SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FamilyDetailID"]), 0, (short)i, false, SQL_MyDataSet_LanguageSetting_Information_Detail_FamilyDetail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                        //}

                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                }
                returnVal = SaveDetailInformation_specialdatedetail(Session, varSoftwareSubComponentID, varEmployeeID, varCreatedByID, SQL_MyDataSet_Detail_Information,SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate, SQL_MyTran);

                if (returnVal == 0)
                {
                    SQL_MyCommand_Detail_Information.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_Detail_Information.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            return returnVal;
        }
        //Grid New Code


        //Grid New Code
        private int SaveDetailInformation_specialdatedetail
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varEmployeeID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate,
                SqlTransaction SQL_MyTran
               )
        {
            int returnVal = 0;
            int varSpecialDateID;
            string varRemark = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);                

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count; i++)
                {
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]), 0, Convert.ToInt16(i), SQL_MyTran, null, varRemark);
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark1"].ToString();
                    //}
                    
                    //$$$ Check case for delete 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Select"]) == false) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_HR_memployee_specialdatedetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SpecialDateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["EmployeeID"]));


                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]) == 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_HR_memployee_specialdatedetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SpecialDateUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Date"] == null ?BL_Common.Common.Const_Zero_Value_In_String_DataType:SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Date"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Yearly", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Yearly"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@SpecialDateID", SqlDbType.Int));
                        SQL_MyCommand_Detail_Information.Parameters["@SpecialDateID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        varSpecialDateID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@SpecialDateID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, varSpecialDateID, 0, (short)i, true, SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                        //}
                    }

                    if ((Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Select"]) == true) && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]) != 0))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_HR_memployee_specialdatedetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SpecialDateID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SpecialDateUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateUserDefineTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Date"] == null ?BL_Common.Common.Const_Zero_Value_In_String_DataType:SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Date"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Yearly", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Yearly"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["Remark"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);


                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, varSoftwareSubComponentID, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[1].Rows[i]["SpecialDateID"]), 0, (short)i, false, SQL_MyDataSet_LanguageSetting_Information_Detail_SPDate, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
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
                SQL_MyCommand.CommandText = "usp_delete_HR_memployee_familydetail_specialdatedetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
    }
}

       
        