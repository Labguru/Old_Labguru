using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;

namespace MetaCube.HR
{
    public partial class pg_hr_MHrInformation : System.Web.UI.Page
    {
        //*** Replace HR_MHrInformation With the your table name
        //*** Replace WS_HR With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MHrInformation = 0;
        const byte pconstDataSet_Table_HR_MHrInformationDetail = 0;

        const byte pconstDataSet_Table_HR_Language = 0;
        const byte pconstDataSet_Table_HR_WorkExp = 1;
        const byte pconstDataSet_Table_HR_Qualification = 2;
        const byte pconstDataSet_Table_HR_FamilyDetail = 3;
        const byte pconstDataSet_Table_HR_TrainingDetail = 4;
        const byte pconstDataSet_Table_HR_IdentificationDetail = 5;
        const byte pconstDataSet_Table_HR_disciplinaryactiondetail = 6;
        const byte pconstDataSet_Table_HR_specialdatedetail = 7;
        const byte pconstDataSet_Table_HR_Accident = 8;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        //grdQualification
        const string pconst_grdQualification_Edit = "Edit";
        const string pconst_grdQualification_Delete = "Delete";
        const string pconst_grdQualification_SerialNo = "SerialNo";
        const string pconst_grdQualification_QualificationID = "QualificationID";
        const string pconst_grdQualification_EmployeeID = "EmployeeID";
        const string pconst_grdQualification_QualificationUserDefineTypeID = "QualificationUserDefineTypeID#";
        const string pconst_grdQualification_InstitutionUserDefineTypeID = "InstitutionUserDefineTypeID#";
        const string pconst_grdQualification_QualificationNatureID = "QualificationNatureID#";
        const string pconst_grdQualification_Percentage = "Percentage#";
        const string pconst_grdQualification_QualificationClassID = "QualificationClassID#";
        const string pconst_grdQualification_FromDate = "FromDate#";
        const string pconst_grdQualification_ToDate = "ToDate#";
        const string pconst_grdQualification_Remark = "Remark";
        const string pconst_grdQualification_Remark1 = "Remark1";
        const string pconst_grdQualification_Createdby = "Createdby";
        const string pconst_grdQualification_CreationDate = "CreationDate";
        const string pconst_grdQualification_ModifyBy = "ModifyBy";
        const string pconst_grdQualification_ModificationDate = "ModificationDate";


        const int pconst_grdQualification_ColIndex_Edit = 0;
        const int pconst_grdQualification_ColIndex_Delete = 1;
        const int pconst_grdQualification_ColIndex_SerialNo = 2;
        const int pconst_grdQualification_ColIndex_QualificationID = 3;
        const int pconst_grdQualification_ColIndex_EmployeeID = 4;
        const int pconst_grdQualification_ColIndex_QualificationUserDefineTypeID = 5;
        const int pconst_grdQualification_ColIndex_InstitutionUserDefineTypeID = 6;
        const int pconst_grdQualification_ColIndex_QualificationNatureID = 7;
        const int pconst_grdQualification_ColIndex_Percentage = 8;
        const int pconst_grdQualification_ColIndex_QualificationClassID = 9;
        const int pconst_grdQualification_ColIndex_FromDate = 10;
        const int pconst_grdQualification_ColIndex_ToDate = 11;
        const int pconst_grdQualification_ColIndex_Remark = 12;
        const int pconst_grdQualification_ColIndex_Remark1 = 13;
        const int pconst_grdQualification_ColIndex_Createdby = 14;
        const int pconst_grdQualification_ColIndex_CreationDate = 15;
        const int pconst_grdQualification_ColIndex_ModifyBy = 16;
        const int pconst_grdQualification_ColIndex_ModificationDate = 17;

        //grdWorkExp
        const string pconst_grdWorkExp_Edit = "Edit";
        const string pconst_grdWorkExp_Delete = "Delete";
        const string pconst_grdWorkExp_SerialNo = "SerialNo";
        const string pconst_grdWorkExp_WorkExpID = "WorkExperienceID";
        const string pconst_grdWorkExp_EmployeeID = "EmployeeID";
        const string pconst_grdWorkExp_Organization = "Organization#";
        const string pconst_grdWorkExp_Organization1 = "Organization1";
        const string pconst_grdWorkExp_FromDate = "FromDate#";
        const string pconst_grdWorkExp_ToDate = "ToDate#";
        const string pconst_grdWorkExp_IndustryTypeUserDefineTypeID = "IndustryTypeUserDefineTypeID#";
        const string pconst_grdWorkExp_GrossAnnualRemuneration = "GrossAnnualRemuneration#";
        const string pconst_grdWorkExp_CurrencyID = "CurrencyID#";
        const string pconst_grdWorkExp_ReasonForChange = "ReasonForChange";
        const string pconst_grdWorkExp_ReasonForChange1 = "ReasonForChange1";
        const string pconst_grdWorkExp_Createdby = "Createdby";
        const string pconst_grdWorkExp_CreationDate = "CreationDate";
        const string pconst_grdWorkExp_ModifyBy = "ModifyBy";
        const string pconst_grdWorkExp_ModificationDate = "ModificationDate";

        const int pconst_grdWorkExp_ColIndex_Edit = 0;
        const int pconst_grdWorkExp_ColIndex_Delete = 1;
        const int pconst_grdWorkExp_ColIndex_SerialNo = 2;
        const int pconst_grdWorkExp_ColIndex_WorkExpID = 3;
        const int pconst_grdWorkExp_ColIndex_EmployeeID = 4;
        const int pconst_grdWorkExp_ColIndex_Organization = 5;
        const int pconst_grdWorkExp_ColIndex_Organization1 = 6;
        const int pconst_grdWorkExp_ColIndex_FromDate = 7;
        const int pconst_grdWorkExp_ColIndex_ToDate = 8;
        const int pconst_grdWorkExp_ColIndex_IndustryTypeUserDefineTypeID = 9;
        const int pconst_grdWorkExp_ColIndex_GrossAnnualRemuneration = 10;
        const int pconst_grdWorkExp_ColIndex_CurrencyID = 11;
        const int pconst_grdWorkExp_ColIndex_ReasonForChange = 12;
        const int pconst_grdWorkExp_ColIndex_ReasonForChange1 = 13;
        const int pconst_grdWorkExp_ColIndex_Createdby = 14;
        const int pconst_grdWorkExp_ColIndex_CreationDate = 15;
        const int pconst_grdWorkExp_ColIndex_ModifyBy = 16;
        const int pconst_grdWorkExp_ColIndex_ModificationDate = 17;

        //grdLanguage
        const string pconst_grdLanguagesKnown_Select = "Select";
        const string pconst_grdLanguagesKnown_EmployeeID = "EmployeeID";
        const string pconst_grdLanguagesKnown_LanguageID = "LanguageID";

        const int pconst_grdLanguagesKnown_ColIndex_Select = 0;
        const int pconst_grdLanguagesKnown_ColIndex_EmployeeID = 1;
        const int pconst_grdLanguagesKnown_ColIndex_LanguageID = 2;


