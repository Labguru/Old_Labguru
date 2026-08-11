using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_TJobDelivery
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
                decimal varNetAmount,
                int varCurrency,
                decimal varExchangeRate,
                int varEmployeeID
            )
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobDelivery";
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
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", varJobDeliveryTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", varThirdPartyCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Currency", varCurrency);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //Output Parameter

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobDeliveryID"].Direction = ParameterDirection.Output;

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

                varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryID"].Value);
                varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Value);
                varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Value.ToString();

                if (returnval == 0)
                {
                    if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery))
                    {
                        returnval = Save_Detail_Information(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session, varGroupCustomerID, varJobDeliveryTransactionNumber, varJobDeliveryTypeID, varLoginOrganizationUnitID);
                    }
                    else
                    {
                        returnval = PP_TJobDelivery_Customer_Save_Detail_Information(varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginLanguageID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, SQL_MyTran);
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

            try
            {
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]) == 0)
                //        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                //        && (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Source"]) == BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS))
                //    {
                //        returnval = new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]), varSoftwareSubComponentID, true);
                //    }
                //}
            }
            catch
            {
            }

            return returnval;
        }

        public bool Check_ChallanExist(int varJobEnryID, int varReferenceID, byte varSituationID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                //SQL_MyCommand.CommandText = "select [dbo].fn_PP_TJobEntry_ProcessStarted (" + varJobEnryID + "," + VarReferenceID + "," + "" + VarProductID + "" + "," + "" + varJobDesignID + ")";
                SQL_MyCommand.CommandText = "select [dbo].fn_PP_TCheck_ChallanOrDispatchExist (" + varJobEnryID + "," + varReferenceID + "," + "''" + "," + varSituationID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (SqlException ex)
            {
                varRetValue = true;
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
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
            int returnval = 0;
            DataSet dsNew = new DataSet();
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("JobDeliveryID", typeof(int));
            dtNew.Columns.Add("ReferenceID", typeof(int));
            dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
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
                bool varRetValue;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRetValue = Check_ChallanExist(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]), 0);

                    if (varRetValue == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDelivery";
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
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", true);
                        SQL_MyCommand.Parameters.AddWithValue("@Currency", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        //Output Parameter

                        SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryID", SqlDbType.Int, 15));
                        SQL_MyCommand.Parameters["@JobDeliveryID"].Direction = ParameterDirection.Output;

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

                        varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryID"].Value);
                        varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Value);
                        varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Value.ToString();

                        if (returnval == 0)
                        {

                            returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                            SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]) + "' and JobEntryNo ='" + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]) + "' "),
                            SQL_MyTran, Session, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryTypeID"]));

                            DataRow dr = dtNew.NewRow();
                            dr["JobDeliveryID"] = varJobDeliveryID;
                            dr["ReferenceID"] = varJobDeliveryReferenceID;
                            dr["JobDeliveryTransactionNumber"] = varJobDeliveryTransactionNumber;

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

            try
            {
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]) == 0)
                //        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                //        && (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Source"]) == BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS))
                //    {
                //        returnval = new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]), varSoftwareSubComponentID, true);
                //    }
                //}
            }
            catch
            {
            }

            return returnval;
        }

        public int ClientService_Insert_Bulk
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
            int returnval = 0;
            DataSet dsNew = new DataSet();
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("JobDeliveryID", typeof(int));
            dtNew.Columns.Add("ReferenceID", typeof(int));
            dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
            dsNew.Tables.Add(dtNew);
            dsNew.Tables[0].TableName = "Challan";
            DataTable dt;
            string[] arr = new string[1];
            arr[0] = "CustomerID";
            dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varJobDeliveryID = 0;
                varJobDeliveryReferenceID = 0;
                varJobDeliveryTransactionNumber = "";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow[] drDist;
                    drDist = SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID ='" + dt.Rows[i]["CustomerID"] + "'");

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_TJobDelivery";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                    SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(drDist[0]["OrganizationUnitID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                    SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", Convert.ToInt32(drDist[0]["NumberingsystemDetailID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                    SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                    SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                    SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                    SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", Convert.ToInt32(drDist[0]["DeliveryTypeID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(drDist[0]["CustomerID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Remark", "");
                    SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                    SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", true);
                    SQL_MyCommand.Parameters.AddWithValue("@Currency", Convert.ToInt32(drDist[0]["CurrencyID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(drDist[0]["ExchangeRate"]));
                    SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(drDist[0]["EmployeeID"])); 

                    //Output Parameter

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@JobDeliveryID", SqlDbType.Int, 15));
                    SQL_MyCommand.Parameters["@JobDeliveryID"].Direction = ParameterDirection.Output;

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

                    varJobDeliveryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryID"].Value);
                    varJobDeliveryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobDeliveryReferenceID"].Value);
                    varJobDeliveryTransactionNumber = SQL_MyCommand.Parameters["@JobDeliveryTransactionNumber"].Value.ToString();

                    if (returnval == 0)
                    {
                        returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobDeliveryID, varJobDeliveryReferenceID, varCreatedbyID, 0,
                        SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(drDist[0]["CustomerID"]) + "'"),
                        SQL_MyTran, Session, Convert.ToInt32(drDist[0]["CustomerID"]), varJobDeliveryTransactionNumber, Convert.ToByte(drDist[0]["DeliveryTypeID"]));

                        DataRow dr = dtNew.NewRow();
                        dr["JobDeliveryID"] = varJobDeliveryID;
                        dr["ReferenceID"] = varJobDeliveryReferenceID;
                        dr["JobDeliveryTransactionNumber"] = varJobDeliveryTransactionNumber;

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
                short varModifyByID,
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
                decimal varNetAmount,
                int varCurrency,
                decimal varExchangeRate,
                int varEmployeeID
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobDelivery";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryTypeID", varJobDeliveryTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", varJobDeliveryModeID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varGroupCustomerID);
                //SQL_MyCommand.Parameters.AddWithValue("@TotalWeight", varTotalWeight);
                //SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                //SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", varOutgoingCourierAWBNo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartyCustomerID", varThirdPartyCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@BaseAmount", varBaseAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAmount", varTCDAmount);
                SQL_MyCommand.Parameters.AddWithValue("@DiscountAmount", varDiscountAmount);
                SQL_MyCommand.Parameters.AddWithValue("@NetAmount", varNetAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Currency", varCurrency);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();

                if (varModuleSSCID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery))
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varJobDeliveryID, varReferenceID, varModifyByID, 0, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session, varGroupCustomerID, varTransactionNumber, varJobDeliveryTypeID, varLoginOrganizationUnitID);
                }
                else
                {
                    returnVal = PP_TJobDelivery_Customer_Save_Detail_Information(varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginLanguageID, varJobDeliveryID, varReferenceID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Impression_Information, SQL_MyTran);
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
                int varReferenceID,
                string varTranactionNumber,
                int varLoginUserID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobDelivery";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTranactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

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
                DateTime varEndDate,
                int varEmployeeID
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDelivery";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobDeliveryDetail";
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
               short varCreatedByID,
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]));

                        SQL_MyCommand.Parameters.AddWithValue("@PackedByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackedByID"]));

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

                        ///**Comment By VIVek Code Not Needed**\\\12.07.2018
                        //#region SMS / EMail Transaction Code - Vikash 
                        ////Added by VIkash to save the details to SMS Transaction 
                        ////Find the message Text then replace the tags
                        ////string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> with <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        ////string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> , is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        //#region Code to hit the DB
                        ////string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                        //DataSet setupForOU = new DataSet();
                        //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varJobDeliveryTransactionNumber, SQL_MyTran);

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
                        //string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                        //int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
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
                        //        objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek//varLoginOrganizationUnitID;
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

                        //        BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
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
                        //objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;// objLogin_Information.LoginOrganizationUnitID;
                        //objEmailTransactionDTO.SituationDescription = "Job Delivery";
                        //objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                        //objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                        //objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                        //BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                        //#endregion

                        ////Vikash ends here
                        //#endregion
                        //**End Here**\\12.07.2018
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MobileNumber"]).ToString());

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OutgoingCourierAWBNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());

                        SQL_MyCommand.Parameters.AddWithValue("@PackedByID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PackedByID"]));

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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDeliveryDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryID", varCustomerJobDeliveryID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerJobDeliveryReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployeeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDesignID"]));

                        SQL_MyCommand.Parameters.AddWithValue("@MobileNumber", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["MobileNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information[i]["JobDeliveryModeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CourierID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["CourierID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@OutgoingCourierAWBNo", Convert.ToString(SQL_MyDataSet_Detail_Information[i]["OutgoingCourierAWBNo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@PackedByID", 0);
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
                        //commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]);
                        //commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]);
                        //commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]);
                        //DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                        //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);

                        //#endregion
                        //DataSet setupForOU = new DataSet();
                        //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varJobDeliveryTransactionNumber, SQL_MyTran);

                        //string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        //string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                        //int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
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
                        //        objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek//objLogin_Information.LoginOrganizationUnitID;
                        //        objSMSTransactionDTO.SituationDescription = "Job Delivery";
                        //        objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                        //        objSMSTransactionDTO.SMSTypeID = 1;
                        //        objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                        //        objSMSTransactionDTO.SentStatus = false;
                        //        objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        //        objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        //        objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //        objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                        //        objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                        //        if (varJobDeliveryTypeID == 3)
                        //        {
                        //            objSMSTransactionDTO.IsGroupCustomer = true;
                        //        }

                        //        BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, SQL_MyTran);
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
                        //objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek// objLogin_Information.LoginOrganizationUnitID;
                        //objEmailTransactionDTO.SituationDescription = "Job Delivery";
                        //objEmailTransactionDTO.TransactionNumber = varJobDeliveryTransactionNumber;
                        //objEmailTransactionDTO.CustomerID = varGroupCustomerID;
                        //objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        //objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                        //objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                        //BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, SQL_MyTran);
                        //#endregion


                        //#endregion

                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch(Exception ex)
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
                int varLoginUserid,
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerJobDeliveryID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDelivery_Customer";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                            SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                            SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobDeliveryDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);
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
                        SQL_MyCommand.Parameters.AddWithValue("@PackedByID", 0);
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
            int varLoginUserid,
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDeliveryID", varJobDeliveryID);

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

        #region Verification of Job Delivery - V!veK
        public int Insert_PP_TDelivery_Verification(string varImpressionNo, int varVerifyById)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TDelivery_Verification";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TransactionNo", varImpressionNo);
                SQL_MyCommand.Parameters.AddWithValue("@VerifyByID", varVerifyById);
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
        #endregion



        public int SA_Insert_Bulk
        (
           int varCreatedbyID,
            int varSoftwareSubComponentID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnval = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "Usp_insert_SA_TJobOut";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        //Output Parameter                        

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
                            SQL_MyCommand.Transaction.Commit();
                        }
                        else
                        {
                            SQL_MyCommand.Transaction.Rollback();
                        }
                    }
                }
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
            return returnval;
        }


        public int InsertImplantCase
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varImplantCaseCode,
                out int varImplantCaseID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnval = 0;
            varImplantCaseID = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PP_MImplantCompany";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ImplantCompanyCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ImplantCompanyCode"].Direction = ParameterDirection.Output;

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ImplantCompanyID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ImplantCompanyID"].Direction = ParameterDirection.Output;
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
                varImplantCaseCode = SQL_MyCommand.Parameters["@ImplantCompanyCode"].Value.ToString();
                varImplantCaseID = Convert.ToInt32(SQL_MyCommand.Parameters["@ImplantCompanyID"].Value);


                if (returnval == 0 && SQL_MyDataSet_Detail_Information != null)
                {
                    Save_Detail_Information_ImplantCase(varImplantCaseID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session);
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
                varImplantCaseCode = "";
            }
            catch
            {
                returnval = -1;
                varImplantCaseCode = "";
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

        public int UpdateImplantCase
            (
                System.Web.SessionState.HttpSessionState Session,
                int varImplantCaseID,
                string varCode,
                string varDescription,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varIsDeactivate
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_PP_MImplantCompany";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                if (returnVal == 0 && SQL_MyDataSet_Detail_Information != null)
                {
                    Save_Detail_Information_ImplantCase(varImplantCaseID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran, Session);
                }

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

        public int DeleteImplantCase
            (int varImplantCaseID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_PP_MImplantCompany";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchImplantCase
            (
                System.Web.SessionState.HttpSessionState Session,
                string varCode,
                string varDescription,
                bool varShowAll,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MImplantCompany";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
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


        public int Save_Detail_Information_ImplantCase
            (
            int varImplantCaseID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran,
            System.Web.SessionState.HttpSessionState Session

            )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //Vikash session code ends here
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImplantCompanyDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_MImplantCompanyDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);
                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImplantCompanyDetailID"]));
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImplantCompanyDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_mImplantCompanydetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;


                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);
                        SQL_MyCommand.Parameters.AddWithValue("@Size", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Size"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Platform", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Platform"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));


                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImplantCompanyDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_MImplantCompanydetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImplantCompanyDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);
                        SQL_MyCommand.Parameters.AddWithValue("@Size", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Size"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Platform", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Platform"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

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

        public DataSet Search_Detail_InformationImplant
(
    int varhdfImplantCaseID
)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MImplantCompanyDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImplantCompanyID", varhdfImplantCaseID);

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


        public bool Check_PP_TJobEntry_ImplantEntry(int varImplantCompanyID,int varImplantCompanyDetailID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].fn_Check_PP_TJobEntry_ImplantEntry (" + varImplantCompanyID + "," + varImplantCompanyDetailID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (SqlException ex)
            {
                varRetValue = true;
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
    }
}
