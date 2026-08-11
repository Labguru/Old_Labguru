//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_TVisitorpass
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert1
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                DataRow MyDataRow
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();                
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_tvisitorpass";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@GateNumber", Convert.ToString(MyDataRow.Table.Rows[0]["GateNumber"]));
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["EntryDate"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["EntryDate"]));
                SQL_MyCommand.Parameters.AddWithValue("@EntryTime", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["EntryTime"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["EntryTime"]));
                SQL_MyCommand.Parameters.AddWithValue("@ExitDate", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["ExitDate"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["ExitDate"]));
                SQL_MyCommand.Parameters.AddWithValue("@ExitTime", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["ExitTime"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["ExitTime"]));
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName", Convert.ToString(MyDataRow.Table.Rows[0]["VisitorName"]));
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", Convert.ToString(MyDataRow.Table.Rows[0]["ContactNumber"]));
                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassNo", Convert.ToString(MyDataRow.Table.Rows[0]["VisitorPassNo"]));
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", Convert.ToString(MyDataRow.Table.Rows[0]["CompanyName"]));
                SQL_MyCommand.Parameters.AddWithValue("@PurposeOfVisit", Convert.ToString(MyDataRow.Table.Rows[0]["PurposeOfVisit"]));
                SQL_MyCommand.Parameters.AddWithValue("@PriorAppointment", Convert.ToBoolean(Convert.ToString(MyDataRow.Table.Rows[0]["PriorAppointment"]) == "" ? false : MyDataRow.Table.Rows[0]["PriorAppointment"]));
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith", Convert.ToString(MyDataRow.Table.Rows[0]["MeetingWith"]));
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(Convert.ToString(MyDataRow.Table.Rows[0]["EmployeeID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : MyDataRow.Table.Rows[0]["EmployeeID"]));
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(Convert.ToString(MyDataRow.Table.Rows[0]["DepartmentID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : MyDataRow.Table.Rows[0]["DepartmentID"]));
                SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(MyDataRow.Table.Rows[0]["Remark"]));
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);



                //Output Parameter
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@UOMCode", SqlDbType.NVarChar, 20));
                //SQL_MyCommand.Parameters["@UOMCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                //varUOMCode = SQL_MyCommand.Parameters["@UOMCode"].Value.ToString();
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
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                string varGateNumber,
                DateTime varEntryDate,
                DateTime varEntryTime,
                bool varIsExit,
                DateTime varExitDate,
                DateTime varExitTime,
                string varVisitorName,
                string varVisitorName1,
                string varContactNumber,
                string varVisitorPassNo,
                string varCompanyName,
                string varCompanyName1,
                byte varPurposeOfVisitID,
                bool varPriorAppointment,
                string varMeetingWith,
                string varMeetingWith1,
                int varEmployeeID,
                string varRemark,
                string varRemark1,
                out int varVisitorPassID,
                out int varVisitorPassReferenceID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;

            string VisitorName = "";
            string CompanyName = "";
            string MeetingWith  = "";
            string Remark = "";

            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
            {
                Remark = varRemark; 
                varRemark = varRemark1;
                varRemark1 = Remark;

                VisitorName = varVisitorName;
                varVisitorName = varVisitorName1;
                varVisitorName1 = VisitorName;

                CompanyName = varCompanyName;
                varCompanyName = varCompanyName1;
                varCompanyName1 = CompanyName;

                MeetingWith = varMeetingWith;
                varMeetingWith = varMeetingWith1;
                varMeetingWith1 = MeetingWith;
            }
            try
            {
                SQL_MyCommand = new SqlCommand();                
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_tvisitorpass";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@GateNumber", varGateNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EntryTime", varEntryTime);
                SQL_MyCommand.Parameters.AddWithValue("@IsExit", varIsExit);
                SQL_MyCommand.Parameters.AddWithValue("@ExitDate", varExitDate);
                SQL_MyCommand.Parameters.AddWithValue("@ExitTime", varExitTime);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName", varVisitorName);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName1", varVisitorName1);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassNo", varVisitorPassNo);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", varCompanyName);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName1", varCompanyName1);
                SQL_MyCommand.Parameters.AddWithValue("@PurposeOfVisitID", varPurposeOfVisitID);
                SQL_MyCommand.Parameters.AddWithValue("@PriorAppointment", varPriorAppointment);
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith", varMeetingWith);
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith1", varMeetingWith1);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Remark1", varRemark1);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@VisitorPassID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@VisitorPassID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@VisitorPassReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@VisitorPassReferenceID"].Direction = ParameterDirection.Output;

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

                varVisitorPassID = Convert.ToInt32(SQL_MyCommand.Parameters["@VisitorPassID"].Value);
                varVisitorPassReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@VisitorPassReferenceID"].Value);

                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varVisitorPassID = 0;
                varVisitorPassReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varVisitorPassID = 0;
                varVisitorPassReferenceID = 0;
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

        public int Update1
            (
                System.Web.SessionState.HttpSessionState Session,
                int varReferenceID,
                DataRow MyDataRow

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();                
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_tvisitorpass";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassID", Convert.ToInt32(MyDataRow.Table.Rows[0]["VisitorPassID"]));
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@GateNumber", Convert.ToString(MyDataRow.Table.Rows[0]["GateNumber"]));
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["EntryDate"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["EntryDate"]));
                SQL_MyCommand.Parameters.AddWithValue("@EntryTime", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["EntryTime"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["EntryTime"]));
                SQL_MyCommand.Parameters.AddWithValue("@ExitDate", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["ExitDate"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["ExitDate"]));
                SQL_MyCommand.Parameters.AddWithValue("@ExitTime", Convert.ToDateTime(Convert.ToString(MyDataRow.Table.Rows[0]["ExitTime"]) == "" ? objLogin_Information.NullDate : MyDataRow.Table.Rows[0]["ExitTime"]));
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName", Convert.ToString(MyDataRow.Table.Rows[0]["VisitorName"]));
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", Convert.ToString(MyDataRow.Table.Rows[0]["ContactNumber"]));
                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassNo", Convert.ToString(MyDataRow.Table.Rows[0]["VisitorPassNo"]));
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", Convert.ToString(MyDataRow.Table.Rows[0]["CompanyName"]));
                SQL_MyCommand.Parameters.AddWithValue("@PurposeOfVisit", Convert.ToString(MyDataRow.Table.Rows[0]["PurposeOfVisit"]));
                SQL_MyCommand.Parameters.AddWithValue("@PriorAppointment", Convert.ToBoolean(Convert.ToString(MyDataRow.Table.Rows[0]["PriorAppointment"]) == "" ? false : MyDataRow.Table.Rows[0]["PriorAppointment"]));
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith", Convert.ToString(MyDataRow.Table.Rows[0]["MeetingWith"]));
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(Convert.ToString(MyDataRow.Table.Rows[0]["EmployeeID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : MyDataRow.Table.Rows[0]["EmployeeID"]));
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(Convert.ToString(MyDataRow.Table.Rows[0]["DepartmentID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : MyDataRow.Table.Rows[0]["DepartmentID"]));
                SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(MyDataRow.Table.Rows[0]["Remark"]));
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varVisitorPassID,
                int varReferenceID,
                string varGateNumber,
                DateTime varEntryDate,
                DateTime varEntryTime,
                bool varIsExit,
                DateTime varExitDate,
                DateTime varExitTime,
                string varVisitorName,
                string varVisitorName1,
                string varContactNumber,
                string varVisitorPassNo,
                string varCompanyName,
                string varCompanyName1,
                byte varPurposeOfVisitID,
                bool varPriorAppointment,
                string varMeetingWith,
                string varMeetingWith1,
                int varEmployeeID,
                string varRemark,
                string varRemark1
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;
            string VisitorName = "";
            string CompanyName = "";
            string MeetingWith = "";
            string Remark = "";

            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
            {
                Remark = varRemark;
                varRemark = varRemark1;
                varRemark1 = Remark;

                VisitorName = varVisitorName;
                varVisitorName = varVisitorName1;
                varVisitorName1 = VisitorName;

                CompanyName = varCompanyName;
                varCompanyName = varCompanyName1;
                varCompanyName1 = CompanyName;

                MeetingWith = varMeetingWith;
                varMeetingWith = varMeetingWith1;
                varMeetingWith1 = MeetingWith;
            }
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_MM_tvisitorpass";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassID", varVisitorPassID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@GateNumber", varGateNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@EntryTime", varEntryTime);
                SQL_MyCommand.Parameters.AddWithValue("@IsExit", varIsExit);
                SQL_MyCommand.Parameters.AddWithValue("@ExitDate", varExitDate);
                SQL_MyCommand.Parameters.AddWithValue("@ExitTime", varExitTime);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName", varVisitorName);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorName1", varVisitorName1);
                SQL_MyCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassNo", varVisitorPassNo);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", varCompanyName);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName1", varCompanyName1);
                SQL_MyCommand.Parameters.AddWithValue("@PurposeOfVisitID", varPurposeOfVisitID);
                SQL_MyCommand.Parameters.AddWithValue("@PriorAppointment", varPriorAppointment);
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith", varMeetingWith);
                SQL_MyCommand.Parameters.AddWithValue("@MeetingWith1", varMeetingWith1);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@Remark1", varRemark1);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            ( int varVisitorPassID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_tvisitorpass";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@VisitorPassID", varVisitorPassID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varCompanyID,
                int varWarehouseID,
                int varOrganizationUnitID,
                int varVisitorPassID,
                string varGateNumber,
                DateTime varEntryDate,
                string varVisitorName,
                string varContactNumber,
                string varVisitorPassNo,
                bool varVisitorNotLeft,
                bool varShowAll,			
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_tvisitorpass";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VisitorPassID", varVisitorPassID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GateNumber", varGateNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VisitorName", varVisitorName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContactNumber", varContactNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VisitorPassNo", varVisitorPassNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VisitorNotLeft", varVisitorNotLeft);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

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
    }
}