        //grdFamilyDetail
        const string pconst_grdFamilyDetail_Edit = "Edit";
        const string pconst_grdFamilyDetail_Delete = "Delete";
        const string pconst_grdFamilyDetail_FamilyDetailID = "FamilyDetailID";
        const string pconst_grdFamilyDetail_EmployeeID = "EmployeeID";
        const string pconst_grdFamilyDetail_Name = "Name#";
        const string pconst_grdFamilyDetail_Name1 = "Name1";
        const string pconst_grdFamilyDetail_RelationUserDefineTypeID = "RelationUserDefineTypeID#";
        const string pconst_grdFamilyDetail_GenderID = "GenderID#";
        const string pconst_grdFamilyDetail_DateOfBirth = "DateOfBirth#";
        const string pconst_grdFamilyDetail_Dependent = "Dependent#";
        const string pconst_grdFamilyDetail_Remark = "Remark";
        const string pconst_grdFamilyDetail_Remark1 = "Remark1";
        const string pconst_grdFamilyDetail_Createdby = "Createdby";
        const string pconst_grdFamilyDetail_CreationDate = "CreationDate";
        const string pconst_grdFamilyDetail_ModifyBy = "ModifyBy";
        const string pconst_grdFamilyDetail_ModificationDate = "ModificationDate";

        const int pconst_grdFamilyDetail_ColIndex_Edit = 0;
        const int pconst_grdFamilyDetail_ColIndex_Delete = 1;
        const int pconst_grdFamilyDetail_ColIndex_FamilyDetailID = 2;
        const int pconst_grdFamilyDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdFamilyDetail_ColIndex_Name = 4;
        const int pconst_grdFamilyDetail_ColIndex_Name1 = 5;
        const int pconst_grdFamilyDetail_ColIndex_RelationUserDefineTypeID = 6;
        const int pconst_grdFamilyDetail_ColIndex_GenderID = 7;
        const int pconst_grdFamilyDetail_ColIndex_DateOfBirth = 8;
        const int pconst_grdFamilyDetail_ColIndex_Dependent = 9;
        const int pconst_grdFamilyDetail_ColIndex_Remark = 10;
        const int pconst_grdFamilyDetail_ColIndex_Remark1 = 11;
        const int pconst_grdFamilyDetail_ColIndex_Createdby = 12;
        const int pconst_grdFamilyDetail_ColIndex_CreationDate = 13;
        const int pconst_grdFamilyDetail_ColIndex_ModifyBy = 14;
        const int pconst_grdFamilyDetail_ColIndex_ModificationDate = 15;

        //grdTrainigDetail
        const string pconst_grdTrainingAttended_Edit = "Edit";
        const string pconst_grdTrainingAttended_Delete = "Delete";
        const string pconst_grdTrainingAttended_TrainingDetailID = "TrainingDetailID";
        const string pconst_grdTrainingAttended_EmployeeID = "EmployeeID";
        const string pconst_grdTrainingAttended_TrainingName = "TrainingName#";
        const string pconst_grdTrainingAttended_TrainingName1 = "TrainingName1";
        const string pconst_grdTrainingAttended_Location = "Location#";
        const string pconst_grdTrainingAttended_Location1 = "Location1";
        const string pconst_grdTrainingAttended_Comments = "Comments";
        const string pconst_grdTrainingAttended_Comments1 = "Comments1";
        const string pconst_grdTrainingAttended_FromDate = "FromDate#";
        const string pconst_grdTrainingAttended_ToDate = "ToDate#";
        const string pconst_grdTrainingAttended_Remark = "Remark";
        const string pconst_grdTrainingAttended_Remark1 = "Remark1";
        const string pconst_grdTrainingAttended_Createdby = "Createdby";
        const string pconst_grdTrainingAttended_CreationDate = "CreationDate";
        const string pconst_grdTrainingAttended_ModifyBy = "ModifyBy";
        const string pconst_grdTrainingAttended_ModificationDate = "ModificationDate";

        const int pconst_grdTrainingAttended_ColIndex_Edit = 0;
        const int pconst_grdTrainingAttended_ColIndex_Delete = 1;
        const int pconst_grdTrainingAttended_ColIndex_TrainingDetailID = 2;
        const int pconst_grdTrainingAttended_ColIndex_EmployeeID = 3;
        const int pconst_grdTrainingAttended_ColIndex_TrainingName = 4;
        const int pconst_grdTrainingAttended_ColIndex_TrainingName1 = 5;
        const int pconst_grdTrainingAttended_ColIndex_Location = 6;
        const int pconst_grdTrainingAttended_ColIndex_Location1 = 7;
        const int pconst_grdTrainingAttended_ColIndex_Comments = 8;
        const int pconst_grdTrainingAttended_ColIndex_Comments1 = 9;
        const int pconst_grdTrainingAttended_ColIndex_FromDate = 10;
        const int pconst_grdTrainingAttended_ColIndex_ToDate = 11;
        const int pconst_grdTrainingAttended_ColIndex_Remark = 12;
        const int pconst_grdTrainingAttended_ColIndex_Remark1 = 13;
        const int pconst_grdTrainingAttended_ColIndex_ColIndex_Createdby = 14;
        const int pconst_grdTrainingAttended_ColIndex_CreationDate = 15;
        const int pconst_grdTrainingAttended_ColIndex_ModifyBy = 16;
        const int pconst_grdTrainingAttended_ColIndex_ModificationDate = 17;

        //grdIdentificationDetail
        const string pconst_grdIdentificationDetail_Edit = "Edit";
        const string pconst_grdIdentificationDetail_Delete = "Delete";
        const string pconst_grdIdentificationDetail_IdentificationDetailID = "IdentificationDetailID";
        const string pconst_grdIdentificationDetail_EmployeeID = "EmployeeID";
        const string pconst_grdIdentificationDetail_IdentificationUserDefineTypeID = "IdentificationUserDefineTypeID";
        const string pconst_grdIdentificationDetail_DocumentNumber = "DocumentNumber#";
        const string pconst_grdIdentificationDetail_DocumentNumber1 = "DocumentNumber1";
        const string pconst_grdIdentificationDetail_PlaceOfIssue = "PlaceOfIssue#";
        const string pconst_grdIdentificationDetail_PlaceOfIssue1 = "PlaceOfIssue1";
        const string pconst_grdIdentificationDetail_IssuingAuthority = "IssuingAuthority#";
        const string pconst_grdIdentificationDetail_IssuingAuthority1 = "IssuingAuthority1";
        const string pconst_grdIdentificationDetail_DateOfIssue = "DateOfIssue#";
        const string pconst_grdIdentificationDetail_ValidFrom = "ValidFrom#";
        const string pconst_grdIdentificationDetail_ValidTill = "ValidTill#";
        const string pconst_grdIdentificationDetail_Remark = "Remark";
        const string pconst_grdIdentificationDetail_Remark1 = "Remark1";
        const string pconst_grdIdentificationDetail_Createdby = "Createdby";
        const string pconst_grdIdentificationDetail_CreationDate = "CreationDate";
        const string pconst_grdIdentificationDetail_ModifyBy = "ModifyBy";
        const string pconst_grdIdentificationDetail_ModificationDate = "ModificationDate";

