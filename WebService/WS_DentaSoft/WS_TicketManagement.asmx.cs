using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Web.UI;
using BL_Common;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_TicketManagement
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_TicketManagement : System.Web.Services.WebService
    {

        #region PP_Common_Check_Referenceexist

        [WebMethod]
        public bool PP_Common_Check_Referenceexist
            (short varSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   byte varSituationID)
        {
            BL_Common.Common clsCommon = new BL_Common.Common();
            return clsCommon.Common_Check_Referenceexist(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID, varSituationID);

        }

        #endregion


        #region Get_Screen_Initial_Information

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);

            return Sql_MyDataSet;
        }

        #endregion

        #region TM_MTicketType

        [WebMethod]
        public int TM_MTicketType_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTicketTypeCode)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketType();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketType.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varTicketTypeCode);
        }

        [WebMethod]
        public int TM_MTicketType_Update
            (int varTicketTypeID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketType();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketType.Update(varTicketTypeID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int TM_MTicketType_Delete
            (int varTicketTypeID)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketType();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketType.Delete(varTicketTypeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TM_MTicketType_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketType();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketType.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region TM_MTicketSource

        [WebMethod]
        public int TM_MTicketSource_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTicketSourceCode)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketSource();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketSource.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varTicketSourceCode);
        }

        [WebMethod]
        public int TM_MTicketSource_Update
            (int varTicketSourceID,
                string varCode,
                string varDescription,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketSource();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketSource.Update(varTicketSourceID, varCode, varDescription, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int TM_MTicketSource_Delete
            (int varTicketSourceID)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketSource();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketSource.Delete(varTicketSourceID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TM_MTicketSource_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MTicketSource();
            return BL_TicketManagement.TicketManagement.ClsTM_MTicketSource.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region TM_MDueTime

        [WebMethod]
        public int TM_MDueTime_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                int varDueTimeDays,
                int varDueTimeHrsMin,
                long varTotalDueTimeHrs,
                bool varToday,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varDueTimeCode)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MDueTime();
            return BL_TicketManagement.TicketManagement.ClsTM_MDueTime.Insert((short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription,
                varDueTimeDays, varDueTimeHrsMin, varTotalDueTimeHrs, varToday, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, out varDueTimeCode);
        }

        [WebMethod]
        public int TM_MDueTime_Update
            (int varDueTimeID,
                string varCode,
                string varDescription,
                int varDueTimeDays,
                int varDueTimeHrsMin,
                long varTotalDueTimeHrs,
                bool varToday,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MDueTime();
            return BL_TicketManagement.TicketManagement.ClsTM_MDueTime.Update(varDueTimeID, varCode, varDescription,
                varDueTimeDays, varDueTimeHrsMin, varTotalDueTimeHrs, varToday, varModifyByID, varAutomaticNumberingSystem);
        }

        [WebMethod]
        public int TM_MDueTime_Delete
            (int varDueTimeID)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MDueTime();
            return BL_TicketManagement.TicketManagement.ClsTM_MDueTime.Delete(varDueTimeID);
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TM_MDueTime_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MDueTime();
            return BL_TicketManagement.TicketManagement.ClsTM_MDueTime.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }

        #endregion

        #region TM_TTicketRegister

        [WebMethod]
        public int TM_TTicketRegister_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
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
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginOrganizationUnitID, varReferenceID, varLanguageID, varNumberingsystemDetailID, varTransactionnumber, varTransactiondate, varCustomerID, varJobEntryID, varJobEntryReferenceID, varSubject, varTicketTypeId,
                    varPriorityID, varDepartment, varStatusID, varTicketSourceID, varEmployeeID, varDeliveryDays, varDescription, varCreatedbyID, varModifyByID,
                    varAutomaticNumberingSystem, varRestrictProcess, varCheckListRemark, varDueDateTime, varImpressionNo, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Checklist_Information, tm_TTicketRegister_OtherInfoDTO, MailToSend, varEmpID, out varTicketRegisterTransactionNumber,
                    SQL_MyDataSet_RestrictProcessDTO, AlternateNo, OrganizationUnit, varQueryActionID);
        }


        [WebMethod]
        public int TM_TTicketRegister_Delete
            (int varTicketRegisterID,
            int varReferenceID,
            string varTransactionnumber)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Delete(varTicketRegisterID, varReferenceID, varTransactionnumber);
        }

        [WebMethod]
        public DataSet TM_TTicketRegister_Search
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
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
                    int varLocationID,
                    int varCaseTypeID,
                    int varQueryActionID,
                    int varJobEntryCaseTypeID,
                    string varUnits,
                    out SqlDataAdapter returnDataAdapter
                    )
        {
            DataSet SQL_MyDataSet;

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            SQL_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginUserid, varLoginRoleTypeID, varTicketRegisterID, varReferenceID, varOrganizationUnitID, varNumberingSystemDetailID, varTransactionnumber, varTransactiondate, varCustomerID, varJobEntryID,
                            varJobEntryReferenceID, varSubject, varTicketTypeId, varPriorityID, varStatusID, varTicketSourceID, varEmployeeID,
                            varDeliveryDays, varDescription, varActiveFlag, varShowAll, varFromDate,
                varToDate,
                varFromTime,
                varToTime,
                varPatient, varAlternateJobNo, varReplyType, varDepartmentID, varExtra2, varExtra3, varDays, varLocationID,
                 varCaseTypeID, varQueryActionID, varJobEntryCaseTypeID, varUnits,
                out returnDataAdapter);
            return SQL_MyDataSet;
        }


        [WebMethod]
        public DataSet jobentryNo_Search(string varImpression)
        {
            DataSet SQL_MyDataSet;

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            SQL_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.jobentryNo_Search(varImpression);
            return SQL_MyDataSet;
        }

        [WebMethod]
        public bool CheckForExistingQuery
    (
             int JobEntryID,
            int JobEntryReferenceID
            )
        {
            bool SQL_MyDataSet;

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            SQL_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.CheckForExistingQuery(JobEntryID, JobEntryReferenceID);
            return SQL_MyDataSet;
        }

        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Detail_Information
            (
                short varSoftwareSubComponentID,
           int varTicketRegisterID,
           int varReferenceID,
           int varTicketFileID,
             string Transactionnumber
            )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Detail_Information(varSoftwareSubComponentID,
                varTicketRegisterID, varReferenceID, varTicketFileID, Transactionnumber);
            return Sql_MyDataSet;
        }




        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Checklist_Information
            (
                short varSoftwareSubComponentID,
                int varTicketRegisterID,
                int varReferenceID,
                int varChecklistDetailID,
                string varTransactionnumber
            )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Checklist_Detail_Information(varSoftwareSubComponentID,
                varTicketRegisterID, varReferenceID, varChecklistDetailID, varTransactionnumber);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Attempt_Information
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
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Attempt_Detail_Information(varSoftwareSubComponentID,
                varTicketRegisterID, varReferenceID, varAttemptID, varTransactionnumber, varOrganizationunitID,
                  varLoginRoleTypeID, varLoginUserid, varLoginReferenceID);
            return Sql_MyDataSet;
        }


        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Attempt_Information_Try_Click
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
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Attempt_Detail_Information_ForTry(varSoftwareSubComponentID,
                varTicketRegisterID, varReferenceID, varAttemptID, varTransactionnumber, varOrganizationunitID,
                  varLoginRoleTypeID, varLoginUserid, varLoginReferenceID);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Attempt_Information_Portal
            (
                short varSoftwareSubComponentID,
                int varTicketRegisterID,
                int varReferenceID,
                int varAttemptID,
                string varTransactionnumber
            )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Attempt_Detail_Information_Portal(varSoftwareSubComponentID,
                varTicketRegisterID, varReferenceID, varAttemptID, varTransactionnumber);
            return Sql_MyDataSet;
        }
        [WebMethod]
        public int Save_TicketRegister_Attempt_Information
            (short varSoftwareSubComponentID,
      int varTicketRegisterID,
      int varReferenceID,
      int varCreatedByID,
      string varTicketRegisterTransactionNumber,
      DataSet SQL_MyDataSet_Detail_Information,
            string varJobEntryNo,
            int varBranchID)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Save_TicketRegister_Attempt_Information(Session, varSoftwareSubComponentID, varTicketRegisterID,
                varReferenceID, varCreatedByID, varTicketRegisterTransactionNumber, SQL_MyDataSet_Detail_Information, varJobEntryNo, varBranchID);
        }
        [WebMethod]
        public int Save_TicketRegister_Attempt_Information_Portal
 (
   short varSoftwareSubComponentID,
   int varTicketRegisterID,
   int varReferenceID,
   int varCreatedByID,
   string varTicketRegisterTransactionNumber,
   byte varAttemptID,
   string varReply)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Save_TicketRegister_Attempt_Information_Portal(varSoftwareSubComponentID, varTicketRegisterID,
                varReferenceID, varCreatedByID, varTicketRegisterTransactionNumber, varAttemptID, varReply);
        }

        [WebMethod]
        public int Save_Attachments_Information
            (short varSoftwareSubComponentID,
       int varTicketRegisterID,
       int varReferenceID,
       int varCreatedByID,
       string varTicketRegisterTransactionNumber,
       DataSet SQL_MyDataSet_Detail_Information)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Save_Attachments_Information(varSoftwareSubComponentID, varTicketRegisterID,
                varReferenceID, varCreatedByID, varTicketRegisterTransactionNumber, SQL_MyDataSet_Detail_Information);
        }


        [WebMethod]
        public int TM_TTicketAnalyser_Insert
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varReferenceID,
                byte varLanguageID,
                int varLastActionByID,
                DataTable SQL_MyDataSet_Detail_Information)
        {

            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.TicketAnalyser_Insert(Session, (short)varSoftwareSubComponentID, varLoginRoleTypeID,
                varLoginOrganizationUnitID, varReferenceID, varLanguageID, varLastActionByID,
                SQL_MyDataSet_Detail_Information);
        }




        [WebMethod]
        public bool Check_TM_TTicketRegister_Response
            (
            int ReferenceID,
            string Transactionnumber
            )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Check_TM_TTicketRegister_Response(ReferenceID, Transactionnumber);

        }

        [WebMethod]
        public DataSet TM_TTicketRegister_Search_Other_Information
            (
                string varTransactionnumber
            )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Search_Other_Information(varTransactionnumber);
            return Sql_MyDataSet;
        }

        [WebMethod]
        public DataSet TM_TTicketRegister_Search_ReplyAttachments
            (
                int varEmailID,
                string varJobEntryNo
            )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.TM_TTicketRegister_Search_ReplyAttachments(varEmailID, varJobEntryNo);
            return Sql_MyDataSet;
        }

        #endregion

        #region PP_Dashboard

        [WebMethod]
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
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.TM_Ticket_Dashboard(
                varSoftwareSubComponentID, varNatureOfBusinessID, varCustomerID, varBranchID, varDoctorID,
                varFromDate, varToDate, varDays, varSituationID,
                varLoginUserid, varLoginRoleTypeID, varReferenceID, varOrganizationUnitID, varDepartmentID,
                varConsiderFinancialYear);
        }


        #endregion

        #region Show_RPT_PP_Impression_Image

        [WebMethod]
        public DataSet Show_PP_JobEntry_RX
    (
        System.Web.SessionState.HttpSessionState Session, Page page, string varImpressionNo,
        int varLoginUserID,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        string varDBCode
    )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_TTicketRegister();
            return BL_TicketManagement.TicketManagement.ClsTM_TTicketRegister.Show_PP_JobEntry_RX(Session, page, varImpressionNo, varLoginUserID, varLoginRoleTypeID, varLoginOrganizationUnitID, varDBCode);
        }

        #endregion



        [WebMethod]
        public int TM_MQueryPreferences_Insert
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            int varParentProductGroupID,
            bool varIsPrimary,
            string varLabel,
            string varDraft,
            int varCreatedByID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
            out int varProductGroupID,
            out string varProductGroupCode,
             bool varDeactivate
            )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Insert(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varCode, varDescription, varParentProductGroupID, varIsPrimary,
                varLabel, varDraft, varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information, out varProductGroupID, out varProductGroupCode,
                varDeactivate);
        }
        [WebMethod]
        public int TM_MQueryPreferences_Update
        (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varProductGroupID,
            string varCode,
            string varDescription,
            int varParentProductGroupID,
            bool varIsPrimary,
            string varLabel,
            string varDraft,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_LanguageSetting_Information,
             bool varDeactivate
        )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Update(Session, (short)varSoftwareSubComponentID, varProductGroupID, varCode, varDescription, varParentProductGroupID, varIsPrimary,
                varLabel, varDraft,
                varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_LanguageSetting_Information,
                varDeactivate);
        }
        [WebMethod]
        public int Update_MQueryTemplate
          (

               int varSoftwareSubComponentID,
               int varTemplateID,
               string varCode,
               string varDescription,
               int varRxTypeID,
               bool varDeactivate,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Update_MQueryTemplate
                (Session, (short)varSoftwareSubComponentID, varTemplateID, varCode, varDescription, varRxTypeID, varDeactivate, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information);
        }
        [WebMethod]
        public int Insert_MQueryTemplate
        (
             short varSoftwareSubComponentID,
             string varCode,
             string varDescription,
             int varRxTypeID,
             bool varDeactivate,
             int varCreatedByID,
             int varModifyByID,
             bool varAutomaticNumberingSystem,
             DataSet SQL_MyDataSet_Detail_Information,
             out string varQueryTemplateCode)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Insert_MQueryTemplate
                (Session, (short)varSoftwareSubComponentID, varCode, varDescription, varRxTypeID, varDeactivate,
                varCreatedByID, varModifyByID, varAutomaticNumberingSystem, SQL_MyDataSet_Detail_Information, out varQueryTemplateCode);
        }

        [WebMethod]
        public int TM_MQueryPreferences_Delete
         (int varPreferenceID)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Delete(varPreferenceID);
        }


        [WebMethod]
        public int TM_MQueryTemplateDelete
           (
               int varTempletateID

           )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.TM_MQueryTemplateDelete(varTempletateID);
        }
        [WebMethod]
        public bool Check_Query_Preferences_Exists
      (
          int PreferenceID

      )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Check_Query_Preferences_Exists(PreferenceID);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TM_MQueryPreferences_Search
         (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageID,
             string varCode,
             string varDescription,
             int varParentProductGroupID,
             bool varIsPrimary,
             string varLabel,
             string varDraft,
             bool varIsLastNode,
             bool varShowAll,
             bool varForQuickSearch,
             int varExcludeProductGroupID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter,
              bool varDeactivate
             )
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varParentProductGroupID, varIsPrimary,
                varLabel, varDraft, varIsLastNode, varShowAll, varForQuickSearch, varExcludeProductGroupID, out returnDataSet, out returnDataAdapter,
                varDeactivate);
        }
        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_MQueryTemplate
         (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
           // int varReferenceID,
           byte varOrganizationLanguageID,
           byte varLoginLanguageID,
           string varCode,
           string varDescription,
           int varRxTypeID,
           bool varDeactivate,
           // int varOrganizationUnitID,
           bool varForQuickSearch,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter)
        {
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            return BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.Search_MQueryTemplate(
                (short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageID, varCode, varDescription, varRxTypeID, varDeactivate,
                varForQuickSearch, out returnDataSet, out returnDataAdapter);
        }
        [WebMethod]
        public DataSet usp_select_MQueryTemplateDetail_Search_Detail_Information
         (
             int varTemplateDetailID,
             int varTemplateIDD
        )
        {
            DataSet Sql_MyDataSet;
            BL_TicketManagement.TicketManagement.Initialize_ClsTM_MQueryPreferences();
            Sql_MyDataSet = BL_TicketManagement.TicketManagement.ClsTM_MQueryPreferences.MQueryTemplateDetail_Search_Detail_Information(
                 varTemplateDetailID, varTemplateIDD);
            return Sql_MyDataSet;
        }

    }
}