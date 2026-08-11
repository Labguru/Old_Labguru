using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_ProductionPlanning
{
    public class PP_TPickUp
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public DataSet Search_Detail_Information_LabguruDetail
                    (
                int varLoginUserID,
                DateTime varFromdate,
                int varCustomer,
                int varoffice,
                int varArea,
                int varState,
                int varCity,
                int varStation,
                int varEmployeeID,
                int varAgeingID,
                int varStatusID,
                int varPickUpAssign,
                string varSelectedOU,
                bool varAllOUs,
                int vardays
                    )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_TPickup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PickTime", varFromdate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficeID", varoffice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AreaID", varArea);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StateID", varState);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityID", varCity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StationID", varStation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AgeingID", varAgeingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PickUpAssignID", varPickUpAssign);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectedOU", varSelectedOU);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AllOUs", varAllOUs);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Days", vardays);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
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
    short varCreatedByID,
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

        public int PickUp_Delete
             (
             int varPickupID
             )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TPickUp";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@PickUpID", varPickupID);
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
            return returnval;
        }


        public int PickUp_Update
             (
             int varCustomerID,
             int varOfficeID,
             DateTime varPickupDate,
             int varCreateById
             )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Update_PP_TPickUp";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@PickUpID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@PickUpID", varOfficeID);
                SQL_MyCommand.Parameters.AddWithValue("@PickUpID", varPickupDate);
                SQL_MyCommand.Parameters.AddWithValue("@CreateById", varCreateById);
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
            return returnval;
        }

        public int PickUp_Insert
             (
             int varCustomerID,
             int varOfficeID,
             DateTime varPickupDate,
             int varCreatedByID,
             int varOUID
             )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TPickUP_Manual";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeID", varOfficeID);
                SQL_MyCommand.Parameters.AddWithValue("@PickUPDatetime", varPickupDate);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.ExecuteNonQuery();

                //try
                //{
                //    if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                //    {
                //        DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile("Mobile", 17008, 0, "", null, "");
                //        if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                //        {

                //            string responseLine1 = new BL_Common.Form_Common_Method().notification("",
                //                PendingNotification_Mobile.Tables[0].Rows[0]["URL"].ToString(),
                //                PendingNotification_Mobile.Tables[0].Rows[0]["OneSignalAppID"].ToString(),
                //                PendingNotification_Mobile.Tables[0].Rows[0]["RESTAPIKey"].ToString(),
                //                PendingNotification_Mobile.Tables[0].Rows[0]["PlayersID"].ToString(),
                //                PendingNotification_Mobile.Tables[0].Rows[0]["Message"].ToString());
                //        }
                //    }

                //}
                //catch (Exception)
                //{

                //}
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


        public int Save_PickUp_Information
           (
               System.Web.SessionState.HttpSessionState Session,
                int varCreatedByID,
                int varModifyByID,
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUpID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TPickUp";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@PickUpID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUpID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PickUPDoneByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PickUPDone", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDone"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PickUpNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickNo"].ToString() == "" ? "" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickNo"].ToString()));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"] == DBNull.Value)
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@PickUPDoneDatetime", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"]);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@PickUPDoneDatetime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"]));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();

                        //try
                        //{
                        //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        //{
                        //    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Employee"]), 3181, 0, SQL_MyTran, "");
                        //    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                        //    {
                        //        //string responseLine1 = new BL_Common.Form_Common_Method().notification("",
                        //        //       PendingNotification_Mobile.Tables[0].Rows[0]["URL"].ToString(),
                        //        //       PendingNotification_Mobile.Tables[0].Rows[0]["OneSignalAppID"].ToString(),
                        //        //       PendingNotification_Mobile.Tables[0].Rows[0]["RESTAPIKey"].ToString(),
                        //        //       PendingNotification_Mobile.Tables[0].Rows[0]["PlayersID"].ToString(),
                        //        //       PendingNotification_Mobile.Tables[0].Rows[0]["Message"].ToString());

                        //        for (int j = 0; j < PendingNotification_Mobile.Tables[0].Rows.Count; j++)
                        //        {
                        //            try
                        //            {
                        //                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                        //                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["ServerKey"]);
                        //                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["PlayersID"]);
                        //                Message_DTP_new.Page = "";
                        //                Message_DTP_new.Params = "";
                        //                Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Message"]);
                        //                Message_DTP_new.Badge = 0;
                        //                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                        //                Message_DTP_new.OnlyData = false;
                        //                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);

                        //                new BL_Common.Form_Common_Method().SetBadge_OnFirebase(1,"Pickup", Convert.ToString(PendingNotification_Mobile.Tables[j].Rows[i]["Parent"]),
                        //                     Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "PickUpCount", 
                        //                     Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString() == "" ? "0" : PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString()), Message_DTP_new);
                        //            }
                        //            catch (Exception)
                        //            {
                        //            }
                        //        }
                        //    }
                        //}

                        //}
                        //catch (Exception)
                        //{

                        //}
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


        public int Role_Mapping_Update
      (
      int varSourceRoleID,
      int varTargetRoleID      
      )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "Usp_update_Role_Mapping";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@SourceRoleID", varSourceRoleID);
                SQL_MyCommand.Parameters.AddWithValue("@TargetRoleID", varTargetRoleID);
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
            return returnval;
        }


    }
}