        const int pconst_grdIdentificationDetail_ColIndex_Edit = 0;
        const int pconst_grdIdentificationDetail_ColIndex_Delete = 1;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationDetailID = 2;
        const int pconst_grdIdentificationDetail_ColIndex_EmployeeID = 3;
        const int pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID = 4;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber = 5;
        const int pconst_grdIdentificationDetail_ColIndex_DocumentNumber1 = 6;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue = 7;
        const int pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1 = 8;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority = 9;
        const int pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1 = 10;
        const int pconst_grdIdentificationDetail_ColIndex_DateOfIssue = 11;
        const int pconst_grdIdentificationDetail_ColIndex_ValidFrom = 12;
        const int pconst_grdIdentificationDetail_ColIndex_ValidTill = 13;
        const int pconst_grdIdentificationDetail_ColIndex_Remark = 14;
        const int pconst_grdIdentificationDetail_ColIndex_Remark1 = 15;
        const int pconst_grdIdentificationDetail_ColIndex_Createdby = 16;
        const int pconst_grdIdentificationDetail_ColIndex_CreationDate = 17;
        const int pconst_grdIdentificationDetail_ColIndex_ModifyBy = 18;
        const int pconst_grdIdentificationDetail_ColIndex_ModificationDate = 19;


        //grdDisciplinaryActions
        const string pconst_grdDisciplinaryActions_Edit = "Edit";
        const string pconst_grdDisciplinaryActions_Delete = "Delete";
        const string pconst_grdDisciplinaryActions_DisciplinaryActionID = "DisciplinaryActionID";
        const string pconst_grdDisciplinaryActions_EmployeeID = "EmployeeID";
        const string pconst_grdDisciplinaryActions_Memo = "Memo#";
        const string pconst_grdDisciplinaryActions_Memo1 = "Memo1";
        const string pconst_grdDisciplinaryActions_IssueByEmployeeID = "IssueByEmployeeID#";
        const string pconst_grdDisciplinaryActions_IssueByEmployeeCode = "IssueByEmployeeCode";
        const string pconst_grdDisciplinaryActions_IssueByEmployee = "IssueByEmployee";
        const string pconst_grdDisciplinaryActions_IssueDate = "IssueDate#";
        const string pconst_grdDisciplinaryActions_Comments = "Comment";
        const string pconst_grdDisciplinaryActions_Comments1 = "Comment1";
        const string pconst_grdDisciplinaryActions_Createdby = "Createdby";
        const string pconst_grdDisciplinaryActions_CreationDate = "CreationDate";
        const string pconst_grdDisciplinaryActions_ModifyBy = "ModifyBy";
        const string pconst_grdDisciplinaryActions_ModificationDate = "ModificationDate";

        const int pconst_grdDisciplinaryActions_ColIndex_Edit = 0;
        const int pconst_grdDisciplinaryActions_ColIndex_Delete = 1;
        const int pconst_grdDisciplinaryActions_ColIndex_DisciplinaryActionID = 2;
        const int pconst_grdDisciplinaryActions_ColIndex_EmployeeID = 3;
        const int pconst_grdDisciplinaryActions_ColIndex_Memo = 4;
        const int pconst_grdDisciplinaryActions_ColIndex_Memo1 = 5;
        const int pconst_grdDisciplinaryActions_ColIndex_IssueByEmployeeID = 6;
        const int pconst_grdDisciplinaryActions_ColIndex_IssueByEmployeeCode = 7;
        const int pconst_grdDisciplinaryActions_ColIndex_IssueByEmployee = 8;
        const int pconst_grdDisciplinaryActions_ColIndex_IssueDate = 9;
        const int pconst_grdDisciplinaryActions_ColIndex_Comments = 10;
        const int pconst_grdDisciplinaryActions_ColIndex_Comments1 = 11;
        const int pconst_grdDisciplinaryActions_ColIndex_Createdby = 12;
        const int pconst_grdDisciplinaryActions_ColIndex_CreationDate = 13;
        const int pconst_grdDisciplinaryActions_ColIndex_ModifyBy = 14;
        const int pconst_grdDisciplinaryActions_ColIndex_ModificationDate = 15;

        //grdSpecialDate
        const string pconst_grdSpecialDate_Edit = "Edit";
        const string pconst_grdSpecialDate_Delete = "Delete";
        const string pconst_grdSpecialDate_SpecialDateID = "SpecialDateID";
        const string pconst_grdSpecialDate_EmployeeID = "EmployeeID";
        const string pconst_grdSpecialDate_Description = "Description#";
        const string pconst_grdSpecialDate_Description1 = "Description1";
        const string pconst_grdSpecialDate_Date = "Date#";
        const string pconst_grdSpecialDate_Yearly = "Yearly";
        const string pconst_grdSpecialDate_ShowinPriviousMonth = "ShowinPriviousMonth";
        const string pconst_grdSpecialDate_Remark = "Remark";
        const string pconst_grdSpecialDate_Remark1 = "Remark1";
        const string pconst_grdSpecialDate_Createdby = "Createdby";
        const string pconst_grdSpecialDate_CreationDate = "CreationDate";
        const string pconst_grdSpecialDate_ModifyBy = "ModifyBy";
        const string pconst_grdSpecialDate_ModificationDate = "ModificationDate";

        const int pconst_grdSpecialDate_ColIndex_Edit = 0;
        const int pconst_grdSpecialDate_ColIndex_Delete = 1;
        const int pconst_grdSpecialDate_ColIndex_SpecialDateID = 2;
        const int pconst_grdSpecialDate_ColIndex_EmployeeID = 3;
        const int pconst_grdSpecialDate_ColIndex_Description = 4;
        const int pconst_grdSpecialDate_ColIndex_Description1 = 5;
        const int pconst_grdSpecialDate_ColIndex_Date = 6;
        const int pconst_grdSpecialDate_ColIndex_Yearly = 7;
        const int pconst_grdSpecialDate_ColIndex_ShowinPriviousMonth = 8;
        const int pconst_grdSpecialDate_ColIndex_Remark = 9;
        const int pconst_grdSpecialDate_ColIndex_Remark1 = 10;
        const int pconst_grdSpecialDate_ColIndex_Createdby = 11;
        const int pconst_grdSpecialDate_ColIndex_CreationDate = 12;
        const int pconst_grdSpecialDate_ColIndex_ModifyBy = 13;
        const int pconst_grdSpecialDate_ColIndex_ModificationDate = 14;

