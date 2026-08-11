using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;


namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployee_Qual_Exp_Training : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MEmployee_Qual_Exp_Training = 0;

        const byte pconstDataSet_Table_HR_Qualification = 0;
        const byte pconstDataSet_Table_HR_WorkExp = 1;
        const byte pconstDataSet_Table_HR_TrainingDetail = 2;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;

        //grdQualification
        const string pconst_grdQualification_Edit = "Edit";
        const string pconst_grdQualification_Delete = "Delete";
        const string pconst_grdQualification_SerialNo = "SerialNo";
        const string pconst_grdQualification_QualificationID = "QualificationID";
        const string pconst_grdQualification_EmployeeID = "EmployeeID";
        const string pconst_grdQualification_QualificationUserDefineTypeID = "QualificationUserDefineTypeID#";
        const string pconst_grdQualification_QualificationUserDefineTypeCode = "QualificationUserDefineTypeCode@";
        const string pconst_grdQualification_QualificationUserDefineType = "QualificationUserDefineType$";
        const string pconst_grdQualification_InstitutionUserDefineTypeID = "InstitutionUserDefineTypeID";
        const string pconst_grdQualification_InstitutionUserDefineTypeCode = "InstitutionUserDefineTypeCode@";
        const string pconst_grdQualification_InstitutionUserDefineType = "InstitutionUserDefineType";
        const string pconst_grdQualification_QualificationNatureID = "QualificationNatureID";
        const string pconst_grdQualification_Percentage = "Percentage";
        const string pconst_grdQualification_QualificationClassID = "QualificationClassID";
        const string pconst_grdQualification_FromDate = "FromDate";
        const string pconst_grdQualification_ToDate = "ToDate";
        const string pconst_grdQualification_Remark = "Remark";
        const string pconst_grdQualification_Remark1 = "Remark1";
        const string pconst_grdQualification_Language = "Language";
        const string pconst_grdQualification_Createdby = "Createdby";
        const string pconst_grdQualification_CreationDate = "CreationDate";
        const string pconst_grdQualification_ModifyBy = "ModifyBy";
        const string pconst_grdQualification_ModificationDate = "ModificationDate";
        const string pconst_grdQualification_QualificationUserDefineTypeID_Old = "QualificationUserDefineTypeID_Old";
        const string pconst_grdQualification_InstitutionUserDefineTypeID_Old = "InstitutionUserDefineTypeID_Old";

        const int pconst_grdQualification_ColIndex_Edit = 0;
        const int pconst_grdQualification_ColIndex_Delete = 1;
        const int pconst_grdQualification_ColIndex_SerialNo = 2;
        const int pconst_grdQualification_ColIndex_QualificationID = 3;
        const int pconst_grdQualification_ColIndex_EmployeeID = 4;
        const int pconst_grdQualification_ColIndex_QualificationUserDefineTypeID = 5;
        const int pconst_grdQualification_ColIndex_QualificationUserDefineTypeCode = 6;
        const int pconst_grdQualification_ColIndex_QualificationUserDefineType = 7;
        const int pconst_grdQualification_ColIndex_InstitutionUserDefineTypeID = 8;
        const int pconst_grdQualification_ColIndex_InstitutionUserDefineTypeCode = 9;
        const int pconst_grdQualification_ColIndex_InstitutionUserDefineType = 10;
        const int pconst_grdQualification_ColIndex_QualificationNatureID = 11;
        const int pconst_grdQualification_ColIndex_Percentage = 12;
        const int pconst_grdQualification_ColIndex_QualificationClassID = 13;
        const int pconst_grdQualification_ColIndex_FromDate = 14;
        const int pconst_grdQualification_ColIndex_ToDate = 15;
        const int pconst_grdQualification_ColIndex_Remark = 16;
        const int pconst_grdQualification_ColIndex_Remark1 = 17;
        const int pconst_grdQualification_ColIndex_Language = 18;
        const int pconst_grdQualification_ColIndex_Createdby = 19;
        const int pconst_grdQualification_ColIndex_CreationDate = 20;
        const int pconst_grdQualification_ColIndex_ModifyBy = 21;
        const int pconst_grdQualification_ColIndex_ModificationDate = 22;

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
        const string pconst_grdWorkExp_IndustryTypeUserDefineTypeID = "IndustryTypeUserDefineTypeID";
        const string pconst_grdWorkExp_IndustryTypeUserDefineTypeCode = "IndustryTypeUserDefineTypeCode@";
        const string pconst_grdWorkExp_IndustryTypeUserDefineType = "IndustryTypeUserDefineType";
        const string pconst_grdWorkExp_GrossAnnualRemuneration = "GrossAnnualRemuneration";
        const string pconst_grdWorkExp_CurrencyID = "CurrencyID";
        const string pconst_grdWorkExp_ReasonForChange = "ReasonForChange";
        const string pconst_grdWorkExp_ReasonForChange1 = "ReasonForChange1";
        const string pconst_grdWorkExp_Language = "Language";
        const string pconst_grdWorkExp_Createdby = "Createdby";
        const string pconst_grdWorkExp_CreationDate = "CreationDate";
        const string pconst_grdWorkExp_ModifyBy = "ModifyBy";
        const string pconst_grdWorkExp_ModificationDate = "ModificationDate";
        const string pconst_grdWorkExp_IndustryTypeUserDefineTypeID_Old = "IndustryTypeUserDefineTypeID_Old";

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
        const int pconst_grdWorkExp_ColIndex_IndustryTypeUserDefineTypeCode = 10;
        const int pconst_grdWorkExp_ColIndex_IndustryTypeUserDefineType = 11;
        const int pconst_grdWorkExp_ColIndex_GrossAnnualRemuneration = 12;
        const int pconst_grdWorkExp_ColIndex_CurrencyID = 13;
        const int pconst_grdWorkExp_ColIndex_ReasonForChange = 14;
        const int pconst_grdWorkExp_ColIndex_ReasonForChange1 = 15;
        const int pconst_grdWorkExp_ColIndex_Language = 16;
        const int pconst_grdWorkExp_ColIndex_Createdby = 17;
        const int pconst_grdWorkExp_ColIndex_CreationDate = 18;
        const int pconst_grdWorkExp_ColIndex_ModifyBy = 19;
        const int pconst_grdWorkExp_ColIndex_ModificationDate = 20;

        //grdTrainigDetail
        const string pconst_grdTrainingAttended_Edit = "Edit";
        const string pconst_grdTrainingAttended_Delete = "Delete";
        const string pconst_grdTrainingAttended_TrainingDetailID = "TrainingDetailID";
        const string pconst_grdTrainingAttended_EmployeeID = "EmployeeID";
        const string pconst_grdTrainingAttended_TrainingName = "TrainingName#";
        const string pconst_grdTrainingAttended_TrainingName1 = "TrainingName1";
        const string pconst_grdTrainingAttended_Location = "Location";
        const string pconst_grdTrainingAttended_Location1 = "Location1";
        const string pconst_grdTrainingAttended_Comments = "Comments";
        const string pconst_grdTrainingAttended_Comments1 = "Comments1";
        const string pconst_grdTrainingAttended_FromDate = "FromDate";
        const string pconst_grdTrainingAttended_ToDate = "ToDate";
        const string pconst_grdTrainingAttended_Remark = "Remark";
        const string pconst_grdTrainingAttended_Remark1 = "Remark1";
        const string pconst_grdTrainingAttended_Language = "Language";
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
        const int pconst_grdTrainingAttended_ColIndex_Language = 14;
        const int pconst_grdTrainingAttended_ColIndex_ColIndex_Createdby = 15;
        const int pconst_grdTrainingAttended_ColIndex_CreationDate = 16;
        const int pconst_grdTrainingAttended_ColIndex_ModifyBy = 17;
        const int pconst_grdTrainingAttended_ColIndex_ModificationDate = 18;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdQualification);
                    BL_Common.Grid_Common_Function.Clear_Grid(grdWorkExp);
                    BL_Common.Grid_Common_Function.Clear_Grid(grdTrainingAttended);

                    grdQualification.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification];
                    grdQualification.VirtualItemCount = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows.Count;
                    grdQualification.DataBind();

                    grdWorkExp.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp];
                    grdWorkExp.VirtualItemCount = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count;
                    grdWorkExp.DataBind();

                    grdTrainingAttended.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail];
                    grdTrainingAttended.VirtualItemCount = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count;
                    grdTrainingAttended.DataBind();
                }

                if (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows.Count > 0) || ((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count > 0) || ((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count > 0))
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployee_Qual_Exp_Training_search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, varEmployeeID);
                Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;
                Session["HR_MEmployee_Qual_Exp_Training_Original"] = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Copy();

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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if ((grdQualification.EditItems.Count != 0) || (grdQualification.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualification);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdWorkExp.EditItems.Count != 0) || (grdWorkExp.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 1;
                    rdmulpagedetails.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdWorkExp);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdTrainingAttended.EditItems.Count != 0) || (grdTrainingAttended.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 2;
                    rdmulpagedetails.SelectedIndex = 2;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTrainingAttended);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], pconst_grdQualification_QualificationID, pconst_grdQualification_Delete, false) == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp], pconst_grdWorkExp_WorkExpID, pconst_grdWorkExp_Delete, false) == false)
                    {

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], pconst_grdTrainingAttended_TrainingName, pconst_grdTrainingAttended_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdQualification, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], BL_Common.Common.Enum_Column_DataType.String, pconst_grdQualification_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdQualification_ColIndex_QualificationUserDefineTypeID) == false)
                {
                    //ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualification);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdTrainingAttended, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdTrainingAttended_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdTrainingAttended_ColIndex_TrainingName, pconst_grdTrainingAttended_ColIndex_TrainingName1, pconst_grdTrainingAttended_ColIndex_FromDate, pconst_grdTrainingAttended_ColIndex_ToDate) == false)
                    {
                        ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 2;
                        rdmulpagedetails.SelectedIndex = 2;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTrainingAttended);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdTrainingAttended, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdTrainingAttended_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdTrainingAttended_ColIndex_TrainingName, pconst_grdTrainingAttended_ColIndex_FromDate, pconst_grdTrainingAttended_ColIndex_ToDate) == false)
                    {
                        ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        rdtabdetails.SelectedIndex = 2;
                        rdmulpagedetails.SelectedIndex = 2;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTrainingAttended);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                for (int i = 0; i < grdQualification.Items.Count; i++)
                {
                    if ((Convert.ToBoolean((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i][pconst_grdQualification_Delete]) == false) && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]).ToString() != "")
                        && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]).ToString() != ""))
                    {
                        if (Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["FromDate"]) >= Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["ToDate"]))
                        {
                            ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, i, pconst_grdQualification_FromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < grdWorkExp.Items.Count; i++)
                {
                    if ((Convert.ToBoolean((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i][pconst_grdWorkExp_Delete]) == false) && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]).ToString() != "")
                        && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]).ToString() != ""))
                    {
                        if (Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["FromDate"]) >= Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["ToDate"]))
                        {
                            ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 1;
                            rdmulpagedetails.SelectedIndex = 1;
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWorkExp, i, pconst_grdWorkExp_FromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < grdTrainingAttended.Items.Count; i++)
                {
                    if ((Convert.ToBoolean((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i][pconst_grdTrainingAttended_Delete]) == false) && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]).ToString() != "")
                        && (((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]).ToString() != ""))
                    {
                        if (Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["FromDate"]) > Convert.ToDateTime((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[i]["ToDate"]))
                        {
                            ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                            rdtabdetails.SelectedIndex = 2;
                            rdmulpagedetails.SelectedIndex = 2;
                            BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdTrainingAttended, i, pconst_grdTrainingAttended_FromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                objWS_HR = new WS_MetaCube.WS_HR();
                int varReturnValue = 0;
                for (int i = 0; i < (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i][pconst_grdQualification_Delete]) == false)
                    {
                        varReturnValue = (objWS_HR.HR_MEmployee_Qual_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["QualificationUserDefineTypeID_Old"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification].Rows[i]["InstitutionUserDefineTypeID_Old"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                {
                                    ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, i, pconst_grdQualification_QualificationUserDefineTypeCode);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, i, pconst_grdQualification_QualificationUserDefineType);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                {
                                    ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdQualification, i, pconst_grdQualification_InstitutionUserDefineTypeCode);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, i, pconst_grdQualification_InstitutionUserDefineType);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }


                for (int i = 0; i < (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i][pconst_grdWorkExp_Delete]) == false)
                    {
                        varReturnValue = (objWS_HR.HR_MEmployee_WorkExp_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID"]),
                                        Convert.ToInt32((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp].Rows[i]["IndustryTypeUserDefineTypeID_Old"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                {
                                    ajxmngr.Alert((Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdWorkExp, i, pconst_grdWorkExp_IndustryTypeUserDefineTypeCode);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdWorkExp, i, pconst_grdWorkExp_IndustryTypeUserDefineType);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                imgbtnSearchCode.Enabled = true;

                Session["HR_MEmployee_Qual_Exp_Training_DataAdapter"] = null;
                Session["HR_MEmployee_Qual_Exp_Training"] = null;
                //*** Screen wise changes
                BL_Common.Grid_Common_Function.Clear_Grid(grdQualification);
                BL_Common.Grid_Common_Function.Clear_Grid(grdWorkExp);
                BL_Common.Grid_Common_Function.Clear_Grid(grdTrainingAttended);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
            
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three)] = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;

            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");

        }

        #endregion

        #region imgbtnSearchCode_Click & txtCode_TextChanged

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }


        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)] = null;
            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)] = null;
            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three)] = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode.Text.ToString(), true,Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualification);
            }

            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                ViewState["EmployeeID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //objWS_HR = new MetaCube.WebRef_Admin.WS_HR();
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                  //  BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    //
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training);
                    Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frm_hr_MEmployee_Qual_Exp_Training);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frm_hr_MEmployee_Qual_Exp_Training, 9053, 2, "A", "Metacube", "Common_i18N", 0);

                    ViewState["EmployeeID"] = 0;
                    ViewState["SetReadOnlyColumn_Qualification"] = true;
                    ViewState["SetReadOnlyColumn_WorkExp"] = true;
                    ViewState["SetReadOnlyColumn_Training"] = true;

               
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;


                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                    }
                    else
                    {
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                    }

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQualification, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWorkExp, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTrainingAttended, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdQualification.Columns[pconst_grdQualification_ColIndex_Remark1].Visible = true;

                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_ReasonForChange1].Visible = true;
                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_Organization1].Visible = true;

                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_TrainingName1].Visible = true;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Location1].Visible = true;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Remark1].Visible = true;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Comments1].Visible = true;

                        grdQualification.Columns[pconst_grdQualification_ColIndex_Language].Visible = false;
                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_Language].Visible = false;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdQualification.Columns[pconst_grdQualification_ColIndex_Remark1].Visible = false;

                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_ReasonForChange1].Visible = false;
                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_Organization1].Visible = false;

                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_TrainingName1].Visible = false;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Location1].Visible = false;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Remark1].Visible = false;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Comments1].Visible = false;

                        grdQualification.Columns[pconst_grdQualification_ColIndex_Language].Visible = true;
                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_Language].Visible = true;
                        grdTrainingAttended.Columns[pconst_grdTrainingAttended_ColIndex_Language].Visible = true;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdQualification.Columns[pconst_grdQualification_ColIndex_InstitutionUserDefineType].HeaderStyle.Font.Italic = true;

                        grdWorkExp.Columns[pconst_grdWorkExp_ColIndex_IndustryTypeUserDefineType].HeaderStyle.Font.Italic = true;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)] = null;
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)] = null;
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three)] = null;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_HR = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_HR.HR_MEmployee_Qual_Exp_Training_save(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), objLogin_Information.LoginUserID, (Session["HR_MEmployee_Qual_Exp_Training"]) as DataSet,
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)] as DataSet))),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two)] as DataSet))),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three)] as DataSet) == null ? null : ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three)] as DataSet))));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Grid New Code
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                            //Grid New Code
                            ViewState["ScreenInEditMode"] = true;
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                            //Clear_Page_Control();
                            ViewState["ScreenInEditMode"] = false;
                            Set_Operation_Button();
                        }
                    }
                    //$$$ If update into database is not sucessful
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    objWS_HR = new WS_MetaCube.WS_HR();
        //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
        //    DataSet Sql_MyDataSet = new DataSet();

        //    try
        //    {
        //        //*** Screen wise changes for parameter
        //        Sql_MyDataSet = objWS_HR.HR_MEmployee_FAMI_SPDate_search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, Convert.ToInt32(ViewState["EmployeeID"]));

        //        //$$$ If in search system found records
        //        if ((Sql_MyDataSet != null) && (Sql_MyDataSet.IsInitialized != false))
        //        {
        //            Session["HR_MEmployee_Qual_Exp_Training"] = Sql_MyDataSet;
        //            //Session["HR_MEmployee_Qual_Exp_Training_DataAdapter"] = SQL_MyDataAdapter;
        //            ViewState["ScreenInEditMode"] = true;
        //            Set_Operation_Button();

        //            //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MVolumeRebate].Rows.Count.ToString() +
        //            lblMessage.Text = " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
        //        }
        //        //$$$ If in search system not found record
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        objWS_HR = null;
        //        Sql_MyDataSet = null;
        //        SQL_MyDataAdapter = null;
        //    }
        //}

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["HR_MEmployee_Qual_Exp_Training"];

                    //*** Screen wise changes for parameter
                    varError_Number = objWS_HR.HR_MEmployee_Qual_Exp_Training_Delete(Convert.ToInt32(ViewState["EmployeeID"]));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_MEmployee_Qual_Exp_Training"] = Sql_MyDataSet;
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                        ViewState["ScreenInEditMode"] = false;
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();

                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }

                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        }

        protected void grdQualification_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Qualification"]) == true)
            {
                for (int i = 0; i < grdQualification.Items.Count; i++)
                {
                    //grdQualification.Items[i][pconst_grdQualification_SerialNo].Text = Convert.ToString((grdQualification.CurrentPageIndex * grdQualification.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdQualification, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], pconst_grdQualification_Edit, pconst_grdQualification_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Qualification"] = false;
            }
        }

        //Grid New Code
        protected void grdQualification_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQualification.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdQualification_ItemDataBound(object sender, GridItemEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //int pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQualification, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdQualification, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;



                if (((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    //SearchResult = objWS_Admin.UserDefineCode_Search(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", true, false, out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    //}
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).Text = "";
                    //}
                }

                if (((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    //SearchResult = objWS_Admin.UserDefineCode_Search(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", true, false, out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    //}
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).Text = "";
                    //}
                }

                ((e.Item as GridEditableItem)[pconst_grdQualification_Percentage].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdQualification_Percentage].Controls[0] as RadNumericTextBox).MaxValue = 100;

                (item[pconst_grdQualification_Percentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdQualification_Percentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).ReadOnly = false;
                }

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdQualification_Language].FindControl("imgbtnLanguage");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQualification, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox), (item[pconst_grdQualification_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQualification, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox), imgbtnLanguage);
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQualification, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox), imgbtnLanguage);
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdQualification_QualificationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdQualification_QualificationID].Controls[0] as RadNumericTextBox).Text);

                //if (Convert.ToInt32(varModuleDetailID) != 0)
                //{
                //    ViewState["grdQualification_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //}
                //else
                //{
                //    varModuleDetailID = 0;
                //    ViewState["grdQualification_ItemsCount"] = grdQualification.Items.Count;
                //}
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.HR + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdQualification.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.One) + ")");

            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdQualification_QualificationUserDefineTypeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdQualification_QualificationUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //Comment by gokul
                hdfFixedColumnText1.Value = pconst_grdQualification_QualificationUserDefineTypeCode + "," + pconst_grdQualification_QualificationUserDefineType + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
              //  BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdQualification_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdQualification_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtInstitutionUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution);

                    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtQualificationUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdQualification.Columns[pconst_grdQualification_ColIndex_QualificationUserDefineType].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtInstitutionUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution);

                    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtQualificationUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdQualification.Columns[pconst_grdQualification_ColIndex_QualificationUserDefineType].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdQualification.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification);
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_Qualification], pconst_grdQualification_Edit, pconst_grdQualification_Delete, pconst_grdQualification_SerialNo);
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEmployee_Qual_Exp_Training"] = null;
                Session["HR_MEmployee_Qual_Exp_Training"] = (Session["HR_MEmployee_Qual_Exp_Training_Original"] as DataSet).Copy();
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
                    if (grdQualification.EditItems.Count != 0 || (grdQualification.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet);
                Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdWorkExp_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_WorkExp"]) == true)
            {
                for (int i = 0; i < grdWorkExp.Items.Count; i++)
                {
                    //grdWorkExp.Items[i][pconst_grdWorkExp_SerialNo].Text = Convert.ToString((grdWorkExp.CurrentPageIndex * grdWorkExp.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdWorkExp, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp], pconst_grdWorkExp_Edit, pconst_grdWorkExp_Delete, i);
                }
                ViewState["SetReadOnlyColumn_WorkExp"] = false;
            }
        }


        //Grid New Code
        protected void grdWorkExp_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWorkExp.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdWorkExp_ItemDataBound(object sender, GridItemEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //int pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;

            int varModuleDetailID;
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWorkExp, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdWorkExp, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    //SearchResult = objWS_Admin.UserDefineCode_Search(BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", true, false, out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    //if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_Qualification].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    //}
                    //else
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                    //    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).Text = "";
                    //}
                }

                ((e.Item as GridEditableItem)[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).MinValue = 0;
                ((e.Item as GridEditableItem)[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;

                (item[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).ReadOnly = false;
                }

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdWorkExp_Language].FindControl("imgbtnLanguage");

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWorkExp, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdWorkExp_Organization].Controls[0] as TextBox), (item[pconst_grdWorkExp_ReasonForChange1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWorkExp, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdWorkExp_Organization].Controls[0] as TextBox), imgbtnLanguage);
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWorkExp, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdWorkExp_Organization].Controls[0] as TextBox), imgbtnLanguage);
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdWorkExp_WorkExpID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdWorkExp_WorkExpID].Controls[0] as RadNumericTextBox).Text);
                               
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.HR + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdWorkExp.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Two) + ")");
                
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText2.Value = pconst_grdWorkExp_Organization + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //Comment by gokul
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Two);
            
            }
        }

        protected void grdWorkExp_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdWorkExp_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtIndustryTypeUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWorkExp_IndustryTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWorkExp.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtIndustryTypeUserDefineType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWorkExp_IndustryTypeUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWorkExp.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType);
                }
                ((e.Item as GridEditableItem)[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox).MinValue = 0;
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
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_WorkExp], pconst_grdWorkExp_Edit, pconst_grdWorkExp_Delete, pconst_grdWorkExp_SerialNo);
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEmployee_Qual_Exp_Training"] = null;
                Session["HR_MEmployee_Qual_Exp_Training"] = (Session["HR_MEmployee_Qual_Exp_Training_Original"] as DataSet).Copy();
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
                    if (grdWorkExp.EditItems.Count != 0 || (grdWorkExp.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_Qual_Exp_Training_Original"] as DataSet);
                Session["HR_MEmployee_Qual_Exp_Training_Original"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdTrainingAttended_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn_Training"]) == true)
            {
                for (int i = 0; i < grdTrainingAttended.Items.Count; i++)
                {
                    //grdTrainingAttended.Items[i][pconst_grdTrainingAttended_SerialNo].Text = Convert.ToString((grdTrainingAttended.CurrentPageIndex * grdTrainingAttended.PageSize) + (i + 1));
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdTrainingAttended, (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], pconst_grdTrainingAttended_Edit, pconst_grdTrainingAttended_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Training"] = false;
            }
        }


        protected void grdTrainingAttended_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTrainingAttended.DataSource = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdTrainingAttended_ItemDataBound(object sender, GridItemEventArgs e)
        {
            int varModuleDetailID;
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTrainingAttended, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTrainingAttended, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdTrainingAttended_Language].FindControl("imgbtnLanguage");

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTrainingAttended, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdTrainingAttended_TrainingName].Controls[0] as TextBox), (item[pconst_grdTrainingAttended_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTrainingAttended, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdTrainingAttended_TrainingName].Controls[0] as TextBox), imgbtnLanguage);
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdTrainingAttended_TrainingDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdTrainingAttended_TrainingDetailID].Controls[0] as RadNumericTextBox).Text);
                                
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.HR + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdTrainingAttended.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.Three) + ")");
           }

            if (e.Item is GridCommandItem)
            {
                //Comment by gokul
                hdfFixedColumnText3.Value = pconst_grdTrainingAttended_TrainingName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.One);
            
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
                //    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["HR_MEmployee_Qual_Exp_Training"] as DataSet).Tables[pconstDataSet_Table_HR_TrainingDetail], pconst_grdTrainingAttended_Edit, pconst_grdTrainingAttended_Delete, pconst_grdTrainingAttended_SerialNo);
                //}

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MEmployee_Qual_Exp_Training"] = null;
                Session["HR_MEmployee_Qual_Exp_Training"] = (Session["HR_MEmployee_Qual_Exp_Training_Original"] as DataSet).Copy();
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
                    if (grdTrainingAttended.EditItems.Count != 0 || (grdTrainingAttended.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["HR_MEmployee_Qual_Exp_Training"] as DataSet);
                Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_Qual_Exp_Training"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdQualification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].NewRow();
                        else if (e.Item.OwnerGridID == grdWorkExp.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].NewRow();
                        else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].NewRow();

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdQualification.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdWorkExp.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[e.Item.ItemIndex];
                        else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[e.Item.ItemIndex];

                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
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
                                else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                                {
                                    DataSet_Row[pconst_grdTrainingAttended_Delete] = false;
                                    DataSet_Row[pconst_grdTrainingAttended_TrainingDetailID] = 0;
                                    //DataSet_Row[pconst_grdWorkExp_SerialNo] = grdWorkExp.Items.Count + 1;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;

                                grdQualification.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows.Count;
                                grdWorkExp.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows.Count;
                                grdTrainingAttended.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows.Count;

                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdQualification.ID)
                                    DataSet_Row[pconst_grdQualification_Edit] = true;
                                else if (e.Item.OwnerGridID == grdWorkExp.ID)
                                    DataSet_Row[pconst_grdWorkExp_Edit] = true;
                                else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                                    DataSet_Row[pconst_grdTrainingAttended_Edit] = true;

                                Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (e.Item.OwnerGridID == grdQualification.ID)
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdQualification.Items.Count + ");", true);
                            else if (e.Item.OwnerGridID == grdWorkExp.ID)
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdWorkExp.Items.Count + ");", true);
                            else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdTrainingAttended.Items.Count + ");", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployee_Qual_Exp_Training"];

                    if (e.Item.OwnerGridID == grdQualification.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdQualification_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdWorkExp.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_WorkExp].Rows[e.Item.ItemIndex][pconst_grdWorkExp_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdWorkExp_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdWorkExp_Delete].ToString()));
                    else if (e.Item.OwnerGridID == grdTrainingAttended.ID)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_TrainingDetail].Rows[e.Item.ItemIndex][pconst_grdTrainingAttended_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdTrainingAttended_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_Qualification].Rows[e.Item.ItemIndex][pconst_grdTrainingAttended_Delete].ToString()));

                    Session["HR_MEmployee_Qual_Exp_Training"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["HR_MEmployee_Qual_Exp_Training_Screen_Initial_Information_Session"];

                if (varColumnUniqueName == pconst_grdTrainingAttended_TrainingName)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdTrainingAttended, varItemIndex, pconst_grdTrainingAttended_TrainingName);
                }
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (varColumnUniqueName == pconst_grdTrainingAttended_TrainingName1)
                    {
                        ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdTrainingAttended, varItemIndex, pconst_grdTrainingAttended_TrainingName1);
                    }
                }
                if (varColumnUniqueName == pconst_grdWorkExp_Organization)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWorkExp, varItemIndex, pconst_grdWorkExp_Organization);
                }
                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    if (varColumnUniqueName == pconst_grdWorkExp_Organization1)
                    {
                        ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdWorkExp, varItemIndex, pconst_grdWorkExp_Organization1);
                    }
                }
                if (varColumnUniqueName == pconst_grdWorkExp_FromDate)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdWorkExp, varItemIndex, pconst_grdWorkExp_FromDate);
                }

                if (varColumnUniqueName == pconst_grdWorkExp_ToDate)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdWorkExp, varItemIndex, pconst_grdWorkExp_ToDate);
                }


                if (varColumnUniqueName == pconst_grdQualification_QualificationUserDefineTypeID)
                {
                    ajxmngr.Alert(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, varItemIndex, pconst_grdQualification_QualificationUserDefineTypeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdQualification, varItemIndex, pconst_grdQualification_QualificationUserDefineType);
                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training);
                                hdfSoftwareSubComponentID.Value = "";
                                return;
                            }
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                            {
                                if (varSearchComponent_Grid.Length == 1)
                                {
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                                }

                                if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                                {

                                    switch (Convert.ToInt16(varSearchComponent[1]))
                                    {
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfEmployeeID);
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;


                                                    if (hdfEmployeeID.Value != "")
                                                    {
                                                        ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQualification);
                                                    }

                                                    else
                                                    {
                                                        hdfEmployeeID.Value = "";
                                                        txtCode.Text = "";
                                                        txtDescription.Text = "";


                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;
                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Work_Experience_Detail)] = null;
                                                        Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Qual_Exp_Training) + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent_Functions.Qualification_Detail)] = null;

                                                        ViewState["EmployeeID"] = 0;
                                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                            {
                                                if (varSearchComponent_Grid[2] == grdQualification.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdQualification_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdQualification_InstitutionUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationNatureID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox));
                                                            }
                                                        }

                                                        hdfSearchComponent.Value = "";
                                                    }

                                                    if (varSearchComponent[2].ToString() == pconst_grdQualification_QualificationUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox));
                                                            }

                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdQualification, ((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdQualification_Row"] = null;
                                                }

                                                if (varSearchComponent_Grid[2] == grdWorkExp.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdWorkExp_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdWorkExp_IndustryTypeUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdWorkExp_Row"] = null;
                                                }
                                            }
                                            break;
                                    }
                                    Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                    hdfSoftwareSubComponentID.Value = "";
                                }
                            }
                            break;
                    }
                }
            }
        }


        protected void txtInstitutionUserDefineType_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineTypeCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", (sender as TextBox).Text, false, true);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Institution, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdQualification_InstitutionUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdQualification_QualificationNatureID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtQualificationUserDefineType_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineTypeCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", (sender as TextBox).Text, false, true);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Qualification, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdQualification_QualificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox));
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdQualification, (varGridEditableItem[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtIndustryTypeUserDefineType_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWorkExp_IndustryTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_IndustryType, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdWorkExp_IndustryTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWorkExp_GrossAnnualRemuneration].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdQualification_Row"];
                GridItemEventArgs e2 = (GridItemEventArgs)Session["grdWorkExp_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineTypeCode.ToString()))
                        {
                            txtQualificationUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineTypeCode].Controls[0] as TextBox), e);
                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineTypeCode.ToString()))
                        {
                            txtInstitutionUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineTypeCode].Controls[0] as TextBox), e);

                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdWorkExp_IndustryTypeUserDefineTypeCode.ToString()))
                        {
                            txtIndustryTypeUserDefineType_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineTypeCode].Controls[0] as TextBox), e);

                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualification_QualificationUserDefineType.ToString()))
                        {
                            txtQualificationUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualification_QualificationUserDefineType].Controls[0] as TextBox), e);
                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdQualification_InstitutionUserDefineType.ToString()))
                        {
                            txtInstitutionUserDefineType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdQualification_InstitutionUserDefineType].Controls[0] as TextBox), e);
                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdWorkExp_IndustryTypeUserDefineType.ToString()))
                        {
                            txtIndustryTypeUserDefineType_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWorkExp_IndustryTypeUserDefineType].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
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

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, true);
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}
