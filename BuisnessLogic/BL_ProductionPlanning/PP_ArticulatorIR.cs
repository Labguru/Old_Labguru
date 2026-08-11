using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_Articulator
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;


        public DataSet PP_ArticulatorIR_Search_Detail_Information
            (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
             int varLoginOrganizationUnitID,
             int varLoginCompanyID,
             int varSituationID,
             string varTransactionNo,
             DateTime varFromDate,
             DateTime varToDate,
            out string CaseNotAvailable
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                CaseNotAvailable = "";
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_Quicksearch_MM_TitemConsumptionDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarCodeNo", varTransactionNo);

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CaseNotAvailable", SqlDbType.NVarChar, 100));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CaseNotAvailable"].Direction = ParameterDirection.Output;
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.Fill(returnDataSet);


                CaseNotAvailable = SQL_MyDataAdapter.SelectCommand.Parameters["@CaseNotAvailable"].Value.ToString();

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }


        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_ArticulatorIR_Search_Detail_Information(
        //     BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
        //     int varLoginOrganizationUnitID,
        //     int varLoginCompanyID,
        //     int varSituationID,
        //     string varTransactionNo,
        //     DateTime varFromDate,
        //     DateTime varToDate,
        //     out string returnDataSet1
        //     )
        //{
        //    DataSet returnDataSet = new DataSet();
        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_Quicksearch_MM_TitemConsumptionDetail";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarCodeNo", varTransactionNo);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //        if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        else
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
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
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //}


        public int Insert_Bulk
           (short varSoftwareSubComponentID,
               int varLoginOrganizationUnitID,
               int varNumberingsystemDetailID,
               string varTransactionNumber,
               DateTime varTransactionDate,
               string varReferenceEntryNumber,
               DateTime varEntryDate,
               short varCreatedbyID,
               short varModifyByID,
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
           
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";
                SQL_MyCommand = new SqlCommand();
                DataTable dt;
                string[] arr = new string[2];
                arr[0] = "CustomerID";
                arr[1] = "OrganizationUnitID";
                dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dt.Rows[i]["CustomerID"]) + "' and OrganizationUnitID='" + Convert.ToInt32(dt.Rows[i]["OrganizationUnitID"]) + "' and Select = true");

                    if ((Convert.ToInt32(dr[0]["JobDispatchID"]) == 0) && (Convert.ToBoolean(dr[0]["Select"]) == true))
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

                            returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                            SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"])+"' "), 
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

                            returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                            SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"])+"' "),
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

                            returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                            SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dr[0]["CustomerID"]) + "' and OrganizationUnitID = '" + Convert.ToInt32(dr[0]["OrganizationUnitID"]+"'")),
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

        //public int Update
        //    (short varSoftwareSubComponentID,
        //    byte varLoginRoleTypeID,
        //        int varLoginOrganizationUnitID,
        //        byte varLoginLanguageID,

        //    int varJobDeliveryID,
        //        int varReferenceID,
        //        string varTransactionNumber,
        //        DateTime varTransactionDate,
        //        string varReferenceEntryNumber,
        //        DateTime varEntryDate,
        //        byte varJobDeliveryTypeID,
        //        int varGroupCustomerID,            
        //        string varRemark,
        //        short varModifyByID,
        //        bool varAutomaticNumberingSystem,
        //        short varModuleSSCID,
        //        DataSet SQL_MyDataSet_Detail_Information,
        //        DataSet SQL_MyDataSet_Impression_Information,
        //        System.Web.SessionState.HttpSessionState Session,//Session Parameter added by sudhir
        //        int varThirdPartyCustomerID
        //    )
        //{
        //    int returnVal = 0;

        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandText = "usp_update_PP_TJobDispatch";
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchID", varJobDeliveryID);
        //        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
        //        SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
        //        SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
        //        SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
        //        SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
        //        SQL_MyCommand.Parameters.AddWithValue("@JobDispatchTypeID", varJobDeliveryTypeID);
        //        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
        //        SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
        //        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
        //        SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", varThirdPartyCustomerID);

        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }
        //        SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
        //        SQL_MyCommand.Transaction = SQL_MyTran;

        //        SQL_MyCommand.ExecuteNonQuery();

        //        if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch))
        //        {
        //            returnVal = Save_Detail_Information(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varModifyByID, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session, varGroupCustomerID, varTransactionNumber, varJobDeliveryTypeID, varLoginOrganizationUnitID);
        //        }
         
        //        if (returnVal == 0)
        //        {
        //            SQL_MyCommand.Transaction.Commit();
        //        }
        //        else
        //        {
        //            SQL_MyCommand.Transaction.Rollback();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnVal = ex.Number;
        //        SQL_MyCommand.Transaction.Rollback();
        //    }
        //    catch
        //    {
        //        returnVal = -1;
        //        SQL_MyCommand.Transaction.Rollback();
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Dispose();
        //        }
        //    }
        //    return returnVal;
        //}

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
                short varLoginUserid,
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public DataSet Search_Detail_Information
          (
                string varBarCode,
                int varEmployeeID,
                int varTypeId,
                DateTime Date
          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TArticulatorIR";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BarCodeNo", varBarCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Date", Date);
                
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
               int varCreatedbyID,
               int varModifyByID,
               int varLoginLanguageID,
               DataSet SQL_MyDataSet_Detail_Information,
               //SqlTransaction SQL_MyTran,
               System.Web.SessionState.HttpSessionState Session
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IRID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TArticulatorIR";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@IRID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IRID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IRID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TArticulatorIR";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BarCodeNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarCodeNo"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FinalPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FinalPrice"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                       
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                     }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IRID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TArticulatorIR";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@IRID ", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IRID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@BarCodeNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarCodeNo"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Date", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FinalPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FinalPrice"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public int Save_Detail_Information_Bulk
          (
              short varSoftwareSubComponentID,
              int varJobDeliveryID,
              int varReferenceID,
              short varCreatedByID,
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
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", 0);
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
            catch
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