        //grdAccident
        const string pconst_grdAccident_Edit = "Edit";
        const string pconst_grdAccident_Delete = "Delete";
        const string pconst_grdAccident_AccidentID = "AccidentID";
        const string pconst_grdAccident_EmployeeID = "EmployeeID";
        const string pconst_grdAccident_Accident = "Accident#";
        const string pconst_grdAccident_Accident1 = "Accident1";
        const string pconst_grdAccident_Location = "Location#";
        const string pconst_grdAccident_Location1 = "Location1";
        const string pconst_grdAccident_Compensation = "Compensation#";
        const string pconst_grdAccident_Date = "Date";
        const string pconst_grdAccident_Remark = "Remark";
        const string pconst_grdAccident_Remark1 = "Remark1";
        const string pconst_grdAccident_Createdby = "Createdby";
        const string pconst_grdAccident_CreationDate = "CreationDate";
        const string pconst_grdAccident_ModifyBy = "ModifyBy";
        const string pconst_grdAccident_ModificationDate = "ModificationDate";

        const int pconst_grdAccident_ColIndex_Edit = 0;
        const int pconst_grdAccident_ColIndex_Delete = 1;
        const int pconst_grdAccident_ColIndex_AccidentID = 2;
        const int pconst_grdAccident_ColIndex_EmployeeID = 3;
        const int pconst_grdAccident_ColIndex_Accident = 4;
        const int pconst_grdAccident_ColIndex_Accident1 = 5;
        const int pconst_grdAccident_ColIndex_Location = 6;
        const int pconst_grdAccident_ColIndex_Location1 = 7;
        const int pconst_grdAccident_ColIndex_Compensation = 8;
        const int pconst_grdAccident_ColIndex_Date = 9;
        const int pconst_grdAccident_ColIndex_Remark = 10;
        const int pconst_grdAccident_ColIndex_Remark1 = 11;
        const int pconst_grdAccident_ColIndex_Createdby = 12;
        const int pconst_grdAccident_ColIndex_CreationDate = 13;
        const int pconst_grdAccident_ColIndex_ModifyBy = 14;
        const int pconst_grdAccident_ColIndex_ModificationDate = 15;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEmployeeCode.ErrorMessage = (Session["HR_MHrInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MHrInformation_DataSet"] == null ? null : (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MHrInformation_DataSet"] == null ? null : (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MHrInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MHrInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MHrInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MHrInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //if ((grdQualification.EditItems.Count != 0) || (grdQualification.MasterTableView.IsItemInserted == true))
                //{
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                //    grdQualification.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MHrInformation_Detail"] as DataSet).Tables[0], pconst_grdQualification_ItemCode, pconst_grdQualification_ContractSaleOrderDetailID, pconst_grdQualification_Delete, (bool)ViewState["ScreenInEditMode"], false) == false)
                //{
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
                //    grdQualification.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[0], pconst_grdQualification_ColIndex_ContractSaleOrderDetailID, pconst_grdQualification_ColIndex_Delete, false, pconst_grdQualification_ColIndex_ItemCode) == false)
                //{
                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                //    grdQualification.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {

            txtRecord_Top.Text = txtRecord.Text;

        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["EmployeeID"] = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                hdfEmployeeID.Value = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                txtRemark.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //*** Screen wise changes
                //Grid New Code
                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                //Grid New Code

                lblCreatedBy.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count.ToString();

                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_HR.HR_MHrInformation_Search_Detail_Information_Detail(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHrInformation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, varEmployeeID);
                Session["HR_MHrInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MHrInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;

        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdQualification.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification];
                    grdQualification.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows.Count;
                    grdQualification.CurrentPageIndex = 0;
                    grdQualification.DataBind();

                    grdWorkExp.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp];
                    grdWorkExp.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count;
                    grdWorkExp.CurrentPageIndex = 0;
                    grdWorkExp.DataBind();

                    grdLanguagesKnown.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Language];
                    grdLanguagesKnown.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Language].Rows.Count;
                    grdLanguagesKnown.CurrentPageIndex = 0;
                    grdLanguagesKnown.DataBind();

