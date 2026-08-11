using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using BL_Common;

namespace BL_HR
{
    public class HR_MHolidayList_New
    {
        //SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
             System.Web.SessionState.HttpSessionState Session,
             int varHolidayListID,
             int varCompanyID,
             int varCalendarID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
            )
        {
            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mgeneralholiday_new";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HolidayListID", varHolidayListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);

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
                objLogin_Information = null;
            }
        }



        public int Save_Detail_Information
             (
                 System.Web.SessionState.HttpSessionState Session,
                 int varCompanyID,
                 int varCalendarID,
                 DataSet SQL_MyDataSet_Detail_Information,
                 DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
             )
        {
            int returnVal = 0;
            int varHolidayListID;
            string varHolidaylist;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnval = 0;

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

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    varHolidaylist = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description1"].ToString();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mgeneralholiday_new";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"].ToString()) == 0)
                         && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_mgeneralholiday_new";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.HR_MHolidayList);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", varCompanyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CalendarID", varCalendarID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsNationalHoliday", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNationalHoliday"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@HolidayListID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@HolidayListID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varHolidayListID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@HolidayListID"].Value);
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNationalHoliday"]) == true)
                        //{
                        //    returnval = returnval = Insert_CityHolidayMappedDTO(Session, SQL_MyDataSet_CityHolidayMappedDTO, varHolidayListID, SQL_MyTran);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_mgeneralholiday_new";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Description"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsNationalHoliday", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNationalHoliday"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }
                    //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsNationalHoliday"]) == true)
                    //{
                    //    returnval = returnval = Insert_CityHolidayMappedDTO(Session, SQL_MyDataSet_CityHolidayMappedDTO, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]), SQL_MyTran);
                    //}
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            return returnVal;
        }




        public int Save_Detail_Information_Insert
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
               int varUserID,
             int HolidayListID
           )
        {
            int returnVal = 0;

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

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"] != 0))
                    {
                        SQL_MyCommand_DetailInformation.CommandText = "Usp_delete_HR_mgeneralholiday_new_cityMapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListMappingID"]));
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"] == 0))
                    {

                        SQL_MyCommand_DetailInformation.CommandText = "Usp_Insert_HR_mgeneralholiday_new_cityMapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", HolidayListID);
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    //{
                    //    SQL_MyCommand_DetailInformation.CommandText = "Usp_update_HR_mgeneralholiday_new_cityMapping";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));
                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                }
                SQL_MyCommand_DetailInformation.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            return returnVal;
        }         

        public int Delete
        (
            System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mgeneralholiday_new";
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HolidayListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HolidayListID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));

                    SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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


        public DataSet HolidayCityMapping_Search(int varHolidayListID, int Date)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mgeneralholiday_new_cityMapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HolidayListID", varHolidayListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@situationID", Date);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }
    }
}
