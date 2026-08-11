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
using System.Collections;
using System.IO;
using System.Data.OleDb;


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobIssueForProcessing : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobIssueForProcessing = 0;
        const byte pconstDataSet_Table_PP_TJobIssueForProcessingDetail = 0;
        const string pconst_IssuingMode_Courier = "1";
        const string pconst_IssuingMode_DeliveryBoy = "2";
        const string pconst_Upload_Folder_Path = "../Upload";

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdJobIssueForProcessing_Edit = "Edit";
        const string pconst_grdJobIssueForProcessing_Delete = "Delete";
        const string pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID = "JobIssueForProcessingDetailID";
        const string pconst_grdJobIssueForProcessing_ReferenceID = "ReferenceID";
        const string pconst_grdJobIssueForProcessing_JobIssueForProcessingID = "JobIssueForProcessingID";
        const string pconst_grdJobIssueForProcessing_FileName = "FileName#";
        const string pconst_grdJobIssueForProcessing_FileName_Not_Compulsory = "FileName";
        const string pconst_grdJobIssueForProcessing_FileNameWithExtension = "FileNameWithExtension";
        const string pconst_grdJobIssueForProcessing_CollectCourierID = "CollectCourierID";
        const string pconst_grdJobIssueForProcessing_CollectCourierCode = "CollectCourierCode@";
        const string pconst_grdJobIssueForProcessing_CollectCourier = "CollectCourier";
        const string pconst_grdJobIssueForProcessing_CollectTrackingNo = "CollectTrackingNo";
        const string pconst_grdJobIssueForProcessing_Upload = "Upload";
        const string pconst_grdJobIssueForProcessing_View = "View";
        const string pconst_grdJobIssueForProcessing_Received = "Received";
        const string pconst_grdJobIssueForProcessing_ImageFile = "ImageFile";
        const string pconst_grdJobIssueForProcessing_Remark = "Remark";
        const string pconst_grdJobIssueForProcessing_Remark1 = "Remark1";
        const string pconst_grdJobIssueForProcessing_Createdby = "Createdby";
        const string pconst_grdJobIssueForProcessing_CreationDate = "CreationDate";
        const string pconst_grdJobIssueForProcessing_ModifyBy = "ModifyBy";
        const string pconst_grdJobIssueForProcessing_ModificationDate = "ModificationDate";

        const int pconst_grdJobIssueForProcessing_ColIndex_Edit = 0;
        const int pconst_grdJobIssueForProcessing_ColIndex_Delete = 1;
        const int pconst_grdJobIssueForProcessing_ColIndex_JobIssueForProcessingDetailID = 2;
        const int pconst_grdJobIssueForProcessing_ColIndex_ReferenceID = 3;
        const int pconst_grdJobIssueForProcessing_ColIndex_JobIssueForProcessingID = 4;
        const int pconst_grdJobIssueForProcessing_ColIndex_FileName = 5;
        const int pconst_grdJobIssueForProcessing_ColIndex_FileNameWithExtension = 6;

        const int pconst_grdJobIssueForProcessing_ColIndex_CollectCourierID = 7;
        const int pconst_grdJobIssueForProcessing_ColIndex_CollectCourierCode = 8;
        const int pconst_grdJobIssueForProcessing_ColIndex_CollectCourier = 9;
        const int pconst_grdJobIssueForProcessing_ColIndex_CollectTrackingNo = 10;

        const int pconst_grdJobIssueForProcessing_ColIndex_ImageFile = 11;
        const int pconst_grdJobIssueForProcessing_ColIndex_Upload = 12;
        const int pconst_grdJobIssueForProcessing_ColIndex_View = 13;
        const int pconst_grdJobIssueForProcessing_ColIndex_Received = 14;
        const int pconst_grdJobIssueForProcessing_ColIndex_Remark = 15;
        const int pconst_grdJobIssueForProcessing_ColIndex_Remark1 = 16;
        const int pconst_grdJobIssueForProcessing_ColIndex_Createdby = 17;
        const int pconst_grdJobIssueForProcessing_ColIndex_CreationDate = 18;
        const int pconst_grdJobIssueForProcessing_ColIndex_ModifyBy = 19;
        const int pconst_grdJobIssueForProcessing_ColIndex_ModificationDate = 20;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDispatchno.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvJobDate.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvIssuingMode.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCourierCode.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvTrackiongNo.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvDeliveryBoyCode.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvReceivingGroupSupp.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //rqfvCmbFolderSelection.ErrorMessage = (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet) == null ? null : (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        #region Delete_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Delete_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet);
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobIssueForProcessing_Received]) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region If_Accepted_Restrict_From_Update and Delete

        private void If_Accepted_Restrict_From_UpdateDelete()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.FinancialYearClose == true)
            {
                btnSave.Enabled = false;
                btnDelete.Enabled = false;
            }
            else
            {
                btnSave.Enabled = Convert.ToBoolean((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                btnDelete.Enabled = Convert.ToBoolean((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Delete]["Hasprivilege"]);
            }
            if (Convert.ToBoolean((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Received"]))
            {
                btnSave.Enabled = false;
                btnDelete.Enabled = false;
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
                ViewState["JobIssueForProcessingID"] = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["JobIssueForProcessingID"].ToString();
                ViewState["ModuleReferenceID"] = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                cmbNumberingType.SelectedValue = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                hdfDispatchnoID.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["JobIssueForProcessingID"].ToString();
                txtDispatchno.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                txtReferenceEntryNo.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                if (Convert.ToDateTime((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Transactiondate"]) == objLogin_Information.NullDate)
                {
                    dtpJobDate.SelectedDate = null;
                }
                else
                {
                    dtpJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                }
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                hdfReceivingGroupSupp.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtReceivingGroupSuppCode.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtReceivingGroupSupp.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                cmbIssuingMode.SelectedValue = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"].ToString();
                Set_IssuingMode();
                hdfCourierID.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtCouriercode.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtCourier.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                hdfDeliveryBoyID.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeID"].ToString();
                txtDeliveryboycode.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeCode"].ToString();
                txtDeliveryBoy.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployee"].ToString();

                txtTrackingno.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OutGogingTrackingNo"].ToString();

                hdfReceivingouID.Value = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString();
                txtReceivingoucode.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"].ToString();
                txtReceivingou.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"].ToString();
                txtReceivedBy.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedBy"].ToString();
                if ((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedDate"] == DBNull.Value)
                {
                    dtpReceivedDate.SelectedDate = null;
                }
                else
                {
                    dtpReceivedDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedDate"]);
                }

                lblCreatedBy.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count.ToString();

                // to clear the session of image as it may have some previous values if not handled, leads to unintended image insertion...
                Session["ScanImage"] = null;
                Session["ImageName"] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobIssueForProcessingID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDispatchno);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobIssueForProcessing(int varJobProcessingID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (varJobProcessingID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobIssueForProcessing);
                    Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TJobIssueForProcessing_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJobProcessingID == 0 && varFromPageLoad == false)
                {
                    (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows.Clear();
                    Session["PP_TJobIssueForProcessing_Detail_Original"] = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (short)objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["JobIssueForProcessingID"]));
                    Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobIssueForProcessing_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varJobProcessingID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJobIssueForProcessing);
                if (Search_Detail_Information_JobIssueForProcessing(varJobProcessingID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobIssueForProcessing.DataSource = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                    grdJobIssueForProcessing.VirtualItemCount = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows.Count;
                    grdJobIssueForProcessing.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet);
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //Status Concept is not Applicable
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(false, Convert.ToByte(ViewState["StatusID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save_And_Authorize ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PM_ACC_TSupplierDirectInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //$$$new OU Validation
                //1st check finYear & then OU & then Numbering System

                #region transaction date validation //Commented
                ////<<<<<  transaction date related validations...............

                //if (dtpJobDate.SelectedDate < objLogin_Information.LoginFinYearStartingDate || dtpJobDate.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (dtpJobDate.SelectedDate > objLogin_Information.ServerDate)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                ////new OU Validation
                //if (dtpJobDate.SelectedDate < Convert.ToDateTime(hdfOUCalendarStartingDate.Value))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (cmbNumberingType.SelectedValue != (BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual).ToString())
                //{
                //    if (dtpJobDate.SelectedDate < Convert.ToDateTime( (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text==""?BL_Common.Common.Const_Zero_Value_In_String_DataType: (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text))
                //    {
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    if (
                //        (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text != "" && 
                //        (dtpJobDate.SelectedDate > ((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text)))
                //        )
                //    {
                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                //>>>>>>>>-----------------------------

                //new OU Validation
                #endregion

                if ((grdJobIssueForProcessing.EditItems.Count != 0) || (grdJobIssueForProcessing.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobIssueForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail], pconst_grdJobIssueForProcessing_FileName, pconst_grdJobIssueForProcessing_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobIssueForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobIssueForProcessing, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail], pconst_grdJobIssueForProcessing_ColIndex_JobIssueForProcessingID, pconst_grdJobIssueForProcessing_ColIndex_Delete, false, pconst_grdJobIssueForProcessing_ColIndex_FileName) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobIssueForProcessing);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // image is compulsory ??


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows[0][pconst_grdJobIssueForProcessing_ImageFile] == DBNull.Value)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobIssueForProcessing, i, pconst_grdJobIssueForProcessing_View);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtDispatchno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfReceivingGroupSupp.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingGroupSupp.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtReceivingGroupSuppCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Supplier"] = txtReceivingGroupSupp.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"] = Convert.ToInt32(cmbIssuingMode.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["IssuingReceivingMode"] = cmbIssuingMode.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeID"] = Convert.ToInt32(hdfDeliveryBoyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeCode"] = txtDeliveryboycode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployee"] = txtDeliveryBoy.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtCouriercode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Courier"] = txtCourier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OutGogingTrackingNo"] = txtTrackingno.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Received"] = chkReceived.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"] = Convert.ToInt32(hdfReceivingouID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingouID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"] = txtReceivingoucode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"] = txtReceivingou.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedBy"] = txtReceivedBy.Text.Trim();
                if (dtpReceivedDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReceivedDate"] = dtpReceivedDate.SelectedDate;
                }

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobIssueForProcessing_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            { 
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

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_Value_In_Controls();
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Enabled = true;
                    txtNumberingTypeDescription.Text = "";
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                hdfDispatchnoID.Value = "";
                txtDispatchno.Text = "";
                txtReferenceEntryNo.Text = "";

                hdfOUCalendarStartingDate.Value = "";
                hdfReceivingGroupSupp.Value = "";
                txtReceivingGroupSuppCode.Text = "";
                txtReceivingGroupSupp.Text = "";
                cmbIssuingMode.SelectedValue = "";

                hdfCourierID.Value = "";
                txtCouriercode.Text = "";
                txtCourier.Text = "";
                txtCouriercode.ReadOnly = true;
                lblCourier.Font.Bold = false;
                imgbtnCourier.Enabled = false;

                hdfDeliveryBoyID.Value = "";
                txtDeliveryboycode.Text = "";
                txtDeliveryBoy.Text = "";
                txtDeliveryboycode.ReadOnly = true;
                lblDeliveryboy.Font.Bold = false;
                imgbtnDeliveryboy.Enabled = false;
                txtTrackingno.Text = "";

                hdfReceivingouID.Value = "";
                txtReceivingoucode.Text = "";
                txtReceivingou.Text = "";
                txtReceivedBy.Text = "";

                dtpJobDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpReceivedDate.SelectedDate = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                ViewState["JobIssueForProcessingID"] = 0;
                ViewState["ModuleReferenceID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                ViewState["Set_Edit_Delete_Column"] = true;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobIssueForProcessingID"]), false);


                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TJobIssueForProcessing_DataAdapter"] = null;
                Session["PP_TJobIssueForProcessing_DataSet"] = null;

                // to clear the session of image as it may have some previous values if not handled, leads to unintended image insertion...
                Session["ScanImage"] = null;
                Session["ImageName"] = null;

                int varUploadedItemCount = (upAttachment.Items.Count - 1);
                for (int intUploadCount = varUploadedItemCount; (intUploadCount <= varUploadedItemCount && intUploadCount >= 0); intUploadCount--)
                {
                    upAttachment.Items[intUploadCount].Remove();
                }
                DirectoryInfo varDirectoryInfo = new DirectoryInfo(Server.MapPath(pconst_Upload_Folder_Path));
                foreach (FileInfo fi in varDirectoryInfo.GetFiles())
                {
                    fi.Delete();
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbIssuingMode.SelectedValue = Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier);
            lblCourier.Font.Bold = true;
            txtCouriercode.ReadOnly = false;
            imgbtnCourier.Enabled = true;
            lblTrackingno.Font.Bold = true;
            txtTrackingno.ReadOnly = false;
            imgbtnDeliveryboy.Enabled = false;

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIssuingMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDispatchno);
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingGroupSuppCode);
                rqfvDispatchno.Enabled = false;
            }
        }

        #endregion



        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCouriercode, txtCouriercode.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryboycode, txtDeliveryboycode.ID, imgbtnDeliveryboy.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtReceivingGroupSuppCode, txtReceivingGroupSuppCode.ID, imgbtnReceivingGroupSupp.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, txtDispatchno, txtDispatchno.ID, imgbtnDispatchno.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, hlnkHelp);
        }

        #endregion

        #region FOlder_Browser_RelatedCode

        //private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
       // private DirectoryInfo folder;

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
                        string[] varAttribute = directory.Attributes.ToString().Split(',');
                        if (varAttribute[0] == FileAttributes.Directory.ToString())
                        {
                            // check this folder for any possible sub-folders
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
              catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                 

            }
        }

        //private void fillTree()
        //{
        //    DirectoryInfo directory;
        //    string sCurPath = "";

        //    (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Clear();
        //    foreach (char c in driveLetters)
        //    {
        //        sCurPath = c + ":\\";
        //        try
        //        {
        //            // get the directory informaiton for this path.
        //            directory = new DirectoryInfo(sCurPath);

        //            if (directory.Exists == true)
        //            {
        //                RadTreeNode newNode = new RadTreeNode(directory.FullName);

        //                (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Add(newNode);
        //                getSubDirs(newNode);			// scan for any sub folders on this drive.
        //            }
        //        }
        //        catch (Exception doh)
        //        {

        //        }
        //    }
        //}

        //protected void btnLoadPath_Click(object sender, EventArgs e)
        //{
        //    fillTree();
        //}

        //protected void cmbFolderSelection_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    fillTree();
        //}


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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["JobIssueForProcessingID"] = 0;
                    ViewState["ModuleReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["AutomaticNumberingSystem"] = false;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdJobIssueForProcessing.Columns[pconst_grdJobIssueForProcessing_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdJobIssueForProcessing.Columns[pconst_grdJobIssueForProcessing_ColIndex_Remark1].Visible = false;
                    }

                    Fill_Combo();
                    //fillTree();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobIssueForProcessingID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobIssueForProcessing, null);
                    Set_Validator_Error_Message();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();

                    lblTrackingno.Font.Bold = true;
                    txtCouriercode.ReadOnly = false;
                    txtTrackingno.ReadOnly = false;
                    rqfvCourierCode.Enabled = true;
                    rqfvTrackiongNo.Enabled = true;
                    imgbtnCourier.Enabled = true;
                    lblCourier.Font.Bold = true;
                    lblDeliveryboy.Font.Bold = false;

                    hdfDeliveryBoyID.Value = "";
                    txtDeliveryboycode.Text = "";
                    txtDeliveryBoy.Text = "";
                    txtDeliveryboycode.ReadOnly = true;
                    rqfvDeliveryBoyCode.Enabled = false;
                    imgbtnDeliveryboy.Enabled = false;

                    Set_Operation_Button();

                    (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Columns[pconst_grdJobIssueForProcessing_ImageFile].DataType = typeof(byte[]);
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #region Operation Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varJobIssueForProcessingTransactionNumber;
                    int varJobIssueForProcessingID;
                    int varError_Number = 0;
                    int varJobIssueForProcessingReferenceID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            varError_Number = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Update(
                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing,
                            Convert.ToInt32((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["JobIssueForProcessingID"].ToString()),
                            Convert.ToInt32((Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                            txtDispatchno.Text.Trim(),
                            Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate),
                            txtReferenceEntryNo.Text.Trim(),
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                            Convert.ToInt32(hdfReceivingGroupSupp.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingGroupSupp.Value),
                            Convert.ToByte(cmbIssuingMode.SelectedValue),
                            Convert.ToInt32(hdfDeliveryBoyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyID.Value),
                            Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                            txtTrackingno.Text.Trim(),
                            objLogin_Information.LoginUserID,
                            (bool)ViewState["AutomaticNumberingSystem"],
                            (Session["PP_TJobIssueForProcessing_Detail"] as DataSet));

                            if (varError_Number == 0)
                            {
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                        else
                        {
                            varError_Number = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Insert(
                                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing,
                                objLogin_Information.LoginRoleTypeID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                objLogin_Information.LoginReferenceID,
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                txtDispatchno.Text.Trim(),
                                Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate),
                                txtReferenceEntryNo.Text.Trim(),
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                Convert.ToInt32(hdfReceivingGroupSupp.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingGroupSupp.Value),
                                Convert.ToByte(cmbIssuingMode.SelectedValue),
                                Convert.ToInt32(hdfDeliveryBoyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyID.Value),
                                Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                                txtTrackingno.Text.Trim(),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"],
                                out varJobIssueForProcessingTransactionNumber,
                                out varJobIssueForProcessingID,
                                out varJobIssueForProcessingReferenceID,
                                (Session["PP_TJobIssueForProcessing_Detail"] as DataSet));


                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varJobIssueForProcessingTransactionNumber.ToString();
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                    }
                     catch (Exception ex)
                    {
                        ajxmngr.Alert (ex.Message);
                     
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);

                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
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

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtDispatchno.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Search(
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        (short)objLogin_Information.LoginUserID,
                        0,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtDispatchno.Text,
                        Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate),
                        txtReferenceEntryNo.Text,
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                        Convert.ToInt32(hdfReceivingGroupSupp.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingGroupSupp.Value),
                        Convert.ToByte(cmbIssuingMode.SelectedValue),
                        Convert.ToInt32(hdfDeliveryBoyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyID.Value),
                        Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value),
                        txtTrackingno.Text, out Sql_MyDataSet,
                        out SQL_MyDataAdapter,
                        Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate),
                        Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));
                } 

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TJobIssueForProcessing_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobIssueForProcessing_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    If_Accepted_Restrict_From_UpdateDelete();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        protected void btnUploadAll_Click(object sender, EventArgs e)
        {

        }
        //protected void btnGetDetails_Click(object sender, EventArgs e)
        //{
        //    bool varErrorOccured = false;
        //    try
        //    {
        //        if(upAttachment.Items.Count == 0)
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
        //            return;
        //        }
        //        string varFolderName = Server.MapPath(pconst_Upload_Folder_Path);// cmbFolderSelection.SelectedItem.Text;
        //        DirectoryInfo varDirectoryInfo;
        //        if (varFolderName != "")
        //        {
        //            varDirectoryInfo = new DirectoryInfo(varFolderName);
        //            bool varDirectoryExists = varDirectoryInfo.Exists;

        //            if (varDirectoryExists)
        //            {
        //                DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
        //                string varDirectoryFileName;
        //                int varDirectoryFilesCount = varDirectoryInfo.GetFiles().Count();

        //                for (int j = 0; j < varDirectoryFilesCount; j++)
        //                {
        //                    string[] varFullDirectoryFileName = varDirectoryInfo.GetFiles().ElementAt(j).Name.Split('.');

        //                    varDirectoryFileName = varFullDirectoryFileName[varFullDirectoryFileName.Length - 3].ToString() + "." + varFullDirectoryFileName[varFullDirectoryFileName.Length - 2];//varDirectoryInfo.GetFiles().ElementAt(j).Name.Substring(0, varDirectoryInfo.GetFiles().ElementAt(j).Name.LastIndexOf('.'));
        //                    FileInfo varFileInfo = new FileInfo(varDirectoryInfo.GetFiles().ElementAt(j).FullName);

        //                    //if ((varFileInfo.Extension == ".jpg" || varFileInfo.Extension == ".jpeg") && (varFileInfo.Attributes ==FileAttributes.ReadOnly == false))
        //                    //{
        //                    string varFileNameOnly = varFullDirectoryFileName[varFullDirectoryFileName.Length - 3];// varDirectoryFileName.Substring(0, varDirectoryFileName.LastIndexOf('.'));
        //                        byte varFileExistsInDataset = 0;

        //                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //                        {
        //                            if (varFileNameOnly == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobIssueForProcessing_FileName_Not_Compulsory].ToString())
        //                            {
        //                                varFileExistsInDataset++;
        //                                break;
        //                            }
        //                        }

        //                        if (varFileExistsInDataset == 0)
        //                        {
        //                            try
        //                            {

        //                                BinaryReader binReader = new BinaryReader(File.Open(varDirectoryInfo.GetFiles().ElementAt(j).FullName, FileMode.Open));

        //                                int varLength = Convert.ToInt32(varFileInfo.Length);
        //                                byte[] varImageArray = new byte[varLength];
        //                                int varResult = binReader.Read(varImageArray, 0, varLength);

        //                                DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
        //                                dr[pconst_grdJobIssueForProcessing_Edit] = false;
        //                                dr[pconst_grdJobIssueForProcessing_Delete] = false;
        //                                dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID] = 0;
        //                                dr[pconst_grdJobIssueForProcessing_ReferenceID] = ViewState["ModuleReferenceID"];
        //                                dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingID] = ViewState["JobIssueForProcessingID"];
        //                                dr[pconst_grdJobIssueForProcessing_FileName_Not_Compulsory] = varFileNameOnly;
        //                                dr[pconst_grdJobIssueForProcessing_FileNameWithExtension] = varDirectoryFileName;
        //                                dr[pconst_grdJobIssueForProcessing_Received] = false;
        //                                dr[pconst_grdJobIssueForProcessing_ImageFile] = varImageArray as byte[];
        //                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr);
        //                                binReader.Close();
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                ViewState["VarFileNameOnly"] = varFileNameOnly;
        //                                varErrorOccured = true;
        //                                break;
        //                            }
        //                            finally
        //                            {

        //                            }
        //                        }
        //                    //}
        //                }

        //                SQL_MyDataSet_Detail_Information.AcceptChanges();
        //                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
        //                grdJobIssueForProcessing.DataSource = SQL_MyDataSet_Detail_Information;
        //                grdJobIssueForProcessing.Rebind();
        //            }
        //            int varUploadedItemCount = (upAttachment.Items.Count-1);
        //            for (int intUploadCount = varUploadedItemCount; (intUploadCount <= varUploadedItemCount && intUploadCount >= 0) ; intUploadCount--)
        //            {
        //                upAttachment.Items[intUploadCount].Remove();
        //            }
        //            varDirectoryInfo = new DirectoryInfo(varFolderName);
        //            foreach (FileInfo fi in varDirectoryInfo.GetFiles())
        //            {
        //                fi.Delete();
        //            }
        //        }
        //        if (varErrorOccured == true)
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + ViewState["VarFileNameOnly"].ToString());
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

        //protected void UplaodFile()
        //{
        //    bool varErrorOccured = false;
        //    try
        //    {
        //        if (upAttachment.Items.Count == 0)
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
        //            return;
        //        }
        //        string varFolderName = Server.MapPath(pconst_Upload_Folder_Path);// cmbFolderSelection.SelectedItem.Text;
        //        DirectoryInfo varDirectoryInfo;
        //        if (varFolderName != "")
        //        {
        //            varDirectoryInfo = new DirectoryInfo(varFolderName);
        //            bool varDirectoryExists = varDirectoryInfo.Exists;

        //            if (varDirectoryExists)
        //            {
        //                DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
        //                string varDirectoryFileName;
        //                int varDirectoryFilesCount = varDirectoryInfo.GetFiles().Count();

        //                for (int j = 0; j < varDirectoryFilesCount; j++)
        //                {
        //                    string[] varFullDirectoryFileName = varDirectoryInfo.GetFiles().ElementAt(j).Name.Split('.');

        //                    varDirectoryFileName = varFullDirectoryFileName[varFullDirectoryFileName.Length - 3].ToString() + "." + varFullDirectoryFileName[varFullDirectoryFileName.Length - 2];//varDirectoryInfo.GetFiles().ElementAt(j).Name.Substring(0, varDirectoryInfo.GetFiles().ElementAt(j).Name.LastIndexOf('.'));
        //                    FileInfo varFileInfo = new FileInfo(varDirectoryInfo.GetFiles().ElementAt(j).FullName);

        //                    //if ((varFileInfo.Extension == ".jpg" || varFileInfo.Extension == ".jpeg") && (varFileInfo.Attributes ==FileAttributes.ReadOnly == false))
        //                    //{
        //                    string varFileNameOnly = varFullDirectoryFileName[varFullDirectoryFileName.Length - 3];// varDirectoryFileName.Substring(0, varDirectoryFileName.LastIndexOf('.'));
        //                    byte varFileExistsInDataset = 0;

        //                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //                    {
        //                        if (varFileNameOnly == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobIssueForProcessing_FileName_Not_Compulsory].ToString())
        //                        {
        //                            varFileExistsInDataset++;
        //                            break;
        //                        }
        //                    }

        //                    if (varFileExistsInDataset == 0)
        //                    {
        //                        try
        //                        {

        //                            BinaryReader binReader = new BinaryReader(File.Open(varDirectoryInfo.GetFiles().ElementAt(j).FullName, FileMode.Open));

        //                            int varLength = Convert.ToInt32(varFileInfo.Length);
        //                            byte[] varImageArray = new byte[varLength];
        //                            int varResult = binReader.Read(varImageArray, 0, varLength);

        //                            DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
        //                            dr[pconst_grdJobIssueForProcessing_Edit] = false;
        //                            dr[pconst_grdJobIssueForProcessing_Delete] = false;
        //                            dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID] = 0;
        //                            dr[pconst_grdJobIssueForProcessing_ReferenceID] = ViewState["ModuleReferenceID"];
        //                            dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingID] = ViewState["JobIssueForProcessingID"];
        //                            dr[pconst_grdJobIssueForProcessing_FileName_Not_Compulsory] = varFileNameOnly;
        //                            dr[pconst_grdJobIssueForProcessing_FileNameWithExtension] = varDirectoryFileName;
        //                            dr[pconst_grdJobIssueForProcessing_Received] = false;
        //                            dr[pconst_grdJobIssueForProcessing_ImageFile] = varImageArray as byte[];
        //                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr);
        //                            binReader.Close();
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            ViewState["VarFileNameOnly"] = varFileNameOnly;
        //                            varErrorOccured = true;
        //                            break;
        //                        }
        //                        finally
        //                        {

        //                        }
        //                    }
        //                    //}
        //                }

        //                SQL_MyDataSet_Detail_Information.AcceptChanges();
        //                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
        //                grdJobIssueForProcessing.DataSource = SQL_MyDataSet_Detail_Information;
        //                grdJobIssueForProcessing.Rebind();
        //            }
        //            int varUploadedItemCount = (upAttachment.Items.Count - 1);
        //            for (int intUploadCount = varUploadedItemCount; (intUploadCount <= varUploadedItemCount && intUploadCount >= 0); intUploadCount--)
        //            {
        //                upAttachment.Items[intUploadCount].Remove();
        //            }
        //            foreach (FileInfo fi in varDirectoryInfo.GetFiles())
        //            {
        //                fi.Delete();
        //            }
        //        }
        //        if (varErrorOccured == true)
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + ViewState["VarFileNameOnly"].ToString());
        //        }

        //    }
        //    catch (Exception ex)
        //    {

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
                if (Delete_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    DataSet Sql_MyDataSet = new DataSet();

                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["PP_TJobIssueForProcessing_DataSet"];
                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count;
                        int varDeletedJobIssueForProcessingID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["JobIssueForProcessingID"]);
                        int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {

                            varError_Number = objWS_ProductionPlanning.PP_TJobIssueForProcessing_Delete(varDeletedJobIssueForProcessingID, varReferenceID);

                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["PP_TJobIssueForProcessing_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control(false);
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
                                    If_Accepted_Restrict_From_UpdateDelete();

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
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(false);
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobIssueForProcessing_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobIssueForProcessing_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        If_Accepted_Restrict_From_UpdateDelete();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        #region Navigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                If_Accepted_Restrict_From_UpdateDelete();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                If_Accepted_Restrict_From_UpdateDelete();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobIssueForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();
                    If_Accepted_Restrict_From_UpdateDelete();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Grid => IssueJobForProcessing

        protected void grdJobIssueForProcessing_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobIssueForProcessing.DataSource = (DataSet)Session["PP_TJobIssueForProcessing_Detail"]; // as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail];

            }
        }
        protected void grdJobIssueForProcessing_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJobIssueForProcessing.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobIssueForProcessing, (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail], pconst_grdJobIssueForProcessing_Edit, pconst_grdJobIssueForProcessing_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }
        protected void grdJobIssueForProcessing_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobIssueForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobIssueForProcessing, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                Button btnUpload = (Button)item[pconst_grdJobIssueForProcessing_View].FindControl("btnUpload");
                btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing) + ")");
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobIssueForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobIssueForProcessing_FileName].Controls[0] as TextBox), (item[pconst_grdJobIssueForProcessing_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobIssueForProcessing, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobIssueForProcessing_FileName].Controls[0] as TextBox), (item[pconst_grdJobIssueForProcessing_Remark].Controls[0] as TextBox));
                }

            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJobIssueForProcessing_FileName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }
        protected void grdJobIssueForProcessing_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                Button btnView = (Button)item[pconst_grdJobIssueForProcessing_View].FindControl("btnView");
                btnView.Click += new EventHandler(btnView_Click);
                ViewState["grd_RowIndex"] = e.Item.ItemIndex;

                Session["grdJobIssueForProcessing_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_Received].Controls[0] as CheckBox).Enabled = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobIssueForProcessing_CollectCourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobIssueForProcessing.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobIssueForProcessing_CollectCourier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobIssueForProcessing.ID);
                }
            }
        }

        protected void txtCourierCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobIssueForProcessing_CollectCourierCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdJobIssueForProcessing_CollectCourierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdJobIssueForProcessing_CollectCourierID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobIssueForProcessing_CollectTrackingNo].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }

        protected void grdJobIssueForProcessing_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["PP_TJobIssueForProcessing_Detail"] = null;
                Session["PP_TJobIssueForProcessing_Detail"] = (Session["PP_TJobIssueForProcessing_Detail_Original"] as DataSet).Copy();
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdJobIssueForProcessing.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (hdfOrganizationUnitID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                    }
                    else
                    {
                        if ((grdJobIssueForProcessing.EditItems.Count != 0) || (grdJobIssueForProcessing.MasterTableView.IsItemInserted == true))
                        {
                            e.Canceled = true;
                        }
                        else
                        {
                            grdJobIssueForProcessing.Rebind();
                        }
                    }

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    Session["ScanImage"] = null;
                    Session["ImageName"] = null;
                }
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    Session["ScanImage"] = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_ImageFile] as byte[];
                    Session["ImageName"] = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_FileNameWithExtension];

                }
            }
            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
            }

        }

        #endregion

        //protected void btnUpload_Click(object sender, EventArgs e)
        //{            
        //    GridItem item =(GridItem) (sender as Button).NamingContainer;
        //    ScriptManager.RegisterStartupScript(this, GetType(), "E", "Open_ImageDetailWindow(" +item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing) + ")", true);
        //}

        #region Update_Single_Row_In_Dataset

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdJobIssueForProcessing.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdJobIssueForProcessing.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows[e.Item.ItemIndex];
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
                        if (Session["ScanImage"] != null && Session["ImageName"] != null)
                        {
                            DataSet_Row[pconst_grdJobIssueForProcessing_ImageFile] = Session["ScanImage"];
                        }
                        else
                        {
                            ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            e.Canceled = true;
                        }

                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdJobIssueForProcessing.ID)
                                {
                                    if (Session["ImageName"] != null)
                                    {
                                        DataSet_Row[pconst_grdJobIssueForProcessing_FileName_Not_Compulsory] = Session["ImageName"].ToString().Substring(0, Session["ImageName"].ToString().LastIndexOf('.'));
                                        DataSet_Row[pconst_grdJobIssueForProcessing_FileNameWithExtension] = Session["ImageName"].ToString();
                                    }
                                    DataSet_Row[pconst_grdJobIssueForProcessing_Delete] = false;
                                    DataSet_Row[pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID] = 0;
                                    DataSet_Row[pconst_grdJobIssueForProcessing_JobIssueForProcessingID] = Convert.ToInt32(ViewState["JobIssueForProcessingID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows.Add(DataSet_Row);

                                }
                                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJobIssueForProcessing.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdJobIssueForProcessing.ID)
                                {
                                    if (Session["ImageName"] != null)
                                    {
                                        DataSet_Row[pconst_grdJobIssueForProcessing_FileName_Not_Compulsory] = Session["ImageName"].ToString().Substring(0, Session["ImageName"].ToString().LastIndexOf('.'));
                                        DataSet_Row[pconst_grdJobIssueForProcessing_FileNameWithExtension] = Session["ImageName"].ToString();
                                    }

                                    DataSet_Row[pconst_grdJobIssueForProcessing_Edit] = true;
                                }
                                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;

                            }
                            Session["ScanImage"] = null;
                            Session["ImageName"] = null;
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobIssueForProcessing.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_Received]) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_Delete] = false;
                        e.Canceled = true;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobIssueForProcessing_Delete].ToString()));
                        Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion
         
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdJobIssueForProcessing_FileName)
                {
                    ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobIssueForProcessing, varItemIndex, pconst_grdJobIssueForProcessing_FileName);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobIssueForProcessing);
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TJobIssueForProcessing_Detail"] as DataSet;

            int varRowIndex = Convert.ToInt32(ViewState["grd_RowIndex"]);

            if (varRowIndex != -1)
            {
                byte[] ImageArray = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows[varRowIndex][pconst_grdJobIssueForProcessing_ImageFile] as byte[];
                string FileName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobIssueForProcessingDetail].Rows[varRowIndex][pconst_grdJobIssueForProcessing_FileNameWithExtension].ToString();
                Session["ImageArray"] = ImageArray;
                Response.Redirect("../General/pg_General_UDownloadSupport.aspx?image=" + ImageArray + "&filename=" + FileName + "");
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
            }
        }

        #region Text Change

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                }
                ViewState["ImageButtonClicked"] = false;

                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                    ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtDispatchno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, txtDispatchno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDispatchno.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtDispatchno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDispatchno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtDispatchno.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfDispatchnoID.Value = My_DataRow["ID"].ToString();
                txtDispatchno.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtDispatchno.Text != "")
                {
                    if (dtpJobDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    }
                    else if (dtpEntryDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingGroupSuppCode);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDispatchno);
                }
            }
        }

        protected void txtCouriercode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCouriercode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCouriercode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtCouriercode.Text = My_DataRow["Code"].ToString();
            txtCourier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
            }
        }

        protected void txtDeliveryboycode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryboycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryboycode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfDeliveryBoyID.Value = My_DataRow["ID"].ToString();
                txtDeliveryboycode.Text = My_DataRow["Code"].ToString();
                txtDeliveryBoy.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, upAttachment);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryboycode);
                }
            }
            catch
            {
                hdfDeliveryBoyID.Value = "";
                txtDeliveryboycode.Text = "";
                txtDeliveryBoy.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryboycode);
            }
        }

        protected void txtReceivingGroupSuppCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch, txtReceivingGroupSuppCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingGroupSuppCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, (hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtReceivingGroupSuppCode.Text.Trim(), true, false);
                ViewState["ImageButtonClicked"] = false;
                hdfReceivingGroupSupp.Value = My_DataRow["ID"].ToString();
                txtReceivingGroupSuppCode.Text = My_DataRow["Code"].ToString();
                txtReceivingGroupSupp.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() != "")
                {
                    if (cmbIssuingMode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIssuingMode);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingGroupSuppCode);
                }
            }
            catch
            {
                hdfReceivingGroupSupp.Value = "";
                txtReceivingGroupSuppCode.Text = "";
                txtReceivingGroupSupp.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingGroupSuppCode);
            }
        }

        #endregion

        #region Set_IssuingMode

        private void Set_IssuingMode()
        {
            if (cmbIssuingMode.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)) //BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                lblTrackingno.Font.Bold = true;
                txtCouriercode.ReadOnly = false;
                txtTrackingno.ReadOnly = false;
                rqfvCourierCode.Enabled = true;
                rqfvTrackiongNo.Enabled = true;
                imgbtnCourier.Enabled = true;
                lblCourier.Font.Bold = true;
                lblDeliveryboy.Font.Bold = false;

                hdfDeliveryBoyID.Value = "";
                txtDeliveryboycode.Text = "";
                txtDeliveryBoy.Text = "";
                txtDeliveryboycode.ReadOnly = true;
                rqfvDeliveryBoyCode.Enabled = false;
                imgbtnDeliveryboy.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
            }
            else if (cmbIssuingMode.SelectedValue == pconst_IssuingMode_DeliveryBoy)
            {
                txtDeliveryboycode.ReadOnly = false;
                rqfvDeliveryBoyCode.Enabled = true;
                imgbtnDeliveryboy.Enabled = true;
                lblCourier.Font.Bold = false;
                lblDeliveryboy.Font.Bold = true;
                lblTrackingno.Font.Bold = false;

                hdfCourierID.Value = "";
                txtCouriercode.Text = "";
                txtCourier.Text = "";
                txtCouriercode.ReadOnly = true;
                rqfvCourierCode.Enabled = false;
                imgbtnCourier.Enabled = false;
                txtTrackingno.Text = "";
                txtTrackingno.ReadOnly = true;
                rqfvTrackiongNo.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryboycode);
            }
            else
            {
                lblCourier.Font.Bold = false;
                lblDeliveryboy.Font.Bold = false;
                lblTrackingno.Font.Bold = false;

                hdfCourierID.Value = "";
                txtCouriercode.Text = "";
                txtCourier.Text = "";
                txtCouriercode.ReadOnly = true;
                rqfvCourierCode.Enabled = false;
                imgbtnCourier.Enabled = false;

                hdfDeliveryBoyID.Value = "";
                txtDeliveryboycode.Text = "";
                txtDeliveryBoy.Text = "";
                txtDeliveryboycode.ReadOnly = true;
                rqfvDeliveryBoyCode.Enabled = false;
                imgbtnCourier.Enabled = false;

                txtTrackingno.Text = "";
                txtTrackingno.ReadOnly = true;
                rqfvTrackiongNo.Enabled = false;
            }
        }

        #endregion

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else
            {
                txtNumberingTypeDescription.Text = "";
            }

        }

        protected void cmbIssuingMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_IssuingMode();
        }

        #region Component Search

        protected void imgbtnUpload_Click(object sender, EventArgs e)
        {
            if (grdJobIssueForProcessing.Items.Count > 0)
            {
                ImageButton imgbtnview = sender as ImageButton;
                GridItem item = (GridItem)imgbtnview.NamingContainer;
                ScriptManager.RegisterStartupScript(this, GetType(), "ViewClick", "Open_ImageDetailWindow(" + item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing) + ")", true);
                //imgbtnview.Attributes.Add("onclick", "Open_ImageDetailWindow(" + item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing) + ")");
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCouriercode_TextChanged(sender, e);
        }

        protected void imgbtnDispatchno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDispatchno_TextChanged(sender, e);
        }

        protected void imgbtnReceivingGroupSupp_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingGroupSuppCode_TextChanged(sender, e);
        }


        protected void imgbtnDeliveryboy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryboycode_TextChanged(sender, e);
        }

        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing);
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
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
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDispatchno.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDispatchnoID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtDispatchno);
                                            varControlArrayList.Add(dtpJobDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtDispatchno.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDispatchno);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobIssueForProcessing.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobIssueForProcessing_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobIssueForProcessing_CollectCourierCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectTrackingNo].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox));
                                                        }

                                                    }

                                                }
                                                Session["grdJobIssueForProcessing_Row"] = null;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCouriercode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCourierID);
                                            varControlArrayList.Add(txtCouriercode);
                                            varControlArrayList.Add(txtCourier);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCourierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingno);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceivingGroupSuppCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingGroupSupp);
                                            varControlArrayList.Add(txtReceivingGroupSuppCode);
                                            varControlArrayList.Add(txtReceivingGroupSupp);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtReceivingGroupSuppCode.Text != "")
                                            {
                                                // Set_IssuingMode(); use for set focus on control 
                                                Set_IssuingMode();
                                                if (cmbIssuingMode.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCouriercode);
                                                }
                                                else if (cmbIssuingMode.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryboycode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIssuingMode);
                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingGroupSuppCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDeliveryboycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDeliveryBoyID);
                                            varControlArrayList.Add(txtDeliveryboycode);
                                            varControlArrayList.Add(txtDeliveryBoy);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfDeliveryBoyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, upAttachment);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryboycode);
                                            }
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

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobIssueForProcessing_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCourierCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourierCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCourierCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobIssueForProcessing_CollectCourier].Controls[0] as TextBox), e);
                    }
                }

            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void upAttachment_UploadCompleted(object sender, CuteWebUI.UploaderEventArgs[] args)
        {
            UplaodFile(args);
        }

        protected void UplaodFile(CuteWebUI.UploaderEventArgs[] args)
        {
            bool varErrorOccured = false;
            try
            {
                if (args.Length == 0)
                {
                    ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    return;
                }
                DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                string varFileName;
                string varFileNameWithoutExtension;
                int varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].FileName;
                    varFileLength = args[j].FileSize;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    byte varFileExistsInDataset = 0;

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (varFileNameWithoutExtension == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobIssueForProcessing_FileName_Not_Compulsory].ToString())
                        {
                            varFileExistsInDataset++;
                            break;
                        }
                    }

                    if (varFileExistsInDataset == 0)
                    {
                        try
                        {
                            string varFilePath = args[j].GetTempFilePath();
                            BinaryReader binReader = new BinaryReader(File.Open(varFilePath, FileMode.Open));

                            byte[] varImageArray = new byte[varFileLength];
                            int varResult = binReader.Read(varImageArray, 0, varFileLength);

                            DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                            dr[pconst_grdJobIssueForProcessing_Edit] = false;
                            dr[pconst_grdJobIssueForProcessing_Delete] = false;
                            dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID] = 0;
                            dr[pconst_grdJobIssueForProcessing_ReferenceID] = ViewState["ModuleReferenceID"];
                            dr[pconst_grdJobIssueForProcessing_JobIssueForProcessingID] = ViewState["JobIssueForProcessingID"];
                            dr[pconst_grdJobIssueForProcessing_FileName_Not_Compulsory] = varFileNameWithoutExtension;
                            dr[pconst_grdJobIssueForProcessing_FileNameWithExtension] = varFileName;
                            dr[pconst_grdJobIssueForProcessing_Received] = false;
                            dr[pconst_grdJobIssueForProcessing_ImageFile] = varImageArray as byte[];
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr);
                            binReader.Close();
                        }
                        catch  
                        {
                            ViewState["VarFileNameOnly"] = varFileNameWithoutExtension;
                            varErrorOccured = true;
                            break;
                        }
                        finally
                        {

                        }
                    }
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
                grdJobIssueForProcessing.DataSource = SQL_MyDataSet_Detail_Information;
                grdJobIssueForProcessing.Rebind();

                if (varErrorOccured == true)
                {
                    ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString() + ViewState["VarFileNameOnly"].ToString());
                }
                else
                {
                    ajxmngr.Alert(args.Length + " " +  (ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                DataTable dt = new DataTable();
                dt = (Session["PP_TJobIssueForProcessing_Detail"] as DataSet).Tables[0].Copy();
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Edit);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Delete);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_JobIssueForProcessingDetailID);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_ReferenceID);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_JobIssueForProcessingID);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_FileName_Not_Compulsory);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_FileNameWithExtension);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_CollectCourierID);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_CollectCourierCode);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_CollectCourier);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_CollectTrackingNo);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Upload);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_View);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Received);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_ImageFile);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Remark);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Remark1);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_Createdby);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_CreationDate);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_ModifyBy);
                dt.Columns.Remove(pconst_grdJobIssueForProcessing_ModificationDate);

                string FileName = "File Name";

                string attachment = "attachment; filename=" + FileName;
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    btnImport.Enabled = true;
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    string strNewPath = Server.MapPath("~/Import/" + strFileName);
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    btnImport.Enabled = false;
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobIssueForProcessing_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                btnImport.Enabled = false;
            }
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable My_Excel_DataTable;
                My_Excel_DataTable = new DataTable();
                //My_Excel_DataTable = objWS_SalesDistribution.SD_MPricelist_Upload_Information(ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString());

                DataSet My_Return_DataSet = new DataSet();
                DataSet My_Excel_DataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter;
                OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString()));

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);
                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_accept_job_for_processing";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());

                SQL_MyDataAdapter.Fill(My_Return_DataSet);

                conn.Close();

                DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                //(Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
                for (int i = 0; i < My_Return_DataSet.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Select("FileName = '" + My_Return_DataSet.Tables[0].Rows[i]["FileName"].ToString() + "'").Length != 0)
                    {
                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("FileName = '" + My_Return_DataSet.Tables[0].Rows[i]["FileName"].ToString() + "'");
                        foreach (DataRow ndr in dr)
                        {
                            ndr["CollectCourierID"] = My_Return_DataSet.Tables[0].Rows[i]["CollectCourierID"].ToString();
                            ndr["CollectCourierCode"] = My_Return_DataSet.Tables[0].Rows[i]["CollectCourierCode"].ToString();
                            ndr["CollectCourier"] = My_Return_DataSet.Tables[0].Rows[i]["CollectCourier"].ToString();
                            ndr["CollectTrackingNo"] = My_Return_DataSet.Tables[0].Rows[i]["CollectTrackingNo"].ToString();
                        }
                        SQL_MyDataSet_Detail_Information.AcceptChanges();
                    }
                }
                Session["PP_TJobIssueForProcessing_Detail"] = SQL_MyDataSet_Detail_Information;
                ViewState["Set_Edit_Delete_Column"] = true;
                grdJobIssueForProcessing.Rebind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //Clear_Page_Control();
            }
        }
    }
}