                    grdFamilyDetail.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail];
                    grdFamilyDetail.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count;
                    grdFamilyDetail.CurrentPageIndex = 0;
                    grdFamilyDetail.DataBind();

                    grdTrainingAttended.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail];
                    grdTrainingAttended.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count;
                    grdTrainingAttended.CurrentPageIndex = 0;
                    grdTrainingAttended.DataBind();

                    grdIdentification.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_IdentificationDetail];
                    grdIdentification.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows.Count;
                    grdIdentification.CurrentPageIndex = 0;
                    grdIdentification.DataBind();

                    grdDisciplinaryActions.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_disciplinaryactiondetail];
                    grdDisciplinaryActions.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows.Count;
                    grdDisciplinaryActions.CurrentPageIndex = 0;
                    grdDisciplinaryActions.DataBind();

                    grdSpecialDate.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail];
                    grdSpecialDate.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail].Rows.Count;
                    grdSpecialDate.CurrentPageIndex = 0;
                    grdSpecialDate.DataBind();

                    grdAccident.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Accident];
                    grdAccident.VirtualItemCount = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Accident].Rows.Count;
                    grdAccident.CurrentPageIndex = 0;
                    grdAccident.DataBind();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_MHrInformation_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MHrInformation_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes

                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
                txtRemark.Text = "";

                int varEmployeeID = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);

                ViewState["SetReadOnlyColumn"] = true;

                Set_Grid_Value_From_DataSet(varEmployeeID, false);
                //Grid New Code

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["HR_MHrInformation_DataAdapter"] = null;
                Session["HR_MHrInformation_DataSet"] = null;


            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHrInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MHrInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["EmployeeID"] = 0;
                    ViewState["SetReadOnlyColumn_Qualification"] = true;
                    ViewState["SetReadOnlyColumn_WorkExp"] = true;
                    ViewState["SetReadOnlyColumn_Language"] = true;
                    Set_Grid_Value_From_DataSet((int)ViewState["EmployeeID"], true);
                    //Grid New Code

                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdDisciplinaryActions.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployeeCode].Visible = false;
                        grdDisciplinaryActions.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployee].HeaderStyle.Font.Bold = true;


                    }
                    else
                    {
                        grdDisciplinaryActions.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployeeCode].HeaderStyle.Font.Bold = true;
                        grdDisciplinaryActions.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployee].HeaderStyle.Font.Italic = true;

                    }

                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["HR_MHrInformation_Detail"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();


                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.HR_MHrInformation_Update(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHrInformation, objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                txtRemark.Text.Trim(), objLogin_Information.LoginUserID, (Session["HR_MHrInformation_Detail"] as DataSet)
                            );

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    //$$$ If update suceesful then search for detail information again.
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                                    //Grid New Code
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                                }
                            }
                        }

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {

                            varError_Number = objWS_HR.HR_MHrInformation_Insert(
                                BL_Common.Common.Enum_SoftwareSubComponent.HR_MHrInformation,
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                txtRemark.Text.Trim(),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                (Session["HR_MHrInformation_Detail"] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                }
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }
        private void search()
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_HR.HR_MHrInformation_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MHrInformation,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginUserID,
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    txtRemark.Text.Trim(),
                    out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["HR_MHrInformation_DataSet"] = Sql_MyDataSet;
                    Session["HR_MHrInformation_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_HR = new WS_MetaCube.WS_HR();
            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();

            //    try
            //    {
            //        Sql_MyDataSet = (Session["HR_MHrInformation_DataSet"] as DataSet);
            //        int varTotalCount = (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count;

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_HR.HR_MHrInformation_Delete(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["HR_MHrInformation_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                else
            //                {
            //                    //$$$ If last record was deleted and that was deleted suceessfully.
            //                    if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();
            //                }
            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
            //                }
            //                else
            //                {
            //                    Sql_MyDataSet.RejectChanges();
            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_HR = null;
            //        Sql_MyDataSet = null;
            //    }
            //}
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_MHrInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MHrInformation_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MHrInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MHrInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }

            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdQualification_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Qualification"]) == true)
            {
                for (int i = 0; i < grdQualification.Items.Count; i++)
                {
                    //grdQualification.Items[i][pconst_grdQualification_SerialNo].Text = Convert.ToString((grdQualification.CurrentPageIndex * grdQualification.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdQualification, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], pconst_grdQualification_Edit, pconst_grdQualification_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Qualification"] = false;
            }
        }

        //Grid New Code
        protected void grdQualification_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQualification.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdQualification_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdQualification
                (item[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_QualificationUserDefineTypeID].HeaderStyle.Width;
                (item[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_InstitutionUserDefineTypeID].HeaderStyle.Width;
                (item[pconst_grdQualification_QualificationNatureID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_QualificationNatureID].HeaderStyle.Width;

                (item[pconst_grdQualification_Percentage].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_Percentage].HeaderStyle.Width;

                (item[pconst_grdQualification_QualificationClassID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_QualificationClassID].HeaderStyle.Width;

                (item[pconst_grdQualification_FromDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_FromDate].HeaderStyle.Width;
                (item[pconst_grdQualification_ToDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_ToDate].HeaderStyle.Width;

                (item[pconst_grdQualification_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdQualification_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdQualification_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdQualification_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdQualification_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], pconst_grdQualification_Edit, pconst_grdQualification_Delete, pconst_grdQualification_SerialNo);
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Qualification"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdQualification.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }


        protected void grdWorkExp_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Qualification"]) == true)
            {
                for (int i = 0; i < grdWorkExp.Items.Count; i++)
                {
                    //grdWorkExp.Items[i][pconst_grdWorkExp_SerialNo].Text = Convert.ToString((grdWorkExp.CurrentPageIndex * grdWorkExp.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdWorkExp, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp], pconst_grdWorkExp_Edit, pconst_grdWorkExp_Delete, i);
                }
                ViewState["SetReadOnlyColumn_WorkExp"] = false;
            }
        }

        //Grid New Code
        protected void grdWorkExp_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWorkExp.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdWorkExp_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdWorkExp

                (item[pconst_grdWorkExp_Organization].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_Organization].HeaderStyle.Width;
                (item[pconst_grdWorkExp_Organization1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_Organization1].HeaderStyle.Width;

                (item[pconst_grdWorkExp_FromDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_FromDate].HeaderStyle.Width;
                (item[pconst_grdWorkExp_ToDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_ToDate].HeaderStyle.Width;

                (item[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_GrossAnnualRemuneration].HeaderStyle.Width;

                (item[pconst_grdWorkExp_CurrencyID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_CurrencyID].HeaderStyle.Width;

                (item[pconst_grdWorkExp_ReasonForChange].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_ReasonForChange].HeaderStyle.Width;
                (item[pconst_grdWorkExp_ReasonForChange1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdWorkExp_ColIndex_ReasonForChange1].HeaderStyle.Width;


                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdWorkExp_Organization1].Controls[0] as TextBox).Visible = true;

                    (item[pconst_grdWorkExp_ReasonForChange1].Controls[0] as TextBox).Visible = true;

                }
            }
        }

        //Grid New Code
        protected void grdWorkExp_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp], pconst_grdWorkExp_Edit, pconst_grdWorkExp_Delete, pconst_grdWorkExp_SerialNo);
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_WorkExp"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdWorkExp.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }


        protected void grdLanguagesKnown_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
            {
                grdLanguagesKnown.Items[i].Edit = true;
            }
            grdLanguagesKnown.Rebind();
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.


        protected void grdFamilyDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_FamilyDetail"]) == true)
            {
                for (int i = 0; i < grdFamilyDetail.Items.Count; i++)
                {
                    //grdFamilyDetail.Items[i][pconst_grdFamilyDetail_SerialNo].Text = Convert.ToString((grdFamilyDetail.CurrentPageIndex * grdFamilyDetail.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdFamilyDetail, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], pconst_grdFamilyDetail_Edit, pconst_grdFamilyDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn_FamilyDetail"] = false;
            }
        }

        //Grid New Code
        protected void grdFamilyDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFamilyDetail.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdFamilyDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdFamilyDetail
                (item[pconst_grdFamilyDetail_Name].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_Name].HeaderStyle.Width;
                (item[pconst_grdFamilyDetail_Name1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_Name1].HeaderStyle.Width;

                (item[pconst_grdFamilyDetail_RelationUserDefineTypeID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_RelationUserDefineTypeID].HeaderStyle.Width;
                (item[pconst_grdFamilyDetail_GenderID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_GenderID].HeaderStyle.Width;

                (item[pconst_grdFamilyDetail_Dependent].Controls[0] as CheckBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_Dependent].HeaderStyle.Width;

                (item[pconst_grdFamilyDetail_DateOfBirth].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_DateOfBirth].HeaderStyle.Width;

                (item[pconst_grdFamilyDetail_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdFamilyDetail_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdFamilyDetail_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdFamilyDetail_Name1].Controls[0] as TextBox).Visible = true;

                    (item[pconst_grdFamilyDetail_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdFamilyDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_FamilyDetail], pconst_grdFamilyDetail_Edit, pconst_grdFamilyDetail_Delete, pconst_grdFamilyDetail_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_FamilyDetail"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdFamilyDetail.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }



        protected void grdTrainingAttended_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Training"]) == true)
            {
                for (int i = 0; i < grdTrainingAttended.Items.Count; i++)
                {
                    //grdTrainingAttended.Items[i][pconst_grdTrainingAttended_SerialNo].Text = Convert.ToString((grdTrainingAttended.CurrentPageIndex * grdTrainingAttended.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTrainingAttended, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], pconst_grdTrainingAttended_Edit, pconst_grdTrainingAttended_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Training"] = false;
            }
        }

        //Grid New Code
        protected void grdTrainingAttended_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTrainingAttended.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTrainingAttended_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdTrainingAttended
                (item[pconst_grdTrainingAttended_TrainingName].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_TrainingName].HeaderStyle.Width;
                (item[pconst_grdTrainingAttended_TrainingName1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_TrainingName1].HeaderStyle.Width;

                (item[pconst_grdTrainingAttended_Location].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Location].HeaderStyle.Width;
                (item[pconst_grdTrainingAttended_Location1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Location1].HeaderStyle.Width;

                (item[pconst_grdTrainingAttended_Comments].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Comments].HeaderStyle.Width;
                (item[pconst_grdTrainingAttended_Comments1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Comments1].HeaderStyle.Width;

                (item[pconst_grdTrainingAttended_FromDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_FromDate].HeaderStyle.Width;
                (item[pconst_grdTrainingAttended_ToDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_ToDate].HeaderStyle.Width;

                (item[pconst_grdTrainingAttended_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdTrainingAttended_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdTrainingAttended_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdTrainingAttended_TrainingName1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdTrainingAttended_Location1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdTrainingAttended_Comments1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdTrainingAttended_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdTrainingAttended_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], pconst_grdTrainingAttended_Edit, pconst_grdTrainingAttended_Delete, pconst_grdTrainingAttended_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Training"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdTrainingAttended.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }



        protected void grdIdentification_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_IdentificationDetail"]) == true)
            {
                for (int i = 0; i < grdIdentification.Items.Count; i++)
                {
                    //grdIdentification.Items[i][pconst_grdIdentification_SerialNo].Text = Convert.ToString((grdIdentification.CurrentPageIndex * grdIdentification.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdIdentification, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_IdentificationDetail], pconst_grdIdentificationDetail_Edit, pconst_grdIdentificationDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn_IdentificationDetail"] = false;
            }
        }

        //Grid New Code
        protected void grdIdentification_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdIdentification.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_IdentificationDetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdIdentification_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdIdentification

                (item[pconst_grdIdentificationDetail_IdentificationUserDefineTypeID].Controls[0] as RadComboBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_IdentificationUserDefineTypeID].HeaderStyle.Width;

                (item[pconst_grdIdentificationDetail_DocumentNumber].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_DocumentNumber1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_DocumentNumber1].HeaderStyle.Width;

                (item[pconst_grdIdentificationDetail_PlaceOfIssue].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_PlaceOfIssue1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_PlaceOfIssue1].HeaderStyle.Width;

                (item[pconst_grdIdentificationDetail_IssuingAuthority].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_IssuingAuthority1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_IssuingAuthority1].HeaderStyle.Width;

                (item[pconst_grdIdentificationDetail_DateOfIssue].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_DateOfIssue].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_ValidFrom].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_ValidFrom].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_ValidTill].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_ValidTill].HeaderStyle.Width;

                (item[pconst_grdIdentificationDetail_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdIdentificationDetail_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdIdentificationDetail_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdIdentificationDetail_DocumentNumber1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdIdentificationDetail_PlaceOfIssue1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdIdentificationDetail_IssuingAuthority1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdIdentificationDetail_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdIdentification_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_IdentificationDetail], pconst_grdIdentificationDetail_Edit, pconst_grdIdentificationDetail_Delete, pconst_grdIdentificationDetail_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_IdentificationDetail"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdIdentification.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }



        protected void grdDisciplinaryActions_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Disciplinaryaction"]) == true)
            {
                for (int i = 0; i < grdDisciplinaryActions.Items.Count; i++)
                {
                    //grdDisciplinaryActions.Items[i][pconst_grdDisciplinaryActions_SerialNo].Text = Convert.ToString((grdDisciplinaryActions.CurrentPageIndex * grdDisciplinaryActions.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDisciplinaryActions, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_disciplinaryactiondetail], pconst_grdDisciplinaryActions_Edit, pconst_grdDisciplinaryActions_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Disciplinaryaction"] = false;
            }
        }


        //Grid New Code
        protected void grdDisciplinaryActions_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDisciplinaryActions.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_disciplinaryactiondetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdDisciplinaryActions_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdDisciplinaryActions
                (item[pconst_grdDisciplinaryActions_Memo].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_Memo].HeaderStyle.Width;
                (item[pconst_grdDisciplinaryActions_Memo1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_Memo1].HeaderStyle.Width;

                (item[pconst_grdDisciplinaryActions_IssueByEmployeeCode].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployeeCode].HeaderStyle.Width;
                (item[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueByEmployee].HeaderStyle.Width;

                (item[pconst_grdDisciplinaryActions_IssueDate].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_IssueDate].HeaderStyle.Width;

                (item[pconst_grdDisciplinaryActions_Comments].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_Comments].HeaderStyle.Width;
                (item[pconst_grdDisciplinaryActions_Comments1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdDisciplinaryActions_ColIndex_Comments1].HeaderStyle.Width;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).Font.Bold = true;
                    (item[pconst_grdDisciplinaryActions_Memo1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdDisciplinaryActions_Comments1].Controls[0] as TextBox).Visible = true;
                }


                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdDisciplinaryActions_Memo1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdDisciplinaryActions_Comments1].Controls[0] as TextBox).Visible = true;
                }
            }
        }


        protected void grdDisciplinaryActions_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdDisciplinaryActions_IssueByEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDisciplinaryActions_IssueByEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtIssuedByEmployee_TextChanged);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtIssuedByEmployee_TextChanged);

                }
            }
        }

        protected void txtIssuedByEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
           
            DataSet My_DataSet = new DataSet(); 
            //SqlDataAdapter My_SqlDataAdapter;
            //DataRow My_DataRow = null; 
            if ((sender as TextBox).Text != "")
            {
                // Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //(varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                //(varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                //(varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            else
            {
                (varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdDisciplinaryActions_IssueByEmployee].Controls[0] as TextBox).Text = "";
            }
        }

        //Grid New Code
        protected void grdDisciplinaryActions_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_disciplinaryactiondetail], pconst_grdDisciplinaryActions_Edit, pconst_grdDisciplinaryActions_Delete, );
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Disciplinaryaction"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdDisciplinaryActions.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }



        protected void grdSpecialDate_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_SpecialDate"]) == true)
            {
                for (int i = 0; i < grdSpecialDate.Items.Count; i++)
                {
                    //grdSpecialDate.Items[i][pconst_grdSpecialDate_SerialNo].Text = Convert.ToString((grdSpecialDate.CurrentPageIndex * grdSpecialDate.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSpecialDate, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail], pconst_grdSpecialDate_Edit, pconst_grdSpecialDate_Delete, i);
                }
                ViewState["SetReadOnlyColumn_SpecialDate"] = false;
            }
        }

        //Grid New Code
        protected void grdSpecialDate_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSpecialDate.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdSpecialDate_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdSpecialDate
                (item[pconst_grdSpecialDate_Description].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Description].HeaderStyle.Width;
                (item[pconst_grdSpecialDate_Description1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Description1].HeaderStyle.Width;

                (item[pconst_grdSpecialDate_Yearly].Controls[0] as CheckBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Yearly].HeaderStyle.Width;
                (item[pconst_grdSpecialDate_ShowinPriviousMonth].Controls[0] as CheckBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_ShowinPriviousMonth].HeaderStyle.Width;

                (item[pconst_grdSpecialDate_Date].Controls[0] as RadDatePicker).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Date].HeaderStyle.Width;

                (item[pconst_grdSpecialDate_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdSpecialDate_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdSpecialDate_ColIndex_Remark1].HeaderStyle.Width;


                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdSpecialDate_Remark1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdSpecialDate_Description1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdSpecialDate_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_specialdatedetail], pconst_grdSpecialDate_Edit, pconst_grdSpecialDate_Delete, pconst_grdSpecialDate_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_SpecialDate"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdSpecialDate.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }



        protected void grdAccident_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Accident"]) == true)
            {
                for (int i = 0; i < grdAccident.Items.Count; i++)
                {
                    //grdAccident.Items[i][pconst_grdAccident_SerialNo].Text = Convert.ToString((grdAccident.CurrentPageIndex * grdAccident.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccident, (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Accident], pconst_grdAccident_Edit, pconst_grdAccident_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Accident"] = false;
            }
        }

        //Grid New Code
        protected void grdAccident_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccident.DataSource = (Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Accident];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAccident_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //grdAccident
                (item[pconst_grdAccident_Accident].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Accident].HeaderStyle.Width;
                (item[pconst_grdAccident_Accident1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Accident1].HeaderStyle.Width;

                (item[pconst_grdAccident_Location].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Location].HeaderStyle.Width;
                (item[pconst_grdAccident_Location1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Location1].HeaderStyle.Width;

                (item[pconst_grdAccident_Compensation].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Compensation].HeaderStyle.Width;


                (item[pconst_grdAccident_Remark].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Remark].HeaderStyle.Width;
                (item[pconst_grdAccident_Remark1].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grdAccident_ColIndex_Remark1].HeaderStyle.Width;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdAccident_Accident1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdAccident_Location1].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdAccident_Remark1].Controls[0] as TextBox).Visible = true;
                }
            }
        }

        //Grid New Code
        protected void grdAccident_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                //if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                //{
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MHrInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_Accident], pconst_grdAccident_Edit, pconst_grdAccident_Delete, pconst_grdAccident_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MHrInformation_Detail"] = null;
                Session["HR_MHrInformation_Detail"] = (Session["HR_MHrInformation_Detail_Original"] as DataSet).Copy();
            }


            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_Accident"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAccident.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MHrInformation_Detail"];

                for (int i = 0; i < grdLanguagesKnown.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[i][pconst_grdLanguagesKnown_Select] = (grdLanguagesKnown.Items[i][pconst_grdLanguagesKnown_Select].Controls[0] as CheckBox).Checked;
                }
                Session["HR_MHrInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion
        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["HR_MHrInformation_Screen_Initial_Information_Session"];
                if (varColumnUniqueName == pconst_grdIdentificationDetail_IdentificationUserDefineTypeID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_DocumentNumber)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_PlaceOfIssue)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_IssuingAuthority)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_DateOfIssue)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_ValidFrom)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdIdentificationDetail_ValidTill)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdTrainingAttended_TrainingName)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdTrainingAttended_Location)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdTrainingAttended_FromDate)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdTrainingAttended_ToDate)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdFamilyDetail_Name)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdFamilyDetail_RelationUserDefineTypeID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdFamilyDetail_GenderID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdFamilyDetail_DateOfBirth)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdFamilyDetail_Dependent)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_Organization)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_FromDate)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_ToDate)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_IndustryTypeUserDefineTypeID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_GrossAnnualRemuneration)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdWorkExp_CurrencyID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdQualification_QualificationID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdQualification_InstitutionUserDefineTypeID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdQualification_QualificationNatureID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdQualification_Percentage)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdQualification_QualificationClassID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdDisciplinaryActions_Memo)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdDisciplinaryActions_IssueByEmployeeID)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdDisciplinaryActions_IssueDate)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdSpecialDate_Description)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString();
                }
                if (varColumnUniqueName == pconst_grdSpecialDate_Date)
                {
                    lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MHrInformation_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdQualification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].NewRow();
                        else if (e.Item.OwnerGridID == grdWorkExp.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].NewRow();
                        else if (e.Item.OwnerGridID == grdLanguagesKnown.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].NewRow();
                        else if (e.Item.OwnerGridID == grdFamilyDetail.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].NewRow();
                        else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].NewRow();
                        else if (e.Item.OwnerGridID == grdIdentification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].NewRow();
                        else if (e.Item.OwnerGridID == grdDisciplinaryActions.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].NewRow();
                        else if (e.Item.OwnerGridID == grdSpecialDate.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].NewRow();
                        else if (e.Item.OwnerGridID == grdAccident.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].NewRow();

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdQualification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdWorkExp.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdLanguagesKnown.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Language].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdFamilyDetail.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdIdentification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdDisciplinaryActions.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdSpecialDate.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdAccident.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {///New added @@@@@@@@
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdQualification.ID)
                                {
                                    DataSet_Row[pconst_grdQualification_Delete] = false;
                                    DataSet_Row[pconst_grdQualification_QualificationID] = 0;
                                    DataSet_Row[pconst_grdQualification_SerialNo] = grdQualification.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdWorkExp.ID)
                                {
                                    DataSet_Row[pconst_grdWorkExp_Delete] = false;
                                    DataSet_Row[pconst_grdWorkExp_WorkExpID] = 0;
                                    DataSet_Row[pconst_grdWorkExp_SerialNo] = grdWorkExp.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdFamilyDetail.ID)
                                {
                                    DataSet_Row[pconst_grdFamilyDetail_Delete] = false;
                                    DataSet_Row[pconst_grdFamilyDetail_FamilyDetailID] = 0;
                                    //DataSet_Row[pconst_grdFamilyDetail_SerialNo] = grdQualification.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                                {
                                    DataSet_Row[pconst_grdTrainingAttended_Delete] = false;
                                    DataSet_Row[pconst_grdTrainingAttended_TrainingDetailID] = 0;
                                    //DataSet_Row[pconst_grdWorkExp_SerialNo] = grdWorkExp.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdIdentification.ID)
                                {
                                    DataSet_Row[pconst_grdIdentificationDetail_Delete] = false;
                                    DataSet_Row[pconst_grdIdentificationDetail_IdentificationDetailID] = 0;
                                    //DataSet_Row[pconst_grdQualification_SerialNo] = grdQualification.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdDisciplinaryActions.ID)
                                {
                                    DataSet_Row[pconst_grdDisciplinaryActions_Delete] = false;
                                    DataSet_Row[pconst_grdDisciplinaryActions_DisciplinaryActionID] = 0;
                                    //DataSet_Row[pconst_grdWorkExp_SerialNo] = grdWorkExp.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdSpecialDate.ID)
                                {
                                    DataSet_Row[pconst_grdSpecialDate_Delete] = false;
                                    DataSet_Row[pconst_grdSpecialDate_SpecialDateID] = 0;
                                    //DataSet_Row[pconst_grdQualification_SerialNo] = grdQualification.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows.Add(DataSet_Row);
                                }
                                else if (e.Item.OwnerGridID == grdAccident.ID)
                                {
                                    DataSet_Row[pconst_grdAccident_Delete] = false;
                                    DataSet_Row[pconst_grdAccident_AccidentID] = 0;
                                    //DataSet_Row[pconst_grdQualification_SerialNo] = grdQualification.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MHrInformation_Detail"] = SQL_MyDataSet_Detail_Information;

                                grdQualification.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Count;
                                grdWorkExp.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count;
                                grdFamilyDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows.Count;
                                grdTrainingAttended.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count;
                                grdIdentification.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows.Count;
                                grdDisciplinaryActions.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows.Count;
                                grdSpecialDate.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows.Count;
                                grdAccident.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdQualification.ID)
                                    DataSet_Row[pconst_grdQualification_Edit] = true;
                                else if (e.Item.OwnerGridID == grdWorkExp.ID)
                                    DataSet_Row[pconst_grdWorkExp_Edit] = true;
                                else if (e.Item.OwnerGridID == grdFamilyDetail.ID)
                                    DataSet_Row[pconst_grdFamilyDetail_Edit] = true;
                                else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                                    DataSet_Row[pconst_grdTrainingAttended_Edit] = true;
                                else if (e.Item.OwnerGridID == grdIdentification.ID)
                                    DataSet_Row[pconst_grdIdentificationDetail_Edit] = true;
                                else if (e.Item.OwnerGridID == grdDisciplinaryActions.ID)
                                    DataSet_Row[pconst_grdDisciplinaryActions_Edit] = true;
                                else if (e.Item.OwnerGridID == grdSpecialDate.ID)
                                    DataSet_Row[pconst_grdSpecialDate_Edit] = true;
                                else if (e.Item.OwnerGridID == grdAccident.ID)
                                    DataSet_Row[pconst_grdAccident_Edit] = true;

                                Session["HR_MHrInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }///New added @@@@@@@@
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MHrInformation_Detail"];

                    if (e.Item.OwnerGridID == grdQualification.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdWorkExp.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[(grdWorkExp.CurrentPageIndex * grdWorkExp.PageSize) + e.Item.ItemIndex][pconst_grdWorkExp_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[(grdWorkExp.CurrentPageIndex * grdWorkExp.PageSize) + e.Item.ItemIndex][pconst_grdWorkExp_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[(grdWorkExp.CurrentPageIndex * grdWorkExp.PageSize) + e.Item.ItemIndex][pconst_grdWorkExp_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdFamilyDetail.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[(grdFamilyDetail.CurrentPageIndex * grdFamilyDetail.PageSize) + e.Item.ItemIndex][pconst_grdFamilyDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[(grdFamilyDetail.CurrentPageIndex * grdFamilyDetail.PageSize) + e.Item.ItemIndex][pconst_grdFamilyDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_FamilyDetail].Rows[(grdFamilyDetail.CurrentPageIndex * grdFamilyDetail.PageSize) + e.Item.ItemIndex][pconst_grdFamilyDetail_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[(grdTrainingAttended.CurrentPageIndex * grdTrainingAttended.PageSize) + e.Item.ItemIndex][pconst_grdTrainingAttended_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[(grdTrainingAttended.CurrentPageIndex * grdTrainingAttended.PageSize) + e.Item.ItemIndex][pconst_grdTrainingAttended_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[(grdTrainingAttended.CurrentPageIndex * grdTrainingAttended.PageSize) + e.Item.ItemIndex][pconst_grdTrainingAttended_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdIdentification.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[(grdIdentification.CurrentPageIndex * grdIdentification.PageSize) + e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[(grdIdentification.CurrentPageIndex * grdIdentification.PageSize) + e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_IdentificationDetail].Rows[(grdIdentification.CurrentPageIndex * grdIdentification.PageSize) + e.Item.ItemIndex][pconst_grdIdentificationDetail_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdDisciplinaryActions.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[(grdDisciplinaryActions.CurrentPageIndex * grdDisciplinaryActions.PageSize) + e.Item.ItemIndex][pconst_grdDisciplinaryActions_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[(grdDisciplinaryActions.CurrentPageIndex * grdDisciplinaryActions.PageSize) + e.Item.ItemIndex][pconst_grdDisciplinaryActions_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_disciplinaryactiondetail].Rows[(grdDisciplinaryActions.CurrentPageIndex * grdDisciplinaryActions.PageSize) + e.Item.ItemIndex][pconst_grdDisciplinaryActions_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdSpecialDate.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[(grdSpecialDate.CurrentPageIndex * grdSpecialDate.PageSize) + e.Item.ItemIndex][pconst_grdSpecialDate_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[(grdSpecialDate.CurrentPageIndex * grdSpecialDate.PageSize) + e.Item.ItemIndex][pconst_grdSpecialDate_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_specialdatedetail].Rows[(grdSpecialDate.CurrentPageIndex * grdSpecialDate.PageSize) + e.Item.ItemIndex][pconst_grdSpecialDate_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdAccident.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows[(grdAccident.CurrentPageIndex * grdAccident.PageSize) + e.Item.ItemIndex][pconst_grdAccident_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows[(grdAccident.CurrentPageIndex * grdAccident.PageSize) + e.Item.ItemIndex][pconst_grdAccident_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Accident].Rows[(grdAccident.CurrentPageIndex * grdAccident.PageSize) + e.Item.ItemIndex][pconst_grdAccident_Delete].ToString()));

                    Session["HR_MHrInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void dsQualification_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsQualification, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsQualificationNature_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsQualificationNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_QualificationNature, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsQualificationClass_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsQualificationClass, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_QualificationClass, objLogin_Information.LoginLanguageID, false, true);

        }

        protected void dsInstitution_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInstitution, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution, objLogin_Information.LoginLanguageID, true);

        }

        protected void dsIndustryType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsIndustryType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType, objLogin_Information.LoginLanguageID, true);

        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, true);
        }

        protected void dsRelationUserDefineType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRelationUserDefineType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation, objLogin_Information.LoginLanguageID, true);

        }

        protected void dsIdentification_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsIdentification, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, objLogin_Information.LoginLanguageID, true);

        }

        protected void dsGender_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_hr_gender);
        }


        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            if (txtEmployeeCode.Text != "")
            {
               // DataRow My_DataRow; DataSet My_DataSet = new DataSet(); SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                //txtEmployeeCode.Text = My_DataRow["Code"].ToString();
                //txtEmployeeDescription.Text = My_DataRow["Description"].ToString();

                search();
            }
            else
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
            }

        }
    }
}
