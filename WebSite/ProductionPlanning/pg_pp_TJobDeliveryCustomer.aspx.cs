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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobDeliveryCustomer : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobDelivery = 0;
        const byte pconstDataSet_Table_PP_TJobDeliveryDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        const string pconst_grdJobDelivery_Select = "Select";

        const string pconst_grdJobDelivery_Edit = "Edit";
        const string pconst_grdJobDelivery_Delete = "Delete";
        const string pconst_grdJobDelivery_CustomerJobDeliveryID = "CustomerJobDeliveryID";
        const string pconst_grdJobDelivery_ReferenceID = "ReferenceID";
        const string pconst_grdJobDelivery_JobDeliveryID = "JobDeliveryID";
        const string pconst_grdJobDelivery_JobDeliveryDate = "JobDeliveryDate";
        const string pconst_grdJobDelivery_CustomerID = "CustomerID#";
        const string pconst_grdJobDelivery_CustomerCode = "CustomerCode@";
        const string pconst_grdJobDelivery_Customer = "Customer$";
        const string pconst_grdJobDelivery_DeliveryModeID = "DeliveryModeID#";
        const string pconst_grdJobDelivery_DeliveryMode = "DeliveryMode";
        const string pconst_grdJobDelivery_CourierIDcomp = "CourierID#";
        const string pconst_grdJobDelivery_CourierID = "CourierID";
        const string pconst_grdJobDelivery_CourierCode = "CourierCode@";
        const string pconst_grdJobDelivery_Courier = "Courier$";
        const string pconst_grdJobDelivery_OutgoingCourierAWBNocomp = "OutgoingCourierAWBNo#";
        const string pconst_grdJobDelivery_OutgoingCourierAWBNo = "OutgoingCourierAWBNo";
        const string pconst_grdJobDelivery_DeliveryBoyIDComp = "DeliveryBoyID#";
        const string pconst_grdJobDelivery_DeliveryBoyID = "DeliveryBoyID";
        const string pconst_grdJobDelivery_DeliveryBoyCode = "DeliveryBoyCode@";
        const string pconst_grdJobDelivery_DeliveryBoy = "DeliveryBoy$";
        const string pconst_grdJobDelivery_TotalWeight = "TotalWeight";
        const string pconst_grdJobDelivery_Remark = "Remark";
        const string pconst_grdJobDelivery_Remark1 = "Remark1";
        const string pconst_grdJobDelivery_Createdby = "Createdby";
        const string pconst_grdJobDelivery_CreationDate = "CreationDate";
        const string pconst_grdJobDelivery_ModifyBy = "ModifyBy";
        const string pconst_grdJobDelivery_ModificationDate = "ModificationDate";
        const string pconst_grdJobDelivery_SelectImpression = "SelectImpression";

        ////*** Changes required grid column index constants
        const int pconst_grdJobDelivery_ColIndex_Edit = 0;
        const int pconst_grdJobDelivery_ColIndex_Delete = 1;
        const int pconst_grdJobDelivery_ColIndex_CustomerJobDeliveryID = 2;
        const int pconst_grdJobDelivery_ColIndex_ReferenceID = 3;
        const int pconst_grdJobDelivery_ColIndex_JobDeliveryID = 4;
        const int pconst_grdJobDelivery_ColIndex_JobDeliveryDate = 5;
        const int pconst_grdJobDelivery_ColIndex_CustomerID = 6;
        const int pconst_grdJobDelivery_ColIndex_CustomerCode = 7;
        const int pconst_grdJobDelivery_ColIndex_Customer = 8;
        const int pconst_grdJobDelivery_ColIndex_DeliveryModeID = 9;
        const int pconst_grdJobDelivery_ColIndex_DeliveryMode = 10;
        const int pconst_grdJobDelivery_ColIndex_CourierID = 11;
        const int pconst_grdJobDelivery_ColIndex_CourierCode = 12;
        const int pconst_grdJobDelivery_ColIndex_Courier = 13;
        const int pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo = 14;
        const int pconst_grdJobDelivery_ColIndex_DeliveryBoyID = 15;
        const int pconst_grdJobDelivery_ColIndex_DeliveryBoyCode = 16;
        const int pconst_grdJobDelivery_ColIndex_DeliveryBoy = 17;
        const int pconst_grdJobDelivery_ColIndex_TotalWeight = 18;
        const int pconst_grdJobDelivery_ColIndex_Remark = 19;
        const int pconst_grdJobDelivery_ColIndex_Remark1 = 20;
        const int pconst_grdJobDelivery_ColIndex_SelectImpression = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                     
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvJobDeliveryNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvJobDate.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvOutgoingCourierNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvTrackingNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvGrpCustomer.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvGrpCustomerGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvTotalweight.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvDeliverytype.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                // rqfvDeliveryMode.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvDeliverytypeGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //    rqfvDeliveryModeGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvOutgoingCourierNo.Enabled = false; 
                // rqfvOrganizationUnitSearch.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobDelivery_DataSet"] as DataSet) == null ? null : (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ViewState["JobDeliveryID"] = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfNumberingTypeID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                cmbNumberingType.Items.Clear();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();
                cmbNumberingType.SelectedValue = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();

                txtNumberingTypeDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;

                cmbDeliverytype.SelectedValue = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryTypeID"].ToString();
                ViewState["cmbDeliverytype_Old"] = cmbDeliverytype.SelectedValue;
                // DeliveryTypeChange();
                //cmbDeliverytype.Enabled = false;
                //txtGroupCustomerCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["GroupCustomerCode"].ToString();
                //txtGroupCustomerDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["GroupCustomer"].ToString();
                //hdfGroupCustomerID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["GroupCustomerID"].ToString();

                //cmbDeliveryMode.SelectedValue = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryModeID"].ToString();
                //ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;

                //cmbDeliveryMode.Enabled = false;

                txtJobDeliveryNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemarks.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                //txtTotalweight.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TotalWeight"].ToString();
                //txtOutgoingcourier.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                //txtOutgoingdescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                //txtOutgoingCourierAWBNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"].ToString();
                //hdfoutgoingcourierid.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                //*** Screen wise changes


                lblCreatedBy.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString();

                ActivateRelatedButtons();
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobDelivery(int varJobDeliveryID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
                if (varFromPageLoad == true && varJobDeliveryID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
                    Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobDelivery_Detail_Original"] = (Session["PP_TJobDelivery_Detail"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Impressions(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, 0, 0, 0);
                    Session["pg_pp_TJobDelivery_Impression_Dataset"] = SQL_MyDataSet_Detail_Information;

                }
                else if (varFromPageLoad == false && varJobDeliveryID == 0)
                {
                    (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TJobDelivery_Detail_Original"] = (Session["PP_TJobDelivery_Detail"] as DataSet).Copy();
                }
                else
                {

                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate,false);
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDeliveryCustomer_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varJobDeliveryID);
                    Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobDelivery_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_JobDelivery(int varJobDeliveryID, bool varFromPageLoad)
        {
            try
            {

                if (Search_Detail_Information_JobDelivery(varJobDeliveryID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdJobDelivery.DataSource = (DataSet)Session["PP_TJobDelivery_Detail"];
                    grdJobDelivery.VirtualItemCount = (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdJobDelivery.Rebind();

                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            }
        }
        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdJobDelivery.EditItems.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail], pconst_grdJobDelivery_CustomerID, pconst_grdJobDelivery_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobDelivery, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0], pconst_grdJobDelivery_ColIndex_CustomerJobDeliveryID, pconst_grdJobDelivery_ColIndex_Delete, false, pconst_grdJobDelivery_ColIndex_CustomerID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["pg_pp_TJobDelivery_Impression_Dataset"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail], pconst_grdJobDelivery_Select) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                // validation for delivery Person compulsory
                //if (cmbDeliveryMode.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                //{
                //    DataRow[] dr = (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Select("Delete = false");
                //    if (dr.Length > 0)
                //    {
                //        for (int i = 0; i < dr.Length; i++)
                //        {
                //            if (Convert.ToBoolean(dr[i][pconst_grdJobDelivery_Delete]) != true)
                //            {
                //                if (dr[i][pconst_grdJobDelivery_DeliveryBoyID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType || dr[i][pconst_grdJobDelivery_DeliveryBoyID].ToString() == "" || dr[i][pconst_grdJobDelivery_DeliveryBoyID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //                {
                //                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //        }
                //    }
                //}
                //else
                //{
                //    DataRow[] dr = (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Select("Delete = false");
                //    if (dr.Length > 0)
                //    {
                //        for (int i = 0; i < dr.Length; i++)
                //        {
                //            if (Convert.ToBoolean(dr[i][pconst_grdJobDelivery_Delete]) != true)
                //            {
                //                if (dr[i][pconst_grdJobDelivery_CourierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType || dr[i][pconst_grdJobDelivery_CourierID].ToString() == "" || dr[i][pconst_grdJobDelivery_CourierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //                {
                //                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //        }
                //    }
                //}

                //grid repeated row information Screen wise

                //DataRow[] dr = (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Select("Delete = false");
                //if (dr.Length > 0)
                //{
                //    for (int i = 0; i < dr.Length; i++)
                //    {
                //        for (int j = 0; j < dr.Length; j++)
                //        {
                //            if (i != j)
                //            {
                //                if ((dr[i][pconst_grdJobDelivery_JobEntryNo.Remove(pconst_grdJobDelivery_JobEntryNo.IndexOf("#"))].ToString() == dr[j][pconst_grdJobDelivery_JobEntryNo.Remove(pconst_grdJobDelivery_JobEntryNo.IndexOf("#"))].ToString()) && (dr[i][pconst_grdJobDelivery_JobEntryReferenceID].ToString() == dr[j][pconst_grdJobDelivery_JobEntryReferenceID].ToString()))
                //                {
                //                    if ((dr[i][pconst_grdJobDelivery_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (dr[j][pconst_grdJobDelivery_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                //                    {
                //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                    }

                //                    if (dr[i][pconst_grdJobDelivery_ProductID].ToString() == dr[j][pconst_grdJobDelivery_ProductID].ToString())
                //                    {
                //                        if ((dr[i][pconst_grdJobDelivery_JobDesign].ToString() == "") || (dr[j][pconst_grdJobDelivery_JobDesign].ToString() == ""))
                //                        {
                //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                        if (dr[i][pconst_grdJobDelivery_JobDesign].ToString() == dr[j][pconst_grdJobDelivery_JobDesign].ToString())
                //                        {
                //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                        }
                //                    }
                //                }
                //            }
                //        }

                //    }
                //}
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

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
                Sql_MyDataSet = (Session["PP_TJobDelivery_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobDeliveryNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryTypeID"] = Convert.ToInt32(cmbDeliverytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliverytype.SelectedValue);
                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["JobDeliveryID"] = 0;
                cmbDeliverytype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtJobDeliveryNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";

                txtGroupCustomerCode.Text = "";
                txtGroupCustomerDescription.Text = "";
                hdfGroupCustomerID.Value = "";
                //cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtRemarks.Text = "";

                dtpJobDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                hdfSoftwareSubComponentID.Value = "";
                hdfJobDeliveryNo.Value = "";

                cmbDeliverytype.Enabled = true;
                //cmbDeliveryMode.Enabled = true;
                // DeliveryTypeChange();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    hdfNumberingTypeID.Value = "";
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //cmbNumberingType.SelectedIndex = Convert.ToInt32(ViewState["NumberingType"]);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = true;
                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), true);
                set_Link_Button_Information();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();




                ViewState["cmbDeliverytype_Old"] = cmbDeliverytype.SelectedValue;
                // ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;
                Session["PP_TJobDelivery_DataAdapter"] = null;
                Session["PP_TJobDelivery_DataSet"] = null;
                hdfSearchComponent.Value = "";

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            Set_Default_OU_Value();
            cmbDeliverytype.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local));
            ViewState["DeliveryType"] = cmbDeliverytype.SelectedValue;
            //cmbDeliveryMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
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

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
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

                cmbNumberingType.Items.Clear();
                cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //Set_Numbering_System_ViewState();                    
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                ViewState["NumberingType"] = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliverytype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDeliveryType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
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

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
            {
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);

            }

            else if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)) || (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == 0))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvJobDeliveryNo.Enabled = true;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvJobDeliveryNo.Enabled = false;
                Set_Focus_To_Next_Control(cmbNumberingType);
            }

        }

        #endregion

        protected void dsDeliveryMode_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobDelivery_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdJobDelivery.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdJobDelivery.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex];
                        }
                    }
                    //***Check Delivery Person Validation

                    //if (Convert.ToBoolean(ViewState["GridColumnVisible"]) == true)
                    //{
                    //    // pconst_grdJobDelivery_DeliveryBoyEmployeeCode                        
                    //    if (DataSet_Row[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode].ToString() == "")
                    //    {
                    //        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    //        e.Canceled = true;
                    //    }
                    //}
                    //********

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
                                if (e.Item.OwnerGridID == grdJobDelivery.ID)
                                {
                                    DataSet_Row[pconst_grdJobDelivery_Delete] = false;
                                    DataSet_Row[pconst_grdJobDelivery_CustomerJobDeliveryID] = 0;
                                    DataSet_Row[pconst_grdJobDelivery_JobDeliveryID] = Convert.ToInt32(ViewState["JobDeliveryID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJobDelivery.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdJobDelivery.ID)
                                {
                                    DataSet_Row[pconst_grdJobDelivery_Edit] = true;
                                }
                                Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobDelivery.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobDelivery_Detail"];
                    if (e.Item.OwnerGridID == grdJobDelivery.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString()));
                    }
                    Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdJobDelivery_CustomerID)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_CustomerCode);
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_Customer);
                    }
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_DeliveryModeID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_OutgoingCourierAWBNo);
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_CourierIDcomp)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_CourierCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_Courier);

                    }
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_DeliveryBoyIDComp)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_DeliveryBoyCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_DeliveryBoy);

                    }
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_OutgoingCourierAWBNocomp)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_OutgoingCourierAWBNocomp);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
            }
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, txtJobDeliveryNo, txtJobDeliveryNo.ID, imgbtnJobdeliveryno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitSearch, txtOrganizationUnitSearch.ID, imgbtnOrganizationunitSearch.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtGroupCustomerCode, txtGroupCustomerCode.ID, imgbtnGroupCustomerCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, hlnkHelp);
        }

        private void ActivateRelatedButtons()
        {
            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer);
            lnkbtnReminderForMaterial.Attributes.Add("OnClick", "Open_ReminderForMaterial('" + Convert.ToInt32(ViewState["JobDeliveryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "')");
            lnkbtnComments.Attributes.Add("OnClick", "Open_Comments('" + Convert.ToInt32(ViewState["JobDeliveryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value) + "')");
        }

        private void DeActivateRelatedButtons()
        {
            lnkbtnReminderForMaterial.Attributes.Remove("Onclick");
            lnkbtnComments.Attributes.Remove("Onclick");
        }

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnComments.Enabled = true;
                lnkbtnReminderForMaterial.Enabled = true;
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnReminderForMaterial.Enabled = false;
                lnkbtnComments.Enabled = false;
            }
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["CustomerID"] = 0;
                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["JobDeliveryID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobDelivery"] = true;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_DeliveryMode"] = false;

                    ViewState["cmbDeliverytype_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["GridColumnVisible"] = true;


                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    //int test = Convert.ToInt16(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local);                    
                    // DeliveryTypeChange();
                    //GridColumnChange();

                    Set_Validator_Error_Message();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    set_Link_Button_Information();

                    Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), true);
                    Set_Operation_Button();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobDelivery, null);
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Remark1].Visible = false;
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                    }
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varJobDeliveryTransactionNumber;
                    int varJobDeliveryID;
                    int varError_Number = 0;
                    int varJobDeliveryReferenceID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //string TestJobDeliveryID = ViewState["JobDeliveryID"].ToString();
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters                                                           

                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["JobDeliveryID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(ViewState["DeliveryType"]), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, (short)objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, (DataSet)Session["PP_TJobDelivery_Detail"], (DataSet)Session["pg_pp_TJobDelivery_Impression_Dataset"], 0, 0, 0, 0, 0, 0,0,0,0);
                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters                             
                            //Session["pg_pp_TJobDelivery_Impression_Dataset"]
                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(ViewState["DeliveryType"]), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, (short)objLogin_Information.LoginUserID, (short)objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, (DataSet)Session["PP_TJobDelivery_Detail"], (DataSet)Session["pg_pp_TJobDelivery_Impression_Dataset"], out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, 0, 0, 0, 0, 0, 0,0,0,0);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJobDeliveryTransactionNumber;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                    }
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                //*** Screen wise changes for parameter                
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobDeliveryNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate,0);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate,0);
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobDelivery_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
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

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TJobDelivery_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count;
                    int varDeletedJobDeliveryID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Delete(varDeletedJobDeliveryID, varReferenceID,"",0);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;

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
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobDelivery_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //}
                    //else
                    //{
                    //    cmbNumberingType.SelectedValue = "-1";
                    //}
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        private void DeliveryMode_Changed()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
            GridEditableItem item = (GridEditableItem)e1.Item;


            if (Convert.ToByte((item[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDcomp;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNocomp;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName = pconst_grdJobDelivery_DeliveryBoyID;

                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox));

                }
            }
            else
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName = pconst_grdJobDelivery_DeliveryBoyIDComp;

                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text = "";
                (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //(item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox));

                }
            }


        }


        protected void grdJobDelivery_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                // grdJobDelivery.DataSource = (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail];
                grdJobDelivery.DataSource = (DataSet)Session["PP_TJobDelivery_Detail"];
            }
        }
        protected void grdJobDelivery_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_JobDelivery"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobDelivery_Detail"];
                for (int i = 0; i < grdJobDelivery.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobDelivery, (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail], pconst_grdJobDelivery_Edit, pconst_grdJobDelivery_Delete, i);
                }
                ViewState["SetReadOnlyColumn_JobDelivery"] = false;
            }

        }

        protected void grdJobDelivery_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobDelivery, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                GridDataItem item1 = (GridDataItem)e.Item;
                Button btnView = (Button)item["SelectImpression"].FindControl("btnSelectImpression");

                btnView.Attributes.Add("onclick", "Open_For_Select_Impressions(" + hdfcustomerid.Value + ")");
                //btnView.Attributes.Add("onclick", "Open_For_Select_Impressions(" + ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text + ")");

                //((e.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryConfirmed].Controls[0] as CheckBox).Enabled = false;                

                if ((item[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode);

                }
                DeliveryMode_Changed();

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox), (item[pconst_grdJobDelivery_Remark1].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox), (item[pconst_grdJobDelivery_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobDelivery_Customer].Controls[0] as TextBox), (item[pconst_grdJobDelivery_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                // hdfItemCommandLabelName.Value = pconst_grdJobDelivery_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJobDelivery_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobDelivery_Row"] = e;
                //GridEditableItem item = (GridEditableItem)e.Item;
                //Button btnView = (Button)item["SelectImpression"].FindControl("btnSelectImpression");
                //btnView.Attributes.Add("onclick", "Open_For_Select_Impressions(" + ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text + "," + objLogin_Information.LoginReferenceID + ")");
                //((e.Item as GridEditableItem)[pconst_grdJobDelivery_SelectImpression].FindControl("btnSelectImpression") as Button).Attributes.Add("onclick", "Open_For_Select_Impressions(" + ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text + "," + objLogin_Information.LoginReferenceID + ")");
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_ForGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCode_ForGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCode_ForGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_Customer.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCode_ForGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoy.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbDeliveryMode_SelectedIndexChanged);

            }
        }

        protected void grdJobDelivery_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["PP_TJobDelivery_Detail"] = null;
                Session["PP_TJobDelivery_Detail"] = (Session["PP_TJobDelivery_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_JobDelivery"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    hdfcustomerid.Value = grdJobDelivery.Items[e.Item.ItemIndex][pconst_grdJobDelivery_CustomerID].Text;
                    //ViewState["RefDocReferenceID"] = grdJobDelivery.Items[e.Item.ItemIndex][pconst_grdJobDelivery_JobEntryReferenceID].Text;
                    //ViewState["RefDocID"] = grdJobDelivery.Items[e.Item.ItemIndex][pconst_grdJobDelivery_JobEntryID].Text;

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_JobDelivery"] = true;
                        grdJobDelivery.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtOrganizationUnitCode.Text == "")
                    {
                        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    //else if (cmbDeliverytype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    //    e.Canceled = true;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
                    //}
                    //else if (Convert.ToInt16(cmbDeliverytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                    //{
                    //    if (hdfGroupCustomerID.Value == "")
                    //    {
                    //        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    //        e.Canceled = true;
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                    //    }
                    //}
                    //else if (cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    //    e.Canceled = true;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                    //}
                    else
                    {
                        if (grdJobDelivery.EditItems.Count != 0 || grdJobDelivery.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobDelivery_Detail"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobDelivery_Detail"];
                Session["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void txtCustomerCode_ForGrid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Customer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_CustomerCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Customer, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_CustomerCode.ToString()), out My_DataRow, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (sender as TextBox).Text.ToString());
            (varGridEditableItem[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            hdfcustomerid.Value = My_DataRow["ID"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Customer].Controls[0] as TextBox));

                }
            }
        }

        protected void txtCourierCode_ForGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_CourierCode.ToString()), out My_DataRow);
            (varGridEditableItem[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobDelivery_CourierIDcomp].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox));

                }
            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyCode.ToString()), out My_DataRow);
            (varGridEditableItem[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_TotalWeight].Controls[0] as RadNumericTextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox));

                }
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
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;

                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                cmbNumberingType.Items.Clear();
                cmbNumberingType.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
                hdfNumberingTypeID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Numbering_System_ViewState();

        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtJobDeliveryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                else if (dtpJobDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }

            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtJobDeliveryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                else if (dtpJobDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
            }

            else if (sender == txtJobDeliveryNo)
            {
                if (txtJobDeliveryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                else if (dtpJobDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
            }

        }


        protected void txtJobDeliveryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, (short)objLogin_Information.LoginUserID, 0, (byte)objLogin_Information.LoginReferenceID, 0, txtJobDeliveryNo.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "");
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobDeliveryNo.Text.Trim(), "", 0, 0, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfJobDeliveryNo.Value = My_DataRow["ID"].ToString();
                    txtJobDeliveryNo.Text = My_DataRow["TransactionNumber"].ToString();
                    dtpJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
            }
            else
            {
                Set_Focus_To_Next_Control(txtJobDeliveryNo);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if (cmbDeliverytype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;

                    if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, "" /*customer code*/, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), null /*customer code*/, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, "", false, true, false, 0, 0);
                    }
                    else
                    {
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, "" /*customer code*/, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), null /*customer code*/, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, "", false, false, false, 0, 0);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        protected void txtGroupCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false, true, false, 0, 0);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false, true, false, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfGroupCustomerID.Value = My_DataRow["ID"].ToString();
                txtGroupCustomerCode.Text = My_DataRow["Code"].ToString();
                txtGroupCustomerDescription.Text = My_DataRow["Description"].ToString();
                if (hdfGroupCustomerID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }


        //protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
        //    txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
        //    txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

        //    if (hdfoutgoingcourierid.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotalweight);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
        //    }
        //}

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }

        protected void cmbDeliverytype_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (((cmbDeliverytype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local))
                || (Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                || (Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Export))) && ((grdJobDelivery.Items.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                return;
            }
            else
            {
                DeliveryTypeChange();
                ViewState["cmbDeliverytype_Old"] = cmbDeliverytype.SelectedValue;
            }

        }


        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (((cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            //    || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdJobDelivery.Items.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true)))
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_DeliveryMode"] = true;
            //    GridColumnChange();
            //    return;
            //}
            //else
            //{
            //    GridColumnChange();
            //    ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;
            //}
            //if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            //{
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Courier].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].Display = false;

            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoy].Display = true;
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = false;
            //    }
            //    else
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = true;
            //    }
            //}
            //else
            //{
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoy].Display = false;

            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Courier].Display = true;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].Display = true;

            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = false;
            //    }
            //    else
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = true;
            //    }
            //}


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == (Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDcomp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNocomp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName = pconst_grdJobDelivery_DeliveryBoyID;

                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox));

                    }
                }
                else
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName = pconst_grdJobDelivery_DeliveryBoyIDComp;

                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    //(varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox));

                    }
                }
            }
            else
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName = pconst_grdJobDelivery_DeliveryBoyID;

                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryModeID].Controls[0] as RadComboBox));
            }

        }

        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            //{
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Courier].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].Display = false;

            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoy].Display = true;
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = false;
            //    }
            //    else
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = true;
            //    }
            //}
            //else
            //{
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyCode].Display = false;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoy].Display = false;

            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Courier].Display = true;
            //    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].Display = true;

            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = false;
            //    }
            //    else
            //    {
            //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierCode].Display = true;
            //    }
            //}

        }

        private void DeliveryTypeChange()
        {
            hdfGroupCustomerID.Value = "";
            txtGroupCustomerCode.Text = "";
            txtGroupCustomerDescription.Text = "";

            lblGroupCustomerCode.Font.Bold = false;


            if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
            {
                txtGroupCustomerCode.ReadOnly = false;
                imgbtnGroupCustomerCode.Enabled = true;
                rqfvGrpCustomer.Enabled = true;
                rqfvGrpCustomerGetDetail.Enabled = true;
                lblGroupCustomerCode.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
            }
            else
            {
                txtGroupCustomerCode.ReadOnly = true;
                imgbtnGroupCustomerCode.Enabled = false;
                rqfvGrpCustomer.Enabled = false;
                rqfvGrpCustomerGetDetail.Enabled = false;
                txtGroupCustomerCode.Font.Bold = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }
        }


        //protected void imgbtnOrganizationunitSearch_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitSearch_TextChanged(sender, e);
        //}
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnJobdeliveryno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDeliveryNo_TextChanged(sender, e);
        }
        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupCustomerCode_TextChanged(sender, e);
        }



        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdJobDelivery.Rebind();

                                DeliveryTypeChange();

                            }
                            else
                            {
                                cmbDeliverytype.SelectedValue = ViewState["cmbDeliverytype_Old"].ToString();

                            }
                            ViewState["ConfirmationPostBack"] = false;
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DeliveryMode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                for (int i = 0; i < (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                {
                                    //(Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                    //(Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode] = "";
                                    //(Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee] = "";
                                    //(Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_MobileNumber] = "";

                                }
                                grdJobDelivery.Rebind();


                            }
                            else
                            {
                                //cmbDeliveryMode.SelectedValue = ViewState["cmbDeliveryMode_Old"].ToString();

                            }
                            ViewState["ConfirmationPostBack_DeliveryMode"] = false;
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_CourierCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                }
                                                Session["grdJobDelivery_Row"] = null;
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_OutgoingCourierAWBNocomp].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox));

                                                    }
                                                }
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_DeliveryBoyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdJobDelivery_Row"] = null;
                                                }
                                                if (((e1.Item as GridEditableItem)[grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_TotalWeight].Controls[0] as RadNumericTextBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox));

                                                    }
                                                }
                                                Session["grdJobDelivery_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Customer:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    hdfcustomerid.Value = ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text;

                                                }
                                                if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox));

                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox));

                                                    }
                                                }
                                                Session["grdJobDelivery_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";
                                                    Session["grdJobDelivery_Row"] = null;
                                                }
                                                //Session["grdJobDelivery_Row"] = null;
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

                                            if (hdfOrganizationUnitID.Value != "")
                                            {

                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery_Customer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                                                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                }
                                                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                ViewState["NumberingType"] = 0;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobDeliveryNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobDeliveryNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtJobDeliveryNo);
                                            varControlArrayList.Add(dtpJobDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtJobDeliveryNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtJobDeliveryNo);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupCustomerID);
                                            varControlArrayList.Add(txtGroupCustomerCode);
                                            varControlArrayList.Add(txtGroupCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfGroupCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                                            }
                                            else
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    hdfcustomerid.Value = ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerID].Controls[0] as RadNumericTextBox).Text;
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdJobDelivery_Row"] = null;
                                                }
                                                //Session["grdJobDelivery_Row"] = null;
                                            }
                                        }

                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                //{
                //    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox), e);
                //}
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                //{
                //   // txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox), e);
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerCode_ForGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerCode_ForGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCourierCode_ForGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCourierCode_ForGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoy].Controls[0] as TextBox), e);
                    }
                }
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
