using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MDayWiseColorCoding
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        SqlCommand SQL_MyCommand_DetailInformation;

        public int Insert
            (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varEmergency,
                string varSunday,
                string varMonday,
                string varTuesday,
                string varWednesday,
                string varThursday,
                string varFriday,
                string varSaturday,
                string varOneDayRush,
                string varTwoDayRush,
                string varMoreThanSevenDay,
                int varCreatedByID,
                int varModifyByID,
                DataSet varPP_MDayWiseColorCoding_Detail)
        {
            int returnval = 0;
            int varDayWiseColorCodingID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MDayWiseColorCoding";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Emergency", varEmergency);
                SQL_MyCommand.Parameters.AddWithValue("@Sunday", varSunday);
                SQL_MyCommand.Parameters.AddWithValue("@Monday", varMonday);
                SQL_MyCommand.Parameters.AddWithValue("@Tuesday", varTuesday);
                SQL_MyCommand.Parameters.AddWithValue("@Wednesday", varWednesday);
                SQL_MyCommand.Parameters.AddWithValue("@Thursday", varThursday);
                SQL_MyCommand.Parameters.AddWithValue("@Friday", varFriday);
                SQL_MyCommand.Parameters.AddWithValue("@Saturday", varSaturday);
                //ADdeB bY VivEK
                SQL_MyCommand.Parameters.AddWithValue("@OneDayRush", varOneDayRush);
                SQL_MyCommand.Parameters.AddWithValue("@TwoDayRush", varTwoDayRush);
                SQL_MyCommand.Parameters.AddWithValue("@SevenDayPlus", varMoreThanSevenDay);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@DayWiseColorCodingID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@DayWiseColorCodingID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varDayWiseColorCodingID = Convert.ToInt32(SQL_MyCommand.Parameters["@DayWiseColorCodingID"].Value);
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varDayWiseColorCodingID, varPP_MDayWiseColorCoding_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                }                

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
            if (returnval == 0)
            {
                Cursor_For_update_data();
            }
            return returnval;
        }

        public int Update
            (System.Web.SessionState.HttpSessionState Session,
            int varDayWiseColorCodingID,
                string varEmergency,
                string varSunday,
                string varMonday,
                string varTuesday,
                string varWednesday,
                string varThursday,
                string varFriday,
                string varSaturday,
                string varOneDayRush,
                string varTwoDayRush,
                string varMoreThanSevenDay,
                int varModifyByID,
                DataSet varPP_MDayWiseColorCoding_Detail)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MDayWiseColorCoding";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@DayWiseColorCodingID", varDayWiseColorCodingID);
                SQL_MyCommand.Parameters.AddWithValue("@Emergency", varEmergency);
                SQL_MyCommand.Parameters.AddWithValue("@Sunday", varSunday);
                SQL_MyCommand.Parameters.AddWithValue("@Monday", varMonday);
                SQL_MyCommand.Parameters.AddWithValue("@Tuesday", varTuesday);
                SQL_MyCommand.Parameters.AddWithValue("@Wednesday", varWednesday);
                SQL_MyCommand.Parameters.AddWithValue("@Thursday", varThursday);
                SQL_MyCommand.Parameters.AddWithValue("@Friday", varFriday);
                SQL_MyCommand.Parameters.AddWithValue("@Saturday", varSaturday);
                //ADdeB bY VivEK
                SQL_MyCommand.Parameters.AddWithValue("@OneDayRush", varOneDayRush);
                SQL_MyCommand.Parameters.AddWithValue("@TwoDayRush", varTwoDayRush);
                SQL_MyCommand.Parameters.AddWithValue("@SevenDayPlus", varMoreThanSevenDay);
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
                    returnVal = Save_Detail_Information(Session, varDayWiseColorCodingID, varPP_MDayWiseColorCoding_Detail, SQL_MyTran, SQL_MyCommand.Connection);
                }                
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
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
            if (returnVal == 0)
            {
                Cursor_For_update_data();
            }
            return returnVal;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
           )
        {

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MDayWiseColorCoding";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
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
        public int Save_Detail_Information
    (
        System.Web.SessionState.HttpSessionState Session,
        int varDayWiseColorCodingID,
        DataSet SQL_MyDataSet_Detail_Information,
        SqlTransaction SQL_MyTran,
        SqlConnection SQL_MyConnection
    )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MDayWiseColorCodingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DayWiseColorCodingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DayWiseColorCodingID", varDayWiseColorCodingID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MDayWiseColorCodingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DayWiseColorCodingID", varDayWiseColorCodingID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Days", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DaysColor", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DaysColor"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() == "" ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MDayWiseColorCodingDetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DayWiseColorCodingDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DayWiseColorCodingDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DayWiseColorCodingID", varDayWiseColorCodingID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Days", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Days"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DaysColor", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DaysColor"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() == "" ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
   (
        System.Web.SessionState.HttpSessionState Session,
        int varDayWiseColorCodingID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_select_PP_MDayWiseColorCodingDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DayWiseColorCodingID", varDayWiseColorCodingID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

        public int Cursor_For_update_data()
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "Usp_Select_EffectiveToDate_Change";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }             
                SQL_MyCommand.ExecuteNonQuery();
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
            return returnVal;
        }
    }
}
