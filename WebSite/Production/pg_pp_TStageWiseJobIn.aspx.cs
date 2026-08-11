using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Web.UI.HtmlControls;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TStageWiseJobIn : System.Web.UI.Page
    {
        //*** Replace PP_TStageWiseJobIn With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TStageWiseJobIn = 0;

        const byte pconstDataSet_Table_PP_TStageWiseJobInDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdJobInInformation_Edit = "Edit";
        const string pconst_grdJobInInformation_Delete = "Delete";
        const string pconst_grdJobInInformation_JobInDetailID = "JobInDetailID";
        const string pconst_grdJobInInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJobInInformation_JobInID = "JobInID";
        const string pconst_grdJobInInformation_JobEntryID = "JobEntryID#";
        const string pconst_grdJobInInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobInInformation_ImpressionCode = "ImpressionCode";
        const string pconst_grdJobInInformation_ReferenceEntryNo = "ReferenceEntryNo$";
        const string pconst_grdJobInInformation_ProductID = "ProductID";
        const string pconst_grdJobInInformation_ProductCode = "ProductCode";
        const string pconst_grdJobInInformation_Product = "Product";
        const string pconst_grdJobInInformation_JobDesignID = "JobDesignID";
        const string pconst_grdJobInInformation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdJobInInformation_JobDesign = "JobDesign";
        const string pconst_grdJobInInformation_Remark = "Remark";
        const string pconst_grdJobInInformation_Remark1 = "Remark1";

        const string pconst_grdJobInInformation_ProcessID = "ProcessID#";
        const string pconst_grdJobInInformation_ProcessCode = "ProcessCode@";
        const string pconst_grdJobInInformation_Process = "Process";
        const string pconst_grdJobInInformation_Duedate = "DueDate#";
        const string pconst_grdJobInInformation_DueTime = "DueTime#";

        const string pconst_grdJobInInformation_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID#";
        const string pconst_grdJobInInformation_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode@";
        const string pconst_grdJobInInformation_DeliveryBoyEmployee = "DeliveryBoyEmployee$";


        //*** Changes required grid column index constants     
        const int pconst_grdJobInInformation_ColIndex_Edit = 0;
        const int pconst_grdJobInInformation_ColIndex_Delete = 1;
        const int pconst_grdJobInInformation_ColIndex_JobInDetailID = 2;
        const int pconst_grdJobInInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJobInInformation_ColIndex_JobInID = 4;
        const int pconst_grdJobInInformation_ColIndex_JobEntryID = 5;
        const int pconst_grdJobInInformation_ColIndex_JobEntryReferenceID = 6;
        const int pconst_grdJobInInformation_ColIndex_ImpressionCode = 7;
        const int pconst_grdJobInInformation_ColIndex_ReferenceEntryNo = 8;
        const int pconst_grdJobInInformation_ColIndex_ProductID = 9;
        const int pconst_grdJobInInformation_ColIndex_ProductCode = 10;
        const int pconst_grdJobInInformation_ColIndex_Product = 11;
        const int pconst_grdJobInInformation_ColIndex_JobDesignID = 12;
        const int pconst_grdJobInInformation_ColIndex_JobDesignCode = 13;
        const int pconst_grdJobInInformation_ColIndex_JobDesign = 14;
        const int pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeID = 15;
        const int pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeCode = 16;
        const int pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployee = 17;
        const int pconst_grdJobInInformation_ColIndex_ProcessID = 18;
        const int pconst_grdJobInInformation_ColIndex_ProcessCode = 19;
        const int pconst_grdJobInInformation_ColIndex_Process = 20;
        const int pconst_grdJobInInformation_ColIndex_DueDate = 21;
        const int pconst_grdJobInInformation_ColIndex_Remark = 22;
        const int pconst_grdJobInInformation_ColIndex_Remark1 = 23;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvJobInNo.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvdtpJobInDate.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvJobStage.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TStageWiseJobIn_DataSet"] as DataSet) == null ? null : (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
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
                ViewState["JobInID"] = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobInID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtOrganizationUnit.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                txtNumberingTypeDescription.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                txtJobInNo.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobInDate.SelectedDate = Convert.ToDateTime((Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                hdfJobStageID.Value = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStageID"].ToString();
                txtJobStageCode.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStageCode"].ToString();
                txtJobStage.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStage"].ToString();
                txtRemarks.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                hdfCourierID.Value = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtCourierCode.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtCourierDescription.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                txtTrackingNo.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["IncomingCourierAWBNo"].ToString();

                hdfPreRxNo.Value = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["PreRxNo"].ToString();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.SelectedValue = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = false;

                cmbDeliveryMode.SelectedValue = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"].ToString();

                cmbDeliveryMode.Enabled = false;
                Set_DeliveryMode();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                ActivateRelatedButtons();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;

            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, txtJobInNo, txtJobInNo.ID, imgbtnJobInno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode, txtCourierCode.ID, imgbtnCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage, txtJobStageCode, txtJobStageCode.ID, imgbtnJobStage.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, hlnkHelp);
        }

        private void ActivateRelatedButtons()
        {
            lnkbtnStageConfiguration.Enabled = true;
            lnkbtnReminderForMaterial.Enabled = true;
            lnkbtnReasonAndComments.Enabled = true;
            short varModuleSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn);
            lnkbtnStageConfiguration.Attributes.Add("OnClick", "Open_StageConfiguration('" + Convert.ToInt32(ViewState["JobInID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value) + "')");
            lnkbtnReminderForMaterial.Attributes.Add("OnClick", "Open_ReminderForMaterial('" + Convert.ToInt32(ViewState["JobInID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn + ")");
            lnkbtnReasonAndComments.Attributes.Add("OnClick", "Open_ReasonAndComments('" + Convert.ToInt32(ViewState["JobInID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn + "," + Convert.ToInt32(hdfOrganizationUnitID.Value) + ")");
        }


        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_TStageWiseJobIn_DataSet"] as DataSet);
                if (Sql_MyDataSet != null)
                {
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    //*** Screen wise changes
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(hdfNumberingSystemID.Value == "" ? "0" : hdfNumberingSystemID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobInNo.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobInDate.SelectedDate;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStageID"] = Convert.ToInt32(hdfJobStageID.Value == "" ? "0" : hdfJobStageID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStageCode"] = txtJobStageCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["JobStage"] = txtJobStage.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["CourierID"] = hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtCourierCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["Courier"] = txtCourierDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["IncomingCourierAWBNo"] = txtTrackingNo.Text.Trim();

                    //*** Screen wise changes

                    Sql_MyDataSet.AcceptChanges();
                    Session["PP_TJobIn_DataSet"] = Sql_MyDataSet;
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["JobInID"] = 0;
                ViewState["ReferenceID"] = 0;
                hdfJobIn.Value = "";
                txtJobInNo.Text = "";
                hdfJobStageID.Value = "";
                txtJobStageCode.Text = "";
                txtJobStage.Text = "";
                txtReferenceEntryNo.Text = "";
                txtRemarks.Text = "";
                dtpJobInDate.Clear();
                dtpEntryDate.Clear();
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                txtCourierDescription.Text = "";
                txtCourierCode.Text = "";
                hdfCourierID.Value = "";
                txtTrackingNo.Text = "";
                lblDeliveryBoyEMP.Font.Bold = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtDeliveryBoyEMP.ReadOnly = true;
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                txtImpressionNo.Text = "";
                hdfImpressionNo.Value = "";
                lnkbtnStageConfiguration.Enabled = false;
                lnkbtnReminderForMaterial.Enabled = false;
                lnkbtnReasonAndComments.Enabled = false;
                dtpJobInDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDeliveryMode.Enabled = true;
                cmbNumberingType.Enabled = true;
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                    txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Enabled = true;
                    txtNumberingTypeDescription.Text = "";

                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {

                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdJobInInformation);
                Session["PP_TStageWiseJobIn_DataAdapter"] = null;
                Session["PP_TStageWiseJobIn_DataSet"] = null;
                (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdJobInInformation.DataSource = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet);
                grdJobInInformation.Rebind();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                hdfSearchComponent.Value = "";

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(0, 0, true);
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_Remark1].Visible = false;
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmStageWiseJobIn);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmStageWiseJobIn, 3023, 4, "", "labguru", "Common_I18N_New", 0);

                    if (!String.IsNullOrEmpty(Request.QueryString["JobInNo"]))
                    {
                        txtJobInNo.Text = Request.QueryString["JobInNo"].ToString();
                        if (txtJobInNo.Text != "..." && txtJobInNo.Text != "")
                        {
                            txtJobInNo_TextChanged(null, null);
                        }
                        else
                        {
                            txtJobInNo.Text = "";
                            hdfPreRxNo.Value = Request.QueryString["PreRxNo"].ToString();
                            //txtDeliveryBoyEMPCode.Text = "NA";
                            //txtDeliveryBoyEMPCode_TextChanged(null, null);                            
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)


                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobInDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobInDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobInDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdJobInInformation.EditItems.Count != 0) || (grdJobInInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdJobInInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0], pconst_grdJobInInformation_ProductCode, pconst_grdJobInInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdJobInInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdJobIssueForProcessing,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0], pconst_grdJobInInformation_ColIndex_JobInDetailID, pconst_grdJobInInformation_ColIndex_Delete, false, pconst_grdJobInInformation_ColIndex_ImpressionCode) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    grdJobInInformation.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //grid repeated row information Screen wise


                if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                {
                    DataRow[] drDeliveryBoy = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Select("Delete = false");
                    if (drDeliveryBoy.Length > 0)
                    {
                        for (int i = 0; i < drDeliveryBoy.Length; i++)
                        {
                            if (Convert.ToBoolean(drDeliveryBoy[i][pconst_grdJobInInformation_Delete]) != true)
                            {
                                if (drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ||
                                    drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == "" ||
                                    drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    ajxmngr.Alert("Please provide Employee");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobInInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                DateTime varExpectedDeliveryDate = Convert.ToDateTime((drDeliveryBoy[i]["DueDate"].ToString() == "" ? objLogin_Information.NullDate : drDeliveryBoy[i]["DueDate"]));
                                var TimePart = (drDeliveryBoy[i]["DueTime"].ToString() == "" ? "0" : drDeliveryBoy[i]["DueTime"]);
                                var date = varExpectedDeliveryDate.AddHours(Convert.ToInt32(TimePart) + 12); // x,y,z are year.month and date respectivel        
                                DateTime varDueDate = Convert.ToDateTime(date);

                                if (
                                    Convert.ToString(drDeliveryBoy[i]["DueDate"]) != "" &&
                                    Convert.ToDateTime(drDeliveryBoy[i]["DueDate"]) != objLogin_Information.NullDate &&
                                    varDueDate < objLogin_Information.ServerDate)
                                {

                                    ajxmngr.Alert("Due date should not be less than server date for selected process.");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }
                    }
                }


                DataRow[] dr = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Select("Delete = false");
                if (dr.Length > 0)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        for (int j = 0; j < dr.Length; j++)
                        {
                            if (i != j)
                            {
                                if ((dr[i][pconst_grdJobInInformation_JobEntryID.Remove(pconst_grdJobInInformation_JobEntryID.IndexOf("#"))].ToString() == dr[j][pconst_grdJobInInformation_JobEntryID.Remove(pconst_grdJobInInformation_JobEntryID.IndexOf("#"))].ToString()) && (dr[i][pconst_grdJobInInformation_JobEntryReferenceID].ToString() == dr[j][pconst_grdJobInInformation_JobEntryReferenceID].ToString()))
                                {
                                    if ((dr[i][pconst_grdJobInInformation_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (dr[j][pconst_grdJobInInformation_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (dr[i][pconst_grdJobInInformation_ProductID].ToString() == dr[j][pconst_grdJobInInformation_ProductID].ToString())
                                    {
                                        if ((dr[i][pconst_grdJobInInformation_JobDesign].ToString() == "") || (dr[j][pconst_grdJobInInformation_JobDesign].ToString() == ""))
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (dr[i][pconst_grdJobInInformation_JobDesignID].ToString() == dr[j][pconst_grdJobInInformation_JobDesignID].ToString())
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
                //grid repeated row information validation end            

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Copy();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobInInformation_Delete]) == true && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobInInformation_JobInDetailID]) != 0)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                            Convert.ToInt32((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["JobEntryID"]),
                            Convert.ToInt32((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["JobEntryReferenceID"]), 0) == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }

                    }
                    if (((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ProcessCode"].ToString() == "") || ((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["ProcessCode"] == null))
                    {
                        ajxmngr.Alert("Please Provide Process");
                        ///BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobInInformation);
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, i, pconst_grdJobInInformation_Process);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                //Start...Srinivas
                string varMsg = "";
                string[] arr = new string[5];
                arr[0] = "ImpressionCode";
                arr[1] = "JobEntryID";
                arr[2] = "JobEntryReferenceID";
                arr[3] = "ProductID";
                arr[4] = "Duedate";

                DataTable dt = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete = false").CopyToDataTable().DefaultView.ToTable(true, arr);

                objWS_ProductionPlanning.Check_JobIn_ProductCount(dt, out varMsg);
                if (varMsg != "")
                {
                    ajxmngr.Alert(varMsg);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //End...Srinivas
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            objWS_ProductionPlanning.Dispose();
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                string varJobInTransactionNumber;
                int varJobInID;
                int varJobInReferenceID;
                int varError_Number = 0;

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TJobIn_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                                Convert.ToInt32(ViewState["JobInID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]),
                                txtJobInNo.Text.Trim(),
                                Convert.ToDateTime(dtpJobInDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobInDate.SelectedDate),
                                txtReferenceEntryNo.Text.Trim(),
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                Convert.ToInt32(hdfJobStageID.Value == "" ? "0" : hdfJobStageID.Value), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text.Trim(),
                                txtRemarks.Text.Trim(),
                                objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet));

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    ViewState["Set_Edit_Delete_Column"] = true;
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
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

                            varError_Number = objWS_ProductionPlanning.PP_TJobIn_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                               Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                               Convert.ToInt32(objLogin_Information.LoginReferenceID),
                               objLogin_Information.LoginLanguageID,
                                Convert.ToInt16(cmbNumberingType.SelectedValue),
                                txtJobInNo.Text.Trim(),
                                Convert.ToDateTime(dtpJobInDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobInDate.SelectedDate),
                                txtReferenceEntryNo.Text.Trim(),
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                //Convert.ToInt32(hdfJobStageID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobStageID.Value), 
                                Convert.ToInt32(cmbDeliveryMode.SelectedValue),
                                Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text.Trim(),
                                txtRemarks.Text.Trim(),
                                Convert.ToInt16(objLogin_Information.LoginUserID),
                                Convert.ToInt16(objLogin_Information.LoginUserID),
                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet),
                                out varJobInTransactionNumber,
                                out varJobInID, out varJobInReferenceID, hdfPreRxNo.Value);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                // ViewState["TransactionNo"] = varJobInTransactionNumber;
                                // ViewState["JobInID"] = varJobInID;
                                // ViewState["ReferenceID"] = varJobInReferenceID;
                                // BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(), btnSave.ID, hdfSoftwareSubComponentID.ID);
                                //ajxmngr.Alert(BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(), btnSave.ID, hdfSoftwareSubComponentID.ID));
                                //  BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(), btnSave.ID, hdfSoftwareSubComponentID.ID);
                                // ViewState["ConfirmationPostBack"] = true;
                                ///  return;
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varJobInTransactionNumber;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
                // }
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
                // Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobOut_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(hdfOrganizationUnitID.Value == "" ? objLogin_Information.LoginReferenceID.ToString() : hdfOrganizationUnitID.Value), 0, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, txtJobOutNo.Text.Trim(), Convert.ToDateTime(dtpJobOutDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobOutDate.SelectedDate), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(hdfJobStageID.Value == "" ? "0" : hdfJobStageID.Value), txtRemarks.Text.Trim(), out SQL_MyDataAdapter);

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobIn_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobInNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_ProductionPlanning.PP_TJobIn_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                        Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                        objLogin_Information.LoginLanguageID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt16(objLogin_Information.LoginUserID),
                        0,
                        Convert.ToInt32(objLogin_Information.LoginReferenceID),
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtJobInNo.Text.Trim(),
                        Convert.ToDateTime(dtpJobInDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobInDate.SelectedDate),
                        txtReferenceEntryNo.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                        Convert.ToInt32(hdfJobStageID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobStageID.Value),
                        Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txtTrackingNo.Text.Trim(),
                        txtRemarks.Text.Trim(), out Sql_MyDataSet,
                        out SQL_MyDataAdapter,
                        Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate),
                        Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate)
                    );
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TStageWiseJobIn_DataSet"] = Sql_MyDataSet;
                    Session["PP_TStageWiseJobIn_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Copy();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                        Convert.ToInt32((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["JobEntryID"]),
                        Convert.ToInt32((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["JobEntryReferenceID"]), 0) == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                        return;

                    }
                }

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TStageWiseJobIn_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count;
                    int varDeletedJobInID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[(int)ViewState["DataSet_RowCounter"]]["JobInID"].ToString());
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_TJobIn_Delete(varDeletedJobInID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TStageWiseJobIn_DataSet"] = Sql_MyDataSet;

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);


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
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                    Sql_MyDataSet = null;
                }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);


                //ajxmngr.FocusControl(txtRecord.ClientID + "_text");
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                // ajxmngr.FocusControl(txtRecord.ClientID + "_text");
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TStageWiseJobIn_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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


                    //ajxmngr.FocusControl(txtRecord.ClientID + "_text");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);


                //ajxmngr.FocusControl(txtRecord.ClientID + "_text");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TStageWiseJobIn_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TStageWiseJobIn_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobIn].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
            }
            else
            {
                Set_Value_ForCombo_OnTextChanged();
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbNumberingType);
            }

        }

        protected void txtJobStageSearch_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage, txtJobStageCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobStageCode.ID, out My_DataRow);
            hdfJobStageID.Value = My_DataRow["ID"].ToString();
            txtJobStageCode.Text = My_DataRow["Code"].ToString();
            txtJobStage.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobStageCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            }
        }

        protected void txtJobInNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, txtJobInNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobInNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobInNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobInNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobInNo.Text.Trim(), txtTrackingNo.Text.Trim(), 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfJobIn.Value = My_DataRow["ID"].ToString();
                txtJobInNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobInDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtJobInNo.Text != "")
                {
                    if (dtpJobInDate.SelectedDate != null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobStageCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobInDate);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);
                }
            }
        }

        protected void Set_Value_ForCombo_OnTextChanged()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                        txtNumberingTypeDescription.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    }
                }
            }
            else
            {
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            }


        }

        #region Numbering_Type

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
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgJobStage_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobStageSearch_TextChanged(sender, e);
        }

        protected void imgbtnJobInno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobInNo_TextChanged(sender, e);
        }

        protected void imgbtnCourierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCourierCode_TextChanged(sender, e);
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpJobInDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbDeliveryMode.SelectedValue = Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy);
            lblDeliveryBoyEMP.Font.Bold = true;
            txtDeliveryBoyEMPCode.ReadOnly = false;
            imgbtnDeliveryBoyEMP.Enabled = true;
            txtDeliveryBoyEMP.ReadOnly = false;
            Set_DeliveryMode();
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;

            }

        }

        private void Set_Numbering_System_ViewState()
        {
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvJobInNo.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);
            }
            else
            {
                //hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                //hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                rqfvJobInNo.Enabled = false;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobInDate);
            }
            Set_Numbering_System_ViewState();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CollectingMode"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobInInformation);
                                    grdJobInInformation.Rebind();
                                }
                                else
                                {
                                    cmbDeliveryMode.SelectedValue = ViewState["cmbDeliveryMode_Old"].ToString();
                                }
                                Set_DeliveryMode();
                                ViewState["ConfirmationPostBack_CollectingMode"] = false;
                            }
                        }
                        break;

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

                                if (varSearchComponent.Length > 1)
                                {
                                    switch (Convert.ToInt16(varSearchComponent[1]))
                                    {
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                            {
                                                if (varSearchComponent[2].ToString() == txtJobInNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfJobIn);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(txtJobInNo);
                                                    varControlArrayList.Add(dtpJobInDate);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                    ViewState["Search_From_TextChange"] = true;
                                                    if (txtJobInNo.Text != "")
                                                    {
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                            {
                                                if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfOrganizationUnitID);
                                                    varControlArrayList.Add(txtOrganizationUnitCode);
                                                    varControlArrayList.Add(txtOrganizationUnit);
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Set_Value_ForCombo_OnTextChanged();
                                                    if (hdfOrganizationUnitID.Value == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                    else
                                                    {
                                                        Set_Value_ForCombo_OnTextChanged();
                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);                                                    
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                            {
                                                if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                                    varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                                    varControlArrayList.Add(txtDeliveryBoyEMP);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfDeliveryBoyEMPID.Value == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                    }
                                                }
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobInInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_DeliveryBoyEmployeeCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            Session["grdJobInInformation_Row"] = null;

                                                            if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_DeliveryBoyEmployee)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            Session["grdJobInInformation_Row"] = null;
                                                            if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                                                            }

                                                        }
                                                        Session["grdJobInInformation_Row"] = null;
                                                    }
                                                }
                                                //if (varSearchComponent[2].ToString() == txtDeliveryboy.ID.ToString())
                                                //{
                                                //    varControlArrayList.Add(hdfDeliveryboyId);
                                                //    varControlArrayList.Add(txtDeliveryboy);
                                                //    varControlArrayList.Add(txtDeliveryboydescription);
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //}
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage:
                                            {
                                                if (varSearchComponent[2].ToString() == txtJobStageCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfJobStageID);
                                                    varControlArrayList.Add(txtJobStageCode);
                                                    varControlArrayList.Add(txtJobStage);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (txtJobStageCode.Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobStageCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobInInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_ImpressionCode
                                                            || varSearchComponent[2].ToString() == pconst_grdJobInInformation_ProductCode
                                                            || varSearchComponent[2].ToString() == pconst_grdJobInInformation_JobDesignCode)
                                                        {
                                                            // varControlArrayList.Add(null);//srinivas
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Product].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox);
                                                            // varControlArrayList.Add(null);
                                                            // varControlArrayList.Add(null);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                            Session["grdJobInInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";

                                                            if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).Text != "")
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text == "")
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox));
                                                                    }
                                                                    else if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox).Text == "")
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Remark].Controls[0] as TextBox));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text == "")
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox));
                                                                    }
                                                                    else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                                    }
                                                                    else
                                                                    {
                                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        Session["grdJobInInformation_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobInInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_ProductCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Product].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            Session["grdJobInInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }

                                                        if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_JobDesignCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            Session["grdJobInInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                    }

                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCourierCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCourierID);
                                                    varControlArrayList.Add(txtCourierCode);
                                                    varControlArrayList.Add(txtCourierDescription);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (hdfCourierID.Value == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Stage:
                                            {
                                                if (varSearchComponent_Grid[2] == grdJobInInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobInInformation_ProcessCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProcessID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProcessCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).Enabled = true;
                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).SelectedDate = null;

                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).Enabled = true;
                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).SelectedValue = "0";

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker);
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).Enabled = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).Enabled = false;
                                                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProcessCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdJobInInformation_Row"] = null;
                                                }
                                            }
                                            break;

                                    }

                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                                //Search_Component

                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobInNo);

            }
        }
        protected void btnClick_Click(object sender, EventArgs e)
        {
            //ArrayList arr = new ArrayList();

            //arr.Add(txtJobStageCode);
            //arr.Add(txtJobStage);

            //if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            //{
            //    BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], arr, 0);
            //}
        }

        // <<<<<<  job in detail part coding -------
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobInID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobInInformation);
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobIn_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobInID);

                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            objWS_ProductionPlanning.Dispose();
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobInID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobInID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobInInformation.DataSource = (DataSet)ViewState["PP_TStageWiseJobIn_Detail_DataSet"];
                    grdJobInInformation.VirtualItemCount = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdJobInInformation.CurrentPageIndex = 0;
                    grdJobInInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        #endregion

        protected void grdJobInInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobInInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobInInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdJobInInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdJobInInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                (item[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                if ((item[pconst_grdJobInInformation_JobInDetailID].Controls[0] as RadNumericTextBox).Text != "0" &&
                    (item[pconst_grdJobInInformation_JobInDetailID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (item[pconst_grdJobInInformation_Process].Controls[0] as TextBox).Enabled = false;
                }

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobInInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox), (item[pconst_grdJobInInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobInInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox), (item[pconst_grdJobInInformation_Remark1].Controls[0] as TextBox));
                }



            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJobInInformation_ImpressionCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJobInInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                e.Canceled = true;
            }
            else
            {
                //$$$ If New row or exiting row information confirmed by user
                hdfSearchComponent.Value = "";
                if (
                    (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                   )
                {
                    Update_Single_Row_In_Dataset(e);
                    ViewState["Enable_Edit_Delete_Column"] = true;
                }
                else if (e.CommandName == RadGrid.RebindGridCommandName)
                {
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = null;
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = (ViewState["PP_TStageWiseJobIn_Detail_DataSet_Original"] as DataSet).Copy();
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
                    ViewState["Set_Edit_Delete_Column"] = true;

                    if (e.CommandName == RadGrid.EditCommandName)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }

                    if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        if ((grdJobInInformation.EditItems.Count != 0) || (grdJobInInformation.MasterTableView.IsItemInserted == true))
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }


        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJobInInformation_JobEntryID)
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, varIndex, pconst_grdJobInInformation_JobEntryID);
                }

                if (varColumnUniqueName == pconst_grdJobInInformation_DeliveryBoyEmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, varIndex, pconst_grdJobInInformation_DeliveryBoyEmployee);
                }

                if (varColumnUniqueName == pconst_grdJobInInformation_ProcessID)
                {
                    ajxmngr.Alert("Please Provide Process");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, varIndex, pconst_grdJobInInformation_Process);
                }
                if (varColumnUniqueName == pconst_grdJobInInformation_Duedate)
                {
                    ajxmngr.Alert("Please Provide Due Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, varIndex, pconst_grdJobInInformation_Duedate);
                }
                if (varColumnUniqueName == pconst_grdJobInInformation_DueTime)
                {
                    ajxmngr.Alert("Please Provide Due Time");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobInInformation, varIndex, pconst_grdJobInInformation_DueTime);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TStageWiseJobIn_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobInInformation.CurrentPageIndex * grdJobInInformation.PageSize) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdJobInInformation_Delete] = false;
                                DataSet_Row[pconst_grdJobInInformation_JobInDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdJobInInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;


                            }
                            else
                            {
                                DataSet_Row[pconst_grdJobInInformation_Edit] = true;
                                ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }

                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobInInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TStageWiseJobIn_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobInInformation.CurrentPageIndex * grdJobInInformation.PageSize) + e.Item.ItemIndex][pconst_grdJobInInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobInInformation.CurrentPageIndex * grdJobInInformation.PageSize) + e.Item.ItemIndex][pconst_grdJobInInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobInInformation.CurrentPageIndex * grdJobInInformation.PageSize) + e.Item.ItemIndex][pconst_grdJobInInformation_Delete].ToString()));
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void grdJobInInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobInInformation.DataSource = (DataSet)ViewState["PP_TStageWiseJobIn_Detail_DataSet"];
            }
        }

        protected void grdJobInInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJobInInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobInInformation, (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobInDetail], pconst_grdJobInInformation_Edit, pconst_grdJobInInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.

        protected void grdJobInInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdJobInInformation.EditItems.Count != 0) || (grdJobInInformation.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdJobInInformation.Rebind();
        }


        protected void grdJobInInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdJobInInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtImpressionCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_ImpressionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);

                }
                else
                {
                    //((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_Process.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobInInformation_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobInInformation.ID);


                }

            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobInInformation_DeliveryBoyEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
            }

        }
        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (
                    (varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text != "" &&
                    (varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text != "0" &&
                    (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text != "" &&
                    (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text != "0"
                )
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Stage, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobInInformation_ProcessCode.ToString()), out My_DataRow,
                  0,
                Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text),
                 Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text),
                 Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text),
                 (sender as TextBox).Text.ToString()

                    );
                (varGridEditableItem[pconst_grdJobInInformation_ProcessID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdJobInInformation_ProcessCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdJobInInformation_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (varGridEditableItem[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker));
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobInInformation_Duedate].Controls[0] as RadDatePicker).SelectedDate = null;

                    (varGridEditableItem[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).Enabled = false;
                    (varGridEditableItem[pconst_grdJobInInformation_DueTime].Controls[0] as RadComboBox).SelectedValue = "0";

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_ProcessCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                ajxmngr.Alert("Please Provide Impression No.");

            }
        }


        protected void txtImpressionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if ((sender as TextBox).Text.Trim() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                ajxmngr.Alert("Please Provide Impression No.");
                return;
            }

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobInInformation_ImpressionCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", 0, false, true);

            (varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).Text = My_DataRow["ImpressionCode"].ToString();

            (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

            if ((varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobInInformation_Product].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobInInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJobInInformation_JobDesignCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobInInformation_JobDesign].Controls[0] as TextBox).Text = "";
            }

            if ((varGridEditableItem[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if ((varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobInInformation_Process].Controls[0] as TextBox));
                    }
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }


        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobInInformation_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn, (byte)objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), "", (sender as TextBox).Text, 0, false, true);
            (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
            (varGridEditableItem[pconst_grdJobInInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                    txtImpressionCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ImpressionCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProcessCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobInInformation_ProcessCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProcessCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobInInformation_Process].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobInInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobInInformation_DeliveryBoyEmployee].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void txtCourierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCourierCode.ID, out My_DataRow);
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtCourierCode.Text = My_DataRow["Code"].ToString();
            txtCourierDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfCourierID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }
        }


        //>>>>>>>>>>>/------------------------------

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        #region Set_IssuingMode

        private void Set_DeliveryMode()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            {
                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeCode].Display = false;
                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployee].Display = false;
                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeID].UniqueName = "DeliveryBoyEmployeeID";

                txtCourierCode.ReadOnly = false;
                rqfvCourierCode.Enabled = true;
                imgbtnCourierCode.Enabled = true;
                lblCourierCode.Font.Bold = true;
                lblTrackingNo.Font.Bold = true;
                lblDeliveryBoyEMP.Font.Bold = false;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfDeliveryBoyEMPID.Value = "0";
                txtTrackingNo.ReadOnly = false;
                rqfvTrackingno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
            {
                lblCourierCode.Font.Bold = false;
                lblTrackingNo.Font.Bold = false;

                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeCode].Display = true;
                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployee].Display = true;
                grdJobInInformation.Columns[pconst_grdJobInInformation_ColIndex_DeliveryBoyEmployeeID].UniqueName = "DeliveryBoyEmployeeID#";
                hdfCourierID.Value = "";
                txtCourierCode.Text = "";
                txtCourierDescription.Text = "";
                txtCourierCode.ReadOnly = true;
                lblDeliveryBoyEMP.Font.Bold = true;
                imgbtnDeliveryBoyEMP.Enabled = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnCourierCode.Enabled = false;

                txtTrackingNo.Text = "";
                txtTrackingNo.ReadOnly = true;
                rqfvCourierCode.Enabled = false;
                rqfvTrackingno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                lblCourierCode.Font.Bold = false;
                lblTrackingNo.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }
        }

        #endregion

        protected void cmbDeliveryModeSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //Set_DeliveryMode();
            if (((cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
               || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdJobInInformation.Items.Count != 0) || (grdJobInInformation.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CollectingMode"] = true;
                ViewState["cmbDeliveryMode_Old"] = e.OldValue;
                Set_DeliveryMode();
            }
            else
            {
                ViewState["cmbDeliveryMode_Old"] = e.OldValue;
                Set_DeliveryMode();
            }

        }
        DataSet ds = new DataSet();
        DataTable tbl = new DataTable();
        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (cmbDeliveryMode.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Delivery Mode");
                txtImpressionNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                return;
            }

            if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
            {
                if (txtDeliveryBoyEMPCode.Text == "")
                {
                    ajxmngr.Alert("Please Provide Delivery Person");
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                    return;
                }
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            {
                if (txtCourierCode.Text == "")
                {
                    ajxmngr.Alert("Please Provide Courier");
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                    return;
                }

                if (txtTrackingNo.Text == "")
                {
                    ajxmngr.Alert("Please Provide Tracking No");
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                    return;
                }
            }

            DataRow[] drExisting = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Select("ImpressionCode = '" + txtImpressionNo.Text.Trim() + "' and delete = false");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Provided Impression no. already exists.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }

            if (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] != null && (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows.Count >= 1 && hdfPreRxNo.Value != "")
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("only set one Record... !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }

           

            if (hdfOrganizationUnitID.Value != "")
            {
                //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

                //Start...Changed by 
                //DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                //    (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, txtImpressionNo.Text.Trim(),
                //    false, false, txtImpressionNo.ID, out My_DataRow,
                //    BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID,
                //    objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                //    objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, txtImpressionNo.Text.Trim(), "", 0, false, true);

                //(BL_Common.Common.Enum_SoftwareSubComponent)(arrArgument[0]), Convert.ToByte(arrArgument[1]), Convert.ToByte(arrArgument[2]), 
                //Convert.ToByte(arrArgument[3]), Convert.ToInt32(arrArgument[4]), Convert.ToInt16(arrArgument[5]), Convert.ToInt32(arrArgument[6]), 
                //Convert.ToInt32(arrArgument[7]), Convert.ToInt32(arrArgument[8]), Convert.ToInt32(arrArgument[9]), Convert.ToInt32(arrArgument[10]), 
                //Convert.ToInt32(arrArgument[11]), Convert.ToInt16(arrArgument[12]), Convert.ToString(arrArgument[13]), Convert.ToString(arrArgument[14]), 
                //Convert.ToInt32(arrArgument[15]), Convert.ToBoolean(arrArgument[16]), Convert.ToBoolean(arrArgument[17])
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet objDS;
                objDS = objWS_ProductionPlanning.JobEntry_ModuleWise_New(
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIn,
                    Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                    Convert.ToByte(objLogin_Information.LoginLanguageID),
                   Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt16(objLogin_Information.LoginUserID),
                    Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, 0, 0, 0, 0, Convert.ToString(txtImpressionNo.Text.Trim()), "", 0, false, true);

                //End...Changed by 


                //if (My_DataRow[5].ToString() != "")//Commented by 
                if (objDS != null && objDS.Tables[0].Rows.Count != 0)
                {
                    string Message = "";
                    Message = new BL_Common.Form_Common_Method().fn_Check_PP_TJobInquiry_CaseHold(
                        Convert.ToInt32(objDS.Tables[0].Rows[0]["JobEntryID"]),
                         Convert.ToInt32(objDS.Tables[0].Rows[0]["JobEntryReferenceID"]));
                    if (Message=="")
                     {
                        if ((ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet) == null || (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ds.Tables.Add(tbl);

                            tbl.Columns.Add("Edit");
                            tbl.Columns.Add("Delete");
                            tbl.Columns.Add("JobInDetailID");
                            tbl.Columns.Add("ReferenceID");
                            tbl.Columns.Add("JobInID");

                            tbl.Columns.Add("JobEntryID");
                            tbl.Columns.Add("JobEntryReferenceID");
                            tbl.Columns.Add("ImpressionCode");
                            //tbl.Columns.Add("CustomerCode");
                            //tbl.Columns.Add("Customer");
                            //tbl.Columns.Add("CustomerID");
                            tbl.Columns.Add("ProductID");
                            tbl.Columns.Add("ProductCode");
                            tbl.Columns.Add("Product");
                            tbl.Columns.Add("JobDesignID");
                            tbl.Columns.Add("JobDesignCode");
                            tbl.Columns.Add("JobDesign");
                            tbl.Columns.Add("DeliveryBoyEmployeeID");
                            tbl.Columns.Add("DeliveryBoyEmployeeCode");
                            tbl.Columns.Add("DeliveryBoyEmployee");
                        }
                    ds = (ViewState["PP_TStageWiseJobIn_Detail_DataSet"] as DataSet);

                    // For loop condition added and replaced 'My_DataRow' object to 'objDS' dataset. 
                    for (int i = 0; i < objDS.Tables[0].Rows.Count; i++)
                    {
                        DataRow dr = ds.Tables[0].NewRow();

                        dr["Edit"] = "false";
                        dr["Delete"] = "false";
                        dr["JobInDetailID"] = 0;
                        dr["ReferenceID"] = 0;
                        dr["JobInID"] = 0;

                        dr["JobEntryID"] = objDS.Tables[0].Rows[i]["JobEntryID"].ToString();
                        dr["JobEntryReferenceID"] = objDS.Tables[0].Rows[i]["JobEntryReferenceID"].ToString();
                        dr["ImpressionCode"] = objDS.Tables[0].Rows[i]["JobEntryNo"].ToString();

                        //dr["CustomerCode"] = objDS.Tables[0].Rows[i]["CustomerCode"].ToString();
                        //dr["Customer"] = objDS.Tables[0].Rows[i]["Customer"].ToString();
                        //dr["CustomerID"] = objDS.Tables[0].Rows[i]["CustomerID"].ToString();
                        dr["ProductID"] = objDS.Tables[0].Rows[i]["ProductID"].ToString();
                        dr["ProductCode"] = objDS.Tables[0].Rows[i]["ProductCode"].ToString();
                        dr["Product"] = objDS.Tables[0].Rows[i]["Product"].ToString();
                        dr["JobDesignID"] = objDS.Tables[0].Rows[i]["JobDesignID"].ToString();
                        dr["JobDesignCode"] = objDS.Tables[0].Rows[i]["JobDesignCode"].ToString();
                        dr["JobDesign"] = objDS.Tables[0].Rows[i]["JobDesign"].ToString();
                        dr["DeliveryBoyEmployeeID"] = Convert.ToInt32(hdfDeliveryBoyEMPID.Value);
                        dr["DeliveryBoyEmployeeCode"] = txtDeliveryBoyEMPCode.Text;
                        dr["DeliveryBoyEmployee"] = txtDeliveryBoyEMP.Text;

                        if (dr["JobEntryID"].ToString() == "")
                        {
                            //dr["CustomerCode"] = "";
                            //dr["Customer"] = "";

                            dr["ProductID"] = "";
                            dr["ProductCode"] = "";
                            dr["Product"] = "";
                            dr["JobDesignID"] = "";
                            dr["JobDesignCode"] = "";
                            dr["JobDesign"] = "";
                        }

                        ds.Tables[0].Rows.Add(dr);

                        ViewState["RefDocID"] = ds.Tables[0].Rows[i]["JobEntryID"].ToString();
                        ViewState["RefDocReferenceID"] = ds.Tables[0].Rows[i]["JobEntryReferenceID"].ToString();
                    }
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet"] = ds;
                    ViewState["PP_TStageWiseJobIn_Detail_DataSet_Original"] = ds.Copy();

                    grdJobInInformation.DataSource = ds;
                    grdJobInInformation.DataBind();


                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                   
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        ajxmngr.Alert(Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                        return;
                    }


                }
                else
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("No Record Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnImpression_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }
        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }
        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
        }
        protected void dtsDueTime_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsDueTime, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_TimePart);
        }
    }
}
