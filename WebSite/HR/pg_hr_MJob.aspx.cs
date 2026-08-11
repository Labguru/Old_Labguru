using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
namespace DentaSoft.HR
{
    public partial class pg_hr_MJob : System.Web.UI.Page
    {

        #region Varibles_Declaration


        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_HR_MJob = 0;
        const byte pconstDataSet_Table_HR_MJob_Grade_Detail = 0;

        const string pconst_grdApplicableGrade_Edit = "Edit";
        const string pconst_grdApplicableGrade_Delete = "Delete";
        const string pconst_grdApplicableGrade_JobGradeID = "JobGradeID";
        const string pconst_grdApplicableGrade_JobID = "JobID";
        const string pconst_grdApplicableGrade_ParentGradeID = "ParentGradeID#";
        const string pconst_grdApplicableGrade_GradeCode = "GradeCode@";
        const string pconst_grdApplicableGrade_Grade = "Grade$";
        const string pconst_grdApplicableGrade_CreatedBy = "CreatedBy";
        const string pconst_grdApplicableGrade_CreationDate = "CreationDate";
        const string pconst_grdApplicableGrade_ModifyBy = "ModifyBy";
        const string pconst_grdApplicableGrade_ModificationDate = "ModificationDate";

        const int pconst_grdApplicableGrade_ColIndex_Edit = 0;
        const int pconst_grdApplicableGrade_ColIndex_Delete = 1;
        const int pconst_grdApplicableGrade_ColIndex_JobGradeID = 2;
        const int pconst_grdApplicableGrade_ColIndex_JobID = 3;
        const int pconst_grdApplicableGrade_ColIndex_ParentGradeID = 4;
        const int pconst_grdApplicableGrade_ColIndex_GradeCode = 5;
        const int pconst_grdApplicableGrade_ColIndex_Grade = 6;
        const int pconst_grdApplicableGrade_ColIndex_CreatedBy = 7;
        const int pconst_grdApplicableGrade_ColIndex_CreationDate = 8;
        const int pconst_grdApplicableGrade_ColIndex_ModifyBy = 9;
        const int pconst_grdApplicableGrade_ColIndex_ModificationDate = 10;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //    rqfvJobCode.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //    rqfvJobDescription.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //    rqfvJobTitle.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //    rqfvJobLevelCode.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //    rqfvJobClassificationCode.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //    rqfcmbStatus.ErrorMessage = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //    //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MJob_Detail_Grade"];
            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        rdmulpagedetails.SelectedIndex = 0;
                        rdtabdetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && (bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true)
                    {
                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        rdmulpagedetails.SelectedIndex = 0;
                        rdtabdetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (txtJobCode.Text == "")
                    {
                        if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                        {
                            ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            rdmulpagedetails.SelectedIndex = 0;
                            rdtabdetails.SelectedIndex = 0;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (txtJobDescription.Text == "")
                    {
                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        rdmulpagedetails.SelectedIndex = 0;
                        rdtabdetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDescription);

                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (Convert.ToByte(cmbStatus.SelectedValue) == 0)
                    {
                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        rdmulpagedetails.SelectedIndex = 0;
                        rdtabdetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (txtJobTitle.Text == "")
                    {
                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        rdmulpagedetails.SelectedIndex = 0;
                        rdtabdetails.SelectedIndex = 0;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobTitle);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    // commented as no udt will be compulsory...........

                    //else if (txtJobLevelCode.Text == "")
                    //{
                    //    ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    //    rdmulpagedetails.SelectedIndex = 0;
                    //    rdtabdetails.SelectedIndex = 0;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //else if (txtJobClassificationCode.Text == "")
                    //{
                    //    ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    //    rdmulpagedetails.SelectedIndex = 0;
                    //    rdtabdetails.SelectedIndex = 0;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if ((((bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else if ((((bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false) || ((bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true)) && (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Activate)))
                        {
                            if (Convert.ToBoolean((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if (Check_For_Change() != true && (bool)ViewState["Detail_Info_Changed"] != true)
                                {
                                    ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            rdmulpagedetails.SelectedIndex = 0;
                            rdtabdetails.SelectedIndex = 0;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdApplicableGrade, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_MJob_Detail_Grade"] as DataSet).Tables[pconstDataSet_Table_HR_MJob_Grade_Detail], pconst_grdApplicableGrade_GradeCode, pconst_grdApplicableGrade_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdApplicableGrade);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Activate)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdApplicableGrade, (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[pconstDataSet_Table_HR_MJob_Grade_Detail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdApplicableGrade_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdApplicableGrade_ColIndex_ParentGradeID) == false)
                        {
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdApplicableGrade);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdApplicableGrade_ParentGradeID.Remove(pconst_grdApplicableGrade_ParentGradeID.Length - 1)]) != 0)
                            {
                                if (objWS_HR.HR_MGrade_Check_deactivate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdApplicableGrade_ParentGradeID.Remove(pconst_grdApplicableGrade_ParentGradeID.Length - 1)].ToString()), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdApplicableGrade_JobGradeID].ToString())) == true)
                                {
                                    ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdApplicableGrade, i, pconst_grdApplicableGrade_GradeCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdApplicableGrade, (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[pconstDataSet_Table_HR_MJob_Grade_Detail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdApplicableGrade_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdApplicableGrade_ColIndex_ParentGradeID) == false)
                        {
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdApplicableGrade);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob), Convert.ToInt32(ViewState["JobID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] = SQL_MyDataSet_MultiLanguage_Information;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_MJob_DataSet"] == null ? null : (Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Grade(int varJobID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varJobID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdApplicableGrade);
                    Session["HR_MJob_Detail_Grade"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MJob_Detail_Grade_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varJobID == 0)
                {
                    (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MJob_Detail_Grade_Original"] = (Session["HR_MJob_Detail_Grade"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MJob_Search_Detail_Information_Grade(0, varJobID);
                    Session["HR_MJob_Detail_Grade"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MJob_Detail_Grade_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_Grade(int varJobID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Grade(varJobID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdApplicableGrade);
                    grdApplicableGrade.DataSource = (DataSet)Session["HR_MJob_Detail_Grade"];
                    grdApplicableGrade.VirtualItemCount = (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[0].Rows.Count;
                    grdApplicableGrade.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                txtJobCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtJobDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                ViewState["JobID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobID"].ToString();

                txtJobTitle.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobTitle"].ToString();
                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                hdfJobLevelUserDefineTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineTypeID"].ToString();
                txtJobLevelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineTypeCode"].ToString();
                txtJobLevelDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineType"].ToString();

                hdfJobClassificationUserDefineTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineTypeID"].ToString();
                txtJobClassificationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineTypeCode"].ToString();
                txtJobClassificationDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineType"].ToString();
                txtProfileDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ProfileDescription"].ToString();
                txtComments.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Comments"].ToString();
                hdfParentJob.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ParentJobID"].ToString();

                cmbVersion.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                chkDeactivate.Enabled = true;
                chkDeactivate.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] = null;


                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(cmbVersion.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count.ToString());
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
                Set_Grid_Value_From_DataSet_Grade(Convert.ToInt32(ViewState["JobID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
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
                Sql_MyDataSet = (DataSet)Session["HR_MJob_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Code"] = txtJobCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Description"] = txtJobDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobID"] = ViewState["JobID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobTitle"] = txtJobTitle.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineTypeID"] = Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineTypeCode"] = txtJobLevelCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobLevelUserDefineType"] = txtJobLevelDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineTypeID"] = Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineTypeCode"] = txtJobClassificationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobClassificationUserDefineType"] = txtJobClassificationDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ProfileDescription"] = txtProfileDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Createdby"] = lblCreatedBy.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ModifyBy"] = lblModifyBy.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["CreationDate"] = lblCreationDate.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ModificationDate"] = lblModificationDate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Comments"] = txtComments.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ParentJobID"] = Convert.ToInt32(hdfParentJob.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentJob.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]);

                Sql_MyDataSet.AcceptChanges();
                Session["HR_MJob_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                txtJobCode.Text = "";
                txtJobDescription.Text = "";
                ViewState["JobID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkDeactivate.Checked = false;
                txtJobTitle.Text = "";
                hdfParentJob.Value = "";
                hdfJobcode.Value = "";
                hdfJobLevelUserDefineTypeID.Value = "";
                txtJobLevelCode.Text = "";
                txtJobLevelDescription.Text = "";
                hdfJobClassificationUserDefineTypeID.Value = "";
                txtJobClassificationCode.Text = "";
                txtJobClassificationDescription.Text = "";
                txtProfileDescription.Text = "";
                txtComments.Text = "";
                cmbVersion.Items.Clear();
                cmbVersion.SelectedValue = "";
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblRecord.Text = "";
                txtRecord.Text = "";
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] = null;

                ViewState["Detail_Info_Changed"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet_Grade(Convert.ToInt32(ViewState["JobID"]), false);
                Session["HR_MJob_DataAdapter"] = null;
                Session["HR_MJob_DataSet"] = null;

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Display_Message_For_Compulsary_Column

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdApplicableGrade_ParentGradeID)
                {
                    ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdApplicableGrade, varItemIndex, pconst_grdApplicableGrade_GradeCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Single_Row_In_Dataset

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            Session["HR_MJob_Detail_Grade_Compare"] = (Session["HR_MJob_Detail_Grade"] as DataSet).Copy();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MJob_Detail_Grade"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdApplicableGrade.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdApplicableGrade.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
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
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdApplicableGrade.ID)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                    DataSet_Row[pconst_grdApplicableGrade_Delete] = false;
                                    DataSet_Row[pconst_grdApplicableGrade_JobGradeID] = 0;
                                    DataSet_Row[pconst_grdApplicableGrade_JobID] = Convert.ToInt32(ViewState["JobID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MJob_Grade_Detail].Rows.Add(DataSet_Row);
                                }
                                Session["HR_MJob_Detail_Grade"] = SQL_MyDataSet_Detail_Information;
                                grdApplicableGrade.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MJob_Grade_Detail].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdApplicableGrade_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdApplicableGrade_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }

                                Session["HR_MJob_Detail_Grade"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdApplicableGrade.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MJob_Detail_Grade"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MJob_Grade_Detail].Rows[e.Item.ItemIndex][pconst_grdApplicableGrade_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MJob_Grade_Detail].Rows[e.Item.ItemIndex][pconst_grdApplicableGrade_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MJob_Grade_Detail].Rows[e.Item.ItemIndex][pconst_grdApplicableGrade_Delete].ToString()));
                    Session["HR_MJob_Detail_Grade"] = SQL_MyDataSet_Detail_Information;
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

        #endregion

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
               (Convert.ToString(DataSet_Row[pconst_grdApplicableGrade_Grade.Remove(pconst_grdApplicableGrade_Grade.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdApplicableGrade_Grade.Remove(pconst_grdApplicableGrade_Grade.Length - 1)]) != Convert.ToString((Session["HR_MJob_Detail_Grade_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[e.Item.ItemIndex][pconst_grdApplicableGrade_Grade.Remove(pconst_grdApplicableGrade_Grade.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_MJob_Detail_Grade_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[e.Item.ItemIndex][pconst_grdApplicableGrade_Grade.Remove(pconst_grdApplicableGrade_Grade.Length - 1)]))
               )
            {
                return true;
            }
            else
            {
                return false;
            }


        }
        #endregion

        #region Fill combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob), objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varAmendmentNo)
        {
            cmbVersion.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentNo); i >= 0; i--)
            {
                if (varAmendmentNo == 0)
                {
                    cmbVersion.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersion.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersion.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,i.ToString()), "" + i));
                }
            }
            cmbVersion.SelectedValue = varAmendmentNo.ToString();
            ViewState["RecordWise_Max_AmendmentNo"] = cmbVersion.SelectedValue;
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            Search_Default_job_level();
            Search_Default_JobClassification();
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varJobCode, out int varJobID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            varJobCode = "";
            varJobID = 0;

            int varError_Number = 0;

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_MJob_Insert(Convert.ToInt32(hdfParentJob.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentJob.Value), Convert.ToInt32(ViewState["JobID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), txtJobCode.Text.Trim(), txtJobDescription.Text.Trim(), Convert.ToByte(cmbVersion.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersion.SelectedValue) + 1), txtJobTitle.Text.Trim(), true, chkDeactivate.Checked, Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value), Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value), txtProfileDescription.Text.Trim(), txtComments.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], Session["HR_MJob_Detail_Grade"] as DataSet, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] as DataSet).Copy()), varFromAuthorized, varFromAmendment, out varJobCode, out varJobID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varJobCode;
                    }
                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;

                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;

            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(object sender, bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["HR_MJob_DataSet"] as DataSet);
            try
            {
                varError_Number = objWS_HR.HR_MJob_Update(Convert.ToInt32(ViewState["JobID"]), Convert.ToInt32(hdfParentJob.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentJob.Value), txtJobCode.Text.Trim(), txtJobDescription.Text.Trim(), chkDeactivate.Checked, txtJobTitle.Text.Trim(), Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value), Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value), txtProfileDescription.Text.Trim(), txtComments.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, Session["HR_MJob_Detail_Grade"] as DataSet, (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob)] as DataSet).Copy());

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        Set_Control_Value_From_DataSet((Session["HR_MJob_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromAuthorized == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (
                    (((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobTitle"]).ToString() != "" && (txtJobTitle.Text != ((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobTitle"]).ToString())) ||

                    (Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value) != Convert.ToInt32((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobLevelUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobLevelUserDefineTypeID"].ToString())) ||

                    (Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value) != Convert.ToInt32((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobClassificationUserDefineTypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobClassificationUserDefineTypeID"].ToString())) ||

                    (txtProfileDescription.Text != ((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ProfileDescription"]).ToString()) ||

                    (txtComments.Text != ((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Comments"]).ToString())

                )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Version_Record

        protected int Version_Record(object sender, bool varFromAuthorized)
        {
            int varJobID = 0;
            string varJobCode = "";
            int varError_Number = 0;

            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varJobCode, out varJobID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["JobID"] = varJobID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                            Set_Control_Value_From_DataSet((Session["HR_MJob_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                        }
                    }
                    //$$$ If amend is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation
                        else
                        {
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;


            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region cmbAmendmentNo_SelectedIndexChanged

        protected void cmbAmendmentNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersion.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MJob_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    //Commentd By Vaibhav,...
                    SearchResult = objWS_HR.HR_MJob_Search(0, 0, txtJobCode.Text.Trim(), "", "", Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, 0, 0, "", "", true, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        rdtabdetails.SelectedIndex = 0;
                        rdmulpagedetails.SelectedIndex = 0;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #endregion

        #region  grdApplicableGrade

        protected void grdApplicableGrade_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Grade"] == true)
            {
                for (int i = 0; i < grdApplicableGrade.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdApplicableGrade, (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[pconstDataSet_Table_HR_MJob_Grade_Detail], pconst_grdApplicableGrade_Edit, pconst_grdApplicableGrade_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Grade"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdApplicableGrade, pconst_grdApplicableGrade_CreationDate, pconst_grdApplicableGrade_ModificationDate);

        }
        protected void grdApplicableGrade_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdApplicableGrade.DataSource = (Session["HR_MJob_Detail_Grade"] as DataSet).Tables[pconstDataSet_Table_HR_MJob_Grade_Detail];
            }
        }

        protected void grdApplicableGrade_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdApplicableGrade, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdApplicableGrade, e);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox));
                }
                //(item[pconst_grdApplicableGrade_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdApplicableGrade_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdApplicableGrade_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdApplicableGrade_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdApplicableGrade,  pconst_grdApplicableGrade_CreationDate, pconst_grdApplicableGrade_ModificationDate);

            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdApplicableGrade_GradeCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdApplicableGrade_Grade + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}

                hdfFixedColumnText1.Value = pconst_grdApplicableGrade_GradeCode + "," + pconst_grdApplicableGrade_Grade + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //Comment by Gokul
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdApplicableGrade_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["ApplicableGrade"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New (((e.Item as GridEditableItem)[grdApplicableGrade.Columns[pconst_grdApplicableGrade_ColIndex_Grade].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdApplicableGrade_GradeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdApplicableGrade.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdApplicableGrade.Columns[pconst_grdApplicableGrade_ColIndex_Grade].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdApplicableGrade_GradeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdApplicableGrade.ID);
                }
            }
        }

        protected void grdApplicableGrade_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)

               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_MJob_Detail_Grade"] = null;
                Session["HR_MJob_Detail_Grade"] = (Session["HR_MJob_Detail_Grade_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_Grade"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Grade"] = true;
                        grdApplicableGrade.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdApplicableGrade, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["ApplicableGrade"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdApplicableGrade_GradeCode.ToString()), out My_DataRow, 0,
                0, (sender as TextBox).Text.Trim(), objLogin_Information.NullDate, 0, false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["SearchComponentButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdApplicableGrade_ParentGradeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdApplicableGrade, (varGridEditableItem[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).Text);
            }
            else
            {
                (varGridEditableItem[pconst_grdApplicableGrade_ParentGradeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).Text = "";
            }
        }
        #endregion

        #region Search_Default_job_level

        private void Search_Default_job_level()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobLevel, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfJobLevelUserDefineTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtJobLevelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtJobLevelDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfJobLevelUserDefineTypeID.Value = "";
                txtJobLevelCode.Text = "";
                txtJobLevelDescription.Text = "";
            }
        }


        #endregion

        #region Search_Default_JobClassification

        private void Search_Default_JobClassification()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobClassification, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfJobClassificationUserDefineTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                txtJobClassificationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtJobClassificationDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["Description"].ToString();
            }
            else
            {
                hdfJobClassificationUserDefineTypeID.Value = "";
                txtJobClassificationCode.Text = "";
                txtJobClassificationDescription.Text = "";
            }
        }
        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJobCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobLevelCode, txtJobLevelCode.ID, imgbtnJobLevelCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobLevel);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobClassificationCode, txtJobClassificationCode.ID, imgbtnJobClassificationCode.ID, "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobClassification);
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob) + ",'" + ViewState["JobID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob) + ",'" + ViewState["JobID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    Session["HR_MJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                 //   BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMJob);

                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Detail_Info_Changed"] = false;

                    Fill_Combo();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_AmendmentNo"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["JobID"] = 0;
                    ViewState["SetReadOnlyColumn_Grade"] = false;

                    hdfParentJob.Value = "";

                    Search_Default_job_level();
                    Search_Default_JobClassification();

                    Set_Grid_Value_From_DataSet_Grade(Convert.ToInt32(ViewState["JobID"]), true);
                    Set_Operation_Button();
                    Set_Screen_Default_Information();

                    Set_Component_Search_Attribute();
                    Set_Validator_Error_Message();

                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdApplicableGrade, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            //rqfvJobCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                        }
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    throw ex;
                }
                finally
                {
                    objWS_HR = null;

                }
            }

        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ReportDocument myReportDocument = new ReportDocument();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Report = new WS_DentaSoft.WS_Reports();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MJob_Register.rpt"));
            if (objWS_Report.RPT_HR_Job_Register(Session, this, myReportDocument,
                0, "", 0, "", "", 0, "", "", Convert.ToDateTime(objLogin_Information.NullDate),true
                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    int varJobID = 0;
                    string varJobCode = "";
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        rdtabdetails.SelectedIndex = 0;
                                        rdmulpagedetails.SelectedIndex = 0;
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varJobCode, out varJobID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                if ((bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session["HR_MJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        rdtabdetails.SelectedIndex = 0;
                                        rdmulpagedetails.SelectedIndex = 0;
                                    }
                                }
                                else
                                {
                                    Update_Record(sender, true);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        rdtabdetails.SelectedIndex = 0;
                                        rdmulpagedetails.SelectedIndex = 0;
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Version_Record(sender, false);
                                }
                            }
                            break;
                    }
                }

            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {        //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_MJob_Search(0, 0, txtJobCode.Text.Trim(), "", "", 0, false, 0, 0, "", "", false, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.HR_MJob_Search(Convert.ToByte(cmbStatus.SelectedValue), Convert.ToInt32(hdfParentJob.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentJob.Value), txtJobCode.Text.Trim(), txtJobDescription.Text.Trim(), txtJobTitle.Text.Trim(), Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, Convert.ToInt32(hdfJobLevelUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobLevelUserDefineTypeID.Value), Convert.ToInt32(hdfJobClassificationUserDefineTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobClassificationUserDefineTypeID.Value), txtProfileDescription.Text.Trim(), txtComments.Text.Trim(), false, chkDeactivate.Checked, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }
                //*** Screen wise changes for parameter
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_MJob_DataSet"] = Sql_MyDataSet;
                    Session["HR_MJob_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Grid_Value_From_DataSet_Grade(Convert.ToInt32(ViewState["JobID"]), true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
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
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["HR_MJob_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count;
                    int varDeletedJobCodeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["JobID"];
                    int varParentDeletedJobCodeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows[pvarDataSet_RowCounter]["ParentJobID"];
                    //$$$ If delete from dataset is successful
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MJob_Delete(varDeletedJobCodeID, varParentDeletedJobCodeID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["HR_MJob_DataSet"] = Sql_MyDataSet;
                                if (cmbVersion.Items.Count == 0)
                                {
                                    //$$$ If only one record was present and that was deleted suceessfully.
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_HR.HR_MJob_Search(0, 0, txtJobCode.Text.Trim(), "", "", Convert.ToByte(cmbVersion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersion.SelectedValue), false, 0, 0, "", "", true, false, true, out SQL_MyDataAdapter, out Sql_MyDataSet);
                                    Session["HR_MJob_DataSet"] = Sql_MyDataSet;
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, false);
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                        rdtabdetails.SelectedIndex = 0;
                                        rdmulpagedetails.SelectedIndex = 0;
                                    }
                                }
                            }
                            //$$$ If delete from database is not successful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                rdtabdetails.SelectedIndex = 0;
                                rdmulpagedetails.SelectedIndex = 0;
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {

                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            rdtabdetails.SelectedIndex = 0;
                            rdmulpagedetails.SelectedIndex = 0;
                        }
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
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
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {   //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_MJob_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_MJob_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Version_Combo(Convert.ToByte((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                    }
                }

                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varJobID = 0;
                    string varJobCode = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    rdtabdetails.SelectedIndex = 0;
                                    rdmulpagedetails.SelectedIndex = 0;
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varJobCode, out varJobID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful]["Description"].ToString() + varJobCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    rdtabdetails.SelectedIndex = 0;
                                    rdmulpagedetails.SelectedIndex = 0;
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Version_Record(sender, true);
                            }
                            else
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    rdtabdetails.SelectedIndex = 0;
                                    rdmulpagedetails.SelectedIndex = 0;
                                }
                            }
                            break;

                    }
                }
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MJob_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Version_Combo(Convert.ToByte((Session["HR_MJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MJob].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_MJob_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["HR_MJob_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MJob].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                    rdtabdetails.SelectedIndex = 0;
                    rdmulpagedetails.SelectedIndex = 0;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                rdtabdetails.SelectedIndex = 0;
                rdmulpagedetails.SelectedIndex = 0;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void imgbtnJobLevelCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobLevelCode_TextChanged(sender, e);

        }

        protected void imgbtnJobClassificationCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobClassificationCode_TextChanged(sender, e);
        }

        protected void imgbtnJobCode_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), true, true, txtJobCode.ID, out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfParentJob.Value = My_DataRow["ParentJobID"].ToString();
                txtJobCode.Text = My_DataRow["Code"].ToString();
                txtJobDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
        }

        protected void txtJobLevelCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobLevelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobLevelCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobLevel, txtJobLevelCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfJobLevelUserDefineTypeID.Value = My_DataRow["ID"].ToString();
            txtJobLevelCode.Text = My_DataRow["Code"].ToString();
            txtJobLevelDescription.Text = My_DataRow["Description"].ToString();
            if (hdfJobLevelUserDefineTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
            }

        }

