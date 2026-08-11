using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TRecieveJobForProcessing : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TRecieveJobForProcessing = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdReceiveJobForProcessing_ClassManagementID = "ClassManagementID";
        const string pconst_grdReceiveJobForProcessing_ClassAttributeID = "ClassAttributeID";
        const string pconst_grdReceiveJobForProcessing_Edit = "Edit";
        const string pconst_grdReceiveJobForProcessing_Delete = "Delete";
        const string pconst_grdReceiveJobForProcessing_JobReceivedForProcessingDetailID = "JobReceivedForProcessingDetailID";
        const string pconst_grdReceiveJobForProcessing_ReferenceID = "ReferenceID";
        const string pconst_grdReceiveJobForProcessing_JobReceivedForProcessingID = "JobReceivedForProcessingID";
        const string pconst_grdReceiveJobForProcessing_JobEntryID = "JobEntryID#";
        const string pconst_grdReceiveJobForProcessing_ImpressionID = "JobEntryID";
        const string pconst_grdReceiveJobForProcessing_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdReceiveJobForProcessing_JobEntryNo = "JobEntryNo";
        const string pconst_grdReceiveJobForProcessing_ReferenceEntryNumber = "ReferenceEntryNumber";
        const string pconst_grdReceiveJobForProcessing_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdReceiveJobForProcessing_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdReceiveJobForProcessing_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdReceiveJobForProcessing_FileName = "FileName#";
        const string pconst_grdReceiveJobForProcessing_FileName_NotComp = "FileName";
        const string pconst_grdReceiveJobForProcessing_FileNameWithExtension = "FileNameWithExtension";
        const string pconst_grdReceiveJobForProcessing_Remark = "Remark";
        const string pconst_grdReceiveJobForProcessing_Remark1 = "Remark1";
        const string pconst_grdReceiveJobForProcessing_Createdby = "Createdby";
        const string pconst_grdReceiveJobForProcessing_CreationDate = "CreationDate";
        const string pconst_grdReceiveJobForProcessing_ModifyBy = "ModifyBy";
        const string pconst_grdReceiveJobForProcessing_ModificationDate = "ModificationDate";
        const string pconst_grdReceiveJobForProcessing_View = "View";
        const string pconst_grdReceiveJobForProcessing_ImageFile = "ImageFile";


        const int pconst_grdReceiveJobForProcessing_ColIndex_Edit = 0;
        const int pconst_grdReceiveJobForProcessing_ColIndex_Delete = 1;
        const int pconst_grdReceiveJobForProcessing_ColIndex_JobReceivedForProcessingDetailID = 2;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ReferenceID = 3;
        const int pconst_grdReceiveJobForProcessing_ColIndex_JobReceivedForProcessingID = 4;
        const int pconst_grdReceiveJobForProcessing_ColIndex_FileName = 5;
        const int pconst_grdReceiveJobForProcessing_ColIndex_JobEntryID = 6;
        const int pconst_grdReceiveJobForProcessing_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdReceiveJobForProcessing_ColIndex_JobEntryNo = 8;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ReferenceEntryNumber = 9;
        const int pconst_grdReceiveJobForProcessing_ColIndex_RefDocSoftwareSubComponentID = 10;
        const int pconst_grdReceiveJobForProcessing_ColIndex_RefDocDetailID = 11;
        const int pconst_grdReceiveJobForProcessing_ColIndex_RefDocReferenceID = 12;
        const int pconst_grdReceiveJobForProcessing_ColIndex_View = 13;


        const int pconst_grdReceiveJobForProcessing_ColIndex_FileNameWithExtension = 14;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ImageFile = 15;
        const int pconst_grdReceiveJobForProcessing_ColIndex_Remark = 16;
        const int pconst_grdReceiveJobForProcessing_ColIndex_Remark1 = 17;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ClassManagementID = 18;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ClassAttributeID = 19;

        const int pconst_grdReceiveJobForProcessing_ColIndex_Createdby = 20;
        const int pconst_grdReceiveJobForProcessing_ColIndex_CreationDate = 21;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ModifyBy = 22;
        const int pconst_grdReceiveJobForProcessing_ColIndex_ModificationDate = 23;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvJobprocessno.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvJobDate.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvRefdocno.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCmbFolderSelection.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvrefdocno1.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvrefdoctype.ErrorMessage = (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet) == null ? null : (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpJobDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        #endregion

        #region Set_Grid_Controls_Login_Wise

        protected void Set_Controls_Refdoctype_Wise()
        {
            if (cmbrefdoctype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //if (grdReceiveJobForProcessing.Items.Count > 0)
                //{
                //    for (int i = 0; i < grdReceiveJobForProcessing.Items.Count; i++)
                //    {
                //        if (grdReceiveJobForProcessing.Items[i][pconst_grdReceiveJobForProcessing_JobEntryID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //        {
                //            grdReceiveJobForProcessing.Items[i][pconst_grdReceiveJobForProcessing_FileName].Text = "";
                //        }
                //    }
                //}
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].Display = false;
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_View].Display = false;
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName = pconst_grdReceiveJobForProcessing_FileName_NotComp;
                txtRefDocNo.Text = "";
                txtRefDocNo.Enabled = false;
                imgbtnRefdocno.Enabled = false;
                rqfvRefdocno.Enabled = false;
                txtIncomingCourierCode.ReadOnly = false;
                txtTrackingNo.ReadOnly = false;
                imgbtncourier.Enabled = true;
                btnGetdetail.Enabled = false;
                btnDownLoadAll.Enabled = false;
                hdfRefDocSoftwaresubComponentID.Value = cmbrefdoctype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbrefdoctype.SelectedValue;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierCode);
            }
            else
            {
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].Display = true;
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_View].Display = true;
                grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName = pconst_grdReceiveJobForProcessing_FileName;
                txtRefDocNo.Enabled = true;
                imgbtnRefdocno.Enabled = true;
                rqfvRefdocno.Enabled = true;
                txtIncomingCourierCode.ReadOnly = true;
                txtTrackingNo.ReadOnly = true;
                btnGetdetail.Enabled = true;
                //btnDownLoadAll.Enabled = true;
                imgbtncourier.Enabled = false;
                txtIncomingCourier.Text = "";
                txtIncomingCourierCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                hdfRefDocSoftwaresubComponentID.Value = Convert.ToString((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing);
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["JobReceivedForProcessingID"] = 0;
                ViewState["ReferenceID"] = 0;
                Session["ScanImage"] = null;
                txtIncomingCourier.Text = "";

                txtIncomingCourierCode.Text = "";
                txtJobprocessno.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtRefDocNo.Text = "";
                txtRecord.Text = "";
                txtReferenceEntryNo.Text = "";
                txtRemarks.Text = "";

                txtTrackingNo.Text = "";

                hdfRefDocReferenceID.Value = "";
                hdfRefDocID.Value = "";
                hdfCourierID.Value = "";
                dtpDispatchdate.SelectedDate = null;
                btnGetdetail.Enabled = true;
                ViewState["StatusID"] = 0;
                //*** Screen wise changes
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    txtOrganizationUnitCode.ReadOnly = false;
                    cmbNumberingType.Items.Clear();
                    imgbtnOrganizationUnit.Enabled = true;
                    //Set_Atribute_For_Search_Component_And_Link_Window();
                }

                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingType.Enabled = true;

                dtpJobDate.Enabled = true;
                dtpEntryDate.SelectedDate = null;
                dtpJobDate.SelectedDate = null;
                cmbrefdoctype.Enabled = true;
                cmbrefdoctype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Controls_Refdoctype_Wise();
                Set_ViewState();

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), false, false);

                ViewState["IsGetDetailClicked"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TReceiveJobForProcessing_DataSet"] = null;
                Session["PP_TReceiveJobForProcessing_DataAdapter"] = null;

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                // cmbNumberingType.Focus();
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdReceiveJobForProcessing.EditItems.Count != 0) || (grdReceiveJobForProcessing.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveJobForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing], pconst_grdReceiveJobForProcessing_JobEntryID, pconst_grdReceiveJobForProcessing_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveJobForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdReceiveJobForProcessing, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[0], pconst_grdReceiveJobForProcessing_ColIndex_JobReceivedForProcessingDetailID, pconst_grdReceiveJobForProcessing_ColIndex_Delete, false, pconst_grdReceiveJobForProcessing_ColIndex_JobEntryID, pconst_grdReceiveJobForProcessing_ColIndex_FileName) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveJobForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(dtpDispatchdate.SelectedDate == null ? objLogin_Information.NullDate : dtpDispatchdate.SelectedDate) > Convert.ToDateTime(dtpJobDate.SelectedDate))
                {
                    ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //validation for grid required jobs. *** screen wise information ***
                int varCountJobs = 0;
                if (Convert.ToInt16(cmbrefdoctype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbrefdoctype.SelectedValue) != 0)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdReceiveJobForProcessing_ClassManagementID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType || SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdReceiveJobForProcessing_ClassAttributeID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                        //BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceiveJobForProcessing, i, pconst_grdJobIssueForProcessing_View);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReceiveJobForProcessing_ImpressionID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        varCountJobs++;
                    }
                }
                if (varCountJobs == SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
                {
                    ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveJobForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbrefdoctype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing), objLogin_Information.LoginLanguageID, false);
        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, txtJobprocessno, txtJobprocessno.ID, imgbtnJobprocessno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, txtRefDocNo, txtRefDocNo.ID, imgbtnRefdocno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode, txtIncomingCourierCode.ID, imgbtncourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, txtTrackingNo, txtTrackingNo.ID, imgbtnTrackingno.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, hlnkHelp);
        }
        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvJobprocessno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvJobprocessno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }

            //if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)) || (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == 0))
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    rqfvJobprocessno.Enabled = true;

            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    rqfvJobprocessno.Enabled = false;
            //}
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;

            }
            return varReturnVal;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["JobReceivedForProcessingID"] = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["JobReceivedForProcessingID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                txtJobprocessno.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                //hdfNumberingSystemID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                //cmbNumberingType.SelectedValue = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemarks.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtIncomingCourierCode.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourierCode"].ToString();
                txtIncomingCourier.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourier"].ToString();
                txtTrackingNo.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingTrackingNo"].ToString();
                txtRefDocNo.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                hdfCourierID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourierID"].ToString();
                cmbrefdoctype.SelectedValue = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocSoftwaresubComponentID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocReferenceID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                hdfRefDocID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                if (Convert.ToInt16(cmbrefdoctype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbrefdoctype.SelectedValue) != 0)
                {
                    dtpDispatchdate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                }
                else
                {
                    dtpDispatchdate.SelectedDate = null;
                }

                //*** Screen wise changes

                Set_ViewState();
                lblCreatedBy.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count.ToString();

                //ActivateRelatedButtons();
                //BL_Common.Grid_Common_Function.Clear_Grid(grdReceiveJobForProcessing);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), false, false);
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                //if ((objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)) && (bool)ViewState["ScreenInEditMode"] == true)
                //{
                //    txtOrganizationUnitCode.ReadOnly = true;
                //    imgbtnOrganizationUnit.Enabled = false;
                //}
                //else
                //{
                //    txtOrganizationUnitCode.ReadOnly = false;
                //    imgbtnOrganizationUnit.Enabled = true;
                //}
                cmbNumberingType.Items.Clear();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.Items.Count > 0)
                {
                    cmbNumberingType.SelectedValue = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                    txtNumberingTypeDescription.Text = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                }
                Set_Controls_Refdoctype_Wise();
                cmbNumberingType.Enabled = false;
                //txtRefDocNo.Enabled = false;
                dtpJobDate.Enabled = false;
                cmbrefdoctype.Enabled = false;
                btnGetdetail.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varReceiveJobForProcessingID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varReceiveJobForProcessingID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReceiveJobForProcessing);
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet_Original"] = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varReceiveJobForProcessingID == 0 && varGetDetail == false)
                {
                    (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet_Original"] = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                                                                        
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varReceiveJobForProcessingID, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), false, "");
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //Session["PP_TReceiveJobForProcessing_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varReceiveJobForProcessingID, Convert.ToInt16(hdfRefDocSoftwaresubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocSoftwaresubComponentID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), false, "");
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private void Set_Grid_Value_From_DataSet(int varReceiveJobForProcessingID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varReceiveJobForProcessingID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdReceiveJobForProcessing.DataSource = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"];
                    grdReceiveJobForProcessing.VirtualItemCount = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdReceiveJobForProcessing.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Display_Message_For_Compulsary_Column
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdReceiveJobForProcessing_JobEntryID)
                {
                    ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceiveJobForProcessing, varItemIndex, pconst_grdReceiveJobForProcessing_JobEntryNo);
                }
                //if (varColumnUniqueName == pconst_grdReceiveJobForProcessing_ReferenceEntryNumber)
                //{
                //    ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceiveJobForProcessing, varItemIndex, pconst_grdReceiveJobForProcessing_ReferenceEntryNumber);                         
                //}
                if (varColumnUniqueName == pconst_grdReceiveJobForProcessing_FileName)
                {
                    ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceiveJobForProcessing, varItemIndex, pconst_grdReceiveJobForProcessing_FileName);
                }

            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveJobForProcessing);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Update_Single_Row_In_Dataset

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        //if (cmbrefdoctype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        //{
                        //if (varCompulsary_Column_UniqueName != pconst_grdReceiveJobForProcessing_FileName)
                        //{
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                                {
                                    if (Session["ScanImage"] != null)
                                    {
                                        DataSet_Row[pconst_grdReceiveJobForProcessing_ImageFile] = Session["ScanImage"];
                                    }
                                    DataSet_Row[pconst_grdReceiveJobForProcessing_Delete] = false;
                                    DataSet_Row[pconst_grdReceiveJobForProcessing_JobReceivedForProcessingDetailID] = 0;
                                    DataSet_Row[pconst_grdReceiveJobForProcessing_JobReceivedForProcessingID] = Convert.ToInt32(ViewState["ReceiveJobForProcessingID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdReceiveJobForProcessing.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                                {
                                    if (Session["ScanImage"] != null)
                                    {
                                        DataSet_Row[pconst_grdReceiveJobForProcessing_ImageFile] = Session["ScanImage"];
                                    }
                                    DataSet_Row[pconst_grdReceiveJobForProcessing_Edit] = true;
                                }
                                Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdReceiveJobForProcessing.Items.Count + " );", true);
                        }
                    }
                    //}
                    //else
                    //{
                    //    Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                    //    e.Canceled = true;
                    //}
                    //}
                    //else
                    //{
                    //    if (e.Canceled == false) ///New added @@@@@@@@
                    //    {
                    //        if (e.Item.OwnerTableView.IsItemInserted)
                    //        {
                    //            if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                    //            {
                    //                if (Session["ScanImage"] != null)
                    //                {
                    //                    DataSet_Row[pconst_grdReceiveJobForProcessing_ImageFile] = Session["ScanImage"];
                    //                }
                    //                DataSet_Row[pconst_grdReceiveJobForProcessing_Delete] = false;
                    //                DataSet_Row[pconst_grdReceiveJobForProcessing_JobReceivedForProcessingDetailID] = 0;
                    //                DataSet_Row[pconst_grdReceiveJobForProcessing_JobReceivedForProcessingID] = Convert.ToInt32(ViewState["ReceiveJobForProcessingID"]);
                    //                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Add(DataSet_Row);
                    //            }
                    //            Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //            grdReceiveJobForProcessing.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count;
                    //        }
                    //        else
                    //        {
                    //            if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                    //            {
                    //                DataSet_Row[pconst_grdReceiveJobForProcessing_Edit] = true;
                    //                if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                    //                {
                    //                    if (Session["ScanImage"] != null)
                    //                    {
                    //                        DataSet_Row[pconst_grdReceiveJobForProcessing_ImageFile] = Session["ScanImage"];
                    //                    }
                    //                    DataSet_Row[pconst_grdReceiveJobForProcessing_Edit] = true;
                    //                }
                    //            }
                    //            Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //        }
                    //        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdReceiveJobForProcessing.Items.Count + " );", true);
                    //    }
                    //}
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdReceiveJobForProcessing.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[e.Item.ItemIndex][pconst_grdReceiveJobForProcessing_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[e.Item.ItemIndex][pconst_grdReceiveJobForProcessing_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[e.Item.ItemIndex][pconst_grdReceiveJobForProcessing_Delete].ToString()));
                    }
                    Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
                Sql_MyDataSet = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = txtNumberingTypeDescription.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobprocessno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourierID"] = Convert.ToInt32(hdfCourierID.Value == "" ? "0" : hdfCourierID.Value);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourierCode"] = txtIncomingCourierCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingCourier"] = txtIncomingCourier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["IncomingTrackingNo"] = txtTrackingNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? "0" : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? "0" : hdfRefDocReferenceID.Value);
                //                    dtpDispatchdate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TReceiveJobForProcessing_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region FOlder_Browser_RelatedCode

        private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private DirectoryInfo folder;

        private string fixPath(RadTreeNode node)
        {
            string sRet = "";
            try
            {
                sRet = node.FullPath;
                int index = sRet.IndexOf("\\");

                if (index >= 0)
                {
                    sRet = node.FullPath.Remove(index, 1);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
            }
            return sRet;
        }

        private void getSubDirs(RadTreeNode parent)
        {
            DirectoryInfo directory;
            try
            {
                // if we have not scanned this folder before
                if (parent.Nodes.Count == 0)
                {
                    directory = new DirectoryInfo(parent.FullPath);
                    foreach (DirectoryInfo dir in directory.GetDirectories())
                    {
                        RadTreeNode newNode = new RadTreeNode(dir.Name);
                        parent.Nodes.Add(newNode);
                    }
                }

                foreach (RadTreeNode node in parent.Nodes)
                {
                    // if we have not scanned this node before.
                    if (node.Nodes.Count == 0)
                    {
                        // get the folder information for the specified path.
                        directory = new DirectoryInfo(node.FullPath);
                        if (directory.Exists)
                        {
                            // check this folder for any possible sub-folders
                            string[] varAttribute = directory.Attributes.ToString().Split(',');
                            if (varAttribute[0] == FileAttributes.Directory.ToString())
                            {
                                foreach (DirectoryInfo dir in directory.GetDirectories())
                                {
                                    // make a new TreeNode and add it to the treeView.
                                    RadTreeNode newNode = new RadTreeNode(dir.Name);
                                    node.Nodes.Add(newNode);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
            }
        }

        private void fillTree()
        {
            DirectoryInfo directory;
            string sCurPath = "";

            (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Clear();
            foreach (char c in driveLetters)
            {
                sCurPath = c + ":/";
                try
                {
                    // get the directory informaiton for this path.
                    directory = new DirectoryInfo(sCurPath);

                    if (directory.Exists == true)
                    {
                        RadTreeNode newNode = new RadTreeNode(directory.FullName);

                        (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Add(newNode);
                        getSubDirs(newNode);			// scan for any sub folders on this drive.
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //
                }
            }
        }
        protected void btnLoadPath_Click(object sender, EventArgs e)
        {
            fillTree();
        }

        protected void btnSelectFolder_Click(object sender, EventArgs e)
        {
            fillTree();
        }

        //protected void cmbFolderSelection_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    fillTree();
        //}



        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            getSubDirs(e.Node);					// get the sub-folders for the selected node.
            cmbFolderSelection.SelectedItem.Text = fixPath(e.Node);// update the user selection text box.
            folder = new DirectoryInfo(e.Node.FullPath);	// get it's Directory info.
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ModuleID"] = 0;
                    ViewState["ModuleReferenceID"] = 0;

                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["IsGetDetailClicked"] = false;
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReceiveJobForProcessingID"]), true, false);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceiveJobForProcessing, null);
                    Set_Controls_Refdoctype_Wise();
                    Set_ViewState();
                    Set_Default_Value_In_Controls();
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_Remark1].Visible = false;
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    // to set datatype of the image column ....
                    (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Columns[pconst_grdReceiveJobForProcessing_ImageFile].DataType = typeof(byte[]);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

                // to fill tree of directory info....
                // fillTree();
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varRecieveJobForProcessingTransactionNumber;
                    int varRecieveJobForProcessingID;
                    int varError_Number = 0;
                    int varRecieveJobForProcessingReferenceID;
                    //Session["PP_TReceiveJobForProcessing_Detail_DataSet"]
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //varError_Number = objWS_ProductionPlanning.PP_TReceivingRowJob_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtReceivingJobNo.Text, Convert.ToDateTime(dtpReceivingJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(cmbReceivingMode.SelectedValue), txtRemarks.Text, (short)objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session["PP_TReceiveJobForProcessing_Detail_DataSet"]) as DataSet);
                            varError_Number = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtJobprocessno.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text, Convert.ToInt16(hdfRefDocSoftwaresubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocSoftwaresubComponentID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRemarks.Text, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"]);
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), false, false);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                                }
                            }
                            //$$$ If update into database is not sucessful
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
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters 
                            varError_Number = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue), txtJobprocessno.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text, Convert.ToInt16(hdfRefDocSoftwaresubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocSoftwaresubComponentID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"], out varRecieveJobForProcessingTransactionNumber, out varRecieveJobForProcessingID, out varRecieveJobForProcessingReferenceID);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varRecieveJobForProcessingTransactionNumber;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            //$$$ If insert into database is not sucessful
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
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        ajxmngr.Alert(ex.Message);
                        //
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //Start Date and EndDate both should be selected if any otherwise OK
                if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                {
                    if (dtpStartDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpStartDate.Focus();
                        return;
                    }
                    if (dtpEndDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpEndDate.Focus();
                        return;
                    }

                }

                //*** Screen wise changes for parameter                
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobprocessno.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, "", 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobprocessno.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text, Convert.ToInt16(hdfRefDocSoftwaresubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocSoftwaresubComponentID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TReceiveJobForProcessing_DataSet"] = Sql_MyDataSet;
                    Session["PP_TReceiveJobForProcessing_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtRefDocNo.Enabled = false;
                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), false, true);
            btnDownLoadAll.Enabled = true;
        }


        protected void btnDownLoadAll_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            string varFolderPath = cmbFolderSelection.SelectedItem.Text;
            if (varFolderPath != "")
            {
                DirectoryInfo varDirectoryInfo = new DirectoryInfo(varFolderPath);
                bool varDirectoryExists = varDirectoryInfo.Exists;
                byte[] imgSearch;

                int varModuleID;
                short varSoftwaresubcomponentID;
                int varModuleReferenceID;

                if (varDirectoryExists)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count; i++)
                    {


                        varModuleID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReceiveJobForProcessing_JobReceivedForProcessingDetailID]);
                        varSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReceiveJobForProcessing_RefDocSoftwareSubComponentID]);
                        varModuleReferenceID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReceiveJobForProcessing_RefDocReferenceID]);

                        // call to the function that returns image.....

                        // imgSearch = objWS_ProductionPlanning.GetImage(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID);

                        imgSearch = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdReceiveJobForProcessing_ImageFile] as byte[];

                        string FileName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[i][pconst_grdReceiveJobForProcessing_FileNameWithExtension].ToString();

                        if (imgSearch != null)
                        {
                            string varDirectoryPath = varDirectoryInfo.FullName;
                            FileStream varFileInfo = new FileStream(varDirectoryPath + "/" + FileName, FileMode.Create);
                            BinaryWriter binWriter = new BinaryWriter(varFileInfo);

                            binWriter.Write(imgSearch);
                            binWriter.Close();
                            varFileInfo.Close();
                        }

                    }
                }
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TReceiveJobForProcessing_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count;
                    int varDeletedReceivedForProcessingID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["JobReceivedForProcessingID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter                    
                        varError_Number = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Delete(varDeletedReceivedForProcessingID, varReferenceID);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TReceiveJobForProcessing_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet_Original"];
                    //SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

                    dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    dtpJobDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    cmbNumberingType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
        }

        protected void cmbrefdoctype_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (grdReceiveJobForProcessing.Items.Count > 0 || grdReceiveJobForProcessing.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }

            ViewState["RefDocType"] = cmbrefdoctype.SelectedValue;

            Set_Controls_Refdoctype_Wise();
        }

        protected void grdReceiveJobForProcessing_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReceiveJobForProcessing.DataSource = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing];
            }
        }

        protected void grdReceiveJobForProcessing_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdReceiveJobForProcessing.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdReceiveJobForProcessing, (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing], pconst_grdReceiveJobForProcessing_Edit, pconst_grdReceiveJobForProcessing_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdReceiveJobForProcessing_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdReceiveJobForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceiveJobForProcessing, e);

                if (Convert.ToInt16(cmbrefdoctype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbrefdoctype.SelectedValue) == 0)
                {
                    (item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).ReadOnly = false;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceiveJobForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdReceiveJobForProcessing_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceiveJobForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdReceiveJobForProcessing_Remark].Controls[0] as TextBox));
                    }

                }

                else
                {
                    (item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceiveJobForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox), (item[pconst_grdReceiveJobForProcessing_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceiveJobForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox), (item[pconst_grdReceiveJobForProcessing_Remark].Controls[0] as TextBox));
                    }
                }


                if (Convert.ToBoolean(ViewState["IsGetDetailClicked"]) == true)
                {
                    //(item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;                    
                    (item[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    //(item[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).ReadOnly = false;
                }

            }
            if (e.Item is GridCommandItem)
            {
                if (cmbrefdoctype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridCommandItem).FindControl("lblFixedColumnText") as Label).Text = "Selected Impression Number:";
                    hdfItemCommandLabelName.Value = pconst_grdReceiveJobForProcessing_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    ((e.Item as GridCommandItem).FindControl("lblFixedColumnText") as Label).Text = "Selected File Name:";
                    hdfItemCommandLabelName.Value = pconst_grdReceiveJobForProcessing_FileName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                //Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                //hdfItemCommandLabelName.Value = pconst_grdReceiveJobForProcessing_FileName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                ////}


            }
        }

        protected void grdReceiveJobForProcessing_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["ItemCommon"] = e;
                Session["grdReceiveJobForProcessing_Row"] = e;
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{

                //    ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).TextChanged += new EventHandler(txtFilename_TextChanged);                    
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_FileName.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveJobForProcessing.ID);

                //}
                //else
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                //    ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtImpressionNo_TextChanged);                    
                //    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveJobForProcessing.ID);

                //  }

                ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).TextChanged += new EventHandler(txtFilename_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, ((e.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_FileName.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveJobForProcessing.ID);

                ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtImpressionNo_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveJobForProcessing.ID);

            }
        }

        protected void grdReceiveJobForProcessing_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)

               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = null;
                Session["PP_TReceiveJobForProcessing_Detail_DataSet"] = (Session["PP_TReceiveJobForProcessing_Detail_DataSet_Origional"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)

                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (grdReceiveJobForProcessing.Items[e.Item.ItemIndex][pconst_grdReceiveJobForProcessing_JobReceivedForProcessingDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        e.Canceled = true;
                    }
                    if (cmbrefdoctype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if (Convert.ToBoolean(ViewState["IsGetDetailClicked"]) == true)
                        {
                            //ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            //e.Canceled = true;
                        }
                    }
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (cmbrefdoctype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        if (Convert.ToBoolean(ViewState["IsGetDetailClicked"]) == true)
                        {
                            ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            e.Canceled = true;
                        }
                        else
                        {
                            if (hdfRefDocID.Value == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                e.Canceled = true;
                            }
                            else
                            {
                                if (grdReceiveJobForProcessing.EditItems.Count != 0 || grdReceiveJobForProcessing.MasterTableView.IsItemInserted == true)
                                {
                                    e.Canceled = true;
                                }
                            }
                        }
                    }
                }
            }
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                Session["ScanImage"] = null;
            }
            if (e.CommandName == RadGrid.EditCommandName)
            {
                Session["ScanImage"] = (Session["PP_TReceiveJobForProcessing_Detail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdReceiveJobForProcessing_ImageFile] as byte[];
            }

        }

        protected void txtFilename_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobReceivedForProcessingDetail_FileName, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_FileName.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), true, (sender as TextBox).Text.ToString());
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox).Text = My_DataRow["ReferenceEntryNo"].ToString();
            (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text = My_DataRow["FileName"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RefDocSoftwareSubComponentID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RefDocDetailID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RefDocReferenceID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_ClassManagementID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassManagementID"].ToString();
            (varGridEditableItem[pconst_grdReceiveJobForProcessing_ClassAttributeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassAttributeID"].ToString();
            //ViewState["ModuleID"] = My_DataRow["ID"].ToString();
            //ViewState["ModuleReferenceID"] = My_DataRow["JobEntryReferenceID"].ToString();

            //string id= varGridEditableItem[pconst_grdReceiveJobForProcessing_ImageFile].Controls[0].ID;
            //RadUpload rd = (varGridEditableItem[pconst_grdReceiveJobForProcessing_ImageFile].Controls[0] as RadUpload);
            //BinarImageDataContainer ddd = new BinarImageDataContainer();
            //ddd.Data = My_DataRow["ImageFile"] as byte[];
            Session["ScanImage"] = My_DataRow["ImageFile"] as byte[];

            //GridDataInsertItem item = (GridDataInsertItem)(sender as TextBox).NamingContainer;
            //(grdReceiveJobForProcessing.Items[item.ItemIndex]["ImageFile"].Controls[0] as RadUpload)
            //(grdReceiveJobForProcessing.Items[item.ItemIndex]["ImageFile"].Controls[0] as RadBinaryImage).DataValue = My_DataRow["ImageFile"] as byte[];

            //RadBinaryImage rad = (varGridEditableItem[pconst_grdReceiveJobForProcessing_ImageFile].Controls[0] as RadBinaryImage);
            ////GridDataInsertItem item = (GridDataInsertItem)(varGridEditableItem[pconst_grdReceiveJobForProcessing_ImageFile].Controls[0] as RadBinaryImage).NamingContainer;
            //rad.DataValue = My_DataRow["ImageFile"] as byte[];
            //rad.DataBind();            
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox));
            }
        }
        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (cmbrefdoctype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            if (hdfOrganizationUnitID.Value != "")
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text == "" ? (sender as TextBox).Text.Trim() : (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", 0, "", 0, 0, 0);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text == "" ? (sender as TextBox).Text.Trim() : (varGridEditableItem[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text, "", 0, 0, 0, 0);
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox).Text = My_DataRow["ReferenceEntryNo"].ToString();
                //(varGridEditableItem[pconst_grdReceiveJobForProcessing_RefDocDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RefDocDetailID"].ToString();
                //(varGridEditableItem[pconst_grdReceiveJobForProcessing_RefDocReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RefDocReferenceID"].ToString();
                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox).Text = "";
                ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            //}
        }

        protected void txtJobprocessno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, txtJobprocessno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobprocessno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobprocessno.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, "", 0, 0, 0, "");
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobprocessno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobprocessno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobprocessno.Text.Trim(), txtTrackingNo.Text.Trim(), 0, 0, 0, 0);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfJobprocessnoID.Value = My_DataRow["ID"].ToString();
                txtJobprocessno.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtJobprocessno.Text != "")
                {
                    if (dtpJobDate.SelectedDate != null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                }
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtTrackingNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTrackingNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtTrackingNo.ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNo.Text.ToString(), txtTrackingNo.Text, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, 0, 0, 1);
            ViewState["ImageButtonClicked"] = false;
            txtTrackingNo.Text = My_DataRow["TrackingNo"].ToString();
            txtIncomingCourier.Text = My_DataRow["Courier"].ToString();
            hdfCourierID.Value = My_DataRow["CourierID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["CourierCode"].ToString();
            if (My_DataRow["TrackingNo"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);

            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtRefDocNo_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }

            if (grdReceiveJobForProcessing.Items.Count > 0 || grdReceiveJobForProcessing.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TRecieveJobForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtRefDocNo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtRefDocNo.ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNo.Text.ToString(), txtTrackingNo.Text, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, 0, 0, 1);

            ViewState["ImageButtonClicked"] = false;
            hdfRefDocID.Value = My_DataRow["ID"].ToString();
            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
            if (My_DataRow["TransactionDate"].ToString() != "")
            {
                dtpDispatchdate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
            }
            else
            {
                dtpDispatchdate.SelectedDate = null;
            }
            txtIncomingCourier.Text = My_DataRow["Courier"].ToString();
            hdfCourierID.Value = My_DataRow["CourierID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["CourierCode"].ToString();
            txtTrackingNo.Text = My_DataRow["TrackingNo"].ToString();

            ViewState["RefDocNo"] = txtRefDocNo.Text;
            ViewState["ConfirmationPostBack_RefDocNo"] = false;

            if (My_DataRow["TransactionNumber"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
            }

        }
        protected void txtIncomingCourierCode_TextChanged(object sender, EventArgs e)
        {

            ((DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"]).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Clear();

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtIncomingCourierCode.ID.ToString()), out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["Code"].ToString();
            txtIncomingCourier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }

        }
        protected void imgbtnTrackingno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTrackingNo_TextChanged(sender, e);
        }

        protected void imgbtncourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIncomingCourierCode_TextChanged(sender, e);
        }

        protected void imgbtnJobprocessno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobprocessno_TextChanged(sender, e);
        }

        protected void imgbtnRefdocno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnView_Click(object sender, EventArgs e)
        {
            if (grdReceiveJobForProcessing.Items.Count > 0 || Session["ScanImage"] != null)
            {
                ImageButton imgbtnview = sender as ImageButton;
                GridItem item = (GridItem)imgbtnview.NamingContainer;
                ScriptManager.RegisterStartupScript(this, GetType(), "ViewClick", "Open_ImageDetailWindow(" + item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing) + ")", true);

                //if (grdReceiveJobForProcessing.MasterTableView.IsItemInserted ==true)
                //{
                //    GridEditableItem varGridEditableItem = (sender as ImageButton).NamingContainer as GridEditableItem;
                //    int varModuleID = Convert.ToInt32((varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox).Text);
                //    int varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text);
                //    if (varModuleID != 0 || varModuleReferenceID != 0)
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "ViewClick", "Open_ImageDetailWindow_New(" + varGridEditableItem.ItemIndex + "," + varModuleID + "," + varModuleReferenceID + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing) + ")", true);
                //    }
                //    else
                //    {
                //        //ajxmngr.Alert();
                //    }
                //}
                //else
                //{
                //    ImageButton imgbtnview = sender as ImageButton;
                //    GridItem item = (GridItem)imgbtnview.NamingContainer;
                //    ScriptManager.RegisterStartupScript(this, GetType(), "ViewClick", "Open_ImageDetailWindow(" + item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing) + ")", true);
                //    //imgbtnview.Attributes.Add("onclick", "Open_ImageDetailWindow(" + item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing) + ")");
                //}
            }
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TRecieveJobForProcessing].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
            }
        }

        protected void Set_ViewState()
        {
            ViewState["RefDocNo"] = txtRefDocNo.Text;
            ViewState["RefDocType"] = cmbrefdoctype.SelectedValue;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Set_Grid_Value_From_DataSet(0, false, false);
                                    Set_Controls_Refdoctype_Wise();
                                    txtRefDocNo.Text = "";
                                    txtRefDocNo.Enabled = true;
                                    dtpDispatchdate.SelectedDate = null;
                                    hdfRefDocID.Value = "";
                                    hdfRefDocReferenceID.Value = "";
                                }
                                else
                                {
                                    cmbrefdoctype.SelectedValue = Convert.ToString(ViewState["RefDocType"]);
                                }
                                ViewState["ConfirmationPostBack_RefDocType"] = false;
                                hdfSoftwareSubComponentID.Value = "";
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    Set_Grid_Value_From_DataSet(0, false, false);
                                    txtRefDocNo_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtRefDocNo.Text = Convert.ToString(ViewState["RefDocNumber"]);
                                }

                                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                                                            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                        else
                                                        {
                                                            txtNumberingTypeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtIncomingCourierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCourierID);
                                                varControlArrayList.Add(txtIncomingCourierCode);
                                                varControlArrayList.Add(txtIncomingCourier);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCourierID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourier);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNo);
                                                varControlArrayList.Add(dtpDispatchdate);
                                                varControlArrayList.Add(txtTrackingNo);
                                                varControlArrayList.Add(hdfCourierID);
                                                varControlArrayList.Add(txtIncomingCourierCode);
                                                varControlArrayList.Add(txtIncomingCourier);
                                                //}
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);

                                                if (txtRefDocNo.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtTrackingNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtTrackingNo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            }
                                            if (varSearchComponent[2].ToString() == txtJobprocessno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobprocessnoID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtJobprocessno);
                                                varControlArrayList.Add(dtpJobDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                ViewState["Search_From_TextChange"] = true;
                                                if (txtJobprocessno.Text != "")
                                                {
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdReceiveJobForProcessing.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveJobForProcessing_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdReceiveJobForProcessing_JobEntryNo)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                        Session["grdReceiveJobForProcessing_Row"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["grdReceiveJobForProcessing_Row"] = null;
                                                }
                                            }



                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtJobprocessno.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfJobprocessnoID);
                                    //            varControlArrayList.Add(null);
                                    //            varControlArrayList.Add(txtJobprocessno);
                                    //            varControlArrayList.Add(dtpJobDate);

                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                    //            ViewState["Search_From_TextChange"] = true;
                                    //            if (txtJobprocessno.Text != "")
                                    //            {
                                    //                btnSearch_Click(sender, e);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobReceivedForProcessingDetail_FileName:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdReceiveJobForProcessing.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveJobForProcessing_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdReceiveJobForProcessing_FileName)
                                                    {
                                                        HiddenField hdfImageArray = new HiddenField();
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_RefDocDetailID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_RefDocReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ClassManagementID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ClassAttributeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ImageFile].Controls[0] as RadUpload);

                                                        //varControlArrayList.Add(hdfImageArray);                                                            
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        DataRow My_DataRow;
                                                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_JobReceivedForProcessingDetail_FileName,
                                                            ((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text, false,
                                                            Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceiveJobForProcessing_FileName.ToString()), out My_DataRow,
                                                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing,
                                                             Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                                             true,
                                                            ((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text);

                                                        Session["ScanImage"] = My_DataRow["ImageFile"] as byte[];
                                                        Session["grdReceiveJobForProcessing_Row"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["grdReceiveJobForProcessing_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdReceiveJobForProcessing.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveJobForProcessing_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdReceiveJobForProcessing_JobEntryNo)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox);
                                                        //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_RefDocDetailID].Controls[0] as RadNumericTextBox);
                                                        //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_RefDocReferenceID].Controls[0] as RadNumericTextBox);                                                            
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdReceiveJobForProcessing_Row"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_ReferenceEntryNumber].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["grdReceiveJobForProcessing_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobprocessno);
            }
        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveJobForProcessing_Row"];
                    txtFilename_TextChanged(((e1.Item as GridEditableItem)[(grdReceiveJobForProcessing.Columns[pconst_grdReceiveJobForProcessing_ColIndex_FileName].UniqueName)].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveJobForProcessing_Row"];
                    txtImpressionNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceiveJobForProcessing_JobEntryNo].Controls[0] as TextBox), e);
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
