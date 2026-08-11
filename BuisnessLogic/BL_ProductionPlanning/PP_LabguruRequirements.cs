using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_LabguruRequirements
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;

        //Search_Detail_Information
        public DataSet Search_Detail_Information_LabguruDetail
                    (
                       //System.Web.SessionState.HttpSessionState Session,
                       int varLoginUserID,
                       DateTime varFromDate,
                       DateTime varToDate,
                       int varStatus,
                       decimal varDeveloper,
                       string varReleaseNo,
                       int varRequirement,
                       int varModule,
                       int varAssignedBy,
                       int varTestingStatus,
                       string varRemark//**vIvEK**\\
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_Common_LabGuru_Requirments";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Status", varStatus);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Developer", varDeveloper);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReleaseNo", varReleaseNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Requirement", varRequirement);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Module", varModule);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssignedBy", varAssignedBy);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TestingStatus", varTestingStatus);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);//**vIvEK**\\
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
        public DataSet PP_LabguruRequirements_Remark_Search_Detail_Information
       (
           BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
           int varLoginOrganizationUnitID,
           byte varLoginLanguageID,
           int varRequirmentID
       )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_Labguru_Requirment_Remark";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequirmentID", varRequirmentID);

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

        public int PP_LabguruRequirements_Remark_Save_Detail_Information
(
    int varRequirmentID,
    int varCreatedByID,
    DataSet SQL_MyDataSet_Detail_Information
   )
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RemarkID"]) == 0)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_Labguru_Requirment_Remark";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@RequirmentID", varRequirmentID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
            finally
            {
                if (SQL_MyCommand != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }

        //Save
        public int Save_LabguruRequirements_Information
           (
               System.Web.SessionState.HttpSessionState Session,
            int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_Auto_Common_LabGuru_Requirments";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@RequirementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Auto_Common_LabGuru_Requirments";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RequirementTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Requirement", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Requirement"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Module", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Module"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AssignedByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignedBy"]));
                        //**vIvEK**\\
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkStartDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkStartDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"]));
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkDoneDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkDoneDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"]));
                        }

                        //===================================================================================================================================

                        SQL_MyCommand.Parameters.AddWithValue("@ReleaseNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseNo"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@ReleaseDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@ReleaseDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@TestingDoneByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDoneByID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TestingStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingStatusID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TestingRemark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingRemark"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TestingDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TestingDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"]));
                        }
                        //===================================================================================================================================

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TargetDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TargetDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));


                        SQL_MyCommand.Parameters.AddWithValue("@StatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Status"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeveloperID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Developer"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_Auto_Common_LabGuru_Requirments";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@RequirementID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RequirementTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequirementType"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Requirement", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Requirement"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Module", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Module"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AssignedByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssignedBy"]));
                        //============================================================================
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"])); //**vIvEK**\\
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkStartDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkStartDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkStartDate"]));
                        }
                        //================================================================================================================================
                        SQL_MyCommand.Parameters.AddWithValue("@ReleaseNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseNo"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@ReleaseDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@ReleaseDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseDate"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@TestingDoneByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDoneByID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TestingStatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingStatusID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TestingRemark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingRemark"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TestingDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TestingDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TestingDate"]));
                        }

                        //================================================================================================================================
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkDoneDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@WorkDoneDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WorkDoneDate"]));
                        }

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TargetDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@TargetDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetDate"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));

                        SQL_MyCommand.Parameters.AddWithValue("@StatusID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Status"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeveloperID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Developer"]));
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }

        ////Update
        //public int Upadte_CreditCaseDetail_Information
        //   (
        //       System.Web.SessionState.HttpSessionState Session,
        //    int varCreatedByID, int varModifyByID,
        //       DataSet SQL_MyDataSet_Detail_Information
        //   )
        //{
        //    int returnval = 0;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {

        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
        //            {

        //                SQL_MyCommand = new SqlCommand();
        //                SQL_MyCommand.CommandText = "usp_update_HR_TEmployeeAdvance";
        //                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                //SQL_MyCommand.Transaction = SQL_MyTran;

        //                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
        //                //SQL_MyCommand.Parameters.AddWithValue("@EmployeeCode", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"]));
        //                //SQL_MyCommand.Parameters.AddWithValue("@Employee", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Employee"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@IssueDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@AdvanceAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"]));
        //                //SQL_MyCommand.Parameters.AddWithValue("@PaymentTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@AuthorizeByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AuthorizeByID"]));
        //                //SQL_MyCommand.Parameters.AddWithValue("@AuthorizeBy", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AuthorizeBy"]));
        //                //SQL_MyCommand.Parameters.AddWithValue("@AuthorizeBy", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AuthorizeBy"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@Reason", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
        //                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand.Connection.Open();
        //                }

        //                SQL_MyCommand.ExecuteNonQuery();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //    }
        //    return returnval;
        //}


    }
}