        protected void txtJobClassificationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtJobClassificationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobClassificationCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob_UDT_JobClassification, txtJobClassificationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfJobClassificationUserDefineTypeID.Value = My_DataRow["ID"].ToString();
            txtJobClassificationCode.Text = My_DataRow["Code"].ToString();
            txtJobClassificationDescription.Text = My_DataRow["Description"].ToString();
            if (hdfJobClassificationUserDefineTypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentJob);
                                            varControlArrayList.Add(txtJobCode);
                                            varControlArrayList.Add(txtJobDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                            if (txtJobCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobLevelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobLevelUserDefineTypeID);
                                            varControlArrayList.Add(txtJobLevelCode);
                                            varControlArrayList.Add(txtJobLevelDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (txtJobCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobLevelCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtJobClassificationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobClassificationUserDefineTypeID);
                                            varControlArrayList.Add(txtJobClassificationCode);
                                            varControlArrayList.Add(txtJobClassificationDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (txtJobClassificationCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobClassificationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdApplicableGrade.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["ApplicableGrade"];
                                            if (varSearchComponent[2].ToString() == pconst_grdApplicableGrade_GradeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_ParentGradeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);

                                                if (((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_ParentGradeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdApplicableGrade, ((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox).Text);
                                                }
                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdApplicableGrade_GradeCode].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdApplicableGrade_Grade].Controls[0] as TextBox);
                                                }


                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["ApplicableGrade"] = null;
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;

            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
