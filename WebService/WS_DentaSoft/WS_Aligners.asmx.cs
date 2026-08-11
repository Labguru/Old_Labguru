using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;


namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_Aligners
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_Aligners : System.Web.Services.WebService
    {

        [WebMethod]
        public DataSet Get_Screen_Initial_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            byte varLoginLanguageID,
                int varLoginUserID,
                byte varRoleTypeID
            )
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID,
                varLoginLanguageID,
                varLoginUserID,
                varRoleTypeID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public int SA_TPatientEntry_Update
             (
                int varPateintID, int varReferenceID, int varNumberingsystemDetailID,
                int varOrganizationUnitID, string varTransactionNumber, DateTime varTransactionDate,
                int varCustomerID, int varBranchID, int varDoctorID, string varPatient, string varFirstName, string varLastNamet, int varAge, string varRemark, string varGender,
                bool varAutomaticNumberingSystem, int varLoginUserID
            )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Update
                (varPateintID, varReferenceID, varNumberingsystemDetailID, varOrganizationUnitID,
                varTransactionNumber, varTransactionDate, varCustomerID, varBranchID, varDoctorID, varPatient, varFirstName, varLastNamet,varAge, varRemark, varGender, varAutomaticNumberingSystem, varLoginUserID);
        }


        [WebMethod]
        public int SA_TPatientEntry_Insert
            (
           int varLoginReferenceID,
                int varLoginRoleTypeID,
                int varNumberingsystemID,
                int varOrganizationUnitID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varRemark,
                int varCustomerID, int varBranchID,
                int varDoctorID, string varPatient, string varFirstName, string varLastName,
                int varAge, string varGender,
                bool varAutomaticNumberingSystem,
                int varLoginUserID,
                out string varContraNo)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Insert
                (
                    varLoginReferenceID, varLoginRoleTypeID, varNumberingsystemID, varOrganizationUnitID,
                    varTransactionNumber, varTransactionDate, varRemark,
                    varCustomerID, varBranchID, varDoctorID, varPatient, varFirstName, varLastName,varAge, varGender, varAutomaticNumberingSystem, varLoginUserID,
                    out varContraNo
                );
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SA_TPatientEntry_Search
        (int varPateintID,
            int varNumberingsystemID,
            int varOrganizationUnitID,
            int varLoginReferenceID,
            int varLoginUserID,
            string varTransactionNumber,
            DateTime varTransactionDate,
            string varRemark,
            int varCustomerID, int varBranchID,
            int varDoctorID, string varPatient, string varFirstName, string varLastName,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter

            )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Search(varPateintID, varNumberingsystemID, varOrganizationUnitID,
                varLoginReferenceID, varLoginUserID, varTransactionNumber, varTransactionDate,
                varRemark, varCustomerID, varBranchID, varDoctorID, varPatient, varFirstName, varLastName, out returnDataSet, out returnDataAdapter);
        }

        [WebMethod]
        public int SA_TPatientEntry_Delete
            (int varPatientID, int varReferenceID)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Delete(varPatientID, varReferenceID);
        }


        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SA_TPatientEntry_QuickSearch
        (
                int varPateintID,
                int varReferenceID,
                string varTransactionnumber,
                DateTime varTransactiondate,
                int varSituationID,
                int OUID,
                out SqlDataAdapter returnDataAdapter,
                out DataSet returnDataSet
            )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.QuickSearch(varPateintID, varReferenceID, varTransactionnumber, varTransactiondate, varSituationID, OUID, out returnDataAdapter, out returnDataSet);
        }
        [WebMethod]
        public string Check_Patient_Validation(int varPatientID, int varPatientReferenceID, int varSituationID)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Check_Patient_Validation(varPatientID, varPatientReferenceID, varSituationID);
        }

        [WebMethod]
        public DataSet Get_Patient_EntryDetail(string varPatientEntryNo, int varSSCID)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Get_Patient_EntryDetail(varPatientEntryNo, varSSCID);
        }

        [WebMethod]
        public DataSet Get_Patient_CaseHistory(string varPatientEntryNo)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Get_Patient_CaseHistory(varPatientEntryNo);
        }


        [WebMethod]
        public DataSet Get_Patient_ALIGNERDASHBOARD(
            string varPatientEntryNo,
            int varCustomerID,
            int varStageID,
            DateTime varFromDate,
            DateTime varToDate,
            int LoginUserID,
            int CaseActionID,
            string varPatientType
            )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Get_Patient_ALIGNERDASHBOARD(varPatientEntryNo,
             varCustomerID, varStageID, varFromDate, varToDate, LoginUserID, CaseActionID, varPatientType);
        }

        [WebMethod]
        public DataSet Get_Patient_ALIGNERReport(
    string varPatientEntryNo,
    int varCustomerID,
    int varStageID,
    DateTime varFromDate,
    DateTime varToDate,
    int LoginUserID,
    int CompanyID,int Type
    )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Get_Patient_ALIGNERReport(varPatientEntryNo,
             varCustomerID, varStageID, varFromDate, varToDate, LoginUserID,
            CompanyID, Type);
        }


        [WebMethod]
        public DataSet Get_Patient_ALIGNERReport_JobOut(
            int varStatusID,
            DateTime varFromDate,
            DateTime varToDate, string varEntrySource,int varOrganizationUnitID
    )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Get_Patient_ALIGNERReport_JobOut(varStatusID, varFromDate, varToDate, varEntrySource, varOrganizationUnitID);
        }


        [WebMethod]
        public int Save_Detail(DataSet varDataset, int varModifybyID)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Save_Detail(varDataset, varModifybyID);
        }


        //[WebMethod]
        //public int Save_Detail(DataSet varDataset, short varModifybyID)
        //{
        //    BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
        //    return BL_Aligners.Aligners.ClsSA_TPatientEntry.Save_Detail(varDataset, varModifybyID);
        //}

        [WebMethod]
        public int Save_PatientEntry_PreferenceDetails(BL_Common.PatientEntry_PreferenceDetailsDTO varPatientEntryPreferenceDetails, short varSituationID)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Insert_PatientEntryPreferenceDetails(varPatientEntryPreferenceDetails, varSituationID);
        }

        [WebMethod]
        public  BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_PatientEntry_PreferenceDetails(BL_Common.PatientEntry_PreferenceDetailsDTO varPatientEntryPreferenceDetails, short varSituationID, out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Search_PatientEntryPreferenceDetails(varPatientEntryPreferenceDetails, varSituationID, out returnDataSet,
                out returnDataAdapter);
        }


        [WebMethod]
        public DataSet Search_Detail_Information(int varPatientDetailID,
          int varReferenceID,
          int varPatientID)
        {
            DataSet Sql_MyDataSet;
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            Sql_MyDataSet = BL_Aligners.Aligners.ClsSA_TPatientEntry.Search_Detail_Information(varPatientDetailID, varReferenceID, varPatientID);
            return Sql_MyDataSet;
        }







        [WebMethod]
        public int Save_MIS_Information(int varReferenceID,int varPatientID, DataSet Sql_MyDataSet_Exceptionaluser, int varModifyby)
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Save_MIS_Information(varReferenceID, varPatientID, Sql_MyDataSet_Exceptionaluser, varModifyby);
        }

        [WebMethod]
        public int Update_Case_Review
            (
               int varJobEntryID  , int varReferenceID,int varCaseReview,
               int varSituationID
           )
        {
            BL_Aligners.Aligners.Initialize_ClsSA_TPatientEntry();
            return BL_Aligners.Aligners.ClsSA_TPatientEntry.Update_Case_Review
                (varJobEntryID, varReferenceID, varCaseReview, varSituationID);
        }
    }
}
