using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using System.Net;
using System.Web.UI;
using System.Configuration;
using BL_Common;

namespace BL_TicketManagement
{
    public class TM_TTicketRegister
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        DataSet SQL_ReportDataSet;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                byte varLanguageID,
                int varNumberingsystemDetailID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varCustomerID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                string varSubject,
                int varTicketTypeId,
                int varPriorityID,
                int varDepartment,
                int varStatusID,
                int varTicketSourceID,
                int varEmployeeID,
                int varDeliveryDays,
                string varDescription,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                bool varRestrictProcess,
                string varCheckListRemark,
                DateTime varDueDateTime,
                string varImpressionNo,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_Checklist_Information,
                BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO,
                bool MailToSend,
                int varEmpID,
                out string varTicketRegisterTransactionNumber,
                List<RestrictProcessDTO> SQL_MyDataSet_RestrictProcessDTO,
                string AlternateNo,
                string OrganizationUnit,
                int varQueryActionID
             )
        {
            int returnval = 0;
            int varTicketRegisterID = 0;
            int varTicketRegisterReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                Guid emailAttachmentID = Guid.NewGuid();
                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("EmailAttachmentsID", emailAttachmentID));

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyCommand.Parameters.AddWithValue("@TicketTypeId", varTicketTypeId);
                SQL_MyCommand.Parameters.AddWithValue("@PriorityID", varPriorityID);
                SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", varDepartment);
                SQL_MyCommand.Parameters.AddWithValue("@AuthorizerequeryEmpID", varEmpID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@TicketSourceID", varTicketSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryDays", varDeliveryDays);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@RestrictProcess", varRestrictProcess);
                SQL_MyCommand.Parameters.AddWithValue("@CheckListRemark", varCheckListRemark);
                SQL_MyCommand.Parameters.AddWithValue("@QueryActionID", varQueryActionID);


                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@DueDateTime", varDueDateTime);
                SQL_MyCommand.Parameters.AddWithValue("@IsMailSent", MailToSend);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TicketRegisterTransactionNumber", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TicketRegisterTransactionNumber"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Parameters.Add(new SqlParameter("@TicketRegisterID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@TicketRegisterID"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TicketRegisterReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@TicketRegisterReferenceID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varTicketRegisterTransactionNumber = SQL_MyCommand.Parameters["@TicketRegisterTransactionNumber"].Value.ToString();
                varTicketRegisterID = Convert.ToInt32(SQL_MyCommand.Parameters["@TicketRegisterID"].Value);
                varTicketRegisterReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@TicketRegisterReferenceID"].Value);

                if (tm_TTicketRegister_OtherInfoDTO != null && returnval == 0)
                {
                    tm_TTicketRegister_OtherInfoDTO.CreatedByID = varCreatedbyID;
                    tm_TTicketRegister_OtherInfoDTO.ModifiedByID = varModifyByID;
                    tm_TTicketRegister_OtherInfoDTO.TransactionNo = varTicketRegisterTransactionNumber;
                    returnval = Save_Other_Information(tm_TTicketRegister_OtherInfoDTO, SQL_MyTran);
                }

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varTicketRegisterID, varTicketRegisterReferenceID, varCreatedbyID,
                        varTicketRegisterTransactionNumber, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnval == 0)
                {
                    returnval = Save_TicketRegister_Checklist_Information(varSoftwareSubComponentID, varTicketRegisterID, varTicketRegisterReferenceID, varCreatedbyID,
                        varTicketRegisterTransactionNumber, SQL_MyDataSet_Checklist_Information, SQL_MyTran);
                }

                if (returnval == 0 && varRestrictProcess == false)
                {
                    returnval = Insert_RestrictProcessDTO(SQL_MyDataSet_RestrictProcessDTO, varModifyByID, varTicketRegisterID, varTicketRegisterReferenceID, SQL_MyTran);
                }
                if (returnval == 0)
                {
                    //try
                    //{
                    //    // Fire Base
                    //    if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                    //    {
                    //        // add new query on firebase...
                    //        DataSet NewQueryrRegistration_Mobile = new BL_Common.Form_Common_Method().NewQueryrRegistration_Mobile(Convert.ToString(varTicketRegisterTransactionNumber), varCustomerID, SQL_MyTran);

                    //        if (NewQueryrRegistration_Mobile.Tables[0].Rows.Count > 0)
                    //        {
                    //            string varQuery = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Query"].ToString();
                    //            string varCreatedby = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Createdby"].ToString();
                    //            string varQuerybyID = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["CreatedbyID"].ToString();
                    //            varQuerybyID = varQuerybyID + "-0";
                    //            string varQueryDate = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["QueryDate"].ToString();
                    //            BL_Common.Form_Common_Method.Set_Query_Firebase("Post", varTicketRegisterTransactionNumber, varQuery, varQuerybyID, varCreatedby, varQueryDate, null, "Text", false);

                    //            DataSet NewQueryrRegistration_Att = new BL_Common.Form_Common_Method().NewQueryrRegistration_Attachments(Convert.ToString(varTicketRegisterTransactionNumber), SQL_MyTran);

                    //            for (int i = 0; i < NewQueryrRegistration_Att.Tables[0].Rows.Count; i++)
                    //            {
                    //                string varMessageType = NewQueryrRegistration_Att.Tables[0].Rows[0]["FileType"].ToString();
                    //                string varURL = NewQueryrRegistration_Att.Tables[0].Rows[0]["VirtualFilePath"].ToString();
                    //                BL_Common.Form_Common_Method.Set_Query_Firebase("Post", varTicketRegisterTransactionNumber, "File", varQuerybyID, varCreatedby, varQueryDate, varURL, varMessageType, true);
                    //            }

                    //            DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(varTicketRegisterTransactionNumber), 9005, 0, SQL_MyTran, "");
                    //            if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                    //            {
                    //                for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                    //                {
                    //                    try
                    //                    {
                    //                        BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                    //                        Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                    //                        Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                    //                        Message_DTP_new.Page = "ChatPage";
                    //                        Message_DTP_new.Params = Convert.ToString(varTicketRegisterTransactionNumber);
                    //                        Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);
                    //                        Message_DTP_new.Badge = 0;
                    //                        Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                    //                        Message_DTP_new.OnlyData = false;
                    //                        Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);

                    //                        new BL_Common.Form_Common_Method().SetBadge_OnFirebase(Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"].ToString()), "Query", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]),
                    //                             Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]), "CommunicationCount", Convert.ToInt32(NewQueryrRegistration_Mobile.Tables[0].Rows[0]["BranchID"].ToString()), Message_DTP_new);

                    //                        new BL_Common.Form_Common_Method().NewQuery_OnFirebase("NewQueryEvent", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]), NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Transactionnumber"].ToString(),
                    //                            NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Doctor"].ToString(), NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Patient"].ToString(), NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString(),
                    //                            NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ReferenceEntryNo"].ToString(), Convert.ToInt32(NewQueryrRegistration_Mobile.Tables[0].Rows[0]["BranchID"].ToString()));
                    //                    }
                    //                    catch (Exception)
                    //                    {
                    //                    }
                    //                }
                    //                //try
                    //                //{
                    //                //    string responseLine1 = new BL_Common.Form_Common_Method().notification(
                    //                //        varTicketRegisterTransactionNumber,
                    //                //        PendingNotification_Mobile.Tables[0].Rows[0]["URL"].ToString(),
                    //                //        PendingNotification_Mobile.Tables[0].Rows[0]["OneSignalAppID"].ToString(),
                    //                //        PendingNotification_Mobile.Tables[0].Rows[0]["RESTAPIKey"].ToString(),
                    //                //        PendingNotification_Mobile.Tables[0].Rows[0]["PlayersID"].ToString(),
                    //                //        PendingNotification_Mobile.Tables[0].Rows[0]["Message"].ToString());
                    //                //}
                    //                //catch (Exception)
                    //                //{
                    //                //}
                    //            }

                    //        }
                    //    }

                    //}
                    //catch
                    //{
                    //    returnval = 0;
                    //}
                }
                if (returnval == 0)
                {
                    if (MailToSend)
                    {
                        #region SMS / Email Transaction Code - Vikash
                        //Added by VIkash to save the details to SMS Transaction 
                        //Find the message Text then replace the tags.

                        #region Code to hit the DB details for SMS and Email
                        //string varReferenceEntryNo = string.Empty, varToothStructure = string.Empty, 
                        string varPatient = string.Empty;
                        BL_Common.CommonDisplayDTO commonDisplayDTO = new BL_Common.CommonDisplayDTO();
                        commonDisplayDTO.SituationID = 3;//Job Entry Information
                        commonDisplayDTO.ID = varJobEntryID;
                        commonDisplayDTO.ProductID = 0;// 
                        commonDisplayDTO.ReferenceID = varJobEntryReferenceID;
                        DataSet dsCommon = new BL_Common.Form_Common_Method().Get_DisplayTable(commonDisplayDTO, SQL_MyTran);

                        if (dsCommon != null && dsCommon.Tables[0].Rows.Count > 0)
                        {
                            varPatient = Convert.ToString(dsCommon.Tables[0].Rows[0]["Patient"]);
                            //varReferenceEntryNo = Convert.ToString(dsCommon.Tables[0].Rows[0]["ReferenceEntryNo"]);
                        }
                        #endregion

                        //string SMSMessageTemplate = "Dear Customer,We have raised a query for patient - <<PATIENT_NAME>> <<ALTJOB_NO>> .Our technician will call you regarding this shortly.Thanks";
                        //string SMSMessageTemplate = "Dear <<DOCTOR>>,Your case for <<PATIENT NAME>>, has been raised for a query. Please check your email for further details. Our technician will call you shortly.";
                        string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID, SQL_MyTran);
                        if (!String.IsNullOrEmpty(SMSMessageTemplate))
                        {
                            if (dsCommon != null)
                            {
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                SMSMessageTemplate = SMSMessageTemplate.Replace("<<COMPANY_NAME>>", OrganizationUnit);

                                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                                objSMSTransactionDTO.TransactionNumber = varTicketRegisterTransactionNumber;
                                objSMSTransactionDTO.CustomerID = varCustomerID;
                                objSMSTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                                //objSMSTransactionDTO.MobileNumber = "7498479074";
                                objSMSTransactionDTO.SituationDescription = "Query Registration";
                                objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                                //objSMSTransactionDTO.SentOn = DateTime.Now;
                                objSMSTransactionDTO.SMSTypeID = 1;
                                objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                                objSMSTransactionDTO.SentStatus = false;
                                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                                objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                                objSMSTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                                objSMSTransactionDTO.JobEntryNo = varImpressionNo;
                                objSMSTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);
                                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                            }
                        }

                        #endregion

                        #region New Email Code - Vikash
                        string EmailMessageTemplate = string.Empty;
                        if (string.IsNullOrEmpty(varCheckListRemark))
                        {
                            // string EmailMessageTemplate = "Dear <<DOCTOR>>,<br><br>A query has been raised regarding your case for Patient - <<PATIENT_NAME>>. Please find the details below:<br><<IMPRESSION_NOT_CLEAR>> <<OCCLUSAL_CLEARANCE>> <<IMPLANT_PARTS_NEEDED>> <<UNDERCUT>> <<SHADES>> <<REDO_REASON>> <<PHOTOS_REQUIRED>> <<CONFIRM_PREPERATION>> <<CONFIRM_BITE_REGISTRATION>> <<BITE_REGISTRATION_NEEDED>> <<ATT_IMG>> <br><br>Kindly respond promptly to avoid any delays with the case.<br><br>Thank you for being a valued member of <<OU_NAME>>.";
                            EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText(varSoftwareSubComponentID, SQL_MyTran);
                            if (!String.IsNullOrEmpty(EmailMessageTemplate))
                            {
                                if (dsCommon != null)
                                {
                                    bool tagAttImgToShow = false;
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OU_NAME>>", objLogin_Information.LoginOrganizationUnit);
                                    if (tm_TTicketRegister_OtherInfoDTO.Void || tm_TTicketRegister_OtherInfoDTO.RepeatImpression || tm_TTicketRegister_OtherInfoDTO.Mesial || tm_TTicketRegister_OtherInfoDTO.Distal || tm_TTicketRegister_OtherInfoDTO.Buccal || tm_TTicketRegister_OtherInfoDTO.Lingual)
                                    {
                                        tagAttImgToShow = true;
                                        //Impression not clear case 
                                        string strMargin = " / Margin not readable <<Mesial>><<Distal>><<Buccal>><<Lingual>>";
                                        string strImpNotClear = "<ul><li>Impression not clear - has a <<Void>><<RepeatImpression>><<Margin>>, please provide a new impression.</li></ul>";
                                        strImpNotClear = (tm_TTicketRegister_OtherInfoDTO.Void) ? strImpNotClear.Replace("<<Void>>", "Void") : strImpNotClear.Replace("<<Void>>", "");
                                        strImpNotClear = (tm_TTicketRegister_OtherInfoDTO.RepeatImpression) ? strImpNotClear.Replace("<<RepeatImpression>>", " / Repeat Impression") : strImpNotClear.Replace("<<RepeatImpression>>", "");
                                        if (tm_TTicketRegister_OtherInfoDTO.Mesial || tm_TTicketRegister_OtherInfoDTO.Distal || tm_TTicketRegister_OtherInfoDTO.Buccal || tm_TTicketRegister_OtherInfoDTO.Lingual)
                                        {
                                            strMargin = (tm_TTicketRegister_OtherInfoDTO.Mesial) ? strMargin.Replace("<<Mesial>>", "M") : strMargin.Replace("<<Mesial>>", "");
                                            strMargin = (tm_TTicketRegister_OtherInfoDTO.Distal) ? strMargin.Replace("<<Distal>>", "-D") : strMargin.Replace("<<Distal>>", "");
                                            strMargin = (tm_TTicketRegister_OtherInfoDTO.Buccal) ? strMargin.Replace("<<Buccal>>", "-B") : strMargin.Replace("<<Buccal>>", "");
                                            strMargin = (tm_TTicketRegister_OtherInfoDTO.Lingual) ? strMargin.Replace("<<Lingual>>", "-L") : strMargin.Replace("<<Lingual>>", "");
                                            strImpNotClear = strImpNotClear.Replace("<<Margin>>", strMargin);
                                        }
                                        else
                                        {
                                            strImpNotClear = strImpNotClear.Replace("<<Margin>>", "");
                                        }
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPRESSION_NOT_CLEAR>>", strImpNotClear);// + "<br>");

                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPRESSION_NOT_CLEAR>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.PrepAdjustment || tm_TTicketRegister_OtherInfoDTO.AdjustOpposing || tm_TTicketRegister_OtherInfoDTO.MetalSpot || tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly || tm_TTicketRegister_OtherInfoDTO.Facing)
                                    {
                                        tagAttImgToShow = true;
                                        //Occlusal Clearance case
                                        string strSelOcclusal = "<ol style='list-style-type: circle'><<PrepAdjustment>><<AdjustOpposing>><<MetalSpot>><<MetalOcclusionOnly>><<Facing>></ol>";
                                        string strOcclusalClearCase = "<ul><li>Occlusal clearance is insufficient. Given below are the options available to resolve the issue:<br><<Occlusal>></li></ul> ";
                                        strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.PrepAdjustment) ? strSelOcclusal.Replace("<<PrepAdjustment>>", "<li>Prep adjustment with Reduction coping</li>") : strSelOcclusal.Replace("<<PrepAdjustment>>", "");
                                        strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.AdjustOpposing) ? strSelOcclusal.Replace("<<AdjustOpposing>>", "<li>Adjust Opposing</li>") : strSelOcclusal.Replace("<<AdjustOpposing>>", "");
                                        strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.MetalSpot) ? strSelOcclusal.Replace("<<MetalSpot>>", "<li>Metal Spot</li>") : strSelOcclusal.Replace("<<MetalSpot>>", "");
                                        strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly) ? strSelOcclusal.Replace("<<MetalOcclusionOnly>>", "<li>Metal Occlusion Only</li>") : strSelOcclusal.Replace("<<MetalOcclusionOnly>>", "");
                                        strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.Facing) ? strSelOcclusal.Replace("<<Facing>>", "<li>Facing (Porcelain Buccal Only)</li>") : strSelOcclusal.Replace("<<Facing>>", "");
                                        strOcclusalClearCase = strOcclusalClearCase.Replace("<<Occlusal>>", strSelOcclusal);
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<OCCLUSAL_CLEARANCE>>", strOcclusalClearCase);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<OCCLUSAL_CLEARANCE>>", "");
                                    }

                                    if (tm_TTicketRegister_OtherInfoDTO.Abutment || tm_TTicketRegister_OtherInfoDTO.Analog)
                                    {
                                        //Implants Parts needed
                                        string strImplants = "<ul><li>Please provide appropriate <<Abutment>> <<ABSPLIT>> <<Analog>> for the case. If you would like us to order the same for you kindly let us know.</li></ul>";
                                        strImplants = (tm_TTicketRegister_OtherInfoDTO.Abutment) ? strImplants.Replace("<<Abutment>>", "Abutment") : strImplants.Replace("<<Abutment>>", "");
                                        strImplants = (tm_TTicketRegister_OtherInfoDTO.Analog) ? strImplants.Replace("<<Analog>>", "Analog") : strImplants.Replace("<<Analog>>", "");
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPLANT_PARTS_NEEDED>>", strImplants);// + "<br>");
                                        if (tm_TTicketRegister_OtherInfoDTO.Abutment && tm_TTicketRegister_OtherInfoDTO.Analog)
                                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<ABSPLIT>>", "/");
                                        else
                                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<ABSPLIT>>", "");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPLANT_PARTS_NEEDED>>", "");
                                    }

                                    if (tm_TTicketRegister_OtherInfoDTO.MetalTryIn || tm_TTicketRegister_OtherInfoDTO.ReductionCoping || tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed || tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression)
                                    {
                                        tagAttImgToShow = true;
                                        //Path of insertion (Undercut)
                                        string strSelUndercut = "<ol style='list-style-type: circle'><<MetalTryIn>><<ReductionCoping>><<AdjPrepMarkRed>><<ucRepeatImpression>></ol>";
                                        string strUndercut = "<ul><li>The preparations have undercuts and we are unable to create an appropriate path of insertion. Given below are the options available to resolve the issue:<br><<Undercut>></li></ul>";
                                        strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.MetalTryIn) ? strSelUndercut.Replace("<<MetalTryIn>>", "<li>Metal Try-In</li>") : strSelUndercut.Replace("<<MetalTryIn>>", "");
                                        strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.ReductionCoping) ? strSelUndercut.Replace("<<ReductionCoping>>", "<li>Reduction Coping</li>") : strSelUndercut.Replace("<<ReductionCoping>>", "");
                                        strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed) ? strSelUndercut.Replace("<<AdjPrepMarkRed>>", "<li>Adjust Preparation & Mark in Red</li>") : strSelUndercut.Replace("<<AdjPrepMarkRed>>", "");
                                        strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression) ? strSelUndercut.Replace("<<ucRepeatImpression>>", "<li>Repeat Impression</li>") : strSelUndercut.Replace("<<ucRepeatImpression>>", "");
                                        strUndercut = strUndercut.Replace("<<Undercut>>", strSelUndercut);
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT>>", strUndercut);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.Shade || tm_TTicketRegister_OtherInfoDTO.StumpShade)
                                    {
                                        //Shade or Stump Shade
                                        string strShades = "<ul><li>Please provide appropriate <<Shade>> <<SHSPLIT>> <<StumpShade>> for the case.</li></ul>";
                                        strShades = (tm_TTicketRegister_OtherInfoDTO.Shade) ? strShades.Replace("<<Shade>>", "Shade") : strShades.Replace("<<Shade>>", "");
                                        strShades = (tm_TTicketRegister_OtherInfoDTO.StumpShade) ? strShades.Replace("<<StumpShade>>", "Stump Shade") : strShades.Replace("<<StumpShade>>", "");
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHADES>>", strShades);// + "<br>");
                                        if (tm_TTicketRegister_OtherInfoDTO.Shade && tm_TTicketRegister_OtherInfoDTO.StumpShade)
                                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHSPLIT>>", "/");
                                        else
                                            EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHSPLIT>>", "");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHADES>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.RedoReason)
                                    {
                                        //Redo Reason
                                        string strRedoReason = "<ul><li>Please provide appropriate Redo reason for the case.</li></ul>";
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<REDO_REASON>>", strRedoReason);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<REDO_REASON>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.PhotosRequired)
                                    {
                                        //Photos Required
                                        string strPhotosReq = "<ul><li>Please provide photos for the case.</li></ul>";
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<PHOTOS_REQUIRED>>", strPhotosReq);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<PHOTOS_REQUIRED>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation)
                                    {
                                        //Confirm preperation 
                                        tagAttImgToShow = true;
                                        string strConfirmPrep = "<ul><li>Kindly confirm the tooth number to be fabricated, as we see an additional tooth prepped which has not been mentioned on the Rx.</li></ul>";
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_PREPERATION>>", strConfirmPrep);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_PREPERATION>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration)
                                    {
                                        //Confirm Bite Registration
                                        string strConfirmBiteReg = "<ul><li>Please view the attached pictures and confirm the mounting as per the bite registration provided for the case.</li></ul>";
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_BITE_REGISTRATION>>", strConfirmBiteReg);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_BITE_REGISTRATION>>", "");
                                    }
                                    if (tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded)
                                    {
                                        //Bite registration needed
                                        string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<BITE_REGISTRATION_NEEDED>>", strBiteRegNeeded);// + "<br>");
                                    }
                                    else
                                    {
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<BITE_REGISTRATION_NEEDED>>", "");
                                    }
                                    if (tagAttImgToShow)
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<ATT_IMG>>", "Kindly refer to the attached photos and let us know how would you like us to proceed.");
                                    else
                                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<ATT_IMG>>", "");

                                }
                            }
                        }
                        else
                        {
                            EmailMessageTemplate = varCheckListRemark;
                        }
                        //Database insertion code
                        BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                        //objEmailTransactionDTO.EmailTo = "vikash.jaiswal@ecgplus.com";
                        //objEmailTransactionDTO.EmailToName = "Vikash Jaiswal";
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                        {
                            objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;// Guid.NewGuid();
                        }
                        objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                        objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                        objEmailTransactionDTO.EmailCC = "";
                        objEmailTransactionDTO.EmailBcc = "";
                        objEmailTransactionDTO.Subject = "Query on Patient # " + varPatient + " & Alt no. # " + AlternateNo;//"Query Registration Email For Impression No. " + varImpressionNo;
                        objEmailTransactionDTO.MessageText = EmailMessageTemplate;//Get the message from Email Template Table
                        objEmailTransactionDTO.ScheduledOn = varTransactiondate;
                        objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                        objEmailTransactionDTO.EmailTypeID = 1;
                        objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
                        objEmailTransactionDTO.OrganisationUnitID = varLoginOrganizationUnitID;
                        objEmailTransactionDTO.SituationDescription = "Query Registration";
                        objEmailTransactionDTO.TransactionNumber = varTicketRegisterTransactionNumber;
                        objEmailTransactionDTO.CustomerID = varCustomerID;
                        objEmailTransactionDTO.BranchID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["BranchID"]);
                        objEmailTransactionDTO.JobEntryNo = varImpressionNo;
                        objEmailTransactionDTO.DoctorID = Convert.ToInt32(dsCommon.Tables[0].Rows[0]["DoctorID"]);

                        BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                        #endregion
                    }
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }

                InsertComments(varReferenceID, varCreatedbyID, varTicketRegisterTransactionNumber);
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTicketRegisterTransactionNumber = "";
                varTicketRegisterID = 0;
                varTicketRegisterReferenceID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnval = -1;
                varTicketRegisterTransactionNumber = "";
                varTicketRegisterID = 0;
                varTicketRegisterReferenceID = 0;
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

        private void InsertComments(int varReferenceID, int varCreatedbyID, string varTicketRegisterTransactionNumber)
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister_Response_System";
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
            SQL_MyCommand.Transaction = SQL_MyTran;
            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", 9005);
            SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
            SQL_MyCommand.Parameters.AddWithValue("@ChecklistRemark", "Mail sent from Labguru for Query");
            SQL_MyCommand.Parameters.AddWithValue("@ResponseDate", Convert.ToDateTime(System.DateTime.Now.Date));
            SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
            SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }

            SQL_MyCommand.ExecuteNonQuery();
        }

        /*
        public int Update
            (
                short varSoftwareSubComponentID,
                int varTicketRegisterID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varCustomerID,
                int varJobEntryID,
                int varJobEntryReferenceID,
                string varSubject,
                int varTicketTypeId,
                int varPriorityID,
                int varStatusID,
                int varTicketSourceID,
                int varEmployeeID,
                int varDeliveryDays,
                string varDescription,
                short varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information
               )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_TM_TTicketRegister";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyCommand.Parameters.AddWithValue("@TicketTypeId", varTicketTypeId);
                SQL_MyCommand.Parameters.AddWithValue("@PriorityID", varPriorityID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@TicketSourceID", varTicketSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryDays", varDeliveryDays);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription); 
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

                //if (returnVal == 0)
                //{
                //    returnVal = Save_Detail_Information(varSoftwareSubComponentID, varTicketRegisterID, varReferenceID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_ToothDetail_Information, SQL_MyDataSet_StageDetail_Information, SQL_MyDataSet_Tooth_MultipleShade_Detail_Information, SQL_MyDataSet_ToothPreferenceDetail_Information, SQL_MyTran);
                //}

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
                    SQL_MyCommand.Connection.Close();
                }
            }
            return returnVal;
        }
        */

        public int Delete
            (int varTicketRegisterID,
            int varReferenceID,
            string varTransactionnumber)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRegister";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);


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

        public DataSet Search_Detail_Information
            (short varSoftwareSubComponentID,
           int varTicketRegisterID,
           int varReferenceID,
           int varTicketFileID,
           string Transactionnumber

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRregisterAttachment";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketFileID", varTicketFileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", Transactionnumber);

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




        public DataSet Search
           (short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageid,
               int varLoginUserid,
               byte varLoginRoleTypeID,
               int varTicketRegisterID,
               int varReferenceID,
               int varOrganizationUnitID,
               int varNumberingSystemDetailID,
               string varTransactionnumber,
               DateTime varTransactiondate,
               int varCustomerID,
               int varJobEntryID,
               int varJobEntryReferenceID,
               string varSubject,
               int varTicketTypeId,
               int varPriorityID,
               int varStatusID,
               int varTicketSourceID,
               int varEmployeeID,
               int varDeliveryDays,
               string varDescription,
               bool varActiveFlag,
               bool varShowAll,
               DateTime varFromDate,
               DateTime varToDate,
               DateTime varFromTime,
               DateTime varToTime,
               string varPatient,
               string varAlternateJobNo,
               string varReplyType,
               int varDepartmentID,
               string varExtra2,
               int varExtra3,
               int varDays,
               int varLocationID, int varCaseTypeID,
                int varQueryActionID,
                  int varJobEntryCaseTypeID,
                   string varUnits,
               out SqlDataAdapter returnDataAdapter

           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemDetailID", varNumberingSystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactiondate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Subject", varSubject);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketTypeId", varTicketTypeId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriorityID", varPriorityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketSourceID", varTicketSourceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DeliveryDays", varDeliveryDays);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ActiveFlag", varActiveFlag);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromTime", varFromTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToTime", varToTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AlternateJobNo", varAlternateJobNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReplyType", varReplyType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Days", varDays);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", varLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CaseTypeID", varCaseTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QueryActionID", varQueryActionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryCaseTypeID", varJobEntryCaseTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Units", varUnits);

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

        public int Save_Detail_Information
      (
          short varSoftwareSubComponentID,
          int varTicketRegisterID,
          int varReferenceID,
          int varCreatedByID,
          string varTicketRegisterTransactionNumber,
          DataSet SQL_MyDataSet_Detail_Information,
          SqlTransaction SQL_MyTran
      )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRregisterAttachment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@TicketFileID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRregisterAttachment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@FileName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FileType", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FileSize", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                        SQL_MyCommand.Parameters.Add(new SqlParameter("@FileContent", DBNull.Value));
                        SQL_MyCommand.Parameters["@FileContent"].DbType = DbType.Binary;
                        SQL_MyCommand.Parameters["@FileContent"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] : DBNull.Value;
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@EmailAttachmentsID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailAttachmentsID"]);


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


        public int Save_Attachments_Information
   (
       short varSoftwareSubComponentID,
       int varTicketRegisterID,
       int varReferenceID,
       int varCreatedByID,
       string varTicketRegisterTransactionNumber,
       DataSet SQL_MyDataSet_Detail_Information
   )
        {
            int returnval = 0;
            Guid emailAttachmentID = Guid.NewGuid();
            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("EmailAttachmentsID", emailAttachmentID));

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRregisterAttachment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@TicketFileID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@DocumentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DocumentID"]));//Added by Vikash
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                        #region Delete Physical image

                        String path = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageFile"]);
                        if (System.IO.File.Exists(path)) { System.IO.File.Delete(path); }

                        #endregion
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TicketFileID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRregisterAttachment";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@FileName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FileType", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@FileSize", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                        SQL_MyCommand.Parameters.Add(new SqlParameter("@FileContent", DBNull.Value));
                        SQL_MyCommand.Parameters["@FileContent"].DbType = DbType.Binary;
                        SQL_MyCommand.Parameters["@FileContent"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] : DBNull.Value;
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@EmailAttachmentsID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmailAttachmentsID"]);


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

        public int TicketAnalyser_Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                byte varLanguageID,
                int varLastActionByID,
                DataTable SQL_MyDataSet_Detail_Information

            )
        {
            int returnval = 0;
            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["TicketRegisterID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRegister";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["TicketRegisterID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Transactionnumber"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["TicketRegisterID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["Edit"]) == true)
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_TM_TTicketAnalyzer";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                        //SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ReferenceID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                        SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["NumberingsystemDetailID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Transactionnumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Rows[i]["Transactiondate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["CustomerID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["JobEntryID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["JobEntryReferenceID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@Subject", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Subject"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TicketTypeId", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["TicketTypeId"])));
                        SQL_MyCommand.Parameters.AddWithValue("@PriorityID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["PriorityID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@StatusID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["StatusID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@TicketSourceID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["TicketSourceID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["EmployeeID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@DeliveryDays", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["DeliveryDays"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Description", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["Description"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["CreatedbyID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["ModifyByID"])));
                        SQL_MyCommand.Parameters.AddWithValue("@DueDateTime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Rows[i]["DueDateTime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@DepartmentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["DepartmentID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AuthorizerequeryEmpID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["AuthorizerequeryEmpID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@RestrictProcess", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["RestrictProcess"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsMailSent", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[i]["IsMailSent"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CheckListRemark", Convert.ToString(SQL_MyDataSet_Detail_Information.Rows[i]["CheckListRemark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", false);
                        SQL_MyCommand.Parameters.AddWithValue("@OldStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Rows[i]["OldStatusID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@QueryActionID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Rows[i]["QueryActionID"]));
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Rows[i]["OldStatusID"]) != Convert.ToByte(SQL_MyDataSet_Detail_Information.Rows[i]["StatusID"]))
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LastActionByID", varLastActionByID);
                            SQL_MyCommand.Parameters.AddWithValue("@LastActionDate", System.DateTime.Now);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LastActionByID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Rows[i]["LastActionByID"]));
                            SQL_MyCommand.Parameters.AddWithValue("@LastActionDate", SQL_MyDataSet_Detail_Information.Rows[i]["LastActionDate"]);
                        }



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

        public DataSet Search_Checklist_Detail_Information
            (
           short varSoftwareSubComponentID,
           int varTicketRegisterID,
           int varReferenceID,
           int varChecklistDetailID,
           string varTransactionnumber

            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister_Checklist";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChecklistDetailID", varChecklistDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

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


        public int Save_TicketRegister_Checklist_Information
    (
        short varSoftwareSubComponentID,
        int varTicketRegisterID,
        int varReferenceID,
        int varCreatedByID,
        string varTicketRegisterTransactionNumber,
        DataSet SQL_MyDataSet_Detail_Information,
        SqlTransaction SQL_MyTran
    )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistDetailID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == false))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRegister_Checklist";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);


                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistDetailID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_TM_TTicketRegister_Checklist";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistDetailID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistDetailID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);


                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistDetailID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister_Checklist";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);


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

        public DataSet Search_Attempt_Detail_Information
           (
          short varSoftwareSubComponentID,
          int varTicketRegisterID,
          int varReferenceID,
          int varAttemptID,
          string varTransactionnumber,
          int varOrganizationunitID,
          byte varLoginRoleTypeID,
          int varLoginUserid,
          int varLoginReferenceID


           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister_Response";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ResponseID", varAttemptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);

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


        public DataSet Search_Attempt_Detail_Information_ForTry
           (
          short varSoftwareSubComponentID,
          int varTicketRegisterID,
          int varReferenceID,
          int varAttemptID,
          string varTransactionnumber,
          int varOrganizationunitID,
          byte varLoginRoleTypeID,
          int varLoginUserid,
          int varLoginReferenceID


           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister_Response_New";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ResponseID", varAttemptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);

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

        public DataSet Search_Attempt_Detail_Information_Portal
          (
         short varSoftwareSubComponentID,
         int varTicketRegisterID,
         int varReferenceID,
         int varAttemptID,
         string varTransactionnumber

          )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister_Response_Portal";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ResponseID", varAttemptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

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


        public int Save_TicketRegister_Attempt_Information
  (
       System.Web.SessionState.HttpSessionState Session,
      short varSoftwareSubComponentID,
      int varTicketRegisterID,
      int varReferenceID,
      int varCreatedByID,
      string varTicketRegisterTransactionNumber,
      DataSet SQL_MyDataSet_Detail_Information,
      string varJobEntryNo,
      int varBranchID
  )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_TM_TTicketRegister_Response";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@ResponseID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);


                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseID"]) != 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_TM_TTicketRegister_Response";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@ResponseID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttemptID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistRemark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistRemark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@ReasonID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonID"].ToString()));
                        

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseID"]) == 0) &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister_Response";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@AttemptID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ChecklistRemark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistRemark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ResponseDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                        SQL_MyCommand.Parameters.AddWithValue("@IsClientResponse", 0);
                        SQL_MyCommand.Parameters.AddWithValue("@ReasonID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReasonID"].ToString()));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                        //Start Send Notification
                        //    try
                        //    {
                        //        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"].ToString() == "1" ||  //call center attempt
                        //            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttemptID"].ToString() == "4")  //query
                        //        {
                        //            try
                        //            {

                        //                if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        //                {
                        //                    DataSet DSSend_NewQueryResponse = new BL_Common.Form_Common_Method().Get_QueryDetail_Mobile(varTicketRegisterTransactionNumber, SQL_MyTran);
                        //                    if (DSSend_NewQueryResponse.Tables[0].Rows.Count > 0)
                        //                    {
                        //                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        //                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        //                        string varQuerybyID = objLogin_Information.LoginUserID + "-0";
                        //                        BL_Common.Form_Common_Method.Set_Query_Firebase("Post", varTicketRegisterTransactionNumber, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ChecklistRemark"].ToString(), varQuerybyID, objLogin_Information.LoginUser, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ResponseDate"].ToString(), null, "Text", false);

                        //                    }
                        //                }
                        //            }
                        //            catch (Exception)
                        //            {
                        //                //throw;
                        //            }
                        //            DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(varTicketRegisterTransactionNumber), 9006, 0, SQL_MyTran, "");
                        //            if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                        //            {

                        //                for (int j = 0; j < PendingNotification_Mobile.Tables[0].Rows.Count; j++)
                        //                {
                        //                    try
                        //                    {
                        //                        BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                        //                        Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["ServerKey"]);
                        //                        Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["PlayersID"]);
                        //                        Message_DTP_new.Page = "ChatPage";
                        //                        Message_DTP_new.Params = Convert.ToString(varTicketRegisterTransactionNumber);
                        //                        Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Message"]);
                        //                        Message_DTP_new.Badge = 0;
                        //                        Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Title"]);
                        //                        Message_DTP_new.OnlyData = false;
                        //                        Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Sound"]);

                        //                        new BL_Common.Form_Common_Method().SetBadge_OnFirebase(Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[j]["LoginTypeID"].ToString()), "Query", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Parent"]),
                        //                             Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CommunicationCount", Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString() == "" ? "0" : PendingNotification_Mobile.Tables[0].Rows[j]["BranchID"].ToString()), Message_DTP_new);

                        //                        new BL_Common.Form_Common_Method().ChatEvent_OnFirebase("Query_Plus", "NewChatEvent", varTicketRegisterTransactionNumber,
                        //                            Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CommunicationCount", 1);
                        //                    }
                        //                    catch (Exception)
                        //                    {
                        //                    }
                        //                }                                    

                        //            }
                        //        }
                        //    }
                        //    catch (Exception)
                        //    {
                        //        //throw;
                        //    }
                        //    //End Send Notification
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
            return returnval;
        }


        public int Save_TicketRegister_Attempt_Information_Portal
     (
       short varSoftwareSubComponentID,
       int varTicketRegisterID,
       int varReferenceID,
       int varCreatedByID,
       string varTicketRegisterTransactionNumber,
       byte varAttemptID,
       string varReply
     )
        {
            int returnval = 0;

            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister_Response";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@AttemptID", varAttemptID);
                SQL_MyCommand.Parameters.AddWithValue("@ChecklistRemark", varReply);
                SQL_MyCommand.Parameters.AddWithValue("@ResponseDate", Convert.ToDateTime(System.DateTime.Now.Date));
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", varTicketRegisterTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@IsClientResponse", 1);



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
        public int Save_Other_Information(BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO, SqlTransaction SQL_MyTran)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_TTicketRegister_OtherInfo";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNo", tm_TTicketRegister_OtherInfoDTO.TransactionNo);
                SQL_MyCommand.Parameters.AddWithValue("@Void", tm_TTicketRegister_OtherInfoDTO.Void);
                SQL_MyCommand.Parameters.AddWithValue("@RepeatImpression", tm_TTicketRegister_OtherInfoDTO.RepeatImpression);
                SQL_MyCommand.Parameters.AddWithValue("@Mesial", tm_TTicketRegister_OtherInfoDTO.Mesial);
                SQL_MyCommand.Parameters.AddWithValue("@Distal", tm_TTicketRegister_OtherInfoDTO.Distal);
                SQL_MyCommand.Parameters.AddWithValue("@Buccal", tm_TTicketRegister_OtherInfoDTO.Buccal);
                SQL_MyCommand.Parameters.AddWithValue("@Lingual", tm_TTicketRegister_OtherInfoDTO.Lingual);
                SQL_MyCommand.Parameters.AddWithValue("@PrepAdjustment", tm_TTicketRegister_OtherInfoDTO.PrepAdjustment);
                SQL_MyCommand.Parameters.AddWithValue("@AdjustOpposing", tm_TTicketRegister_OtherInfoDTO.AdjustOpposing);
                SQL_MyCommand.Parameters.AddWithValue("@MetalSpot", tm_TTicketRegister_OtherInfoDTO.MetalSpot);
                SQL_MyCommand.Parameters.AddWithValue("@MetalOcclusionOnly", tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly);
                SQL_MyCommand.Parameters.AddWithValue("@Facing", tm_TTicketRegister_OtherInfoDTO.Facing);
                SQL_MyCommand.Parameters.AddWithValue("@MetalTryIn", tm_TTicketRegister_OtherInfoDTO.MetalTryIn);
                SQL_MyCommand.Parameters.AddWithValue("@ReductionCoping", tm_TTicketRegister_OtherInfoDTO.ReductionCoping);
                SQL_MyCommand.Parameters.AddWithValue("@AdjPrepMarkRed", tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed);
                SQL_MyCommand.Parameters.AddWithValue("@ucRepeatImpression", tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression);
                SQL_MyCommand.Parameters.AddWithValue("@Abutment", tm_TTicketRegister_OtherInfoDTO.Abutment);
                SQL_MyCommand.Parameters.AddWithValue("@Analog", tm_TTicketRegister_OtherInfoDTO.Analog);
                SQL_MyCommand.Parameters.AddWithValue("@Shade", tm_TTicketRegister_OtherInfoDTO.Shade);
                SQL_MyCommand.Parameters.AddWithValue("@StumpShade", tm_TTicketRegister_OtherInfoDTO.StumpShade);
                SQL_MyCommand.Parameters.AddWithValue("@RedoReason", tm_TTicketRegister_OtherInfoDTO.RedoReason);
                SQL_MyCommand.Parameters.AddWithValue("@PhotosRequired", tm_TTicketRegister_OtherInfoDTO.PhotosRequired);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmPreperation", tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation);
                SQL_MyCommand.Parameters.AddWithValue("@ConfirmBiteRegistration", tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration);
                SQL_MyCommand.Parameters.AddWithValue("@BiteRegistrationNeeded", tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded);
                SQL_MyCommand.Parameters.AddWithValue("@NA", tm_TTicketRegister_OtherInfoDTO.NA);
                SQL_MyCommand.Parameters.AddWithValue("@Labial", tm_TTicketRegister_OtherInfoDTO.Labial);
                SQL_MyCommand.Parameters.AddWithValue("@Lingual1", tm_TTicketRegister_OtherInfoDTO.Lingual1);
                SQL_MyCommand.Parameters.AddWithValue("@Lineangles", tm_TTicketRegister_OtherInfoDTO.Lineangles);
                SQL_MyCommand.Parameters.AddWithValue("@Allwalls", tm_TTicketRegister_OtherInfoDTO.Allwalls);
                SQL_MyCommand.Parameters.AddWithValue("@Blockthecavity", tm_TTicketRegister_OtherInfoDTO.Blockthecavity);
                SQL_MyCommand.Parameters.AddWithValue("@Useasretention", tm_TTicketRegister_OtherInfoDTO.Useasretention);
                SQL_MyCommand.Parameters.AddWithValue("@Mesial1", tm_TTicketRegister_OtherInfoDTO.Mesial1);
                SQL_MyCommand.Parameters.AddWithValue("@Distal1", tm_TTicketRegister_OtherInfoDTO.Distal1);
                SQL_MyCommand.Parameters.AddWithValue("@Reduceaspermarking", tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", tm_TTicketRegister_OtherInfoDTO.CreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifiedByID", tm_TTicketRegister_OtherInfoDTO.ModifiedByID);
                SQL_MyCommand.Parameters.AddWithValue("@Out_or_Arch", tm_TTicketRegister_OtherInfoDTO.Out_or_Arch);
                SQL_MyCommand.Parameters.AddWithValue("@Change_Product", tm_TTicketRegister_OtherInfoDTO.Change_Product);
                SQL_MyCommand.Parameters.AddWithValue("@Product_Confirm", tm_TTicketRegister_OtherInfoDTO.Product_Confirm);
                SQL_MyCommand.Parameters.AddWithValue("@Need_Models", tm_TTicketRegister_OtherInfoDTO.Need_Models);
                SQL_MyCommand.Parameters.AddWithValue("@Extra_Alloy", tm_TTicketRegister_OtherInfoDTO.Extra_Alloy);
                SQL_MyCommand.Parameters.AddWithValue("@Call_Dr", tm_TTicketRegister_OtherInfoDTO.Call_Dr);
                SQL_MyCommand.Parameters.AddWithValue("@Keep_Close_Diastema", tm_TTicketRegister_OtherInfoDTO.Keep_Close_Diastema);
                SQL_MyCommand.Parameters.AddWithValue("@Maintain_The_Diastema", tm_TTicketRegister_OtherInfoDTO.Maintain_The_Diastema);
                SQL_MyCommand.Parameters.AddWithValue("@Extra_Prep", tm_TTicketRegister_OtherInfoDTO.Extra_Prep);
                SQL_MyCommand.Parameters.AddWithValue("@Other_Query", tm_TTicketRegister_OtherInfoDTO.Other_Query);

                SQL_MyCommand.Connection = SQL_MyTran.Connection;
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

        public DataSet Search_Other_Information
            (
                string Transactionnumber
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TTicketRegister_OtherInfo";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNo", Transactionnumber);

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


        #region TM_Ticket_Dashboard

        public DataSet TM_Ticket_Dashboard(
            short varSoftwareSubComponentID,
            byte varNatureOfBusinessID,
            int varCustomerID,
            int varBranchID,
            int varDoctorID,
            DateTime varFromDate,
            DateTime varToDate,
            byte varDays,
            byte varSituationID,
            int varLoginUserid,
            byte varLoginRoleTypeID,
            int varReferenceID,
            int varOrganizationUnitID,
            int varDepartmentID,
            bool varConsiderFinancialYear
            )
        {

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_Ticket_Dashboard";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BranchID", varBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Days", varDays);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderFinancialYear", varConsiderFinancialYear);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_TM_Ticket_Dashboard");

            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                //  SQL_ReportDataSet = null;
            }
            return SQL_ReportDataSet;
        }


        #endregion


        #region Show_PP_JobEntry_RX

        public DataSet Show_PP_JobEntry_RX
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page,
            string varImpressionNo,
            int varLoginUserID,
            byte varLoginRoleTypeID,
            int varLoginOrganizationUnitID,
            string varDBCode
        )
        {
            try
            {
                //string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PP_TJobEntry_Image";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNumber", varImpressionNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet);

                return SQL_ReportDataSet;
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                //return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        public DataSet TM_TTicketRegister_Search_ReplyAttachments
           (int varEmailID,
            string varJobEntryNo

           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_Email_Receiver_Attachements";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmailID", varEmailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryNo", varJobEntryNo);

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


        public bool CheckForExistingQuery
   (
            int JobEntryID,
            int JobEntryReferenceID
   )
        {
            DataSet returnDataSet = new DataSet();
            bool CheckForExistingQuery = false;
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_SELECT_CHECKFOREXISTINGQUERY";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobEntryID", JobEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", JobEntryReferenceID);

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@CheckForExistingQuery", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@CheckForExistingQuery"].Direction = ParameterDirection.Output;

                SQL_MyDataAdapter.Fill(returnDataSet);

                CheckForExistingQuery = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@CheckForExistingQuery"].Value);
                return CheckForExistingQuery;
            }
            catch (Exception ex)
            {
                CheckForExistingQuery = false;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return CheckForExistingQuery;
        }

        #endregion



        public DataSet jobentryNo_Search(string varAlternateJobNo)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_Tjobentry_Product_Process";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobentryNo", varAlternateJobNo);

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

        public int Insert_RestrictProcessDTO(List<RestrictProcessDTO> SQL_MyDataSet_Detail_Information, int varModifyByID, int varTicketRegisterID, int varTicketRegisterReferenceID, SqlTransaction SQL_MyTran)
        {
            int returnval = 0;

            try
            {
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Count; i++)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "USP_INSERT_TM_TTICKETREGISTER_RESTRICTEDPROCESS";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i].ProductID));
                        SQL_MyCommand.Parameters.AddWithValue("@ProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information[i].ProcessID));
                        SQL_MyCommand.Parameters.AddWithValue("@TicketRegisterID", varTicketRegisterID);
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varTicketRegisterReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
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


        public bool Check_TM_TTicketRegister_Response
                 (
                  int ReferenceID,
                  string Transactionnumber
                 )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_TM_TTicketRegister_Response] (" + ReferenceID + ",'" + Transactionnumber + "')";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception ex)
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

    }
}
