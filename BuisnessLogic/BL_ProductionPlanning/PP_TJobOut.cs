using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TJobOut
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
            byte varIssuingReceivingModeID,
            int varCourierID,
            string varOutgoingTrackingNo,
            string varCourier,
            string varRemark,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varJobOutTransactionNumber,
            out int varJobOutID,
            out int varJobOutReferenceID,
            System.Web.SessionState.HttpSessionState Session//Session Parameter added by Vikash

        )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobOut";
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
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@OutgoingTrackingNo", varOutgoingTrackingNo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@JobOutTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobOutID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JobOutReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varJobOutTransactionNumber = SQL_MyCommand.Parameters["@JobOutTransactionNumber"].Value.ToString();
                varJobOutID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobOutID"].Value);
                varJobOutReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobOutReferenceID"].Value);
                //SQL_MyCommand.Transaction.Commit();

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varJobOutID, varJobOutReferenceID, varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, varIssuingReceivingModeID, varCourier, varOutgoingTrackingNo, varLoginOrganizationUnitID, Session, varJobOutTransactionNumber);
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
                varJobOutTransactionNumber = "";
                varJobOutID = 0;
                varJobOutReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobOutTransactionNumber = "";
                varJobOutID = 0;
                varJobOutReferenceID = 0;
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
            (
                short varSoftwareSubComponentID,
                int varJobOutID,
                int varReferenceID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varRemark,
                int varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                System.Web.SessionState.HttpSessionState Session//Session Parameter added by Vikash
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobOut";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@OutgoingTrackingNo", varOutgoingTrackingNo);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //SQL_MyCommand.Transaction.Commit();

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varJobOutID, varReferenceID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran, 0, "", "", 0, Session, varTransactionNumber);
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
            (int varJobOutID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobOut";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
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
                int varJobOutID,
                int varReferenceID,
                int varNumberingsystemDetailID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                byte varIssuingReceivingModeID,
                int varCourierID,
                string varOutgoingTrackingNo,
                string varRemark,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                int varcustomer

            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobOut";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OutgoingTrackingNo", varOutgoingTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varcustomer);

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
          (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varJobOutDetailID,
                int varReferenceID,
                int varJobOutID,
                bool varGetDetail,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varCustomerID,
                int varCustomerAreaID,
                DateTime varFromDueDate,
                DateTime varToDueDate)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobOutdetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobOutDetailID", varJobOutDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDueDate", varFromDueDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDueDate", varToDueDate);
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
               int varJobOutID,
               int varReferenceID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               byte varIssuingReceivingModeID,
               string varCourier,
               string varOutgoingTrackingNo,
               int varLoginOrganizationUnitID,
               System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
               string varJobOutTransactionNumber
           )
        {
            int returnval = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobOutDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TJobOutDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobOutDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobOutDetailID"]));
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobOutDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobOutDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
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
                        #region SMS / Email Transaction Code - Vikash
                        //Added by VIkash to save the details to SMS Transaction 
                        //Find the message Text then replace the tags
                        //string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> <<STAGE_TAG>> with <<DELIVERY_MODE>><<DELIVERY_DESC>>.Thanks";
                        //Added by Vikash to get session data
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        //Vikash session code ends here
                        //string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> <<STAGE_TAG>>, is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        #region Code to hit the DB
                        string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, varPatient = string.Empty, varStage = string.Empty;
                        BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                        commonDisplayDTO.SituationID = 4;//Job Entry Information
                        commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]);
                        commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]);
                        commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]);
                        DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                        if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        {
                            varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                            varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);
                        }

                        #endregion
                        string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);

                        DataSet setupForOU = new DataSet();
                        setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varJobOutTransactionNumber, SQL_MyTran);
                        string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                        int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
                        if (!String.IsNullOrEmpty(SMSMessageTemplate))
                        {

                            if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                            {
                                //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                //varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);

                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<STAGE_TAG>>", "Stage-" + varStage);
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
                                    if (varIssuingReceivingModeID == 1)//Courier
                                    {
                                        string CourierInfo = varCourier + "- (Tracking No: " + varOutgoingTrackingNo + ")";
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                    }
                                    else
                                    {
                                        string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person ");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                    }
                                }
                                //else
                                //{
                                //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                                //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                                //}

                                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                                objSMSTransactionDTO.TransactionNumber = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                                objSMSTransactionDTO.CustomerID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["ReferenceCustomerID"]);
                                objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//varLoginOrganizationUnitID;
                                objSMSTransactionDTO.SituationDescription = "Job Out";
                                objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                                objSMSTransactionDTO.SMSTypeID = 1;
                                objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                                objSMSTransactionDTO.SentStatus = false;
                                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                                objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO,null);
                            }
                        }

                        #region Email Code - Vikash
                        //string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> <<STAGE_TAG>>, is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                        string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        {
                            //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                            //varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);

                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<STAGE_TAG>>", "Stage-" + varStage);

                            if (SQL_MyDataSet_Detail_Information != null)
                            {
                                if (varIssuingReceivingModeID == 1)//Courier
                                {
                                    string CourierInfo = varCourier + "- (Tracking No: " + varOutgoingTrackingNo + ")";
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                }
                                else
                                {
                                    string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployee"]);
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person ");
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                }
                            }

                            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                            objEmailTransactionDTO.EmailCC = "";
                            objEmailTransactionDTO.EmailBcc = "";
                            objEmailTransactionDTO.Subject = "Job Out Email";
                            objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                            objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                            objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                            objEmailTransactionDTO.EmailTypeID = 1;
                            objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                            objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;
                            objEmailTransactionDTO.SituationDescription = "Job Out";
                            objEmailTransactionDTO.TransactionNumber = varJobOutTransactionNumber;
                            objEmailTransactionDTO.CustomerID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["ReferenceCustomerID"]);
                            objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                            objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryNo"]);
                            objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO,null);
                        }
                        #endregion
                        //Vikash ends here
                        #endregion
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobOutDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TJobOutDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@JobOutDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobOutDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryBoyEmployeeID"]));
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

        public bool Check_Job_In
            (int varJobOutID,
                int varJobOutDetailID,
                int varJobOutReferenceID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_PP_TJobEntry_JobIn](" + varJobOutID + "," + varJobOutDetailID + "," + varJobOutReferenceID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
            {
                varRetValue = false;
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
          byte varLoginRoleTypeID,
          int varLoginOrganizationUnitID,
          int varLoginReferenceID,
          byte varLoginLanguageID,
          int varNumberingsystemDetailID,
          string varTransactionNumber,
          DateTime varTransactionDate,
          string varReferenceEntryNumber,
          DateTime varEntryDate,
          byte varIssuingReceivingModeID,
          int varCourierID,
          string varOutgoingTrackingNo,
          string varCourier,
          string varRemark,
          int varCreatedByID,
          int varModifyByID,
          bool varAutomaticNumberingSystem,
          DataSet SQL_MyDataSet_Detail_Information,
          out string varJobOutTransactionNumber,
          out int varJobOutID,
          out int varJobOutReferenceID,
          System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
          out DataSet dsOut

      )
        {
            int returnval = 0;
            dsOut = new DataSet();
            DataSet dsNew = new DataSet();
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("JobOutID", typeof(int));
            dtNew.Columns.Add("ReferenceID", typeof(int));
            dtNew.Columns.Add("JobOutTransactionNumber", typeof(string));
            dsNew.Tables.Add(dtNew);
            dsNew.Tables[0].TableName = "Challan";

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varJobOutID = 0;
                varJobOutReferenceID = 0;
                varJobOutTransactionNumber = "";
                //Start...Srinivas
                DataTable dt;
                string[] arr = new string[2];
                arr[0] = "JobEntryNo";
                arr[1] = "CustomerID";
                dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, arr);
                //End...Srinivas
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_TJobOut";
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
                    SQL_MyCommand.Parameters.AddWithValue("@IssuingReceivingModeID", varIssuingReceivingModeID);
                    SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                    SQL_MyCommand.Parameters.AddWithValue("@OutgoingTrackingNo", varOutgoingTrackingNo);
                    SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                    SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                    SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                    //Output Parameter
                    SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutTransactionNumber", SqlDbType.NVarChar, 20));
                    SQL_MyCommand.Parameters["@JobOutTransactionNumber"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutID", SqlDbType.Int, 15));
                    SQL_MyCommand.Parameters["@JobOutID"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Parameters.Add(new SqlParameter("@JobOutReferenceID", SqlDbType.Int, 15));
                    SQL_MyCommand.Parameters["@JobOutReferenceID"].Direction = ParameterDirection.Output;

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }
                    SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                    SQL_MyCommand.Transaction = SQL_MyTran;

                    SQL_MyCommand.ExecuteNonQuery();

                    varJobOutTransactionNumber = SQL_MyCommand.Parameters["@JobOutTransactionNumber"].Value.ToString();
                    varJobOutID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobOutID"].Value);
                    varJobOutReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobOutReferenceID"].Value);



                    if (returnval == 0)
                    {
                        returnval = Save_Detail_Information_Bulk(varSoftwareSubComponentID, varJobOutID, varJobOutReferenceID, varCreatedByID,
                        SQL_MyDataSet_Detail_Information.Tables[0].Select("CustomerID = '" + Convert.ToInt32(dt.Rows[i]["CustomerID"]) + "' and JobEntryNo ='" + Convert.ToString(dt.Rows[i]["JobEntryNo"]) + "' "), 
                        SQL_MyTran, varIssuingReceivingModeID, varCourier, varOutgoingTrackingNo, varLoginOrganizationUnitID, Session, varJobOutTransactionNumber);
                        DataRow dr = dtNew.NewRow();
                        dr["JobOutID"] = varJobOutID;
                        dr["ReferenceID"] = varJobOutReferenceID;
                        dr["JobOutTransactionNumber"] = varJobOutTransactionNumber;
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
                varJobOutTransactionNumber = "";
                varJobOutID = 0;
                varJobOutReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobOutTransactionNumber = "";
                varJobOutID = 0;
                varJobOutReferenceID = 0;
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
        public int Save_Detail_Information_Bulk
           (
               short varSoftwareSubComponentID,
               int varJobOutID,
               int varReferenceID,
               int varCreatedByID,
               DataRow[] SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran,
               byte varIssuingReceivingModeID,
               string varCourier,
               string varOutgoingTrackingNo,
               int varLoginOrganizationUnitID,
               System.Web.SessionState.HttpSessionState Session,//Session Parameter added by Vikash
               string varJobOutTransactionNumber
           )
        {
            int returnval = 0;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Length; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobOutDetailID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information[i]["Delete"]) == false))
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TJobOutDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobOutID", varJobOutID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobDesignID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryBoyEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployeeID"]));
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
                        #region SMS / Email Transaction Code - Vikash
                        //Added by VIkash to save the details to SMS Transaction 
                        //Find the message Text then replace the tags
                        //string SMSMessageTemplate = "Dear Customer,We have sent your case of patient <<PATIENT_NAME>> <<ALTJOB_NO>> <<PRODUCT>> <<TOOTHSTRUCTURE>> <<STAGE_TAG>> with <<DELIVERY_MODE>><<DELIVERY_DESC>>.Thanks";
                        //Added by Vikash to get session data
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        //Vikash session code ends here
                        //string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> <<STAGE_TAG>>, is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks";
                        #region Code to hit the DB
                        string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, varPatient = string.Empty, varStage = string.Empty;
                        BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                        commonDisplayDTO.SituationID = 4;//Job Entry Information
                        commonDisplayDTO.ID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryID"]);
                        commonDisplayDTO.ProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["ProductID"]);
                        commonDisplayDTO.ReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information[i]["JobEntryReferenceID"]);
                        DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);
                        if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        {
                            varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                            varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);
                        }

                        #endregion

                        DataSet setupForOU = new DataSet();
                        setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varJobOutTransactionNumber, SQL_MyTran);
                        string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                        int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
                        string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        if (!String.IsNullOrEmpty(SMSMessageTemplate))
                        {

                            if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                            {
                                //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                                //varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);

                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<STAGE_TAG>>", "Stage-" + varStage);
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
                                    if (varIssuingReceivingModeID == 1)//Courier
                                    {
                                        string CourierInfo = varCourier + "- (Tracking No: " + varOutgoingTrackingNo + ")";
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                    }
                                    else
                                    {
                                        string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]);
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person ");
                                        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                    }
                                }
                                //else
                                //{
                                //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PRODUCT>>", "");
                                //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                                //}

                                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                                objSMSTransactionDTO.TransactionNumber = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                                objSMSTransactionDTO.CustomerID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["ReferenceCustomerID"]);
                                objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//varLoginOrganizationUnitID;
                                objSMSTransactionDTO.SituationDescription = "Job Out";
                                objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                                objSMSTransactionDTO.SMSTypeID = 1;
                                objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                                objSMSTransactionDTO.SentStatus = false;
                                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                objSMSTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                                objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO,null);
                            }
                        }

                        #region Email Code - Vikash
                        //string EmailMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>> <<STAGE_TAG>>, is out for delivery : <<DELIVERY_MODE>> <<DELIVERY_DESC>>.Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br>This is an auto generated email, please reach us with Support@laxmidental.com<br>--------------------------------------------------------------------------------------------------";
                        string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        {
                            //varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                            //varStage = Convert.ToString(dsCommon.Tables[0].Rows[0]["Stage"]);

                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<STAGE_TAG>>", "Stage-" + varStage);

                            if (SQL_MyDataSet_Detail_Information != null)
                            {
                                if (varIssuingReceivingModeID == 1)//Courier
                                {
                                    string CourierInfo = varCourier + "- (Tracking No: " + varOutgoingTrackingNo + ")";
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Courier");
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", CourierInfo);
                                }
                                else
                                {
                                    string DeliveryBoyInfo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["DeliveryBoyEmployee"]);
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_MODE>>", "Delivery Person ");
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DELIVERY_DESC>>", DeliveryBoyInfo);
                                }
                            }

                            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                            objEmailTransactionDTO.EmailCC = "";
                            objEmailTransactionDTO.EmailBcc = "";
                            objEmailTransactionDTO.Subject = "Job Out Email";
                            objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                            objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                            objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                            objEmailTransactionDTO.EmailTypeID = 1;
                            objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                            objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;//varLoginOrganizationUnitID;
                            objEmailTransactionDTO.SituationDescription = "Job Out";
                            objEmailTransactionDTO.TransactionNumber = varJobOutTransactionNumber;
                            objEmailTransactionDTO.CustomerID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["ReferenceCustomerID"]);
                            objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                            objEmailTransactionDTO.JobEntryNo = Convert.ToString(SQL_MyDataSet_Detail_Information[i]["JobEntryNo"]);
                            objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO,null);
                        }
                        #endregion
                        //Vikash ends here
                        #endregion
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


    }
}
