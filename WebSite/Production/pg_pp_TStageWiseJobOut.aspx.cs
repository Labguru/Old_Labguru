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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TStageWiseJobOut : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobOut = 0;
        const byte pconstDataSet_Table_PP_TJobOutDetail = 0;

        //*** Changes required if module is different

        const string pconst_grdJobOutInformation_Edit = "Edit";
        const string pconst_grdJobOutInformation_Delete = "Delete";
        const string pconst_grdJobOutInformation_JobOutDetailID = "JobOutDetailID";
        const string pconst_grdJobOutInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJobOutInformation_JobOutID = "JobOutID";
        const string pconst_grdJobOutInformation_JobEntryID = "JobEntryID";
        const string pconst_grdJobOutInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobOutInformation_JobEntryNo = "JobEntryNo#";
        const string pconst_grdJobOutInformation_CustomerID = "CustomerID";
        const string pconst_grdJobOutInformation_CustomerCode = "CustomerCode";
        const string pconst_grdJobOutInformation_Customer = "Customer";
        const string pconst_grdJobOutInformation_ProductID = "ProductID";
        const string pconst_grdJobOutInformation_ProductCode = "ProductCode";
        const string pconst_grdJobOutInformation_Product = "Product";

        const string pconst_grdJobOutInformation_JobDesignID = "JobDesignID";
        const string pconst_grdJobOutInformation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdJobOutInformation_JobDesign = "JobDesign";

        const string pconst_grdJobOutInformation_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID#";
        const string pconst_grdJobOutInformation_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode@";
        const string pconst_grdJobOutInformation_DeliveryBoyEmployee = "DeliveryBoyEmployee$";
        const string pconst_grdJobOutInformation_Remark = "Remark";
        const string pconst_grdJobOutInformation_Remark1 = "Remark1";
        const string pconst_grdJobOutInformation_Createdby = "Createdby";
        const string pconst_grdJobOutInformation_CreationDate = "CreationDate";
        const string pconst_grdJobOutInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJobOutInformation_ModificationDate = "ModificationDate";
        const string pconst_grdJobOutInformation_SerialNo = "SerialNo";
        //const string pconst_grdJobOutInformation_MaterialInfo = "MaterialInfo";
        //const string pconst_grdJobOutInformation_ImpressionCode = "ImpressionCode";
        //const string pconst_grdJobOutInformation_Impression = "Impression";


        const int pconst_grdJobOutInformation_ColIndex_Edit = 0;
        const int pconst_grdJobOutInformation_ColIndex_Delete = 1;
        const int pconst_grdJobOutInformation_ColIndex_JobOutDetailID = 2;
        const int pconst_grdJobOutInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdJobOutInformation_ColIndex_JobOutID = 4;
        const int pconst_grdJobOutInformation_ColIndex_JobEntryID = 5;
        const int pconst_grdJobOutInformation_ColIndex_JobEntryReferenceID = 6;
        const int pconst_grdJobOutInformation_ColIndex_JobEntryNo = 7;
        const int pconst_grdJobOutInformation_ColIndex_ProductID = 8;
        const int pconst_grdJobOutInformation_ColIndex_ProductCode = 9;
        const int pconst_grdJobOutInformation_ColIndex_Product = 10;
        const int pconst_grdJobOutInformation_ColIndex_JobDesignID = 11;
        const int pconst_grdJobOutInformation_ColIndex_JobDesignCode = 12;
        const int pconst_grdJobOutInformation_ColIndex_JobDesign = 13;
        const int pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeID = 14;
        const int pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeCode = 15;
        const int pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployee = 16;
        //const int pconst_grdJobOutInformation_ColIndex_MaterialInfo = 17;
        const int pconst_grdJobOutInformation_ColIndex_CustomerID = 17;
        const int pconst_grdJobOutInformation_ColIndex_CustomerCode = 18;
        const int pconst_grdJobOutInformation_ColIndex_Customer = 19;
        const int pconst_grdJobOutInformation_ColIndex_Remark = 20;
        const int pconst_grdJobOutInformation_ColIndex_Remark1 = 21;
        const int pconst_grdJobOutInformation_ColIndex_Createdby = 22;
        const int pconst_grdJobOutInformation_ColIndex_CreationDate = 23;
        const int pconst_grdJobOutInformation_ColIndex_ModifyBy = 24;
        const int pconst_grdJobOutInformation_ColIndex_ModificationDate = 25;


        const byte pconstDataSet_Table_PP_TStageWiseJobOut = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationUnitGetDetail.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvJobOutNo.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvdtpJobOutDate.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvDeliveryMode.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvDeliveryModeGetDetail.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCourierCode.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvTrackingno.ErrorMessage = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                //$$$ If code generation setting is automatic.               
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobOut_DataSet"] as DataSet) == null ? null : (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["JobOutID"] = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["JobOutID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                cmbNumberingType.Items.Clear();
                btnGetDetails.Enabled = false;


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingType.SelectedValue = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                //Set_Numbering_System_ViewState();

                txtJobOutNo.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobOutDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemarks.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                txtCourier.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                txtCouriercode.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                hdfCourierID.Value = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                cmbDeliveryMode.SelectedValue = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"].ToString();

                cmbDeliveryMode.Enabled = false;

                txttrackingno.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OutgoingTrackingNo"].ToString();

                //*** Screen wise changes
                Set_DeliveryMode();
                ViewState["IsGetDetail"] = false;
                lblCreatedBy.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count.ToString();

                ActivateRelatedButtons();

                Set_Grid_Value_From_DataSet_JobOut(Convert.ToInt32(ViewState["JobOutID"]), false, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_JobOut(int varJobOutID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobOutInformation);
                if (Search_Detail_Information_JobOut(varJobOutID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobOutInformation.DataSource = (DataSet)ViewState["PP_TJobOut_Detail"];
                    grdJobOutInformation.VirtualItemCount = (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdJobOutInformation.Rebind();
                    ViewState["SetReadOnlyColumn_JobOut"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }
        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobOut(int varJobOutID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varJobOutID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobOutInformation);
                    ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobOut_Detail_Original"] = (ViewState["PP_TJobOut_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varJobOutID == 0 && varGetDetail == false)
                {
                    (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_TJobOut_Detail_Original"] = (ViewState["PP_TJobOut_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varJobOutID == 0 && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobOut_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobOutID, varGetDetail, Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfCustomercodeId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomercodeId.Value), Convert.ToInt32(hdfcustomerareaid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfcustomerareaid.Value), Convert.ToDateTime(dtpFromduedate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromduedate.SelectedDate), Convert.ToDateTime(dtpToduedate.SelectedDate == null ? objLogin_Information.NullDate : dtpToduedate.SelectedDate));
                    ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobOut_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                    
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobOut_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varJobOutID, varGetDetail, 0, 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobOut_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobOutDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobOutDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobOutDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((grdJobOutInformation.EditItems.Count != 0) || (grdJobOutInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobOutInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TJobOut_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobOutDetail], pconst_grdJobOutInformation_JobEntryNo, pconst_grdJobOutInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobOutInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobOutInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0], pconst_grdJobOutInformation_ColIndex_ProductCode, pconst_grdJobOutInformation_ColIndex_Delete, false, pconst_grdJobOutInformation_ColIndex_JobEntryID, pconst_grdJobOutInformation_ColIndex_ProductID, pconst_grdJobOutInformation_ColIndex_JobDesignID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobOutInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                // validation for delivery person compulsory
                if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                {
                    DataRow[] drDeliveryBoy = (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Select("Delete = false");
                    if (drDeliveryBoy.Length > 0)
                    {
                        for (int i = 0; i < drDeliveryBoy.Length; i++)
                        {
                            if (Convert.ToBoolean(drDeliveryBoy[i][pconst_grdJobOutInformation_Delete]) != true)
                            {
                                if (drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType ||
                                    drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == "" ||
                                    drDeliveryBoy[i]["DeliveryBoyEmployeeID"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobOutInformation);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }

                DataSet MyDataSet = (ViewState["PP_TJobOut_Detail"] as DataSet);

                if (MyDataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdJobOutInformation_Delete]) == true)
                        {
                            int varJobEntryID, varJobEntryreferenceID;
                            varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobOutInformation_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobOutInformation_JobEntryReferenceID]);
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut,
                                varJobEntryID, varJobEntryreferenceID, 0) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            objWS_ProductionPlanning.Dispose();
                        }

                    }
                }
                //grid repeated row information Screen wise

                DataRow[] dr = (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Select("Delete = false");
                if (dr.Length > 0)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        for (int j = 0; j < dr.Length; j++)
                        {
                            if (i != j)
                            {
                                if ((dr[i][pconst_grdJobOutInformation_JobEntryNo.Remove(pconst_grdJobOutInformation_JobEntryNo.IndexOf("#"))].ToString() == dr[j][pconst_grdJobOutInformation_JobEntryNo.Remove(pconst_grdJobOutInformation_JobEntryNo.IndexOf("#"))].ToString()) && (dr[i][pconst_grdJobOutInformation_JobEntryReferenceID].ToString() == dr[j][pconst_grdJobOutInformation_JobEntryReferenceID].ToString()))
                                {
                                    if ((dr[i][pconst_grdJobOutInformation_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (dr[j][pconst_grdJobOutInformation_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (dr[i][pconst_grdJobOutInformation_ProductID].ToString() == dr[j][pconst_grdJobOutInformation_ProductID].ToString())
                                    {
                                        if ((dr[i][pconst_grdJobOutInformation_JobDesign].ToString() == "") || (dr[j][pconst_grdJobOutInformation_JobDesign].ToString() == ""))
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (dr[i][pconst_grdJobOutInformation_JobDesign].ToString() == dr[j][pconst_grdJobOutInformation_JobDesign].ToString())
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
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_TJobOut_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["JobOutID"] = ViewState["JobOutID"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobOutNo.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobOutDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"] = Convert.ToByte(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtCouriercode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["Courier"] = txtCourier.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["OutgoingTrackingNo"] = txttrackingno.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobOut_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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
                txtJobOutNo.Text = "";
                txtReferenceEntryNo.Text = "";
                txtRemarks.Text = "";
                dtpJobOutDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtCourier.Text = "";
                txtCouriercode.Text = "";
                hdfCourierID.Value = "";
                hdfcustomerareaid.Value = "";

                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDeliveryMode.Enabled = true;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMobileNo.Font.Bold = false;
                lbltrackingno.Font.Bold = false;

                lblDeliveryBoyEMP.Font.Bold = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtDeliveryBoyEMP.ReadOnly = true;

                txtMobileNo.ReadOnly = true;
                lblCourier.Font.Bold = false;
                txtCouriercode.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtCourier.ReadOnly = true;
                txttrackingno.ReadOnly = true;
                hdfDeliveryBoyEMPID.Value = "0";
                cmbNumberingType.Enabled = true;
                ViewState["IsGetDetail"] = false;
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";

                //hdfDeliveryboyId.Value = "";
                hdfJobOut.Value = "";
                hdfCustomercodeId.Value = "";
                hdfOrganizationUnitID.Value = "";
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                txttrackingno.Text = "";
                //**search criteria controls
                dtpFromduedate.SelectedDate = null;
                dtpToduedate.SelectedDate = null;
                txtCustomerarea.Text = "";
                txtCustomerareaDescription.Text = "";
                hdfcustomerareaid.Value = "";

                txtCustomercode.Text = "";
                txtCustomercodeDescription.Text = "";
                hdfCustomercodeId.Value = "";

                txtImpressionNo.Text = "";
                hdfImpressionNo.Value = "";
                //txtDeliveryboy.Text = "";
                //txtDeliveryboydescription.Text = "";
                //hdfDeliveryboyId.Value = "";
                //*****
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                    txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnitCode.Enabled = false;

                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Enabled = true;
                    txtNumberingTypeDescription.Text = "";
                }
                btnPrint.Enabled = false;
                btnGetDetails.Enabled = true;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {

                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                DeactiveRelatedButtons();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //ViewState["JobOutID"] = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TJobOut_DataAdapter"] = null;
                Session["PP_TJobOut_DataSet"] = null;

                (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["PP_TJobOut_Detail_Original"] as DataSet).Tables[0].Rows.Clear();

                grdJobOutInformation.DataSource = (ViewState["PP_TJobOut_Detail"] as DataSet);
                grdJobOutInformation.DataBind();
                hdfSearchComponent.Value = "";

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

                throw ex;
            }
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobOutStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobOut_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, txtJobOutNo, txtJobOutNo.ID, imgbtnJoboutno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpression.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryboy, txtDeliveryboy.ID, imgbtnDeliverboy.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCouriercode, txtCouriercode.ID, imgbtnCourier.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode, txtCustomercode.ID, imgbtnCustomercode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerarea, txtCustomerarea.ID, imgbtnCustomerarea.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, hlnkHelp);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
        }

        private void ActivateRelatedButtons()
        {
            lnkbtnComments.Enabled = true;
            lnkbtnReminderForMaterial.Enabled = true;
            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut);
            lnkbtnReminderForMaterial.Attributes.Add("OnClick", "Open_ReminderForMaterial('" + Convert.ToInt32(ViewState["JobOutID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value) + "')");
            lnkbtnComments.Attributes.Add("OnClick", "Open_Comments('" + Convert.ToInt32(ViewState["JobOutID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value) + "')");
        }

        private void DeactiveRelatedButtons()
        {
            lnkbtnComments.Enabled = false;
            lnkbtnReminderForMaterial.Enabled = false;

            lnkbtnComments.Attributes.Remove("OnClick");
            lnkbtnReminderForMaterial.Attributes.Remove("OnClick");

        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpJobOutDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //dtpServerDate.SelectedDate = objLogin_Information.ServerDate;
            //dtpfyStartingdate.SelectedDate = objLogin_Information.LoginFinYearStartingDate;
            //dtpfyEndingdate.SelectedDate = objLogin_Information.LoginFinYearEndingDate;
            cmbDeliveryMode.SelectedValue = Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy);
            lblDeliveryBoyEMP.Font.Bold = true;
            txtDeliveryBoyEMPCode.ReadOnly = false;
            imgbtnDeliveryBoyEMP.Enabled = true;
            txtDeliveryBoyEMP.ReadOnly = false;

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                //cmbNumberingType.SelectedValue = "0";
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
        }

        protected void Set_Value_ForCombo_OnTextChanged()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.Enabled = true;
            }
            else
            {
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtOrganizationUnitCode.Focus();
            }

        }

        protected void Set_Attribute_On_SaveButton()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            System.Globalization.DateTimeFormatInfo dtformat = new System.Globalization.CultureInfo("en-US", false).DateTimeFormat;
            //System.Globalization.DateTimeFormatInfo dtformat = new System.Globalization.CultureInfo("ar-SA", false).DateTimeFormat;

            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            string[] strMessages = new string[(ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count];

            for (int i = 0; i < (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count; i++)
            {
                strMessages[i] = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[i]["Description"].ToString();
            }
            //,'" + strMessages[6] + "','" + strMessages[7] + "','" + strMessages[8] + "'
            string strRepeatedColumns = pconst_grdJobOutInformation_JobEntryID + "," + pconst_grdJobOutInformation_ProductID + "," + pconst_grdJobOutInformation_JobDesignID;
            string strRepeatedColumn_Name = pconst_grdJobOutInformation_JobEntryNo + "," + pconst_grdJobOutInformation_ProductCode + "," + pconst_grdJobOutInformation_JobDesignCode;
            btnSave.Attributes.Add("onClick", "var Returnval = true; if(Saving_Validation(" + frmTStageWiseJobOut.ClientID + ",'','" + (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning + "','" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut + "'," + cmbNumberingType.ClientID + ",'" + strMessages[1] + "','" + strMessages[2] + "','" + strMessages[3] + "','" + strMessages[4] + "','" + strMessages[5] + "','" + strMessages[6] + "')== false) " +
            "{ " +
            "Returnval = false; " +
            "}" +
            "else if (NumberingSystemCheck('" + cmbNumberingType.ID + "','','" + txtJobOutNo.ID + "','" + strMessages[3] + "') == false) " +
            "{ " +
             "Returnval = false;" +
            "}" +
            "else if (JobOutDeliveryMode('" + strMessages[7] + "','" + strMessages[8] + "')== false)" +
            "{ " +
            "Returnval = false;" +
            "}" +
            "else if( ValidateTransactionDate('','" + dtpJobOutDate.ID + "','" + dtpEntryDate.ID + "','" + lblJobOutDate.Text + "','" + lblEntryDate.Text + "','" + objLogin_Information.ServerDate.ToString(dtformat) + "','" + objLogin_Information.LoginFinYearStartingDate.ToString(dtformat) + "','" + objLogin_Information.LoginFinYearEndingDate.ToString(dtformat) + "','" + objLogin_Information.NullDate.ToString(dtformat) + "'," + hdfOUCalendarStartingDate.ClientID + "," + hdfEffectiveFrom.ClientID + "," + hdfEffectiveTo.ClientID + ",'" + cmbNumberingType.ID + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OUStartingDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystem_EffectiveFrom_EffectiveToViolation]["Description"].ToString() + "')== false)" +
            "{ " +
            "Returnval = false;" +
            "}" +
            //"else if( ValidateTransactionDate('','" + dtpJobOutDate.SelectedDate + "','" + dtpEntryDate.SelectedDate + "','" + lblJobOutDate.Text + "','" + lblEntryDate.Text + "','" + objLogin_Information.ServerDate + "','" + objLogin_Information.LoginFinYearStartingDate + "','" + objLogin_Information.LoginFinYearEndingDate + "','" + objLogin_Information.NullDate.ToString(dtformat) + "'," + hdfOUCalendarStartingDate.ClientID + "," + hdfEffectiveFrom.ClientID + "," + hdfEffectiveTo.ClientID + ",'" + cmbNumberingType.ID + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OUStartingDateViolation]["Description"].ToString() + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystem_EffectiveFrom_EffectiveToViolation]["Description"].ToString() + "')== false)" +
            //"{ " +
            //"Returnval = false;" +
            //"}" +
            "else if (Check_For_Grid_Sufficient_Row_Information('" + grdJobOutInformation.ID + "','" + hdfIsTrueDelete.Value + "'," + pconst_grdJobOutInformation_ColIndex_Delete + ",' false ','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString() + "') == false) " +
            "{ " +
            "Returnval = false;" +
            "}" +
            "else if (CheckForIsItemInserted('" + grdJobOutInformation.ID + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString() + "') == false) " +
            "{" +
            "Returnval = false;" +
            "}" +
            "else if (Check_For_Grid_Repeated_Rows('" + grdJobOutInformation.ID + "'," + pconst_grdJobOutInformation_ColIndex_Delete + ",'false ','" + strRepeatedColumns + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + "') == false)  " +
            "{" +
            "Returnval = false;" +
            "}" +
             "else if (Check_For_Grid_Repeated_Rows_For_ImpressionNumber('" + grdJobOutInformation.ID + "','" + hdfIsTrueDelete.Value + "'," + pconst_grdJobOutInformation_ColIndex_Delete + ",'false ','" + strRepeatedColumn_Name + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + "') == false)  " +
            "{" +
            "Returnval = false;" +
            "}" +

            "if(Returnval == true)" +
            "{" +
            "document.getElementById('" + btnSave.ID + "').click();" +
            "}  " +
            "else" +
            "{" +
            "return false;" +
            "}");

            //SAVING VALIDATION FOR GET DETAIL
            btnGetDetails.Attributes.Add("onClick", "var Returnval = true; if(GetDetail_Saving_Validation('" + strMessages[1] + "','" + strMessages[6] + "')== false) " +
            "{ " +
            "Returnval = false; " +
            "}" +
            "if(Returnval == true)" +
            "{" +
            "document.getElementById('" + btnGetDetails.ID + "').click();" +
            "}  " +
            "else" +
            "{" +
            "return false;" +
            "}");

            // "else if (Check_For_Grid_Repeated_Rows_For_ImpressionNumber('" + grdJobOutInformation.ID + "'," + pconst_grdJobOutInformation_ColIndex_Delete + ",'false ','" + strRepeatedColumn_Name + "','" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + "') == false)  " +
            //"{" +
            //"Returnval = false;" +
            //"}" +
        }

        protected void Set_Delete_Column_For_Grid(DataSet SQL_MyDataSet_Detail_Information)
        {
            for (int i = 0; i < grdJobOutInformation.Items.Count; i++)
            {
                hdfIsTrueDelete.Value += SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows[i][pconst_grdJobOutInformation_Delete] + ",";
            }
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["JobOutID"] = 0;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["IsGetDetail"] = false;
                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobOut"] = true;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Grid_Value_From_DataSet_JobOut(Convert.ToInt32(ViewState["JobOutID"]), true, false);
                    Set_Operation_Button();
                    Set_Default_Value_In_Controls();
                    Set_DeliveryMode();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobOutInformation, null);
                    txtOrganizationUnitCode.Focus();

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_Remark1].Visible = false;
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    string[] strMessages = new string[(ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count];

                    for (int i = 0; i < (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count; i++)
                    {
                        strMessages[i] = (ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[i]["Description"].ToString();
                    }
                    //--,'" + strMessages[6] + "','" + strMessages[7] + "','" + strMessages[8] + "'



                    //Set_Attribute_On_SaveButton();
                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTStageWiseJobOut);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTStageWiseJobOut , 3024, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }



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
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //objWS_ProductionPlanning = new DentaSoft.WebRef_Ctrl.WS_ProductionPlanning();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varJobOutTransactionNumber = "";
                    int varJobOutID;
                    int varError_Number = 0;
                    int varJobOutReferenceID;



                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            string TestJobOutID = ViewState["JobOutID"].ToString();
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters                                                           
                            varError_Number = objWS_ProductionPlanning.PP_TJobOut_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut,
                            Convert.ToInt32(ViewState["JobOutID"]),
                            Convert.ToInt32(ViewState["ReferenceID"]),
                            txtJobOutNo.Text.Trim(), Convert.ToDateTime(dtpJobOutDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobOutDate.SelectedDate), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), txttrackingno.Text, txtRemarks.Text, objLogin_Information.LoginUserID, (DataSet)ViewState["PP_TJobOut_Detail"]);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Grid_Value_From_DataSet_JobOut(Convert.ToInt32(ViewState["JobOutID"]), false, false);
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
                        //$$$ If Screen is in insert mode then insert record
                        else
                        {

                            //*** Screen wise changes for parameters                             
                            //varError_Number = objWS_ProductionPlanning.PP_TJobOut_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, 
                            //objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 
                            //objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbNumberingType.SelectedValue), 
                            //txtJobOutNo.Text, Convert.ToDateTime(dtpJobOutDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobOutDate.SelectedDate),
                            //txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                            //Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                            //txtCourier.Text.Trim(),txttrackingno.Text, txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], 
                            //(DataSet)ViewState["PP_TJobOut_Detail"], out varJobOutTransactionNumber, out varJobOutID, out varJobOutReferenceID);
                            DataSet ds = new DataSet();
                            varError_Number = objWS_ProductionPlanning.PP_TJobOut_Insert_Bulk(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut,
                            objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbNumberingType.SelectedValue),
                            txtJobOutNo.Text, Convert.ToDateTime(dtpJobOutDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobOutDate.SelectedDate),
                            txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                            Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                            txtCourier.Text.Trim(), txttrackingno.Text, txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"],
                            (DataSet)ViewState["PP_TJobOut_Detail"], out varJobOutTransactionNumber, out varJobOutID, out varJobOutReferenceID, out ds);


                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = "Record Saved Successfully.";
                            }

                            if (ds != null) // && dt.Rows.Count == 1
                            {
                                ViewState["ds"] = ds;
                                btnPrint_Click(null, null);
                            }

                            //if (varError_Number == 0)
                            //{
                            //    ViewState["JobOutTransactionNumber"] = varJobOutTransactionNumber;
                            //    ViewState["JobOutID"] = varJobOutID;
                            //    ViewState["ReferenceID"] = varJobOutReferenceID;
                            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                            //    ViewState["ConfirmationPostBackSave"] = true;
                            //    return;
                            //}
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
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
                    SearchResult = objWS_ProductionPlanning.PP_TJobOut_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobOutNo.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        Convert.ToInt32(hdfCustomercodeId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomercodeId.Value));
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobOut_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(hdfJobOut.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobOut.Value), objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobOutNo.Text, Convert.ToDateTime(dtpJobOutDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobOutDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue),
                        Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), "", txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate), Convert.ToInt32(hdfCustomercodeId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomercodeId.Value));
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TJobOut_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobOut_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;
                    if (Sql_MyDataSet.Tables[0].Rows.Count != 0)
                    {
                        btnPrint.Enabled = true;
                    }
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    txtOrganizationUnitCode.Focus();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if ((hdfOrganizationUnitID.Value != "") && (cmbDeliveryMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                Set_Grid_Value_From_DataSet_JobOut(Convert.ToInt32(ViewState["JobOutID"]), false, true);
                if (ViewState["PP_TJobOut_Detail"].ToString() != "")
                {
                    if (((DataSet)ViewState["PP_TJobOut_Detail"]).Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                    else
                    {
                        ViewState["IsGetDetail"] = true;
                    }
                }
            }
            else
            {
                if (hdfOrganizationUnitID.Value == "")
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                }

            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            DataSet MyDataSet = (ViewState["PP_TJobOut_Detail"] as DataSet);

            if (MyDataSet.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                {
                    int varJobEntryID, varJobEntryreferenceID;
                    varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobOutInformation_JobEntryID]);
                    varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobOutInformation_JobEntryReferenceID]);
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut,
                        varJobEntryID, varJobEntryreferenceID, 0) == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                        return;
                    }

                }
            }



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
                    Sql_MyDataSet = (DataSet)Session["PP_TJobOut_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count;

                    int varDeletedJobOutID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobOut].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["JobOutID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobOut].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_TJobOut_Delete(varDeletedJobOutID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TJobOut_DataSet"] = Sql_MyDataSet;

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
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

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
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobOut_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                dtpEntryDate.SelectedDate = null;
                dtpJobOutDate.SelectedDate = null;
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobOut_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobOut_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TStageWiseJobOut].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                    }
                    txtOrganizationUnitCode.Focus();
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
        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobOutNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                rqfvJobOutNo.Enabled = false;
            }

            //if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    rqfvJobOutNo.Enabled = true;
            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    rqfvJobOutNo.Enabled = false;
            //}            
        }
        protected void cmbNumberingTypeSelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberingTypeDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
            }
        }
        #region Set_IssuingMode

        private void Set_DeliveryMode()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            {
                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeCode].Display = false;
                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployee].Display = false;
                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeID].UniqueName = "DeliveryBoyEmployeeID";

                txtCouriercode.ReadOnly = false;
                rqfvCourierCode.Enabled = true;
                imgbtnCourier.Enabled = true;
                lblCourier.Font.Bold = true;
                lbltrackingno.Font.Bold = true;

                lblDeliveryBoyEMP.Font.Bold = false;
                imgbtnDeliveryBoyEMP.Enabled = false;
                lblMobileNo.Font.Bold = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                txtMobileNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                txtMobileNo.Text = "";
                hdfDeliveryBoyEMPID.Value = "0";

                txttrackingno.ReadOnly = false;
                rqfvTrackingno.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
            {
                lblCourier.Font.Bold = false;
                lbltrackingno.Font.Bold = false;

                lblDeliveryBoyEMP.Font.Bold = true;
                imgbtnDeliveryBoyEMP.Enabled = true;
                //lblMobileNo.Font.Bold = true;
                //txtMobileNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = false;

                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeCode].Display = true;
                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployee].Display = true;
                grdJobOutInformation.Columns[pconst_grdJobOutInformation_ColIndex_DeliveryBoyEmployeeID].UniqueName = "DeliveryBoyEmployeeID#";
                hdfCourierID.Value = "";
                txtCouriercode.Text = "";
                txtCourier.Text = "";
                txtCouriercode.ReadOnly = true;

                imgbtnCourier.Enabled = false;

                txttrackingno.Text = "";
                txttrackingno.ReadOnly = true;
                rqfvCourierCode.Enabled = false;
                rqfvTrackingno.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                lblCourier.Font.Bold = false;
                lbltrackingno.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }
        }

        #endregion

        protected void cmbDeliveryModeSelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (((cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
               || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdJobOutInformation.Items.Count != 0) || (grdJobOutInformation.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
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
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            //if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            //{
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                            {
                                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                                {
                                    if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                    {
                                        BL_Common.Grid_Common_Function.Clear_Grid(grdJobOutInformation);
                                        if ((ViewState["PP_TJobOut_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows.Count > 0)
                                        {
                                            (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows.Clear();
                                            grdJobOutInformation.Rebind();
                                        }
                                        ViewState["ConfirmationPostBack_OrganizationUnit"] = false;

                                        ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                                        ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                                        ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;
                                    }
                                    else
                                    {
                                        hdfOrganizationUnitID.Value = (string)ViewState["OrganizationUnitID_Old"];
                                        txtOrganizationUnitCode.Text = (string)ViewState["OrganizationUnitCode_Old"];
                                        txtOrganizationUnit.Text = (string)ViewState["OrganizationUnit_Old"];
                                    }
                                    if (hdfOrganizationUnitID.Value != "")
                                    {
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                        }
                                        else
                                        {
                                            txtNumberingTypeDescription.Text = "";
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        }
                                        Set_Numbering_System_ViewState();
                                    }
                                    else
                                    {
                                        cmbNumberingType.Items.Clear();
                                        txtNumberingTypeDescription.Text = "";
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }

                                if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CollectingMode"]) == true)
                                {
                                    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                    {
                                        (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Rows.Clear();
                                        BL_Common.Grid_Common_Function.Clear_Grid(grdJobOutInformation);
                                        grdJobOutInformation.Rebind();
                                    }
                                    else
                                    {
                                        cmbDeliveryMode.SelectedValue = ViewState["cmbDeliveryMode_Old"].ToString();
                                    }
                                    Set_DeliveryMode();
                                    ViewState["ConfirmationPostBack_CollectingMode"] = false;
                                }
                                if (Convert.ToBoolean(ViewState["ConfirmationPostBackSave"]) == true)
                                {
                                    if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobOutTransactionNumber"];
                                        btnPrint_Click(sender, e);
                                        Clear_Page_Control(true);
                                    }
                                    else
                                    {
                                        Clear_Page_Control(true);
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobOutTransactionNumber"];
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                                    }
                                    ViewState["ConfirmationPostBackSave"] = false;
                                    hdfSoftwareSubComponentID.Value = "";
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnPrint.ID.ToString(), false);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut);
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
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                                                    }
                                                }
                                            }
                                            break;



                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:

                                            if (varSearchComponent[2].ToString() == txtCustomercode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomercodeId);
                                                varControlArrayList.Add(txtCustomercode);
                                                varControlArrayList.Add(txtCustomercodeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            }

                                            break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobOutInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_JobEntryNo)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_CustomerCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox);


                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                            ViewState["RefDocID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["RefDocReferenceID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                            Session["grdJoboutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";

                                                            if (((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
                                                            {
                                                                if (((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text == "")
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox));
                                                                }
                                                                else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Remark].Controls[0] as TextBox));
                                                                }
                                                            }

                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        Session["grdJoboutInformation_Row"] = null;
                                                    }

                                                }
                                                if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfImpressionNo);
                                                    varControlArrayList.Add(hdfJobEntryReferenceID);
                                                    varControlArrayList.Add(txtImpressionNo);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    if (txtImpressionNo.Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromduedate);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobOutInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_JobEntryNo)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_CustomerCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);                                        
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            ViewState["RefDocID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["RefDocReferenceID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                            Session["grdJoboutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdJoboutInformation_Row"] = null;
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == txtJobOutNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfJobOut);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(txtJobOutNo);
                                                    varControlArrayList.Add(dtpJobOutDate);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    ViewState["Search_From_TextChange"] = true;
                                                    if (txtJobOutNo.Text != "")
                                                    {
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobOutNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobOutInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_ProductCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            Session["grdJoboutInformation_Row"] = null;
                                                        }
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_Product)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            Session["grdJoboutInformation_Row"] = null;
                                                        }
                                                        Session["grdJoboutInformation_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCouriercode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCourierID);
                                                    varControlArrayList.Add(txtCouriercode);
                                                    varControlArrayList.Add(txtCourier);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (txtCouriercode.Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttrackingno);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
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

                                                    if (grdJobOutInformation.MasterTableView.Items.Count > 0)
                                                    {
                                                        if ((string)ViewState["OrganizationUnitID_Old"] != hdfOrganizationUnitID.Value)
                                                        {
                                                            BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                            ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                                                        ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                                                        ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;
                                                        if (hdfOrganizationUnitID.Value != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
                                                }

                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobOutInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobOutInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_JobEntryNo)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_CustomerID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_CustomerCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox);
                                                            //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);                                        
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                            ViewState["RefDocID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["RefDocReferenceID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text;
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                            Session["grdJobOutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdJobOutInformation_Row"] = null;
                                                    }
                                                }
                                                if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfImpressionNo);
                                                    varControlArrayList.Add(hdfJobEntryReferenceID);
                                                    varControlArrayList.Add(txtImpressionNo);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                    if (txtImpressionNo.Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromduedate);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut:
                                            //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                            {
                                                if (varSearchComponent[2].ToString() == txtJobOutNo.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfJobOut);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(txtJobOutNo);
                                                    varControlArrayList.Add(dtpJobOutDate);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    ViewState["Search_From_TextChange"] = true;
                                                    if (txtJobOutNo.Text != "")
                                                    {
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobOutNo);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdJobOutInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_ProductCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                            Session["grdJoboutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_JobDesignCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                            Session["grdJobOutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        if (varSearchComponent[2].ToString() == pconst_grdJobOutInformation_Product)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                            Session["grdJoboutInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdJoboutInformation_Row"] = null;
                                                    }
                                                }

                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCustomerarea.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfcustomerareaid);
                                                    varControlArrayList.Add(txtCustomerarea);
                                                    varControlArrayList.Add(txtCustomerareaDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (txtCustomerarea.Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerarea);
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                            {
                                                if (varSearchComponent[2].ToString() == txtCustomercode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCustomercodeId);
                                                    varControlArrayList.Add(txtCustomercode);
                                                    varControlArrayList.Add(txtCustomercodeDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    if (txtCustomercode.Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerarea);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                                    }
                                                }
                                            }
                                            break;
                                    }
                                }
                                //Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                            }
                            break;
                    }
                }
                // }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobOutNo);
            }
        }


        protected void grdJobOutInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobOutInformation.DataSource = (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobOutDetail];
            }
        }

        protected void grdJobOutInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_JobOut"] == true)
            {
                for (int i = 0; i < grdJobOutInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobOutInformation, (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobOutDetail], pconst_grdJobOutInformation_Edit, pconst_grdJobOutInformation_Delete, i);
                }
                //Set_Attribute_On_SaveButton();
                ViewState["SetReadOnlyColumn_JobOut"] = false;
            }
        }
        protected void grdJobOutInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobOutInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobOutInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdJobOutInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToBoolean(ViewState["IsGetDetail"]) == true && grdJobOutInformation.Items.Count > 0)
                {
                    (item[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobOutInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobOutInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobOutInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobOutInformation_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdJobOutInformation_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }
        protected void grdJobOutInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["ItemCommon"] = e;
                Session["grdJoboutInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                    //((e.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobOutInformation_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobOutInformation.ID);

                }
            }
        }

        protected void grdJobOutInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                ViewState["PP_TJobOut_Detail"] = null;
                ViewState["PP_TJobOut_Detail"] = (ViewState["PP_TJobOut_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_JobOut"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    //user can not update if job status as 'IN'.
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    if (objWS_ProductionPlanning.PP_TJobOut_Check_Job_In(Convert.ToInt32(grdJobOutInformation.Items[e.Item.ItemIndex][pconst_grdJobOutInformation_JobOutID].Text), Convert.ToInt32(grdJobOutInformation.Items[e.Item.ItemIndex][pconst_grdJobOutInformation_JobOutDetailID].Text), Convert.ToInt32(grdJobOutInformation.Items[e.Item.ItemIndex][pconst_grdJobOutInformation_ReferenceID].Text)) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        e.Canceled = true;
                    }
                    else if (Convert.ToBoolean(ViewState["IsGetDetail"]) == false)
                    {
                        ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        e.Canceled = true;
                    }

                    ViewState["RefDocReferenceID"] = grdJobOutInformation.Items[e.Item.ItemIndex][pconst_grdJobOutInformation_JobEntryReferenceID].Text;
                    ViewState["RefDocID"] = grdJobOutInformation.Items[e.Item.ItemIndex][pconst_grdJobOutInformation_JobEntryID].Text;

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_JobOut"] = true;
                        grdJobOutInformation.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobOut_Detail"];
                    objWS_ProductionPlanning.Dispose();
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtOrganizationUnitCode.Text == "")
                    {
                        ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    else if (cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    }
                    else if (Convert.ToBoolean(ViewState["IsGetDetail"]) == true && grdJobOutInformation.Items.Count > 0)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    }
                    else
                    {
                        if ((grdJobOutInformation.EditItems.Count != 0) || (grdJobOutInformation.MasterTableView.IsItemInserted == true))
                        {
                            e.Canceled = true;
                        }
                    }
                }
            }

        }


        protected void txtCouriercode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (hdfOrganizationUnitID.Value != "")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCouriercode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCouriercode.ID, out My_DataRow);
                    hdfCourierID.Value = My_DataRow["ID"].ToString();
                    txtCouriercode.Text = My_DataRow["Code"].ToString();
                    txtCourier.Text = My_DataRow["Description"].ToString();

                    if (My_DataRow["Description"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttrackingno);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                hdfCourierID.Value = "";
                txtCouriercode.Text = "";
                txtCourier.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
            }
        }


        protected void txtCustomerarea_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerarea.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerarea.ID, out My_DataRow);
            hdfcustomerareaid.Value = My_DataRow["ID"].ToString();
            txtCustomerarea.Text = My_DataRow["Code"].ToString();
            txtCustomerareaDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerarea);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomercode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercode.ID, out My_DataRow);
            hdfCustomercodeId.Value = My_DataRow["ID"].ToString();
            txtCustomercode.Text = My_DataRow["Code"].ToString();
            txtCustomercodeDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }

        }
        protected void txtJobOutNoTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, txtJobOutNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobOutNo.ID, out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, txtJobOutNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobOutNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobOutNo.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, "", "");
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobOutNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobOutNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobOutNo.Text.Trim(), txttrackingno.Text.Trim(), 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfJobOut.Value = My_DataRow["ID"].ToString();
                txtJobOutNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobOutDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtJobOutNo.Text != "")
                {
                    if (dtpJobOutDate.SelectedDate != null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobOutDate);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobOutNo);
                }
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
                if (txtCouriercode.Text == "")
                {
                    ajxmngr.Alert("Please Provide Courier");
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
                    return;
                }

                if (txttrackingno.Text == "")
                {
                    ajxmngr.Alert("Please Provide Tracking No");
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txttrackingno);
                    return;
                }
            }

            DataRow[] drExisting = (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and delete = false");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Provided Impression no. already exists.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            


            if (hdfOrganizationUnitID.Value != "")
            {
                //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

                //Start...Changed by srinivas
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
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut,
                    Convert.ToByte(objLogin_Information.OrganizationLanguageID),
                    Convert.ToByte(objLogin_Information.LoginLanguageID),
                   Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt16(objLogin_Information.LoginUserID),
                    Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, 0, 0, 0, 0, Convert.ToString(txtImpressionNo.Text.Trim()), "", 0, false, true);

                //End...Changed by srinivas


                //if (My_DataRow[5].ToString() != "")//Commented by Sriniva
                if (objDS != null && objDS.Tables[0].Rows.Count != 0)//Srinivas
                {

                    string Message = "";
                    Message = new BL_Common.Form_Common_Method().fn_Check_PP_TJobInquiry_CaseHold(
                        Convert.ToInt32(objDS.Tables[0].Rows[0]["JobEntryID"]),
                         Convert.ToInt32(objDS.Tables[0].Rows[0]["JobEntryReferenceID"]));
                    if(Message=="")
                    {

                        if ((ViewState["PP_TJobOut_Detail"] as DataSet) == null || (ViewState["PP_TJobOut_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ds.Tables.Add(tbl);

                            tbl.Columns.Add("Edit");
                            tbl.Columns.Add("Delete");
                            tbl.Columns.Add("JobOutDetailID");
                            tbl.Columns.Add("ReferenceID");
                            tbl.Columns.Add("JobOutID");

                            tbl.Columns.Add("JobEntryID");
                            tbl.Columns.Add("JobEntryReferenceID");
                            tbl.Columns.Add("JobEntryNo");
                            tbl.Columns.Add("CustomerCode");
                            tbl.Columns.Add("Customer");
                            tbl.Columns.Add("CustomerID");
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
                        ds = (ViewState["PP_TJobOut_Detail"] as DataSet);

                        // For loop condition added and replaced 'My_DataRow' object to 'objDS' dataset.  by Srinivas
                        for (int i = 0; i < objDS.Tables[0].Rows.Count; i++)
                        {
                            DataRow dr = ds.Tables[0].NewRow();

                            dr["Edit"] = "false";
                            dr["Delete"] = "false";
                            dr["JobOutDetailID"] = 0;
                            dr["ReferenceID"] = 0;
                            dr["JobOutID"] = 0;

                            dr["JobEntryID"] = objDS.Tables[0].Rows[i]["JobEntryID"].ToString();
                            dr["JobEntryReferenceID"] = objDS.Tables[0].Rows[i]["JobEntryReferenceID"].ToString();
                            dr["JobEntryNo"] = objDS.Tables[0].Rows[i]["JobEntryNo"].ToString();

                            dr["CustomerCode"] = objDS.Tables[0].Rows[i]["CustomerCode"].ToString();
                            dr["Customer"] = objDS.Tables[0].Rows[i]["Customer"].ToString();
                            dr["CustomerID"] = objDS.Tables[0].Rows[i]["CustomerID"].ToString();
                            dr["ProductID"] = objDS.Tables[0].Rows[i]["ProductID"].ToString();
                            dr["ProductCode"] = objDS.Tables[0].Rows[i]["ProductCode"].ToString();
                            dr["Product"] = objDS.Tables[0].Rows[i]["Product"].ToString();
                            dr["JobDesignID"] = objDS.Tables[0].Rows[i]["JobDesignID"].ToString();
                            dr["JobDesignCode"] = objDS.Tables[0].Rows[i]["JobDesignCode"].ToString();
                            dr["JobDesign"] = objDS.Tables[0].Rows[i]["JobDesign"].ToString();
                            dr["DeliveryBoyEmployeeID"] = Convert.ToInt32(hdfDeliveryBoyEMPID.Value);
                            dr["DeliveryBoyEmployeeCode"] = txtDeliveryBoyEMPCode.Text;
                            dr["DeliveryBoyEmployee"] = txtDeliveryBoyEMP.Text;

                            if (dr[pconst_grdJobOutInformation_JobEntryID].ToString() == "")
                            {
                                dr["CustomerCode"] = "";
                                dr["Customer"] = "";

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
                        ViewState["PP_TJobOut_Detail"] = ds;
                        ViewState["PP_TJobOut_Detail_Original"] = ds.Copy();

                        grdJobOutInformation.DataSource = ds;
                        grdJobOutInformation.DataBind();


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
                ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        protected void txtOrganizationUnitCodeTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (grdJobOutInformation.MasterTableView.Items.Count > 0)
            {
                if ((string)ViewState["OrganizationUnitID_Old"] != hdfOrganizationUnitID.Value)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                }
            }
            else
            {
                ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;

                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            DataSet My_DataSet = new DataSet();
                            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, "", false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), cmbNumberingType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue), 0);
                            txtNumberingTypeDescription.Text = My_DataRow["Description"].ToString();
                            Set_Numbering_System_ViewState();
                            txtNumberingTypeDescription.Focus();
                        }
                        else
                        {
                            cmbNumberingType.Items.Clear();
                            txtNumberingTypeDescription.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                        }
                    }
                    else
                    {
                        cmbNumberingType.Items.Clear();
                        txtNumberingTypeDescription.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobOutInformation_DeliveryBoyEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_Remark].Controls[0] as TextBox));
            }

        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobOutInformation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", 0, false, true);
                (varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

                (varGridEditableItem[pconst_grdJobOutInformation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["CustomerCode"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox).Text = My_DataRow["Customer"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["CustomerID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                if ((varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdJobOutInformation_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).Text = "";
                }

                if ((varGridEditableItem[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
                {

                    if ((varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox));
                    }
                    else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_Remark].Controls[0] as TextBox));
                    }
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox));
                }

                ViewState["RefDocID"] = (varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text;
                ViewState["RefDocReferenceID"] = (varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text;
                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (ViewState["RefDocReferenceID"].ToString() != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobOutInformation_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, (byte)objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), "", (sender as TextBox).Text, 0, false, true);
                (varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobOutInformation_Product].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox).Focus();
                ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }
        protected void txtJobDesign_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobInInformation_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobInInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobInInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobInInformation_ProductID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.ToString());
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobOutInformation_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobOutInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobOutInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobOutInformation_ProductID].Controls[0] as RadNumericTextBox).Text), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign), "", (sender as TextBox).Text, 0, false, true);
            (varGridEditableItem[pconst_grdJobOutInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
            (varGridEditableItem[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
            (varGridEditableItem[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJobOutInformation_JobEntryNo)
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdJobOutInformation_DeliveryBoyEmployeeID)
                {
                    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                }

                //if (varColumnUniqueName == pconst_grdJobOutInformation_ProductID)
                //{
                //    ajxmngr.Alert((ViewState["PP_TStageWiseJobOut_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //}             
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobOut_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdJobOutInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdJobOutInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows[e.Item.ItemIndex];
                        }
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
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdJobOutInformation.ID)
                                {
                                    DataSet_Row[pconst_grdJobOutInformation_Delete] = false;
                                    DataSet_Row[pconst_grdJobOutInformation_JobOutDetailID] = 0;
                                    DataSet_Row[pconst_grdJobOutInformation_JobOutID] = Convert.ToInt32(ViewState["JobOutID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows.Add(DataSet_Row);
                                }

                                ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJobOutInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdJobOutInformation.ID)
                                {
                                    DataSet_Row[pconst_grdJobOutInformation_Edit] = true;
                                }
                                ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobOutInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobOut_Detail"];
                    if (e.Item.OwnerGridID == grdJobOutInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows[e.Item.ItemIndex][pconst_grdJobOutInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows[e.Item.ItemIndex][pconst_grdJobOutInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobOutDetail].Rows[e.Item.ItemIndex][pconst_grdJobOutInformation_Delete].ToString()));
                    }
                    hdfIsTrueDelete.Value = "";
                    Set_Delete_Column_For_Grid(SQL_MyDataSet_Detail_Information);
                    ViewState["PP_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCodeTextChanged(sender, e);
        }
        protected void imgbtnJoboutno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobOutNoTextChanged(sender, e);
        }
        protected void imgbtnImpression_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }
        protected void imgbtnCustomercode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerarea_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerarea_TextChanged(sender, e);
        }
        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCouriercode_TextChanged(sender, e);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }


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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobEntryNo].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_Product].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_DeliveryBoyEmployee].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJoboutInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobOutInformation_JobDesign].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                ReportDocument myReportDocument = new ReportDocument();

                //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_JobOut_Challan.rpt"));
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Job_Out_Bulk_New.rpt"));

                if (objWS_ProductionPlanning.Show_RPT_PP_JobOut_Challan(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["JobOutID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobOutID"]), objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(ViewState["ReferenceID"]),
                    ViewState["ds"] == null ? "" : Convert.ToString((ViewState["ds"] as DataSet).DataSetName),
                    ViewState["ds"] == null ? "" : Convert.ToString((ViewState["ds"] as DataSet).Tables[0].TableName),
                    false, 0, 0, (ViewState["ds"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                objWS_ProductionPlanning.Dispose();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
    }
}


