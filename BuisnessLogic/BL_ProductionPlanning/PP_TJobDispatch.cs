using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using RestSharp;

namespace BL_ProductionPlanning
{
    public class PP_TJobDispatch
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
                //byte varJobDeliveryModeID,
                int varGroupCustomerID,
                //decimal varTotalWeight,
                //int varCourierID,
                //string varOutgoingCourierAWBNo,
                string varRemark,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                short varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                out string varJobDeliveryTransactionNumber,
                out int varJobDeliveryID,
                out int varJobDeliveryReferenceID,
                System.Web.SessionState.HttpSessionState Session,//Session Parameter added by sudhir
                int varThirdPartyCustomerID
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobDispatch";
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
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDispatchTypeID", varJobDeliveryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", varThirdPartyCustomerID);
                //Output Parameter

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDispatchID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobDispatchID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDispatchID"].Value);
                varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Value);
                varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch))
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

        public bool Check_DispatchExist(int varJobEnryID, int varReferenceID, string varType, byte varSituationID, SqlTransaction SQL_MyTran)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                // SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
                SQL_MyCommand.Transaction = SQL_MyTran;
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select [dbo].fn_PP_TJobEntry_ProcessStarted (" + varJobEnryID + "," + VarReferenceID + "," + "" + VarProductID + "" + "," + "" + varJobDesignID + ")";
                SQL_MyCommand.CommandText = "select [dbo].fn_PP_TCheck_ChallanOrDispatchExist (" + varJobEnryID + "," + varReferenceID + "," + "'" + varType + "'" + "," + varSituationID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (SqlException ex)
            {
                varRetValue = true;
                throw ex;
            }
            finally
            {
                //if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                //{
                //    SQL_MyCommand.Connection.Dispose();
                //}
            }
            return varRetValue;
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
              out DataSet dsOut
           )
        {
            dsOut = new DataSet();
            DataTable dtNew = new DataTable();
            DataSet dsNew = new DataSet();
            int returnval = 0;
            dtNew.Columns.Add("JobDispatchID", typeof(int));
            dtNew.Columns.Add("ReferenceID", typeof(int));
            dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
            dsNew.Tables.Add(dtNew);
            dsNew.Tables[0].TableName = "Challan";

            try
            {
                varSoftwareSubComponentID = 3165;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand = new SqlCommand();
                DataTable dt;
                bool varRetValue;
                string[] arr = new string[2];
                arr[0] = "CustomerID";
                arr[1] = "OrganizationUnitID";
                dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dt.Rows[i]["CustomerID"]) + "' and OrganizationUnitID='" + Convert.ToInt32(dt.Rows[i]["OrganizationUnitID"]) + "' and (Select = true or Select = 1 )");
                    if (dr.Length > 0)
                    {
                        if ((Convert.ToInt32(dr[0]["JobDispatchID"]) == 0) && (Convert.ToBoolean(dr[0]["Select"]) == true))
                        {
                            //varRetValue = Check_DispatchExist(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]),
                            //              Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]),
                            //              SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Type"].ToString(),
                            //              1);

                            // if (varRetValue == false)
                            {
                                SQL_MyCommand = new SqlCommand();
                                SQL_MyCommand.CommandText = "usp_insert_PP_TJobDispatch";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(dr[0]["OrganizationUnitID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(dr[0]["NumberingsystemDetailID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                                SQL_MyCommand.Parameters.AddWithValue("@JobDispatchTypeID", Convert.ToInt32(dr[0]["DeliveryTypeID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(dr[0]["CustomerID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", true);

                                //Output Parameter

                                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDispatchID", SqlDbType.Int, 15));
                                SQL_MyCommand.Parameters["@JobDispatchID"].Direction = ParameterDirection.Output;

                                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryReferenceID", SqlDbType.Int, 15));
                                SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Direction = ParameterDirection.Output;

                                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryTransactionNumber", SqlDbType.NVarChar, 20));
                                SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Direction = ParameterDirection.Output;

                                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand.Connection.Open();
                                }
                                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                                SQL_MyCommand.Transaction = SQL_MyTran;

                                SQL_MyCommand.ExecuteNonQuery();
                                varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDispatchID"].Value);
                                varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Value);
                                varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Value.ToString();

                                if (returnval == 0)
                                {

                                    returnval = Save_Detail_Information_Bulk(Convert.ToInt32(dr[0]["OrganizationUnitID"]), varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                                    SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"]) + "' "),
                                    SQL_MyTran, Session, Convert.ToInt32(dr[0]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(dr[0]["DeliveryTypeID"]));
                                    DataRow dr1 = dtNew.NewRow();
                                    dr1["JobDispatchID"] = varJobDeliveryID;
                                    dr1["ReferenceID"] = varJobDeliveryReferenceID;
                                    dr1["JobDeliveryTransactionNumber"] = varJobDeliveryTransactionNumber;
                                    dtNew.Rows.Add(dr1);
                                }

                                if (returnval == 0)
                                {
                                    SQL_MyCommand.Transaction.Commit();
                                }
                                else
                                {
                                    SQL_MyCommand.Transaction.Rollback();
                                }
                                dsOut = dsNew;
                            }
                        }
                        if ((Convert.ToInt32(dr[0]["JobDispatchID"]) != 0) && (Convert.ToBoolean(dr[0]["Select"]) == true))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_PP_TJobDispatch";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                            //SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(dr[0]["OrganizationUnitID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", Convert.ToInt32(dr[0]["JobDeliveryReferenceID"]));
                            //SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                            //SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                            //SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(dr[0]["NumberingsystemDetailID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", Convert.ToInt32(dr[0]["JobDispatchID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(dr[0]["ReferenceID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                            SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                            SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchTypeID", Convert.ToInt32(dr[0]["DeliveryTypeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(dr[0]["CustomerID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", dr[0]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                            SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", true);
                            SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", 0);


                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.ExecuteNonQuery();



                            if (returnval == 0)
                            {

                                returnval = Save_Detail_Information_Bulk(Convert.ToInt32(dr[0]["OrganizationUnitID"]), varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                                SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"]) + "' "),
                                SQL_MyTran, Session, Convert.ToInt32(dr[0]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(dr[0]["DeliveryTypeID"]));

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
                        if ((Convert.ToInt32(dr[0]["JobDispatchID"]) != 0) && (Convert.ToBoolean(dr[0]["Select"]) == false))
                        {

                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchDetailID", Convert.ToInt32(dr[0]["JobDispatchDetailID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", Convert.ToInt32(dr[0]["JobDispatchID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(dr[0]["ReferenceID"]));


                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                            SQL_MyCommand.Transaction = SQL_MyTran;


                            if (returnval == 0)
                            {

                                returnval = Save_Detail_Information_Bulk(Convert.ToInt32(dr[0]["OrganizationUnitID"]), varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                                SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"] + "'")),
                                SQL_MyTran, Session, Convert.ToInt32(dr[0]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(dr[0]["DeliveryTypeID"]));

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
                    }
                }

                //  dsOut = dsNew;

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
                if (SQL_MyCommand.Connection != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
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
                int varGroupCustomerID,
                string varRemark,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                short varModuleSSCID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Impression_Information,
                System.Web.SessionState.HttpSessionState Session,//Session Parameter added by sudhir
                int varThirdPartyCustomerID
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobDispatch";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDispatchTypeID", varJobDeliveryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", varThirdPartyCustomerID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch))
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
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobDispatch";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDispatch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchTypeID", varJobDeliveryTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDispatchDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchDetailID", varJobDeliveryDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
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
               System.Web.SessionState.HttpSessionState Session,//Session Parameter added by sudhir
               int varGroupCustomerID,
               string varJobDeliveryTransactionNumber,
               byte varJobDeliveryTypeID,
                int varLoginOrganizationUnitID

           )
        {
            int returnval = 0;
            //Added by sudhir to get session data
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //sudhir session code ends here
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDispatchDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDispatchDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDispatchDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Type", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Type"].ToString());
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                        //try
                        //{

                        //    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                        //    {
                        //        // FCMt API call
                        //        var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/FCM_Notification");

                        //        client.Timeout = -1;
                        //        var request = new RestRequest(Method.POST);
                        //        request.AlwaysMultipartFormData = true;
                        //        request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"].ToString() + "\"}");

                        //        IRestResponse response = client.Execute(request);
                        //        Console.WriteLine(response.Content);
                        //    }

                        //}
                        //catch (Exception)
                        //{


                        //}

                        //Start Send Notification
                        //try
                        //{
                        //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        //{
                        //    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]), 3158, 0, "",SQL_MyTran, "");
                        //    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                        //    {
                        //string responseLine1 = new BL_Common.Form_Common_Method().notification("",
                        //      PendingNotification_Mobile.Tables[0].Rows[0]["URL"].ToString(),
                        //      PendingNotification_Mobile.Tables[0].Rows[0]["OneSignalAppID"].ToString(),
                        //      PendingNotification_Mobile.Tables[0].Rows[0]["RESTAPIKey"].ToString(),
                        //      PendingNotification_Mobile.Tables[0].Rows[0]["PlayersID"].ToString(),
                        //      PendingNotification_Mobile.Tables[0].Rows[0]["Message"].ToString());

                        //for (int j = 0; j < PendingNotification_Mobile.Tables[0].Rows.Count; j++)
                        //{
                        //    try
                        //    {
                        //        BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                        //        Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["ServerKey"]);
                        //        Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["PlayersID"]);
                        //        Message_DTP_new.Page = "CaseStatusPage";
                        //        Message_DTP_new.Params = "";
                        //        Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Message"]);
                        //        Message_DTP_new.Badge = 0;
                        //        Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                        //        Message_DTP_new.OnlyData = false;
                        //        Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);

                        //        new BL_Common.Form_Common_Method().SetBadge_OnFirebase(1,"Case", Convert.ToString(PendingNotification_Mobile.Tables[j].Rows[i]["Parent"]),
                        //             Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CaseSearchCount", Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString() == "" ? "0" : PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString()), Message_DTP_new);
                        //    }
                        //    catch (Exception)
                        //    {
                        //    }
                        //}
                        //        }
                        //    }

                        //}
                        //catch
                        //{
                        //    //throw;
                        //}
                        //End Send Notification
                        #region Job Dispatch

                        {
                            //#region SMS / EMail Transaction Code - sudhir
                            //Added by sudhir to save the details to SMS Transaction 
                            //Find the message Text then replace the tags
                            //string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> with <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                            //string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                            //#region Code to hit the DB
                            //string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                            string varPatient = string.Empty;
                            BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                            commonDisplayDTO.SituationID = 5;//Job Entry Information
                            commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]);
                            commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                            commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]);
                            DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                            if (dsCommon.Tables[0].Rows.Count > 0)
                            {
                                varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                string varAmount = Convert.ToString(dsCommon.Tables[0].Rows[0]["Amount"]);
                                string varLinkURL = Convert.ToString(dsCommon.Tables[0].Rows[0]["LinkURL"]);
                                string varCC_PhoneNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["CC_PhoneNo"]);
                                string varOUName = Convert.ToString(dsCommon.Tables[0].Rows[0]["OUName"]);

                                //#endregion

                                string SMSMessageTemplate = "";
                                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Type"].ToString() == "Job Delivered")
                                {


                                    //SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                                    SMSMessageTemplate = new BL_Common.Form_Common_Method().Get_Auto_SMS_EventSmsMessageText(varSoftwareSubComponentID, objLogin_Information.LoginOrganizationUnitID, SQL_MyTran);
                                }
                                else if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Type"].ToString() == "Job Out")
                                {
                                    SMSMessageTemplate = Convert.ToString(dsCommon.Tables[1].Rows[0]["SMSMessage"]);
                                }

                                if (!String.IsNullOrEmpty(SMSMessageTemplate))
                                {

                                    //if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                                    {
                                        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                        //varReferenceEntryNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["ReferenceEntryNo"]);
                                        //varToothStructure = Convert.ToString(dsCommon.Tables[0].Rows[0]["ToothStructure"]);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<AMOUNT>>", varAmount);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<LINK>>", varLinkURL);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<CREDIT_CONTROL>>", varCC_PhoneNo);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<OU_NAME>>", varOUName);

                                        SMSMessageTemplate = SMSMessageTemplate.Replace("(AAA)", "Doctor");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("(BBB)", varPatient);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("(CCC)", varOUName);
                                        //if (!String.IsNullOrEmpty(varReferenceEntryNo))
                                        //{
                                        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "Alt Job No " + varReferenceEntryNo);
                                        //}
                                        //else
                                        //{
                                        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "");
                                        //}
                                        if (SQL_MyDataSet_Detail_Information != null)
                                        {
                                            //string prdText = "Product-";
                                            //string Product = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"].ToString();
                                            //string SelectedToothNumberSequenceID = varToothStructure;
                                            //prdText = prdText + Product + "(" + SelectedToothNumberSequenceID + ")";
                                            //SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>> <<TOOTHSTRUCTURE>>", prdText);
                                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]) == 1)//Courier
                                            {
                                                string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]) + ")";
                                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                            }
                                            else
                                            {
                                                string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]) + ")";
                                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                            }

                                        }
                                        //else
                                        //{
                                        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                                        //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                                        //}

                                        BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                                        objSMSTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                                        objSMSTransactionDTO.CustomerID = varGroupCustomerID;
                                        objSMSTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                                        objSMSTransactionDTO.SituationDescription = "Job Dispatch";
                                        objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                                        objSMSTransactionDTO.SMSTypeID = 1;
                                        objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                                        objSMSTransactionDTO.SentStatus = false;
                                        objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                        objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                        objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                        objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                                        objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                                        if (varJobDeliveryTypeID == 3)
                                        {
                                            objSMSTransactionDTO.IsGroupCustomer = true;
                                        }

                                        BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                                    }
                                }

                                //    #region Email Code - sudhir
                                //    //  string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                                //    string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

                                //    if (SQL_MyDataSet_Detail_Information != null)
                                //    {
                                //        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]) == 1)//Courier
                                //        {
                                //            string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]) + ")";
                                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                //        }
                                //        else
                                //        {
                                //            string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]) + ")";
                                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                //        }

                                //    }

                                //    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                                //    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                                //    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                                //    objEmailTransactionDTO.EmailCC = "";
                                //    objEmailTransactionDTO.EmailBcc = "";
                                //    objEmailTransactionDTO.Subject = "Job Dispatch Email";
                                //    objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                                //    objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                                //    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                //    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                                //    objEmailTransactionDTO.EmailTypeID = 1;
                                //    objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                //    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                                //    objEmailTransactionDTO.SituationDescription = "Job Dispatch";
                                //    objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                                //    objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                                //    objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                //    objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                                //    objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                                //    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO);
                                //    #endregion
                            }
                        }
                        #endregion Job Dispatch
                        ////sudhir ends here
                        //#endregion
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDispatchDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDispatchDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));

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
            int varOrganizationUnitID,
              short varSoftwareSubComponentID,
              int varJobDeliveryID,
              int varReferenceID,
              int varCreatedByID,
              int varCustomerJobDeliveryID,
              DataRow[] SQL_MyDataSet_Detail_Information,
              SqlTransaction SQL_MyTran,
              System.Web.SessionState.HttpSessionState Session,//Session Parameter added by sudhir
              int varGroupCustomerID,
              string varJobDeliveryTransactionNumber,
              byte varJobDeliveryTypeID

          )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Length; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Select"]) == true))
                    {
                        bool varRetValue = false;

                        varRetValue = Check_DispatchExist(Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]),
                                      Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]),
                                      SQL_MyDataSet_Detail_Information[i]["Type"].ToString(),
                                      1, SQL_MyTran);

                        if (varRetValue == false)
                        {


                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_PP_TJobDispatchDetail";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                            SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployeeID"]));


                            SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]));
                            SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CourierID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]));

                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information[i]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                            SQL_MyCommand.Parameters.AddWithValue("@Type", SQL_MyDataSet_Detail_Information[i]["Type"].ToString());
                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();

                            


                            //Start Send Notification
                            //try
                            //{
                            //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                            //{
                            //    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]), 3158, 0, SQL_MyTran, "");
                            //    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                            //    {

                            //        //string responseLine1 = new BL_Common.Form_Common_Method().notification("",
                            //        //    PendingNotification_Mobile.Tables[0].Rows[0]["URL"].ToString(),
                            //        //    PendingNotification_Mobile.Tables[0].Rows[0]["OneSignalAppID"].ToString(),
                            //        //    PendingNotification_Mobile.Tables[0].Rows[0]["RESTAPIKey"].ToString(),
                            //        //    PendingNotification_Mobile.Tables[0].Rows[0]["PlayersID"].ToString(),
                            //        //    PendingNotification_Mobile.Tables[0].Rows[0]["Message"].ToString());

                            //        for (int j = 0; j < PendingNotification_Mobile.Tables[0].Rows.Count; j++)
                            //        {
                            //            try
                            //            {
                            //                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                            //                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["ServerKey"]);
                            //                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["PlayersID"]);
                            //                Message_DTP_new.Page = "CaseStatus";
                            //                Message_DTP_new.Params = "";
                            //                Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Message"]);
                            //                Message_DTP_new.Badge = 0;
                            //                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                            //                Message_DTP_new.OnlyData = false;
                            //                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);

                            //                new BL_Common.Form_Common_Method().SetBadge_OnFirebase(1,"Case", Convert.ToString(PendingNotification_Mobile.Tables[j].Rows[i]["Parent"]),
                            //                     Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CaseSearchCount", Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString() == "" ? "0" : PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString()), Message_DTP_new);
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
                            //    //throw;
                            //}
                            //End Send Notification

                            //#region SMS / EMail Transaction Code - sudhir
                            ////Added by sudhir to save the details to SMS Transaction 
                            ////Find the message Text then replace the tags
                            ////string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> with <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                            ////string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                            //#region Code to hit the DB
                            ////string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                            ///
                            #region Job Dispatch

                            {
                                string varPatient = string.Empty;
                                BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                                commonDisplayDTO.SituationID = 5;//Job Entry Information
                                commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]);
                                commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]);
                                commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]);
                                DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);

                                if (dsCommon.Tables[0].Rows.Count > 0)
                                {

                                    varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                    string varAmount = Convert.ToString(dsCommon.Tables[0].Rows[0]["Amount"]);
                                    string varLinkURL = Convert.ToString(dsCommon.Tables[0].Rows[0]["LinkURL"]);
                                    string varCC_PhoneNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["CC_PhoneNo"]);
                                    string varOUName = Convert.ToString(dsCommon.Tables[0].Rows[0]["OUName"]);

                                    string varCustomer = Convert.ToString(dsCommon.Tables[0].Rows[0]["Customer"]);

                                    //#endregion
                                    string SMSMessageTemplate = "";

                                    if (SQL_MyDataSet_Detail_Information[i]["Type"].ToString() == "Job Delivered")
                                    {
                                        // SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText((int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, SQL_MyTran);
                                        SMSMessageTemplate = new BL_Common.Form_Common_Method().Get_Auto_SMS_EventSmsMessageText((int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, varOrganizationUnitID, SQL_MyTran);

                                    }
                                    else if (SQL_MyDataSet_Detail_Information[i]["Type"].ToString() == "Job Out")
                                    {
                                        SMSMessageTemplate = Convert.ToString(dsCommon.Tables[1].Rows[0]["SMSMessage"]);
                                    }

                                    if (!String.IsNullOrEmpty(SMSMessageTemplate))
                                    {

                                        //if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                                        {
                                            //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                            //varReferenceEntryNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["ReferenceEntryNo"]);
                                            //varToothStructure = Convert.ToString(dsCommon.Tables[0].Rows[0]["ToothStructure"]);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<AMOUNT>>", varAmount);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<LINK>>", varLinkURL);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<CREDIT_CONTROL>>", varCC_PhoneNo);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("<<OU_NAME>>", varOUName);

                                            SMSMessageTemplate = SMSMessageTemplate.Replace("(AAA)", "Doctor");
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("(BBB)", varPatient);
                                            SMSMessageTemplate = SMSMessageTemplate.Replace("(CCC)", varOUName);

                                            //if (!String.IsNullOrEmpty(varReferenceEntryNo))
                                            //{
                                            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "Alt Job No " + varReferenceEntryNo);
                                            //}
                                            //else
                                            //{
                                            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<ALTJOB_NO>>", "");
                                            //}
                                            if (SQL_MyDataSet_Detail_Information != null)
                                            {
                                                //string prdText = "Product-";
                                                //string Product = SQL_MyDataSet_Detail_Information[i]["Product"].ToString();
                                                //string SelectedToothNumberSequenceID = varToothStructure;
                                                //prdText = prdText + Product + "(" + SelectedToothNumberSequenceID + ")";
                                                //SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>> <<TOOTHSTRUCTURE>>", prdText);
                                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]) == 1)//Courier
                                                {
                                                    string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]) + ")";
                                                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                                }
                                                else
                                                {
                                                    string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]) + ")";
                                                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                                                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                                }

                                            }
                                            //else
                                            //{
                                            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                                            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                                            //}

                                            BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                                            objSMSTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                                            objSMSTransactionDTO.CustomerID = varGroupCustomerID;
                                            objSMSTransactionDTO.OrganisationUnitID = varOrganizationUnitID;
                                            objSMSTransactionDTO.SituationDescription = "Job Dispatch";
                                            objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                                            objSMSTransactionDTO.SMSTypeID = 1;
                                            objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                                            objSMSTransactionDTO.SentStatus = false;
                                            objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                            objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                            objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                            objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                                            objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                                            if (varJobDeliveryTypeID == 3)
                                            {
                                                objSMSTransactionDTO.IsGroupCustomer = true;
                                            }

                                            BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                                        }
                                    }

                                    //    #region Email Code - sudhir
                                    //    //  string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                                    //    string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                    //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

                                    //    if (SQL_MyDataSet_Detail_Information != null)
                                    //    {
                                    //        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]) == 1)//Courier
                                    //        {
                                    //            string CourierInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["CourierCode"]) + "- (Tracking No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]) + ")";
                                    //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                    //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                    //        }
                                    //        else
                                    //        {
                                    //            string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]) + "- (Mobile No: " + Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]) + ")";
                                    //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person");
                                    //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                    //        }

                                    //    }

                                    //    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                                    //    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                                    //    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                                    //    objEmailTransactionDTO.EmailCC = "";
                                    //    objEmailTransactionDTO.EmailBcc = "";
                                    //    objEmailTransactionDTO.Subject = "Job Dispatch Email";
                                    //    objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                                    //    objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                                    //    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                    //    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                                    //    objEmailTransactionDTO.EmailTypeID = 1;
                                    //    objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                    //    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                                    //    objEmailTransactionDTO.SituationDescription = "Job Dispatch";
                                    //    objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                                    //    objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                                    //    objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                    //    objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                                    //    objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                                    //    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO);

                                }
                            }
                            #endregion
                            //#endregion
                        }
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Select"]) == true))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        //SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ReferenceID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                        //SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployeeID"]));


                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]));

                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information[i]["Remark"].ToString());
                        //SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Select"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDispatchID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ReferenceID"]));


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
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }

        public DataSet Search_Impressions
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varJobDeliveryDetailID,
                int varReferenceID,
                int varJobDeliveryID,
                int varCustomerJobDeliveryID,
                int varCustomerJobDeliveryReferenceID,
                int varCustomerID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDeliveryDetail_customer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryDetailID", varJobDeliveryDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varCustomerJobDeliveryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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

        public int PP_TJobDelivery_Customer_Save_Detail_Information
           (
               short varSoftwareSubComponentID,
               byte varRoleTypeID,
               int varOrganizationUnitID,
               byte varLoginLanguageID,
               int varJobDeliveryID,
               int varReferenceID,
               short varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_Impression_Information,
               SqlTransaction SQL_MyTran
           )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDelivery_Customer";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        DataRow[] dr = SQL_MyDataSet_Impression_Information.Tables[0].Select("CustomerID=" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        if (dr.Length > 0)
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_insert_PP_TJobDelivery_Customer";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varRoleTypeID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@DeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryModeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@TotalWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalWeight"]));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                            //output parameter
                            SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerJobDeliveryID", SqlDbType.Int, 15));
                            SQL_MyCommand.Parameters["@CustomerJobDeliveryID"].Direction = ParameterDirection.Output;

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();

                            int varCustomerJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerJobDeliveryID"].Value);
                            if (returnval == 0)
                            {
                                returnval = Save_Detail_Information_Impression(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varCreatedByID, varCustomerJobDeliveryID, dr, SQL_MyTran);
                            }
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        DataRow[] dr = SQL_MyDataSet_Impression_Information.Tables[0].Select("CustomerID=" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        if (dr.Length > 0)
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_PP_TJobDelivery_Customer";
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@DeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryModeID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@TotalWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalWeight"]));
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }
                            SQL_MyCommand.ExecuteNonQuery();

                            if (returnval == 0)
                            {
                                returnval = Save_Detail_Information_Impression(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varCreatedByID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]), dr, SQL_MyTran);
                            }
                        }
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

        public int Save_Detail_Information_Impression
         (
             short varSoftwareSubComponentID,
             int varJobDeliveryID,
             int varReferenceID,
             short varCreatedByID,
             int varCustomerJobDeliveryID,
             DataRow[] dr,
             SqlTransaction SQL_MyTran
         )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(dr[i]["JobDeliveryDetailID"]) != 0) && (Convert.ToBoolean(dr[i]["Select"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryDetailID", Convert.ToInt32(dr[i]["JobDeliveryDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(dr[i]["JobDeliveryDetailID"]) == 0) && (Convert.ToBoolean(dr[i]["Select"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDispatchDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(dr[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(dr[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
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

        public DataSet PP_TJobDeliveryCustomer_Search_Detail_Information
         (short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
            byte varLoginLanguageid,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            short varLoginUserid,
            int varCustomerJobDeliveryID,
            int varReferenceID,
            int varJobDeliveryID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDelivery_Customer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);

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

        public DataSet Search_Detail
         ()
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDelivery_Customer";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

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

    }
}
