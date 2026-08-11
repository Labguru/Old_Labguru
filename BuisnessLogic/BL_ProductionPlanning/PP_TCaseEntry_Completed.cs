using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_TCaseEntry_Completed
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varGroupCustomerID,
                string varRemark,
                short varCreatedbyID,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                short varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TCaseEntry_CompletedCase";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCaseNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", varJobDeliveryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                //Output Parameter

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntry_CompletedID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CaseEntry_CompletedID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntryReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CaseEntryReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntry_CompletedTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CaseEntry_CompletedTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CaseEntry_CompletedID"].Value);
                varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CaseEntryReferenceID"].Value);
                varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@CaseEntry_CompletedTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCaseEntry_Completed))
                    {
                        returnval = Save_Detail_Information(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session, varGroupCustomerID, varJobDeliveryTransactionNumber, varJobDeliveryTypeID, varLoginOrganizationUnitID);
                    }
                }

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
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

        public int Insert_Bulk
           (short varSoftwareSubComponentID,
               int varLoginOrganizationUnitID,
               int varNumberingsystemDetailID,
               string varTransactionNumber,
               DateTime varTransactionDate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               int varCreatedbyID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               out string varJobDeliveryTransactionNumber,
               out int varJobDeliveryID,
              out int varJobDeliveryReferenceID,
              System.Web.SessionState.HttpSessionState Session,
              out  DataSet dsOut
           )
        {
            dsOut = new DataSet();
            int returnval = 0;
            DataSet dsNew = new DataSet();
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("CaseEntry_CompletedID", typeof(int));
            dtNew.Columns.Add("CaseEntryReferenceID", typeof(int));
            dtNew.Columns.Add("CaseEntry_CompletedTransactionNumber", typeof(string));
            dsNew.Tables.Add(dtNew);
            dsNew.Tables[0].TableName = "Challan";
            //DataTable dt;
            //string[] arr = new string[2];
            //arr[0] = "DeliveryTypeID";
            //arr[1] = "CustomerID";
            //dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);

            try 
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_TCaseEntry_CompletedCase";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    //SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                    SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                    //SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                    //SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                    SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingsystemDetailID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                    SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                    SQL_MyCommand.Parameters.AddWithValue("@ReferenceCaseNumber", varReferenceEntryNumber);
                    SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                    //SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryTypeID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID",0);
                    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                    SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                    SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", true);

                    //Output Parameter

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntry_CompletedID", SqlDbType.Int, 15));
                    SQL_MyCommand.Parameters["@CaseEntry_CompletedID"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntryReferenceID", SqlDbType.Int, 15));
                    SQL_MyCommand.Parameters["@CaseEntryReferenceID"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@CaseEntry_CompletedTransactionNumber", SqlDbType.NVarChar, 20));
                    SQL_MyCommand.Parameters["@CaseEntry_CompletedTransactionNumber"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }
                    SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                    SQL_MyCommand.Transaction = SQL_MyTran;

                     SQL_MyCommand.ExecuteNonQuery();

                    varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CaseEntry_CompletedID"].Value);
                    varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@CaseEntryReferenceID"].Value);
                    varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@CaseEntry_CompletedTransactionNumber"].Value.ToString();

                    if (returnval == 0)
                    {

                        returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID,0, 
                        SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]) + "' and CaseEntryNo ='" + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntryNo"]) + "' "),
                        SQL_MyTran, Session, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(0));
                        DataRow dr = dtNew.NewRow();
                        dr["CaseEntry_CompletedID"] = varJobDeliveryID;
                        dr["CaseEntryReferenceID"] = varJobDeliveryReferenceID;
                        dr["CaseEntry_CompletedTransactionNumber"] = varJobDeliveryTransactionNumber;
                      
                        dtNew.Rows.Add(dr);
                    }

                    if (returnval == 0)
                    {
                        SQL_MyCommand.Transaction.Commit();
                    }
                    else
                    {
                        SQL_MyCommand.Transaction.Rollback();
                    }
                }

                dsOut = dsNew;

            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand.Transaction.Rollback();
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
            (short varSoftwareSubComponentID,
            byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                byte varLoginLanguageID,
                int varJobDeliveryID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
            //byte varJobDeliveryModeID,
                int varGroupCustomerID,
            //decimal varTotalWeight,
            //int varCourierID,
            //string varOutgoingCourierAWBNo,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                short varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
                int varThirdPartyCustomerID,
                int varGroupTCDID,
                decimal varBaseAmount,
                decimal varTCDAmount,
                decimal varDiscountAmount,
                decimal varNetAmount
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TCaseEntry_CompletedCase";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCaseNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", varJobDeliveryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();

                if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCaseEntry_Completed))
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varModifyByID, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session, varGroupCustomerID, varTransactionNumber, varJobDeliveryTypeID, varLoginOrganizationUnitID);
                }
               

                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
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
            return returnVal;
        }

        public int Delete
            (int varJobDeliveryID,
                int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TCaseEntry_Completed";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                //SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                //SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                //SQL_MyCommand.Transaction.Rollback();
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varJobDeliveryTypeID,
                int varCustomerID,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCaseEntry_CompletedCase";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCaseNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryTypeID", varJobDeliveryTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryModeID", varJobDeliveryModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TotalWeight", varTotalWeight);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);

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

        public DataSet Search_Detail_Information
          (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerID,
                bool varIsGroupCustomer,
                bool varShowAll,
                DateTime varFromDate,
                DateTime varTodate,
                byte varJobDeliveryModeID,
                int varCourierID,
                int varDeliveryBoyEmployeeID,
                string varOutgoingCourierAWBNo,
                bool varGetDetail
          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCaseEntry_CompletedCaseDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryDetailID", varJobDeliveryDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Todate", varTodate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeliveryModeID", varJobDeliveryModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", varDeliveryBoyEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutGoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);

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

        public int Save_Detail_Information
           (
               short varSoftwareSubComponentID,
               int varJobDeliveryID,
               int varReferenceID,
               int varCreatedByID,
               int varCustomerJobDeliveryID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
               int varGroupCustomerID,
               string varJobDeliveryTransactionNumber,
               byte varJobDeliveryTypeID,
                int varLoginOrganizationUnitID

           )
        {
            int returnval = 0;
            //Added by Vikash to get session data
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Vikash session code ends here
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntry_CompletedDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TCaseEntry_CompletedDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntry_CompletedDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntry_CompletedDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TCaseEntry_CompletedCaseDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                        //#region SMS / EMail Transaction Code - Vikash
                        ////Added by VIkash to save the details to SMS Transaction 
                        ////Find the message Text then replace the tags
                        ////string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> with <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        ////string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        //#region Code to hit the DB
                        ////string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                        //string varPatient = string.Empty;
                        //BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                        //commonDisplayDTO.SituationID = 3;//Job Entry Information
                        //commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]);
                        //commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        //commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]);
                        //DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);

                        //#endregion

                        //string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        //if (!String.IsNullOrEmpty(SMSMessageTemplate))
                        //{

                        //    //if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        //    {
                        //        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                        //        //varReferenceEntryNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["ReferenceEntryNo"]);
                        //        //varToothStructure = Convert.ToString(dsCommon.Tables[0].Rows[0]["ToothStructure"]);
                        //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                        //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                        //        //if (!String.IsNullOrEmpty(varReferenceEntryNo))
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "Alt Job No " + varReferenceEntryNo);
                        //        //}
                        //        //else
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "");
                        //        //}
                        //        if (SQL_MyDataSet_Detail_Information != null)
                        //        {
                        //            //string prdText = "Product-";
                        //            //string Product = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"].ToString();
                        //            //string SelectedToothNumberSequenceID = varToothStructure;
                        //            //prdText = prdText + Product + "(" + SelectedToothNumberSequenceID + ")";
                        //            //SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>> <<TOOTHSTRUCTURE>>", prdText);
                        //            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]) == 1)//Courier
                        //            {
                        //                string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]) + ")";
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                        //            }
                        //            else
                        //            {
                        //                string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]) + ")";
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                        //            }

                        //        }
                        //        //else
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                        //        //}

                        //        BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                        //        objSMSTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //        objSMSTransactionDTO.CustomerID = varGroupCustomerID;
                        //        objSMSTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                        //        objSMSTransactionDTO.SituationDescription = "Job Delivery";
                        //        objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                        //        objSMSTransactionDTO.SMSTypeID = 1;
                        //        objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                        //        objSMSTransactionDTO.SentStatus = false;
                        //        objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        //        objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        //        objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //        objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                        //        objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                        //        if (varJobDeliveryTypeID == 3)
                        //        {
                        //            objSMSTransactionDTO.IsGroupCustomer = true;
                        //        }

                        //        BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO);
                        //    }
                        //}

                        //#region Email Code - Vikash
                        ////  string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                        //string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        //EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                        //EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

                        //if (SQL_MyDataSet_Detail_Information != null)
                        //{
                        //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]) == 1)//Courier
                        //    {
                        //        string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]) + ")";
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                        //    }
                        //    else
                        //    {
                        //        string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]) + ")";
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                        //    }

                        //}

                        //BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                        //objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                        //objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                        //objEmailTransactionDTO.EmailCC = "";
                        //objEmailTransactionDTO.EmailBcc = "";
                        //objEmailTransactionDTO.Subject = "Job Delivery Email";
                        //objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                        //objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                        //objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        //objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                        //objEmailTransactionDTO.EmailTypeID = 1;
                        //objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        //objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                        //objEmailTransactionDTO.SituationDescription = "Job Delivery";
                        //objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                        //objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                        //objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                        //BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO);
                        //#endregion

                        ////Vikash ends here
                        //#endregion

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntry_CompletedDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TCaseEntry_CompletedCaseDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntry_CompletedDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]).ToString());

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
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

        public int Save_Detail_Information_Bulk
          (
              short varSoftwareSubComponentID,
              int varJobDeliveryID,
              int varReferenceID,
              int varCreatedByID,
              int varCustomerJobDeliveryID,
              DataRow[] SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
              int varGroupCustomerID,
              string varJobDeliveryTransactionNumber,
              byte varJobDeliveryTypeID

          )
        {
            int returnval = 0;
            //Added by Vikash to get session data
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Vikash session code ends here
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Length; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CaseEntry_CompletedDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TCaseEntry_CompletedCaseDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntry_CompletedID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CaseEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CaseEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CaseEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDesignID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                        //#region SMS / EMail Transaction Code - Vikash
                        ////Added by VIkash to save the details to SMS Transaction 
                        ////Find the message Text then replace the tags
                        ////string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> with <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        ////string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        //#region Code to hit the DB
                        ////string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                        //string varPatient = string.Empty;
                        //BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                        //commonDisplayDTO.SituationID = 3;//Job Entry Information
                        //commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CaseEntryID"]);
                        //commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]);
                        //commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CaseEntryReferenceID"]);
                        //DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);

                        //#endregion

                        //string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        //if (!String.IsNullOrEmpty(SMSMessageTemplate))
                        //{

                        //    //if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        //    {
                        //        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                        //        //varReferenceEntryNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["ReferenceEntryNo"]);
                        //        //varToothStructure = Convert.ToString(dsCommon.Tables[0].Rows[0]["ToothStructure"]);
                        //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                        //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                        //        //if (!String.IsNullOrEmpty(varReferenceEntryNo))
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "Alt Job No " + varReferenceEntryNo);
                        //        //}
                        //        //else
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "");
                        //        //}
                        //        if (SQL_MyDataSet_Detail_Information != null)
                        //        {
                        //            //string prdText = "Product-";
                        //            //string Product = SQL_MyDataSet_Detail_Information[i]["Product"].ToString();
                        //            //string SelectedToothNumberSequenceID = varToothStructure;
                        //            //prdText = prdText + Product + "(" + SelectedToothNumberSequenceID + ")";
                        //            //SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>> <<TOOTHSTRUCTURE>>", prdText);
                        //            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]) == 1)//Courier
                        //            {
                        //                string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]) + ")";
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                        //            }
                        //            else
                        //            {
                        //                string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]) + ")";
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                        //                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                        //            }

                        //        }
                        //        //else
                        //        //{
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                        //        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                        //        //}

                        //        BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                        //        objSMSTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //        objSMSTransactionDTO.CustomerID = varGroupCustomerID;
                        //        objSMSTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                        //        objSMSTransactionDTO.SituationDescription = "Job Delivery";
                        //        objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                        //        objSMSTransactionDTO.SMSTypeID = 1;
                        //        objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                        //        objSMSTransactionDTO.SentStatus = false;
                        //        objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        //        objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        //        objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //        objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CaseEntryNo"]);
                        //        objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                        //        if (varJobDeliveryTypeID == 3)
                        //        {
                        //            objSMSTransactionDTO.IsGroupCustomer = true;
                        //        }

                        //        BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO);
                        //    }
                        //}

                        //#region Email Code - Vikash
                        ////  string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                        //string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        //EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                        //EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

                        //if (SQL_MyDataSet_Detail_Information != null)
                        //{
                        //    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]) == 1)//Courier
                        //    {
                        //        string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]) + ")";
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                        //    }
                        //    else
                        //    {
                        //        string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]) + ")";
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                        //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                        //    }

                        //}

                        //BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                        //objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                        //objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                        //objEmailTransactionDTO.EmailCC = "";
                        //objEmailTransactionDTO.EmailBcc = "";
                        //objEmailTransactionDTO.Subject = "Job Delivery Email";
                        //objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                        //objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                        //objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        //objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                        //objEmailTransactionDTO.EmailTypeID = 1;
                        //objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        //objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                        //objEmailTransactionDTO.SituationDescription = "Job Delivery";
                        //objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                        //objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CaseEntryNo"]);
                        //objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                        //BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO);
                        //#endregion


                        //#endregion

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

        //public DataSet Search_Impressions
        //    (short varSoftwareSubComponentID,
        //        byte varOrganizationLanguageID,
        //        byte varLoginLanguageid,
        //        byte varLoginRoleTypeID,
        //        int varLoginOrganizationUnitID,
        //        short varLoginUserid,
        //        int varJobDeliveryDetailID,
        //        int varReferenceID,
        //        int varJobDeliveryID,
        //        int varCustomerJobDeliveryID,
        //        int varCustomerJobDeliveryReferenceID,
        //        int varCustomerID)
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDeliveryDetail_customer";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryDetailID", varJobDeliveryDetailID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varCustomerJobDeliveryReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //        }
        //    }
        //    return returnDataSet;
        //}

        //public int PP_TJobDelivery_Customer_Save_Detail_Information
        //   (
        //       short varSoftwareSubComponentID,
        //       byte varRoleTypeID,
        //       int varOrganizationUnitID,
        //       byte varLoginLanguageID,
        //       int varJobDeliveryID,
        //       int varReferenceID,
        //       short varCreatedByID,
        //       DataSet SQL_MyDataSet_Detail_Information,
        //       DataSet SQL_MyDataSet_Impression_Information,
        //       SqlTransaction SQL_MyTran
        //   )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //        {   //$$$ Check case for delete 
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
        //            {
        //                SQL_MyCommand = new SqlCommand();
        //                SQL_MyCommand.CommandText = "usp_delete_PP_TJobDelivery_Customer";
        //                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand.Transaction = SQL_MyTran;

        //                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //                SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

        //                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                SQL_MyCommand.Connection = SQL_MyTran.Connection;
        //                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand.Connection.Open();
        //                }
        //                SQL_MyCommand.ExecuteNonQuery();
        //            }
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
        //            {
        //                DataRow[] dr = SQL_MyDataSet_Impression_Information.Tables[0].Select("CustomerID=" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
        //                if (dr.Length > 0)
        //                {
        //                    SQL_MyCommand = new SqlCommand();
        //                    SQL_MyCommand.CommandText = "usp_insert_PP_TJobDelivery_Customer";
        //                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                    SQL_MyCommand.Transaction = SQL_MyTran;

        //                    SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varRoleTypeID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@DeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryModeID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@TotalWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalWeight"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

        //                    //output parameter
        //                    SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerJobDeliveryID", SqlDbType.Int, 15));
        //                    SQL_MyCommand.Parameters["@CustomerJobDeliveryID"].Direction = ParameterDirection.Output;

        //                    //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                    SQL_MyCommand.Connection = SQL_MyTran.Connection;
        //                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                    {
        //                        SQL_MyCommand.Connection.Open();
        //                    }
        //                    SQL_MyCommand.ExecuteNonQuery();

        //                    int varCustomerJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerJobDeliveryID"].Value);
        //                    if (returnval == 0)
        //                    {
        //                        returnval = Save_Detail_Information_Impression(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varCreatedByID, varCustomerJobDeliveryID, dr, SQL_MyTran);
        //                    }
        //                }
        //            }

        //            //$$$ Check case for update
        //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
        //            {
        //                DataRow[] dr = SQL_MyDataSet_Impression_Information.Tables[0].Select("CustomerID=" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
        //                if (dr.Length > 0)
        //                {
        //                    SQL_MyCommand = new SqlCommand();
        //                    SQL_MyCommand.CommandText = "usp_update_PP_TJobDelivery_Customer";
        //                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                    SQL_MyCommand.Transaction = SQL_MyTran;

        //                    SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //                    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@DeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryModeID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyID"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@TotalWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalWeight"]));
        //                    SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
        //                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

        //                    //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                    SQL_MyCommand.Connection = SQL_MyTran.Connection;
        //                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                    {
        //                        SQL_MyCommand.Connection.Open();
        //                    }
        //                    SQL_MyCommand.ExecuteNonQuery();

        //                    if (returnval == 0)
        //                    {
        //                        returnval = Save_Detail_Information_Impression(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varCreatedByID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]), dr, SQL_MyTran);
        //                    }
        //                }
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

        //public int Save_Detail_Information_Impression
        // (
        //     short varSoftwareSubComponentID,
        //     int varJobDeliveryID,
        //     int varReferenceID,
        //     short varCreatedByID,
        //     int varCustomerJobDeliveryID,
        //     DataRow[] dr,
        //     SqlTransaction SQL_MyTran
        // )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        for (int i = 0; i < dr.Length; i++)
        //        {   //$$$ Check case for delete 
        //            if ((Convert.ToInt32(dr[i]["JobDeliveryDetailID"]) != 0) && (Convert.ToBoolean(dr[i]["Select"]) == false))
        //            {
        //                SQL_MyCommand = new SqlCommand();
        //                SQL_MyCommand.CommandText = "usp_delete_PP_TJobDeliveryDetail";
        //                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand.Transaction = SQL_MyTran;

        //                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryDetailID", Convert.ToInt32(dr[i]["JobDeliveryDetailID"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


        //                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                SQL_MyCommand.Connection = SQL_MyTran.Connection;
        //                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //                {
        //                    SQL_MyCommand.Connection.Open();
        //                }
        //                SQL_MyCommand.ExecuteNonQuery();

        //            }
        //            if ((Convert.ToInt32(dr[i]["JobDeliveryDetailID"]) == 0) && (Convert.ToBoolean(dr[i]["Select"]) == true))
        //            {
        //                SQL_MyCommand = new SqlCommand();
        //                SQL_MyCommand.CommandText = "usp_insert_PP_TJobDeliveryDetail";
        //                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //                SQL_MyCommand.Transaction = SQL_MyTran;

        //                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
        //                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(dr[i]["JobEntryID"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(dr[i]["JobEntryReferenceID"]));
        //                SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
        //                SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
        //                SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@ProductID", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@CourierID", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", 0);
        //                SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
        //                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
        //                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
        //                //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //                SQL_MyCommand.Connection = SQL_MyTran.Connection;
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

        //public DataSet PP_TJobDeliveryCustomer_Search_Detail_Information
        // (short varSoftwareSubComponentID,
        //    byte varOrganizationLanguageID,
        //    byte varLoginLanguageid,
        //    byte varLoginRoleTypeID,
        //    int varLoginOrganizationUnitID,
        //    short varLoginUserid,
        //    int varCustomerJobDeliveryID,
        //    int varReferenceID,
        //    int varJobDeliveryID)
        //{
        //    DataSet returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDelivery_Customer";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //        }
        //    }
        //    return returnDataSet;
        //}
    }
}
