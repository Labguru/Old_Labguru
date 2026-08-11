using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using System.Net;
using BL_Common;
//hh
namespace BL_ProductionPlanning
{
    public class PP_TJobEntry
    {

        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                byte varLanguageID,
                short varJobTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varReferenceJobEntryID,
                int varReferenceJobEntryReferenceID,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                string varBranch,
                int varBranchID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                string varCourier,
                int varCourierID,
                string varRemark,
                bool varInvoiceGenerated,
                bool varRepeatJob,
                bool varOneDyRus,
                bool varTwoDyRus,
                bool varBadJobEntry,
                bool varFullAndFinal,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGender,
                int varThirdPartylab,
                int varApprovedBy,
                bool varIsDigitalCase,
                int varJobEntryLocationID,
                int varAttentionID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ToothDetail_Information,
                DataSet SQL_MyDataSet_StageDetail_Information,
                DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
                DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
                List<PP_TJobEntry_OtherInfoDTO> obj,
                DataSet DS_ProcessDetail,
                string varOUName,
                bool varLabRedo,
                int varLabRedoReasonID,
                bool varDoctorRedo,
                int varDoctorRedoReasonID,
                byte varRedoAttempID,
                bool varOneDayExtra, int varCaseType,
                out string varJobEntryTransactionNumber,
                out int varJobEntryID,
                out int varJobEntryReferenceID,
                int PatientEntryID,
                int PatientReferenceID,
                int StepID,
                int FabricationModeID,
                string Source,
                int VirtualStepID,
                string txtVirtualStep, int varDigitalDentistID,
                byte CorrectionAttempt, int varCaseActionID, JobEntry_RelatedInfo JobEntry_RelatedInfo, DataSet ImplantCaseDetails, string OrganizationUnit
            )
        {
            int returnval = 0;
            varJobEntryID = 0;
            varJobEntryReferenceID = 0;

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobEntry";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@JobTypeSoftwareSubComponentID", varJobTypeSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceJobEntryID", varReferenceJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceJobEntryReferenceID", varReferenceJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyCommand.Parameters.AddWithValue("@ExpectedDeliveryDate", varExpectedDeliveryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ShadeGuideID", varShadeGuideID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@IncomingAWBNo", varIncomingAWBNo);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@InvoiceGenerated", varInvoiceGenerated);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyJob", varRepeatJob);
                SQL_MyCommand.Parameters.AddWithValue("@BadJobEntry", varBadJobEntry);
                SQL_MyCommand.Parameters.AddWithValue("@BadReasionID", varBadReasionID);
                SQL_MyCommand.Parameters.AddWithValue("@RedoReasionID", varRedoReasionID);
                SQL_MyCommand.Parameters.AddWithValue("@CorrectionReasionID", varCorrectionReasionID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyCommand.Parameters.AddWithValue("@FullAndFinal", varFullAndFinal);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Gender", varGender);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartylab", varThirdPartylab);
                SQL_MyCommand.Parameters.AddWithValue("@OneDayRush", varOneDyRus);
                SQL_MyCommand.Parameters.AddWithValue("@TwoDayRush", varTwoDyRus);
                SQL_MyCommand.Parameters.AddWithValue("@LabRedo", varLabRedo);
                SQL_MyCommand.Parameters.AddWithValue("@LabRedoReasonID", varLabRedoReasonID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorRedo", varDoctorRedo);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorRedoReasonID", varDoctorRedoReasonID);
                SQL_MyCommand.Parameters.AddWithValue("@RedoAttempt", varRedoAttempID);
                SQL_MyCommand.Parameters.AddWithValue("@OneDayExtra", varOneDayExtra);
                SQL_MyCommand.Parameters.AddWithValue("@ApprovedByID", varApprovedBy);
                SQL_MyCommand.Parameters.AddWithValue("@IsDigitalCase", varIsDigitalCase);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryLocationID", varJobEntryLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@AttentionID", varAttentionID);
                SQL_MyCommand.Parameters.AddWithValue("@CaseTypeID", varCaseType);


                SQL_MyCommand.Parameters.AddWithValue("@PatientEntryID", PatientEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@PatientReferenceID", PatientReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StepID", StepID);
                SQL_MyCommand.Parameters.AddWithValue("@FabricationModeID", FabricationModeID);
                SQL_MyCommand.Parameters.AddWithValue("@EntrySource", Source);

                SQL_MyCommand.Parameters.AddWithValue("@VirtualStepID", VirtualStepID);
                SQL_MyCommand.Parameters.AddWithValue("@VirtualStep", txtVirtualStep);
                SQL_MyCommand.Parameters.AddWithValue("@DigitalDentistID", varDigitalDentistID);
                SQL_MyCommand.Parameters.AddWithValue("@CorrectionAttempt", CorrectionAttempt);
                SQL_MyCommand.Parameters.AddWithValue("@CaseActionID", varCaseActionID);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobEntryTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@JobEntryTransactionNumber"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobEntryID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobEntryID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@JobEntryReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JobEntryReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varJobEntryTransactionNumber = SQL_MyCommand.Parameters["@JobEntryTransactionNumber"].Value.ToString();
                varJobEntryID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobEntryID"].Value);
                varJobEntryReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JobEntryReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varJobEntryID, varJobEntryReferenceID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran, obj, varJobEntryTransactionNumber, DS_ProcessDetail);
                }
                if (returnval == 0)
                {
                    returnval = JobEntry_AdditionalInformation(JobEntry_RelatedInfo, varJobEntryID, varJobEntryReferenceID, SQL_MyTran, varCreatedbyID);
                }

                if (returnval == 0 && ImplantCaseDetails != null)
                {
                    returnval = BulkInsert_PP_TJobEntry_ImplantEntry(varJobEntryID, varJobEntryReferenceID, varCreatedbyID, ImplantCaseDetails, SQL_MyTran);
                }

                #region Job Entry Old code before 15-09-2020
                //DataSet setupForOU = new DataSet();
                //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varJobEntryTransactionNumber, SQL_MyTran);
                //if (returnval == 0)
                //{

                //DataSet ds = new DataSet();                    
                //if (Source == BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY)
                //{
                //    #region SMS Transaction Code - Vikash
                //    string SMSMessageTemplate = "";
                //    int CityID = 0;

                //    if (JobEntry_RelatedInfo.PreRxNo == "")
                //    {
                //        SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                //        CityID = 0;
                //    }

                //    DateTime varDeliveryDate = new DateTime();
                //    DateTime varDeliveryDate1 = new DateTime();
                //    varDeliveryDate1 = varExpectedDeliveryDate;

                //    if (varExpectedDeliveryDate != null && CityID != 54) //City 54 is Mumbai
                //    {
                //        var time = varExpectedDeliveryDate.ToString("hh");
                //        if (Convert.ToInt32(time) == 8)
                //        {
                //            if (varExpectedDeliveryDate.AddDays(1).ToString("dddd") == "Sunday")
                //            {
                //                varDeliveryDate = varExpectedDeliveryDate.AddDays(2);
                //            }
                //            else
                //            {
                //                varDeliveryDate = varExpectedDeliveryDate.AddDays(1);
                //            }

                //        }
                //        else
                //        {
                //            varDeliveryDate = varExpectedDeliveryDate;
                //        }

                //    }
                //    else
                //    {
                //        varDeliveryDate = varExpectedDeliveryDate;
                //    }

                //    string varSETUPOUNAME = "";
                //    int varSETUPOUID = 0;
                //    if (setupForOU.Tables[0].Rows.Count != 0)
                //    {
                //        varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                //        varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
                //    }
                //    if (!String.IsNullOrEmpty(SMSMessageTemplate))
                //    {
                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<OU_NAME>>", varSETUPOUNAME); //Vivek//varOUName
                //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DUE_DATE>>", varDeliveryDate1.ToString("dd MMM")); //Sudhir//varOUName

                //        SMSMessageTemplate = SMSMessageTemplate.Replace("(Date)", varDeliveryDate.ToString("dd-MM-yyyy hh:mm tt"));
                //        SMSMessageTemplate = SMSMessageTemplate.Replace("(patient)", varPatient);
                //        SMSMessageTemplate = SMSMessageTemplate.Replace("(Company)", OrganizationUnit);


                //        BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                //        objSMSTransactionDTO.TransactionNumber = varJobEntryTransactionNumber;
                //        objSMSTransactionDTO.CustomerID = varReferenceCustomerID;
                //        objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;
                //        objSMSTransactionDTO.SituationDescription = "Job Entry";
                //        objSMSTransactionDTO.ScheduledOn = varTransactiondate;
                //        objSMSTransactionDTO.SMSTypeID = 1;
                //        objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                //        objSMSTransactionDTO.SentStatus = false;
                //        objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                //        objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                //        objSMSTransactionDTO.BranchID = varBranchID;
                //        objSMSTransactionDTO.JobEntryNo = varJobEntryTransactionNumber;
                //        objSMSTransactionDTO.DoctorID = varDoctorID;
                //        SearchResult = BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                //    }

                //    #endregion

                //    #region Email Code

                //    //   string EmailMessageTemplate = "Dear Customer,<br><br>We have received your case of <br>patient:-<b><<PATIENT_NAME>></b><br><<ALTJOB_NO>> <br><<PRODUCT>> <<TOOTHSTRUCTURE>>.<br><br>Thanks<br>Labguru Support Team<br><br><br><br>--------------------------------------------------------------------------------------------------<br><b>This is an auto generated email, please do not reply.</b><br>--------------------------------------------------------------------------------------------------";
                //    string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                //    if (!String.IsNullOrEmpty(EmailMessageTemplate))
                //    {
                //        EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                //        if (!String.IsNullOrEmpty(varReferenceEntryNo))
                //        {
                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<ALTJOB_NO>>", "Alt Job No:- <b>" + varReferenceEntryNo + "</b>");
                //        }
                //        else
                //        {
                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<ALTJOB_NO>>", "");
                //        }
                //        if (SQL_MyDataSet_Detail_Information != null)
                //        {
                //            string prdText = "Product:-"; int rowCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                //            if (rowCount > 1)
                //                prdText = "Products:-";
                //            string[] prdWithTooth = new string[rowCount];
                //            string Product = string.Empty, SelectedToothNumberSequenceID = string.Empty;

                //            for (int i = 0; i < rowCount; i++)
                //            {
                //                Product = Product + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"].ToString();
                //                SelectedToothNumberSequenceID = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SelectedToothNumber"].ToString();
                //                prdWithTooth[i] = Product + "(" + SelectedToothNumberSequenceID + ")";
                //            }
                //            prdText = prdText + "<b>" + string.Join(",", prdWithTooth) + "</b>";
                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<PRODUCT>> <<TOOTHSTRUCTURE>>", prdText);

                //        }
                //        else
                //        {
                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<PRODUCT>>", "");
                //            EmailMessageTemplate = EmailMessageTemplate.Replace("<<TOOTHSTRUCTURE>>", "");
                //        }
                //        BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                //        //objEmailTransactionDTO.EmailTo = "vikash.jaiswal@ecgplus.com";
                //        //objEmailTransactionDTO.EmailToName = "Vikash Jaiswal";
                //        objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                //        objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                //        objEmailTransactionDTO.EmailCC = "";
                //        objEmailTransactionDTO.EmailBcc = "";
                //        objEmailTransactionDTO.Subject = "Job Entry Email";
                //        objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                //        objEmailTransactionDTO.ScheduledOn = varTransactiondate;
                //        objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                //        objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                //        objEmailTransactionDTO.EmailTypeID = 1;
                //        objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                //        objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;// varLoginOrganizationUnitID;
                //        objEmailTransactionDTO.SituationDescription = "Job Entry";
                //        objEmailTransactionDTO.TransactionNumber = varJobEntryTransactionNumber;
                //        objEmailTransactionDTO.CustomerID = varReferenceCustomerID;
                //        objEmailTransactionDTO.BranchID = varBranchID;
                //        objEmailTransactionDTO.JobEntryNo = varJobEntryTransactionNumber;
                //        objEmailTransactionDTO.DoctorID = varDoctorID;
                //        SearchResult = BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                //    }
                //    #endregion
                //}

                // SQL_MyCommand.Transaction.Commit();

                //Update_pp_tjobentry_Units(varJobEntryTransactionNumber);
                //JobEntry_ApplyCoupon(varJobEntryTransactionNumber);

                //if (Source == BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY)
                //{
                //    if (varJobTypeSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New))
                //    {
                //        JobEntry_Add_FaceBow_Product(varJobEntryTransactionNumber, varJobEntryID, varJobEntryReferenceID, varCustomerID, 0);
                //    }
                //    // smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry;      //New SMS Transaction 2020                   
                //    //  SearchResult = BL_Common.Form_Common_Method.Save_SMSTransaction_New(smsTransation_NewDTO, null);  //New SMS Transaction 2020
                //}
                //else if (Source == BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS)
                //{
                //    #region New SMS Transaction 2020
                //    BL_Common.SMSTransation_NewDTO smsTransation_NewDTO = new BL_Common.SMSTransation_NewDTO();
                //    smsTransation_NewDTO.SoftwareSubComponentID = varSoftwareSubComponentID;
                //    smsTransation_NewDTO.ModuleID = varJobEntryID;
                //    smsTransation_NewDTO.ModuleReferenceID = varJobEntryReferenceID;
                //    smsTransation_NewDTO.CustomerID = varReferenceCustomerID;
                //    smsTransation_NewDTO.OrganisationUnitID = varLoginOrganizationUnitID;

                //    #endregion
                //    //New SMS Transaction 2020
                //    if (StepID == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Review)
                //    {
                //        if (SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID in (1178)").Count() != 0)
                //        {
                //            smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry_Review;
                //        }
                //    }

                //    if (StepID == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.VS)
                //    {
                //        if (SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID in (1291,1479,1496)").Count() != 0)
                //        {
                //            smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry_VirtualsetupVS;
                //        }
                //        else if (SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID in (1232)").Count() != 0)
                //        {
                //            smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry_Virtualsetup_ZAWC;
                //        }
                //    }

                //    if (StepID == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication && FabricationModeID == 1 && VirtualStepID != 0)
                //    {
                //        JobEntry_Add_FaceBow_Product(varJobEntryTransactionNumber, varJobEntryID, varJobEntryReferenceID, varCustomerID, 1);
                //        smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry_Fabrication;  //New SMS Transaction 2020
                //    }
                //    else if (StepID == (int)BL_Common.Common.Enum_SA_CaseEntry_Stage.Fabrication && FabricationModeID == 2 && VirtualStepID != 0)
                //    {
                //        if (Get_fn_SA_TJobEntry_Aligners(PatientEntryID, PatientReferenceID, varJobEntryID, varJobEntryReferenceID))
                //        {
                //            JobEntry_Add_FaceBow_Product(varJobEntryTransactionNumber, varJobEntryID, varJobEntryReferenceID, varCustomerID, 1);
                //        }
                //        smsTransation_NewDTO.EventID = (int)BL_Common.Common.Enum_SMS_Event_ID.JobEntry_Fabrication;  //New SMS Transaction 2020
                //    }
                //    SearchResult = BL_Common.Form_Common_Method.Save_SMSTransaction_New(smsTransation_NewDTO, null);  //New SMS Transaction 2020
                //}

                //try
                //{
                //    ds = Search_TechnicalSupportNo_SMS(varJobEntryID, varJobEntryReferenceID, varSoftwareSubComponentID, varLoginOrganizationUnitID);
                //}
                //catch
                //{
                //}

                //call api
                //if (returnval == 0 && Source == BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS)
                //{
                //    try
                //    {
                //        returnval = new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(varJobEntryID, varJobEntryReferenceID, varSoftwareSubComponentID, true);
                //    }
                //    catch
                //    {

                //    }
                //}

                #endregion


                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                    #region Job Entry NEw
                    returnval = JobEntry_Post_Insert_Activity(varJobEntryID, varJobEntryReferenceID, Source, false, varSoftwareSubComponentID);
                    #endregion
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varJobEntryTransactionNumber = "";
                varJobEntryID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varJobEntryTransactionNumber = "";
                varJobEntryID = 0;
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

        private void Update_pp_tjobentry_Units(string varTransactionnumber)
        {
            // to update Units and teeths...
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandText = "usp_update_pp_tjobentry_Units";
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

            SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.ExecuteNonQuery();
        }

        public int Update
            (
                short varSoftwareSubComponentID,
                int varJobEntryID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                int varReferenceJobEntryID,
                int varReferenceJobEntryReferenceID,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varBranchID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                int varCourierID,
                string varRemark,
                bool varInvoiceGenerated,
                bool varRepeatJob,
                bool varOneDyRus,
                bool varTwoDyRus,
                bool varBadJobEntry,
                bool varFullAndFinal,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varGender,
                int varThirdPartylab,
                bool varLabRedo,
                int varLabRedoReasonID,
                bool varDoctorRedo,
                int varDoctorRedoReasonID,
                byte varRedoAttempID,
                bool varOneDayExtra,
                bool varIsDigitalCase,
                int varApprovedByID, int varJobEntryLocationID,
                int varAttentionID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_ToothDetail_Information,
                DataSet SQL_MyDataSet_StageDetail_Information,
                DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
                DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
                List<PP_TJobEntry_OtherInfoDTO> obj,
                DataSet DS_ProcessDetail,
                short varJobTypeSoftwareSubComponentID,
                int PatientEntryID,
                int PatientReferenceID,
                int StepID,
                int FabricationModeID,
                string Source,
                int VirtualStepID,
                string txtVirtualStep, int varDigitalDentistID,
                byte CorrectionAttempt, int varCaseActionID, JobEntry_RelatedInfo JobEntry_RelatedInfo, DataSet ImplantCaseDetails
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobEntry";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceJobEntryID", varReferenceJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceJobEntryReferenceID", varReferenceJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyCommand.Parameters.AddWithValue("@ExpectedDeliveryDate", varExpectedDeliveryDate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ShadeGuideID", varShadeGuideID);
                SQL_MyCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@IncomingAWBNo", varIncomingAWBNo);
                SQL_MyCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyJob", varRepeatJob);
                SQL_MyCommand.Parameters.AddWithValue("@BadJobEntry", varBadJobEntry);
                SQL_MyCommand.Parameters.AddWithValue("@BadReasionID", varBadReasionID);
                SQL_MyCommand.Parameters.AddWithValue("@RedoReasionID", varRedoReasionID);
                SQL_MyCommand.Parameters.AddWithValue("@CorrectionReasionID", varCorrectionReasionID);


                SQL_MyCommand.Parameters.AddWithValue("@LabRedo", varLabRedo);
                SQL_MyCommand.Parameters.AddWithValue("@LabRedoReasonID", varLabRedoReasonID);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorRedo", varDoctorRedo);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorRedoReasonID", varDoctorRedoReasonID);


                SQL_MyCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyCommand.Parameters.AddWithValue("@FullAndFinal", varFullAndFinal);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Gender", varGender);
                SQL_MyCommand.Parameters.AddWithValue("@ThirdPartylab", varThirdPartylab);
                SQL_MyCommand.Parameters.AddWithValue("@OneDayRush", varOneDyRus);
                SQL_MyCommand.Parameters.AddWithValue("@TwoDayRush", varTwoDyRus);
                SQL_MyCommand.Parameters.AddWithValue("@RedoAttempt", varRedoAttempID);
                SQL_MyCommand.Parameters.AddWithValue("@OneDayExtra", varOneDayExtra);
                SQL_MyCommand.Parameters.AddWithValue("@IsDigitalCase", varIsDigitalCase);
                SQL_MyCommand.Parameters.AddWithValue("@ApprovedByID", varApprovedByID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryLocationID", varJobEntryLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@AttentionID", varAttentionID);



                SQL_MyCommand.Parameters.AddWithValue("@PatientEntryID", PatientEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@PatientReferenceID", PatientReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StepID", StepID);
                SQL_MyCommand.Parameters.AddWithValue("@FabricationModeID", FabricationModeID);
                SQL_MyCommand.Parameters.AddWithValue("@EntrySource", Source);

                SQL_MyCommand.Parameters.AddWithValue("@VirtualStepID", VirtualStepID);
                SQL_MyCommand.Parameters.AddWithValue("@VirtualStep", txtVirtualStep);
                SQL_MyCommand.Parameters.AddWithValue("@DigitalDentistID", varDigitalDentistID);
                SQL_MyCommand.Parameters.AddWithValue("@CorrectionAttempt", CorrectionAttempt);
                SQL_MyCommand.Parameters.AddWithValue("@CaseActionID", varCaseActionID);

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
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varJobEntryID, varReferenceID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran, obj, varTransactionnumber, DS_ProcessDetail);
                }
                if (returnVal == 0)
                {
                    returnVal = JobEntry_AdditionalInformation(JobEntry_RelatedInfo, varJobEntryID, varReferenceID, SQL_MyTran, varModifyByID);
                }
                if (returnVal == 0 && ImplantCaseDetails != null)
                {
                    returnVal = BulkInsert_PP_TJobEntry_ImplantEntry(varJobEntryID, varReferenceID, varModifyByID, ImplantCaseDetails, SQL_MyTran);
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();

                    #region Job Entry Old code before 15-09-2020
                    //Update_pp_tjobentry_Units(varTransactionnumber);

                    //if (varJobTypeSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_New) && (Source == BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY))
                    //{
                    //    JobEntry_Add_FaceBow_Product(varTransactionnumber, varJobEntryID, varReferenceID, varCustomerID, 0);
                    //}  
                    #endregion

                    #region New Job Entry
                    returnVal = JobEntry_Post_Insert_Activity(varJobEntryID, varReferenceID, Source, true, varSoftwareSubComponentID);
                    #endregion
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
            (int varJobEntryID,
            int varReferenceID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_TJobEntry";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public DataSet Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginUserid,
                byte varLoginRoleTypeID,
                int varJobEntryID,
                int varReferenceID,
                int varOrganizationUnitID,
                short varJobTypeSoftwareSubComponentID,
                int varNumberingSystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                string varReferenceEntryNo,
                DateTime varEntryDate,
                string varPatient,
                DateTime varExpectedDeliveryDate,
                int varCustomerID,
                int varReferenceCustomerID,
                int varBranchID,
                int varDoctorID,
                int varShadeGuideID,
                string varIncomingAWBNo,
                int varCourierID,
                string varRemark,
                int varBadReasionID,
                int varRedoReasionID,
                int varCorrectionReasionID,
                out SqlDataAdapter returnDataAdapter,
                DateTime varStartDate,
                DateTime varEndDate,
                string JobEntry_Source, DateTime varExpectedDeliveryDate_New

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobTypeSoftwareSubComponentID", varJobTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemDetailID", varNumberingSystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceJobEntryID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceJobEntryReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExpectedDeliveryDate", varExpectedDeliveryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShadeGuideID", varShadeGuideID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncomingAWBNo", varIncomingAWBNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CourierID", varCourierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BadReasionID", varBadReasionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RedoReasionID", varRedoReasionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CorrectionReasionID", varCorrectionReasionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartDate", varStartDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EndDate", varEndDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntrySource", JobEntry_Source);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Production_DueDate", varExpectedDeliveryDate_New);


                returnDataAdapter = SQL_MyDataAdapter;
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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }


        public DataSet PP_TJobEntry_Coupon_Search(int varJobEntryID, int varJobEntryReferenceID, int varCustomerID, int varProductID, string varCouponCode)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_Coupon";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CouponCode", varCouponCode);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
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

        public DataSet Search_Detail_Information
            (short varSoftwareSubComponentID,
            byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           int varLoginUserID,
           int varJobEntryDetailID,
           int varReferenceID,
           int varJobEntryID,
           bool varOldJobEntry

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntryDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryDetailID", varJobEntryDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OldJobEntry", varOldJobEntry);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }

        public DataSet Search_ToothDetail
           (short varSoftwareSubComponentID,
                   byte varOrganizationLanguageID,
                   byte varLoginLanguageID,
                   int varLoginUserID,
                   int varToothDetailID,
                   int varModuleReferenceID,
                   int varJobEntryID,
                   short varModuleSSCID,
                   int varModuleID,
                   bool varShowLatest,
                   bool varOldJobEntry


           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_ToothDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSSCID", varModuleSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowLatest", varShowLatest);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OldJobEntry", varOldJobEntry);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }


        public DataSet Search_StageDetail_Information
           (short varSoftwareSubComponentID,
            short varModuleSSCID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           int varModuleReferenceID,
           int varJobEntryID,
           int varProductID,
           int varProcessPlanID,
           int varJobInID,
           int varJobInReferenceID,
           bool varShowOriginal,
           bool varOldJobEntry


           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_Stage";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSSCID", varModuleSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobInID", varJobInID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobInReferenceID", varJobInReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOriginal", varShowOriginal);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OldJobEntry", varOldJobEntry);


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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }


        public DataSet PP_TJobEntry_Search_Process
          (int varJobEntryID,
           int varModuleReferenceID,
           int varProductID,
           int varProcessPlanID,
           int varDesignID


          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_Correction_Process";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessPlanID", varProcessPlanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DesignID", varDesignID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }


        public DataSet PP_TJobEntry_CustomerProduct_TeethNumberingSystem
           (
               short varModuleSoftwareSubComponentID,
               int varModuleID

           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Module_TeethNumberingSystem";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }

        public int Save_Detail_Information
           (short varSoftwareSubComponentID,
               int varJobEntryID,
               int varReferenceID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_ToothDetail_Information,
               DataSet SQL_MyDataSet_StageDetail_Information,
               DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
               DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
               SqlTransaction SQL_MyTran,
               List<PP_TJobEntry_OtherInfoDTO> obj,
              string varTransactionNumber,
              DataSet DS_ProcessDetail)
        {
            int returnVal = 0;
            int varJobEntryDetailID = 0;
            ArrayList arrProduct = new ArrayList();
            DataRow[] dr;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (arrProduct.Contains(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString()) == false)
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"].ToString()) != 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)

                            )
                        {
                            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete= 0 and ProductID=" + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString());
                            if (dr.Length == 0)
                            {
                                SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntryDetail";
                                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varJobEntryID);

                                //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }

                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntryDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varJobEntryID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Latest"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RequiredDesignWise", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequiredDesignWise"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlloyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Price", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListPrice"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefPrice"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefPriceListPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefPriceListPrice"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponCode"].ToString());
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsProductChange", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsProductChange"].ToString());


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"].ToString()));


                            SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JobEntryDetailID", SqlDbType.Int));
                            SQL_MyCommand_DetailInformation.Parameters["@JobEntryDetailID"].Direction = ParameterDirection.Output;

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            varJobEntryDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JobEntryDetailID"].Value);

                            // end of insert ends here.........
                        }

                        //$$$ Check case for update
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"].ToString()) != 0)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntryDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Latest"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlloyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Price", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Price"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefPrice", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefPrice"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefPrice"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CouponCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CouponCode"].ToString());
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsProductChange", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsProductChange"].ToString());


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperAligner"].ToString()));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerAligner", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerAligner"].ToString()));


                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            varJobEntryDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]);
                            varReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]);
                        }
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        //{
                        arrProduct.Add(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString());

                        if (SQL_MyDataSet_ToothDetail_Information != null && returnVal == 0)
                        {
                            returnVal = Save_JobEntryDesignDetail_Information(varSoftwareSubComponentID, varJobEntryID, varJobEntryDetailID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]), varCreatedByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran);
                        }

                        if (returnVal == 0 && obj != null)
                        {
                            if (obj.Count > 0)
                            {
                                returnVal = Save_JobEntryOther_Information(varSoftwareSubComponentID, varJobEntryID, varJobEntryDetailID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]), varCreatedByID, obj, SQL_MyTran, varTransactionNumber);
                            }
                        }

                        if (DS_ProcessDetail != null)
                        {
                            returnVal = Save_JobEntry_Correction_Process_Information(varSoftwareSubComponentID, varJobEntryID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDesignID"]), varCreatedByID, DS_ProcessDetail, SQL_MyTran);
                        }
                        //}


                    }//end of contains........ 
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public int Delete_JobEntry_Detail_Information_OnDigitalChange
          (short varSoftwareSubComponentID,
              int varJobEntryID,
              int varReferenceID,
              DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntryDetail";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryDetailID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varJobEntryID);

                    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnVal;
        }


        public int Save_ToothDetail_Information
           (short varSoftwareSubComponentID,
               int varModuleID,
               int varJobEntryDesignDetailID,
               int varReferenceID,
               int varProductID,
               int varJobDesignID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_ToothDetail_Information,
               DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
               DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            int varToothDetailID = 0;
            try
            {
                //DataRow[] dr = SQL_MyDataSet_ToothDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID);
                DataRow[] dr = SQL_MyDataSet_ToothDetail_Information.Tables[0].Select("ProductID ='" + varProductID + "' and JobDesignID=" + varJobDesignID);
                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(dr[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", Convert.ToInt32(dr[i]["ToothDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        }
                    }
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(dr[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", varJobEntryDesignDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothNumberSequenceID", Convert.ToByte(dr[i]["ToothNumberSequenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShortClose", false);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", dr[i]["JobPreferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HasMultipalShade", Convert.ToBoolean(dr[i]["HasMultipalShade"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", true);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleSSCID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PrevModuleReferenceID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ToothDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ToothDetailID"].Direction = ParameterDirection.Output;

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varToothDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ToothDetailID"].Value);

                        if (Convert.ToBoolean(dr[i]["HasMultipalShade"]) == true && SQL_MyDataSet_Tooth_MultipleShade_Detail_Information != null)
                        {
                            Save_ToothMultipleShadeDetail_Information(varSoftwareSubComponentID, varToothDetailID, varReferenceID, Convert.ToByte(dr[i]["ToothNumberSequenceID"]), varProductID, varJobDesignID, varCreatedByID, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyTran);
                        }
                        if (SQL_MyDataSet_ToothPreferenceDetail_Information != null)
                        {
                            SaveToothPreferenceDetail(varSoftwareSubComponentID, varReferenceID, varToothDetailID, varCreatedByID, SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + "and ToothNumberSequenceID=" + Convert.ToByte(dr[i]["ToothNumberSequenceID"])), SQL_MyTran);
                        }

                    }

                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(dr[i]["ToothDetailID"].ToString()) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", Convert.ToInt32(dr[i]["ToothDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothNumberSequenceID", Convert.ToByte(dr[i]["ToothNumberSequenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShortClose", false);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobPreferenceID", dr[i]["JobPreferenceID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HasMultipalShade", Convert.ToBoolean(dr[i]["HasMultipalShade"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varToothDetailID = Convert.ToInt32(dr[i]["ToothDetailID"]);

                        if (SQL_MyDataSet_Tooth_MultipleShade_Detail_Information != null)
                        {
                            Save_ToothMultipleShadeDetail_Information(varSoftwareSubComponentID, varToothDetailID, Convert.ToInt32(dr[i]["ModuleReferenceID"]), Convert.ToByte(dr[i]["ToothNumberSequenceID"]), varProductID, varJobDesignID, varCreatedByID, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyTran);
                        }
                        if (SQL_MyDataSet_ToothPreferenceDetail_Information != null)
                        {
                            SaveToothPreferenceDetail(varSoftwareSubComponentID, Convert.ToInt32(dr[i]["ModuleReferenceID"]), varToothDetailID, varCreatedByID, SQL_MyDataSet_ToothPreferenceDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + "and ToothNumberSequenceID=" + Convert.ToByte(dr[i]["ToothNumberSequenceID"])), SQL_MyTran);
                        }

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


        public int Save_JobEntryDesignDetail_Information
           (short varSoftwareSubComponentID,
               int varJobEntryID,
               int varJobEntryDetailID,
               int varReferenceID,
               int varProductID,
               int JobDesignNotInUseID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_ProductDetail_Information,
               DataSet SQL_MyDataSet_ToothDetail_Information,
               DataSet SQL_MyDataSet_Tooth_MultipleShade_Detail_Information,
               DataSet SQL_MyDataSet_StageDetail_Information,
               DataSet SQL_MyDataSet_ToothPreferenceDetail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            int varJobEntryDesignDetailID = 0;
            try
            {

                DataRow[] dr = SQL_MyDataSet_ProductDetail_Information.Tables[0].Select("ProductID = " + varProductID);
                for (int i = 0; i < dr.Length; i++)
                {
                    varJobEntryDesignDetailID = 0;
                    if ((Convert.ToInt32(dr[i]["JobEntryDesignDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(dr[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_DesignDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(dr[i]["JobEntryDetailID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    if ((Convert.ToInt32(dr[i]["JobEntryDesignDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(dr[i]["Delete"]) == false))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_DesignDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", varJobEntryDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(dr[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfUnit", Convert.ToInt32(dr[i]["NoOfUnit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(dr[i]["Weight"].ToString() == "" ? "0" : dr[i]["Weight"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JobEntryDesignDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@JobEntryDesignDetailID"].Direction = ParameterDirection.Output;


                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varJobEntryDesignDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JobEntryDesignDetailID"].Value);

                    }

                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(dr[i]["JobEntryDesignDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_DesignDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDesignDetailID", Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(dr[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoOfUnit", Convert.ToInt32(dr[i]["NoOfUnit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Weight", Convert.ToDecimal(dr[i]["Weight"].ToString() == "" ? "0" : dr[i]["Weight"]));

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varJobEntryDesignDetailID = Convert.ToInt32(dr[i]["JobEntryDesignDetailID"]);
                        varReferenceID = Convert.ToInt32(dr[i]["ModuleReferenceID"]);
                    }

                    if (SQL_MyDataSet_ToothDetail_Information != null && returnVal == 0 && varJobEntryDesignDetailID != 0)
                    {
                        returnVal = Save_ToothDetail_Information(varSoftwareSubComponentID, varJobEntryID, varJobEntryDesignDetailID, varReferenceID, Convert.ToInt32(dr[i]["ProductID"]), Convert.ToInt32(dr[i]["JobDesignID"]), varCreatedByID, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran);
                    }

                    if (SQL_MyDataSet_StageDetail_Information != null && returnVal == 0)
                    {
                        returnVal = SaveStageDetailInformation(varSoftwareSubComponentID, varJobEntryID, varJobEntryDetailID, varReferenceID, Convert.ToInt32(dr[i]["ProductID"]), Convert.ToInt32(dr[i]["JobDesignID"]), Convert.ToInt32(dr[i]["ProcessPlanID"]), varCreatedByID, SQL_MyDataSet_StageDetail_Information, SQL_MyTran);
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

        public int Save_JobEntryOther_Information
          (short varSoftwareSubComponentID,
              int varJobEntryID,
              int varJobEntryDetailID,
              int varReferenceID,
              int varProductID,
              int varJobDesignID,
              int varCreatedByID,
              List<PP_TJobEntry_OtherInfoDTO> obj,
              SqlTransaction SQL_MyTran,
             string varTransactionNumber)
        {
            int returnVal = 0;
            try
            {
                List<PP_TJobEntry_OtherInfoDTO> objNew = new List<PP_TJobEntry_OtherInfoDTO>();
                objNew = obj.Where(x => x.ProductID == varProductID).ToList();
                if (objNew != null)
                {
                    for (int i = 0; i < objNew.Count; i++)
                    {
                        if (objNew[i].OtherInfoID != 0 && objNew[i].delete == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_OtherInfo";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OtherInfoID", objNew[i].OtherInfoID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", objNew[i].ReferenceID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        }
                        if (objNew[i].OtherInfoID == 0 && objNew[i].delete == false)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_OtherInfo";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", varProductID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DesignID", objNew[i].JobDesignID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryNo", varTransactionNumber);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Shoulder", objNew[i].Shoulder);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeepChamper", objNew[i].DeepChamper);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LightChamfer", objNew[i].LightChamfer);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Chamfer", objNew[i].Chamfer);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShoulderWithBevel", objNew[i].ShoulderWithBevel);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeatherEdge", objNew[i].FeatherEdge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn", objNew[i].TrayIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BisqueBake", objNew[i].BisqueBake);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CopingTryIn", objNew[i].CopingTryIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PMMATryIn", objNew[i].PMMATryIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Final", objNew[i].Final);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn_Other", objNew[i].TrayIn_Other);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn_Remarks", objNew[i].TrayIn_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionUL", objNew[i].ImpressionUL);


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Bite", objNew[i].Bite);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleUL", objNew[i].ModuleUL);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos", objNew[i].Photos);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Enclosed_Other", objNew[i].Enclosed_Other);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Enclosed_Remarks", objNew[i].Enclosed_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Light", objNew[i].Light);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Medium", objNew[i].Medium);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Heavy", objNew[i].Heavy);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FollRelief", objNew[i].FollRelief);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PositiveContact", objNew[i].PositiveContact);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalOcculusal", objNew[i].MetalOcculusal);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReductionCoping", objNew[i].ReductionCoping);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdjustOpposite", objNew[i].AdjustOpposite);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Broad_CE", objNew[i].Broad_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Light_CE", objNew[i].Light_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tight_CE", objNew[i].Tight_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Facial180", objNew[i].Facial180);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AllAround360", objNew[i].AllAround360);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifiedRidge", objNew[i].ModifiedRidge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullRidge", objNew[i].FullRidge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Sanitary", objNew[i].Sanitary);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Ovate", objNew[i].Ovate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoMetalCollar", objNew[i].NoMetalCollar);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalLingualCollar", objNew[i].MetalLingualCollar);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalCollar360", objNew[i].MetalCollar360);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalOccusal", objNew[i].MetalOccusal_Lingual);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalIsland", objNew[i].MetalIsland);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OtherInstructions", objNew[i].OtherInstructions);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionLower", objNew[i].ImpressionLower);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModelsLower", objNew[i].ModelsLower);
                            //New Options - Vikash
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Email", objNew[i].Photos_Email);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Case", objNew[i].Photos_Case);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Rx", objNew[i].Photos_Rx);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dark", objNew[i].Dark);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Staining_Pan", objNew[i].Staining_Pan);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tobacco", objNew[i].Tobacco);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Florocis", objNew[i].Florocis);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Occlusal_Others", objNew[i].Occlusal_Others);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Occlusal_Remarks", objNew[i].Occlusal_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CloseEmbrasures", objNew[i].CloseEmbrasures);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiastemaCloseMesial", objNew[i].DiastemaCloseMesial);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CloseDistal", objNew[i].CloseDistal);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Bullet", objNew[i].Bullet);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalCollar180", objNew[i].MetalCollar180);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@pointMetalColor", objNew[i].pointMetalColor);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GumsMargin", objNew[i].GumsMargin);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeepMargin", objNew[i].DeepMargin);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StudyModel", objNew[i].StudyModel);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PD", objNew[i].PD);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShoulderPorcelain", objNew[i].ShoulderPorcelain);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PinkPorcelain", objNew[i].PinkPorcelain);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise5mm", objNew[i].BiteRaise5mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise6mm", objNew[i].BiteRaise6mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise7mm", objNew[i].BiteRaise7mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Jig", objNew[i].Jig);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BallTop", objNew[i].BallTop);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionPostScrew", objNew[i].ImpressionPostScrew);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Analog", objNew[i].Analog);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalMask", objNew[i].GingivalMask);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Abutment", objNew[i].Abutment);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CementRetained", objNew[i].CementRetained);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScrewRetained", objNew[i].ScrewRetained);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CRWithScrewAccessHole", objNew[i].CRWithScrewAccessHole);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbutmentFinishLine", objNew[i].AbutmentFinishLine);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalFinishLine", objNew[i].GingivalFinishLine);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Supragingival", objNew[i].Supragingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dot5mm_Subgingival", objNew[i].Dot5mm_Subgingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Equigingival", objNew[i].Equigingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OnemmSubgingival", objNew[i].OnemmSubgingival);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TripleTray", objNew[i].TripleTray);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TripleTray_Color", objNew[i].TripleTray_Color);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoHighPoint", objNew[i].NoHighPoint);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SmallScrew", objNew[i].SmallScrew);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SmallScrew_Qty", objNew[i].SmallScrew_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Abutment_Qty", objNew[i].Abutment_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalMask_Qty", objNew[i].GingivalMask_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Analog_Qty", objNew[i].Analog_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpPostScrew_Qty", objNew[i].ImpPostScrew_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BallTop_Qty", objNew[i].BallTop_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Jig_Qty", objNew[i].Jig_Qty);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArch", objNew[i].FullArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HalfArch", objNew[i].HalfArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArch_Qty", objNew[i].FullArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HalfArch_Qty", objNew[i].HalfArch_Qty);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTFullArch", objNew[i].TTFullArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTHalfArch", objNew[i].TTHalfArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTFullArch_Qty", objNew[i].TTFullArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTHalfArch_Qty", objNew[i].TTHalfArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SettingTry", objNew[i].SettingTry);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DesignCPD", objNew[i].DesignCPD);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JIGGtry", objNew[i].JIGGtry);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Articulator", objNew[i].Articulator);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Articulator_Qty", objNew[i].Articulator_Qty);


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinalImpU", objNew[i].FinalImpU);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinalImpL", objNew[i].FinalImpL);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontOcclusionView", objNew[i].FrontOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RightOcclusionView", objNew[i].RightOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LeftOcclusionView", objNew[i].LeftOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperOcclusalView", objNew[i].UpperOcclusalView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerOcclusalView", objNew[i].LowerOcclusalView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontFaceNotSmiling", objNew[i].FrontFaceNotSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontFaceSmiling", objNew[i].FrontFaceSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileNotSmiling", objNew[i].ProfileNotSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileSmiling", objNew[i].ProfileSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@threeFourthFaceSmiling", objNew[i].threeFourthFaceSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OPG", objNew[i].OPG);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LatCeph", objNew[i].LatCeph);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CBCT", objNew[i].CBCT);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Anterior", objNew[i].Anterior);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArchOther", objNew[i].FullArchOther);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LocalOutstation", objNew[i].LocalOutstation);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OutstationPatientDate", objNew[i].OutstationPatientDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TentativePlan", objNew[i].TentativePlan);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlginateImpression", objNew[i].AlginateImpression);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@finalmodelupper", objNew[i].finalmodelupper);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@finalmodellower", objNew[i].finalmodellower);


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Upper_Fr", objNew[i].FI_Upper_Fr);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Upper_To", objNew[i].FI_Upper_To);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Lower_Fr", objNew[i].FI_Lower_Fr);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Lower_To", objNew[i].FI_Lower_To);


                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        }

                        //$$$ Check case for update
                        // tobedone
                        if (objNew[i].OtherInfoID != 0 && objNew[i].edit == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_OtherInfo";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OtherInfoID", objNew[i].OtherInfoID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryNo", varTransactionNumber);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Shoulder", objNew[i].Shoulder);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeepChamper", objNew[i].DeepChamper);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LightChamfer", objNew[i].LightChamfer);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Chamfer", objNew[i].Chamfer);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShoulderWithBevel", objNew[i].ShoulderWithBevel);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeatherEdge", objNew[i].FeatherEdge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn", objNew[i].TrayIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BisqueBake", objNew[i].BisqueBake);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CopingTryIn", objNew[i].CopingTryIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PMMATryIn", objNew[i].PMMATryIn);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Final", objNew[i].Final);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn_Other", objNew[i].TrayIn_Other);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TrayIn_Remarks", objNew[i].TrayIn_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionUL", objNew[i].ImpressionUL);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Bite", objNew[i].Bite);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleUL", objNew[i].ModuleUL);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos", objNew[i].Photos);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Enclosed_Other", objNew[i].Enclosed_Other);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Enclosed_Remarks", objNew[i].Enclosed_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Light", objNew[i].Light);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Medium", objNew[i].Medium);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Heavy", objNew[i].Heavy);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FollRelief", objNew[i].FollRelief);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PositiveContact", objNew[i].PositiveContact);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalOcculusal", objNew[i].MetalOcculusal);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReductionCoping", objNew[i].ReductionCoping);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AdjustOpposite", objNew[i].AdjustOpposite);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Broad_CE", objNew[i].Broad_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Light_CE", objNew[i].Light_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tight_CE", objNew[i].Tight_CE);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Facial180", objNew[i].Facial180);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AllAround360", objNew[i].AllAround360);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifiedRidge", objNew[i].ModifiedRidge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullRidge", objNew[i].FullRidge);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Sanitary", objNew[i].Sanitary);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Ovate", objNew[i].Ovate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoMetalCollar", objNew[i].NoMetalCollar);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalLingualCollar", objNew[i].MetalLingualCollar);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalCollar360", objNew[i].MetalCollar360);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalOccusal", objNew[i].MetalOccusal_Lingual);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalIsland", objNew[i].MetalIsland);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OtherInstructions", objNew[i].OtherInstructions);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionLower", objNew[i].ImpressionLower);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModelsLower", objNew[i].ModelsLower);

                            //New Options - Vikash
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Email", objNew[i].Photos_Email);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Case", objNew[i].Photos_Case);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Photos_Rx", objNew[i].Photos_Rx);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dark", objNew[i].Dark);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Staining_Pan", objNew[i].Staining_Pan);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Tobacco", objNew[i].Tobacco);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Florocis", objNew[i].Florocis);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Occlusal_Others", objNew[i].Occlusal_Others);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Occlusal_Remarks", objNew[i].Occlusal_Remarks);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CloseEmbrasures", objNew[i].CloseEmbrasures);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiastemaCloseMesial", objNew[i].DiastemaCloseMesial);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CloseDistal", objNew[i].CloseDistal);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Bullet", objNew[i].Bullet);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MetalCollar180", objNew[i].MetalCollar180);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@pointMetalColor", objNew[i].pointMetalColor);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GumsMargin", objNew[i].GumsMargin);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeepMargin", objNew[i].DeepMargin);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StudyModel", objNew[i].StudyModel);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PD", objNew[i].PD);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShoulderPorcelain", objNew[i].ShoulderPorcelain);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PinkPorcelain", objNew[i].PinkPorcelain);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise5mm", objNew[i].BiteRaise5mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise6mm", objNew[i].BiteRaise6mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRaise7mm", objNew[i].BiteRaise7mm);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Jig", objNew[i].Jig);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BallTop", objNew[i].BallTop);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpressionPostScrew", objNew[i].ImpressionPostScrew);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Analog", objNew[i].Analog);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalMask", objNew[i].GingivalMask);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Abutment", objNew[i].Abutment);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CementRetained", objNew[i].CementRetained);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ScrewRetained", objNew[i].ScrewRetained);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CRWithScrewAccessHole", objNew[i].CRWithScrewAccessHole);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AbutmentFinishLine", objNew[i].AbutmentFinishLine);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalFinishLine", objNew[i].GingivalFinishLine);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Supragingival", objNew[i].Supragingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Dot5mm_Subgingival", objNew[i].Dot5mm_Subgingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Equigingival", objNew[i].Equigingival);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OnemmSubgingival", objNew[i].OnemmSubgingival);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TripleTray", objNew[i].TripleTray);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TripleTray_Color", objNew[i].TripleTray_Color);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NoHighPoint", objNew[i].NoHighPoint);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SmallScrew", objNew[i].SmallScrew);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SmallScrew_Qty", objNew[i].SmallScrew_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Abutment_Qty", objNew[i].Abutment_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GingivalMask_Qty", objNew[i].GingivalMask_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Analog_Qty", objNew[i].Analog_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpPostScrew_Qty", objNew[i].ImpPostScrew_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BallTop_Qty", objNew[i].BallTop_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Jig_Qty", objNew[i].Jig_Qty);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArch", objNew[i].FullArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HalfArch", objNew[i].HalfArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArch_Qty", objNew[i].FullArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HalfArch_Qty", objNew[i].HalfArch_Qty);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTFullArch", objNew[i].TTFullArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTHalfArch", objNew[i].TTHalfArch);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTFullArch_Qty", objNew[i].TTFullArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TTHalfArch_Qty", objNew[i].TTHalfArch_Qty);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SettingTry", objNew[i].SettingTry);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DesignCPD", objNew[i].DesignCPD);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JIGGtry", objNew[i].JIGGtry);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Articulator", objNew[i].Articulator);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Articulator_Qty", objNew[i].Articulator_Qty);



                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinalImpU", objNew[i].FinalImpU);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinalImpL", objNew[i].FinalImpL);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontOcclusionView", objNew[i].FrontOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RightOcclusionView", objNew[i].RightOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LeftOcclusionView", objNew[i].LeftOcclusionView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperOcclusalView", objNew[i].UpperOcclusalView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerOcclusalView", objNew[i].LowerOcclusalView);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontFaceNotSmiling", objNew[i].FrontFaceNotSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FrontFaceSmiling", objNew[i].FrontFaceSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileNotSmiling", objNew[i].ProfileNotSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileSmiling", objNew[i].ProfileSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@threeFourthFaceSmiling", objNew[i].threeFourthFaceSmiling);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OPG", objNew[i].OPG);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LatCeph", objNew[i].LatCeph);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CBCT", objNew[i].CBCT);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Anterior", objNew[i].Anterior);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FullArchOther", objNew[i].FullArchOther);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LocalOutstation", objNew[i].LocalOutstation);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OutstationPatientDate", objNew[i].OutstationPatientDate);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TentativePlan", objNew[i].TentativePlan);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlginateImpression", objNew[i].AlginateImpression);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@finalmodelupper", objNew[i].finalmodelupper);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@finalmodellower", objNew[i].finalmodellower);


                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Upper_Fr", objNew[i].FI_Upper_Fr);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Upper_To", objNew[i].FI_Upper_To);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Lower_Fr", objNew[i].FI_Lower_Fr);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FI_Lower_To", objNew[i].FI_Lower_To);


                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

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


        public int SaveStageDetailInformation
           (short varSoftwareSubComponentID,
               int varModuleID,
               int varJobEntryDetailID,
               int varReferenceID,
               int varProductID,
               int varJobDesignID,
               int varProcessPlanID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_StageDetail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] dr = SQL_MyDataSet_StageDetail_Information.Tables[0].Select("ProductID =" + varProductID + " and JobDesignID=" + varJobDesignID);

                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if (((bool)dr[i]["Select"] == false) && (Convert.ToInt32(dr[i]["JobStageID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(dr[i]["JobStageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", Convert.ToInt32(dr[i]["JobEntryDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)dr[i]["Select"] == true) && (Convert.ToInt32(dr[i]["JobStageID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryDetailID", varJobEntryDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDesignID", Convert.ToInt32(dr[i]["JobDesignID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanDetailID", Convert.ToInt32(dr[i]["ProcessPlanDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DueDate", Convert.ToDateTime(dr[i]["DueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SendDate", dr[i]["SendDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiveDate", dr[i]["ReceiveDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", dr[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Latest", true);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();

                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if (((bool)dr[i]["Select"] == true) && (Convert.ToInt32(dr[i]["JobStageID"]) != 0) && (dr[i]["DueDate"] != dr[i]["DueDate_Old"] || dr[i]["SendDate"] != dr[i]["SendDate_Old"] || dr[i]["ReceiveDate"] != dr[i]["ReceiveDate_Old"] || dr[i]["Remark"] != dr[i]["Remark_Old"]))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_Stage";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobStageID", Convert.ToInt32(dr[i]["JobStageID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DueDate", Convert.ToDateTime(dr[i]["DueDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SendDate", dr[i]["SendDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiveDate", dr[i]["ReceiveDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", dr[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", dr[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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

        public DataSet Search_ShadeDetail_Information
            (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             int varModuleReferenceID,
             int varModuleID,
             int varShadeGuideID,
              bool varOldJobEntry

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_ToothShadeDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShadeGuideID", varShadeGuideID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OldJobEntry", varOldJobEntry);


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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }

        public int Save_ToothMultipleShadeDetail_Information
          (short varSoftwareSubComponentID,
              int varToothDetailID,
              int varReferenceID,
              byte varToothNumberSequenceID,
              int varProductID,
              int varJobDesignID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_ToothMultipleShadeDetail_Information,
              SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                DataRow[] dr = SQL_MyDataSet_ToothMultipleShadeDetail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID=" + varJobDesignID + " and ToothNumberSequenceID = " + varToothNumberSequenceID);
                for (int i = 0; i < dr.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(dr[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothShadeDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothShadeDetailID", Convert.ToInt32(dr[i]["ToothShadeDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(dr[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothShadeDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    // tobedone
                    if ((Convert.ToInt32(dr[i]["ToothShadeDetailID"].ToString()) != 0) && (Convert.ToBoolean(dr[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothShadeDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothShadeDetailID", Convert.ToInt32(dr[i]["ToothShadeDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr[i]["ModuleReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShadeID", dr[i]["ShadeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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

        public DataSet Search_ToothPreferenceDetail
            (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             int varModuleReferenceID,
             int varModuleID,
             int varProductID,
            int varJobDesignID,
            int varCustomerID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_ToothPreferenceDetail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobDesignID", varJobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }

        public int SaveToothPreferenceDetail
           (short varSoftwareSubComponentID,
               int varReferenceID,
               int varToothDetailID,
               int varCreatedByID,
               DataRow[] dr_ToothPreferenceDetail,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {

                for (int i = 0; i < dr_ToothPreferenceDetail.Length; i++)
                {   //$$$ Check case for delete 
                    //if (((bool)dr_ToothPreferenceDetail[i]["Select"] == false) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) != 0))
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TJobEntry_ToothPreferenceDetail";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothPreferenceDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleReferenceID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);

                    //    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //}
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) == 0) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_ToothPreferenceDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FeedBackDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["FeedBackDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["QuestionChoicesID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(dr_ToothPreferenceDetail[i]["DescriptiveAnswer"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();

                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(dr_ToothPreferenceDetail[i]["ModuleID"]) != 0) && (Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]) != 0))
                    {
                        if ((dr_ToothPreferenceDetail[i]["DescriptiveAnswer"] != dr_ToothPreferenceDetail[i]["DescriptiveAnswer_Old"]) || (dr_ToothPreferenceDetail[i]["QuestionChoicesID"].ToString() != dr_ToothPreferenceDetail[i]["QuestionChoicesID_Old"].ToString()))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TJobEntry_ToothPreferenceDetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothPreferenceDetailID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["ToothPreferenceDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToothDetailID", varToothDetailID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QuestionChoicesID", Convert.ToInt32(dr_ToothPreferenceDetail[i]["QuestionChoicesID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DescriptiveAnswer", Convert.ToString(dr_ToothPreferenceDetail[i]["DescriptiveAnswer"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.ConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful JobEntry_Quicksearch_Patient
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varReferenceID,
                short varJobTypeSoftwareSubComponentID,
                string varTransactionnumber,
                string varPatient,
                int varCustomerID,
                int varReferenceCustomerID,
                int varBranchID,
                int varDoctorID,
                bool varIncludeSisterConcern,
                bool varDelivered,
                bool varShowGroupCustomerImpression,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_QuickSearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobTypeSoftwareSubComponentID", varJobTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceCustomerID", varReferenceCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeSisterConcern", varIncludeSisterConcern);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Delivered", varDelivered);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowGroupCustomerImpression", varShowGroupCustomerImpression);

                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    //   return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobEntry_Quicksearch_TM
            (
                System.Web.SessionState.HttpSessionState Session,
                 string varTransactionnumber,
                byte varSituationID,
                int varOrganizationUnitID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_TM";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", 9005);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SitutionID", varSituationID);

                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
                    //returnDataAdapter = SQL_MyDataAdapter;
                    //SQL_MyDataAdapter.Fill(returnDataSet);

                    //if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //}
                    //else
                    //{
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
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
                objLogin_Information = null;
            }
        }






        public int Get_Default_Process_Plan_OrganizationUnit(int varProductID, int varOrganizationUnitID, int varCaseTypeID)
        {

            int varRetValue = 0;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_Defualt_ProcessPlanID_OrganizationUnit](" + varProductID + "," + varOrganizationUnitID + "," + Convert.ToInt32(varCaseTypeID) + ")";

                varRetValue = Convert.ToInt32(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = 0;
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


        public int Update_DueDate
           (
                string varImpression,
                DateTime varDueDate,
                string varRemark,
                int varModifyByID,
                int varRescheduleReason
           )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobEntry_Duedate";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varImpression);
                SQL_MyCommand.Parameters.AddWithValue("@ExpectedDeliveryDate", varDueDate);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@RescheduleReason", varRescheduleReason);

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

        public int Insert_JobEntryRelatedInfo   //rupesh 31Oct2020
          (

               int varJobEntryID,
               int varReferenceID,
               bool varChkholdPayment
              
          )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_TJobEntry_RelatedInfo";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@IsHoldPayment", varChkholdPayment);
               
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

        //public List<PP_TJobEntry_OtherInfoDTO> Search_Other_Information
        //   (
        //      int varCustomerID,
        //    int varBranchID,
        //    int varDoctorID

        //   )
        //{
        //    DataSet returnDataSet = new DataSet();
        //    DataTable dtTable = new DataTable();
        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_Preference";
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varBranchID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);

        //        SQL_MyDataAdapter.Fill(returnDataSet);
        //        if (returnDataSet != null)
        //            dtTable = returnDataSet.Tables[0];
        //        List<PP_TJobEntry_OtherInfoDTO> objOtherInfoDTO = dtTable.DataTableToList<PP_TJobEntry_OtherInfoDTO>();
        //        return objOtherInfoDTO;
        //    }
        //    catch (Exception ex)
        //    {
        //        returnDataSet = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //        }
        //    }

        //}


        public List<PP_TJobEntry_OtherInfoDTO> Search_Other_Information
          (
             int varJobEntryID,
           int varReferenceID,
           string varJobEntryNo

          )
        {
            DataSet returnDataSet = new DataSet();
            DataTable dtTable = new DataTable();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_OtherInfo";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DesignID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);

                SQL_MyDataAdapter.Fill(returnDataSet);
                if (returnDataSet != null)
                    dtTable = returnDataSet.Tables[0];
                List<PP_TJobEntry_OtherInfoDTO> objOtherInfoDTO = dtTable.DataTableToList<PP_TJobEntry_OtherInfoDTO>();
                return objOtherInfoDTO;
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

        }

        public int Save_JobEntry_Correction_Process_Information
          (short varSoftwareSubComponentID,
              int varJobEntryID,
              int varReferenceID,
              int varProductID,
              int JobDesignID,
              int varCreatedByID,
              DataSet SQL_MyDataSet_Process_Information,
              SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            try
            {

                DataRow[] dr = SQL_MyDataSet_Process_Information.Tables[0].Select("ProductID = " + varProductID);
                for (int i = 0; i < dr.Length; i++)
                {
                    SQL_MyCommand_DetailInformation = new SqlCommand();
                    SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TJobEntry_Correction_Process";
                    SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CorrectionID", Convert.ToInt32(dr[i]["CorrectionID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(dr[i]["ProductID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DesignID", Convert.ToInt32(dr[i]["DesignID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(dr[i]["ProcessPlanID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(dr[i]["ProcessID"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Select", Convert.ToBoolean(dr[i]["Select"]));
                    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedByID", varCreatedByID);

                    SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Open();
                    }

                    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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



        #region Verification of Job Entry - Vikash
        public int Insert_PP_TJobEntry_Verification(string varImpressionNo, int varVerifyById)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobEntry_Verification";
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

        public int Update_PP_TJobEntry_EntryDate(DataSet ds, DateTime varNewEntryDate, int varUserID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_update_PP_TJobEntry_EntryDate";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@TransactionNo", ds.Tables[0].Rows[i]["ImpressionNo"]);
                    SQL_MyCommand.Parameters.AddWithValue("@NewEntryDate", varNewEntryDate);
                    SQL_MyCommand.Parameters.AddWithValue("@UserID", varUserID);

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }
        #endregion
        public DataSet Search_TechnicalSupportNo_SMS
        (
        int varJobEntryID,
        int varReferenceID,
        int varSoftwareSubComponentID,
        int varLoginOrganizationUnitID
        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TechnicalSupportNo_SMS";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TTeethstructure_Search
           (
               string varCode,
               string varDescription,
               out DataSet returnDataSet
               )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_Common_PP_TTeethstructure";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);

                //returnDataAdapter = SQL_MyDataAdapter;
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
                //returnDataAdapter = null;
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


        private void JobEntry_ApplyCoupon(string varTransactionnumber)
        {
            // to Apply Coupon...
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandText = "usp_PP_TJobEntry_ApplyCoupon";
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand.CommandType = CommandType.StoredProcedure;

            SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.ExecuteNonQuery();
        }


        private void JobEntry_Add_FaceBow_Product(string varTransactionnumber, int varJobEntryID, int varReferenceID, int varCustomerID, int varSituationID)
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_PP_TJobEntry_Add_FaceBow_Product";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                throw;
            }
        }



        public DataSet get_CustomerDetail
            (
                int PatientID,
                int ReferenceID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_SA_TPatientEntry_CustomerDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientID", PatientID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", ReferenceID);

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

        public List<PP_TJobEntry_OtherInfoDTO> Search_Other_Information_Aligners
  (
            int varPatientEntryID,
           int varPatientEntryReferenceID,
           int varProductID,
           int JobDesignID, int varStepID

  )
        {
            DataSet returnDataSet = new DataSet();
            DataTable dtTable = new DataTable();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_OtherInfo_Aligners";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientEntryID", varPatientEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientReferenceID", varPatientEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DesignID", JobDesignID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StepID", varStepID);
                SQL_MyDataAdapter.Fill(returnDataSet);
                if (returnDataSet != null)
                    dtTable = returnDataSet.Tables[0];
                List<PP_TJobEntry_OtherInfoDTO> objOtherInfoDTO = dtTable.DataTableToList<PP_TJobEntry_OtherInfoDTO>();
                return objOtherInfoDTO;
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

        }


        public DataSet Search_Other_Information_VirtualSetup
            (
                int varJobEntryID,
               string ImpressionNo,
               int PatientEntryID,
               int PatientReferenceID

            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_select_SA_TJobEntryDetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpressionNo", ImpressionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientEntryID", PatientEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PatientReferenceID", PatientReferenceID);

                SQL_MyDataAdapter.Fill(returnDataSet);
                return returnDataSet;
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

        }

        public bool Get_fn_SA_TJobEntry_Aligners(int varPatientEntryID, int varPatientReferenceID, int varJobEntryID, int varJobEntryReferenceID)
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[Fn_SA_TJobEntry_Aligners](" + varPatientEntryID + "," + varPatientReferenceID + "," + varJobEntryID + "," + varJobEntryReferenceID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = false;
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


        public int JobEntry_AdditionalInformation(JobEntry_RelatedInfo AdditionalInformation, int varJobentryID, int varReferenceID, SqlTransaction SQL_MyTran, int varLoginUserID)
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_PP_TJobEntry_RelatedInfo";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@Production_DueDate", AdditionalInformation.ExpectedDeliveryDate_new);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobentryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CorrectionTypeID", AdditionalInformation.cmbCorrectionTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@IsImplantCompany", AdditionalInformation.chkISImplantCompany);
                SQL_MyCommand.Parameters.AddWithValue("@chkAlginate", AdditionalInformation.chkAlginate);
                SQL_MyCommand.Parameters.AddWithValue("@chkRubberBase", AdditionalInformation.chkRubberBase);

                SQL_MyCommand.Parameters.AddWithValue("@ImpressionPost", AdditionalInformation.txtImpressionPost);
                SQL_MyCommand.Parameters.AddWithValue("@LabAnalog", AdditionalInformation.txtLabAnalog);
                SQL_MyCommand.Parameters.AddWithValue("@Implant", AdditionalInformation.txtImplant);

                SQL_MyCommand.Parameters.AddWithValue("@PreRxNo", AdditionalInformation.PreRxNo);
                SQL_MyCommand.Parameters.AddWithValue("@DB_EmployeeID", AdditionalInformation.DB_EmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@ChargeRedoCase", AdditionalInformation.chargeRedoCase);
                SQL_MyCommand.Parameters.AddWithValue("@ChargeRedoCaseID", AdditionalInformation.chargeRedoCaseID);
                SQL_MyCommand.Parameters.AddWithValue("@CaseEntryNo", AdditionalInformation.CaseEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

                SQL_MyCommand.Parameters.AddWithValue("@PlanTypeID", AdditionalInformation.PlanTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@IsProductPriceChange", AdditionalInformation.chkIsProductPriceChange);
                
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Connection = SQL_MyTran.Connection;


                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch
            {
                returnval = -1;
            }
            return returnval;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_PP_GetImpressionDetails
          (
               string ImpressionNo,
               int varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter
          )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_JobEntry_InternalRedo";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpressionNo", ImpressionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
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
                objLogin_Information = null;
            }
        }




        public DataSet Search_ImplantCaseDetail
    (
     int varImplantCaseID,
     int varSituationID,
     int varJobEntryID,
     int varReferenceID
    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_select_PP_TJobEntry_ImplantEntry";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImplantCompanyID", varImplantCaseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryRefID", varReferenceID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

            return returnDataSet;
        }


        public int BulkInsert_PP_TJobEntry_ImplantEntry
    (
        int varJobEntryID,
       int varJobEntryReferenceID,
       int CreatedbyID,
       DataSet PP_TJobEntry_ImplantEntryDetail,
       SqlTransaction SQL_MyTran
    )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows.Count; i++)
                {
                    //if (Convert.ToBoolean(PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows[i]["Select"].ToString()) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "Usp_insert_PP_TJobEntry_ImplantEntry";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@ImplantCompanyID", Convert.ToInt32(PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows[i]["ImplantCompanyID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@SelectedImplantEntry", PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows[i]["ImplantDetails"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", CreatedbyID);
                        SQL_MyCommand.Parameters.AddWithValue("@ImplantEntryID", Convert.ToInt32(PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows[i]["ImplantEntryID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@Select", Convert.ToBoolean(PP_TJobEntry_ImplantEntryDetail.Tables[0].Rows[i]["Select"].ToString()));

                        SQL_MyCommand.Transaction = SQL_MyTran;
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
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            return returnval;
        }


        public DataSet Search_CaseEntry_Details
        (
            string TransactionNumber,
            int varSituationID
        )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_PP_TCaseEntry_JobEntry";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", TransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        // public int Insert_PP_TJobEntry_RejectAndQuery
        //(
        //     string varImpression,
        //     string CheckListRemark,
        //     string CaseEntryNo,
        //     int SituationID,
        //     int LoginUserID,
        //     out string varQueryNo
        //)
        // {
        //     int returnVal = 0;
        //     try
        //     {
        //         SQL_MyCommand = new SqlCommand();
        //         SQL_MyCommand.CommandText = "Usp_Select_PP_TJobEntry_RejectAndQuery";
        //         SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //         SQL_MyCommand.CommandType = CommandType.StoredProcedure;

        //         SQL_MyCommand.Parameters.AddWithValue("@JobEntryNo", varImpression);
        //         SQL_MyCommand.Parameters.AddWithValue("@CheckListRemark", CheckListRemark);
        //         SQL_MyCommand.Parameters.AddWithValue("@CaseEntryNo", CaseEntryNo);
        //         SQL_MyCommand.Parameters.AddWithValue("@SituationID", SituationID);
        //         SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", LoginUserID);

        //         SQL_MyCommand.Parameters.Add(new SqlParameter("@QueryNo", SqlDbType.NVarChar, 20));
        //         SQL_MyCommand.Parameters["@QueryNo"].Direction = ParameterDirection.Output;

        //         SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //         if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //         {
        //             SQL_MyCommand.Connection.Open();
        //         }
        //         SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
        //         SQL_MyCommand.Transaction = SQL_MyTran;

        //         SQL_MyCommand.ExecuteNonQuery();

        //         varQueryNo = SQL_MyCommand.Parameters["@QueryNo"].Value.ToString();

        //         if (returnVal == 0)
        //         {
        //             SQL_MyCommand.Transaction.Commit();
        //         }
        //         else
        //         {
        //             SQL_MyCommand.Transaction.Rollback();
        //         }
        //     }
        //     catch (SqlException ex)
        //     {
        //         returnVal = ex.Number;
        //         SQL_MyCommand.Transaction.Rollback();
        //     }
        //     catch
        //     {
        //         returnVal = -1;
        //         SQL_MyCommand.Transaction.Rollback();
        //     }
        //     finally
        //     {
        //         if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //         {
        //             SQL_MyCommand.Connection.Dispose();
        //         }
        //     }
        //     return returnVal;
        // }

        public int Insert_PP_TJobEntry_RejectAndQuery
    (
            string varImpression,
            string CheckListRemark,
            string CaseEntryNo,
            int SituationID,
            int LoginUserID,
            out string varQueryNo,
            string Path
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "Usp_Select_PP_TJobEntry_RejectAndQuery";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JobEntryNo", varImpression);
                SQL_MyCommand.Parameters.AddWithValue("@CheckListRemark", CheckListRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CaseEntryNo", CaseEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", SituationID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@Path", Path);


                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@QueryNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@QueryNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                // SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                // SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varQueryNo = SQL_MyCommand.Parameters["@QueryNo"].Value.ToString();
                // SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varQueryNo = "";
                //  SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varQueryNo = "";
                // SQL_MyCommand.Transaction.Rollback();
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


        public string Send_SMS_For_PreRX(int varCustomerID, int varBranchID, int varDoctorID, string PreRxNo, string Source,
                            short varSoftwareSubComponentID, DateTime varExpectedDeliveryDate, string JobEntryNo, string varPatient,
                            string OrganizationUnit, DateTime varTransactiondate, string LoginUser,
                            int JobEntryID, int ReferenceID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //DataSet setupForOU = new DataSet();
            //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, JobEntryNo, null);

            //DataSet ds = new DataSet();

            //string SMSMessageTemplate = "";
            //int CityID = 0;

            ////if (Source == "Job Entry" && PreRxNo != "")
            ////{
            //DataSet dsMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageTextForJObEntryandJobIn(varCustomerID, null);
            ////    if (dsMessageTemplate != null && dsMessageTemplate.Tables[0].Rows.Count != 0)
            ////    {
            ////        SMSMessageTemplate = dsMessageTemplate.Tables[0].Rows[0]["SMSFormatForJobEntry"].ToString();
            //CityID = Convert.ToInt32(dsMessageTemplate.Tables[0].Rows[0]["CityID"].ToString());
            ////    }
            ////    else
            ////    {
            ////        SMSMessageTemplate = "";
            ////        CityID = 0;
            ////    }
            ////}
            ////if (PreRxNo != "")
            //{
            //    SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, null);
            //    //CityID = 0;
            //}

            //DateTime varDeliveryDate = new DateTime();
            //DateTime varDeliveryDate1 = new DateTime();
            ////= varExpectedDeliveryDate;

            //if (varExpectedDeliveryDate != null) //City 54 is Mumbai
            //{
            //    varDeliveryDate1 = varExpectedDeliveryDate;
            //    var time = varExpectedDeliveryDate.ToString("hh");
            //    if (Convert.ToInt32(time) == 8)
            //    {
            //        if (varExpectedDeliveryDate.AddDays(1).ToString("dddd") == "Sunday")
            //        {
            //            varDeliveryDate = varExpectedDeliveryDate.AddDays(2);
            //        }
            //        else
            //        {
            //            varDeliveryDate = varExpectedDeliveryDate.AddDays(1);
            //        }

            //    }
            //    else
            //    {
            //        varDeliveryDate = varExpectedDeliveryDate;
            //    }
            //}
            //else
            //{
            //    varDeliveryDate = varExpectedDeliveryDate;
            //}

            //string varSETUPOUNAME = "";
            //int varSETUPOUID = 0;
            //if (setupForOU.Tables[0].Rows.Count != 0)
            //{
            //    varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
            //    varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
            //}
            //if (!String.IsNullOrEmpty(SMSMessageTemplate) && (Skip_SMS_Email_From_JobEntry(JobEntryID, ReferenceID) == false))
            //{
            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);

            //    SMSMessageTemplate = SMSMessageTemplate.Replace("<<OU_NAME>>", varSETUPOUNAME); //Vivek//varOUName

            //    if (CityID != 650)
            //    {
            //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DUE_DATE>>", varDeliveryDate1.ToString("dd MMM")); //Sudhir//varOUName
            //    }
            //    else
            //    {
            //        DateTime varDate = Convert.ToDateTime(Get_Next_Working_Day(varDeliveryDate1));
            //        SMSMessageTemplate = SMSMessageTemplate.Replace("<<DUE_DATE>>", varDate.ToString("dd MMM")); //Sudhir//varOUName
            //    }


            //    SMSMessageTemplate = SMSMessageTemplate.Replace("(Date)", varDeliveryDate.ToString("dd-MM-yyyy hh:mm tt"));
            //    SMSMessageTemplate = SMSMessageTemplate.Replace("(patient)", varPatient);
            //    SMSMessageTemplate = SMSMessageTemplate.Replace("(Company)", OrganizationUnit);


            //    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
            //    objSMSTransactionDTO.TransactionNumber = JobEntryNo;
            //    objSMSTransactionDTO.CustomerID = varCustomerID;
            //    objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek//varLoginOrganizationUnitID;
            //    objSMSTransactionDTO.SituationDescription = "Job Entry";
            //    objSMSTransactionDTO.ScheduledOn = varTransactiondate;
            //    objSMSTransactionDTO.SMSTypeID = 1;
            //    objSMSTransactionDTO.MessageText = SMSMessageTemplate;
            //    objSMSTransactionDTO.SentStatus = false;
            //    objSMSTransactionDTO.CreatedBy = LoginUser;
            //    objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
            //    objSMSTransactionDTO.BranchID = varBranchID;
            //    objSMSTransactionDTO.JobEntryNo = JobEntryNo;
            //    objSMSTransactionDTO.DoctorID = varDoctorID;
            //    SearchResult = BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
            //    return "";
            //}
            JobEntry_Email_Insert(JobEntryID, ReferenceID, "Job Entry",3036);
            return "";
        }


        public int JobEntry_Email_Insert(int varJobentryID, int varReferenceID, string varEntrySource, int varSSCID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_Send_Mail_or_SMS_JobEntry";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobentryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EntrySource", varEntrySource);                
                SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.ExecuteNonQuery();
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

        public int JobEntry_Post_Insert_Activity(int varJobentryID, int varReferenceID, string varEntrySource, bool varInsertUpdate, int varSSCID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "Usp_PP_TJobEntry_Post_Insert_Activity";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobentryID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@EntrySource", varEntrySource);
                SQL_MyCommand.Parameters.AddWithValue("@InsertUpdate", varInsertUpdate);
                SQL_MyCommand.Parameters.AddWithValue("@SSCID", varSSCID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.ExecuteNonQuery();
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



        public bool Skip_SMS_Email_From_JobEntry(int varJobEntryID, int varJobEntryReferenceID)
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_Skip_SMS_Email_From_JobEntry](" + varJobEntryID + "," + varJobEntryReferenceID + "," + 0 + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = false;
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


        public DateTime? Get_Next_Working_Day(DateTime dateTime)
        {

            DateTime? varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[get_Next_Working_Day]('" + dateTime + "')";

                varRetValue = Convert.ToDateTime(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = null;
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