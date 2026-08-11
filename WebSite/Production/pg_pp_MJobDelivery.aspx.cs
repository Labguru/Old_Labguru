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
using CrystalDecisions.CrystalReports.Engine;
using System.Text.RegularExpressions;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MJobDelivery : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobDelivery = 0;
        const byte pconstDataSet_Table_PP_TJobDeliveryDetail = 0;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        const string pconst_grdJobDelivery_Edit = "Edit";
        const string pconst_grdJobDelivery_Delete = "Delete";
        const string pconst_grdJobDelivery_JobDeliveryDetailID = "JobDeliveryDetailID";
        const string pconst_grdJobDelivery_ReferenceID = "ReferenceID";
        const string pconst_grdJobDelivery_JobDeliveryID = "JobDeliveryID";
        const string pconst_grdJobDelivery_JobEntryID = "JobEntryID";
        const string pconst_grdJobDelivery_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobDelivery_JobEntryNo = "JobEntryNo#";
        const string pconst_grdJobDelivery_TransactionDate = "TransactionDate1";

        const string pconst_grdJobDelivery_CustomerID = "CustomerID";
        const string pconst_grdJobDelivery_CustomerCode = "CustomerCode@";
        const string pconst_grdJobDelivery_Customer = "Customer";

        const string pconst_grdJobDelivery_JobDeliveryModeID = "JobDeliveryModeID#";
        const string pconst_grdJobDelivery_JobDeliveryModeTypeID = "JobDeliveryModeID";
        const string pconst_grdJobDelivery_JobDeliveryMode = "JobDeliveryMode";
        const string pconst_grdJobDelivery_CourierIDComp = "CourierID#";
        const string pconst_grdJobDelivery_CourierID = "CourierID";
        const string pconst_grdJobDelivery_CourierCode = "CourierCode@";
        const string pconst_grdJobDelivery_Courier = "Courier$";
        const string pconst_grdJobDelivery_OutgoingCourierAWBNoComp = "OutgoingCourierAWBNo#";
        const string pconst_grdJobDelivery_OutgoingCourierAWBNo = "OutgoingCourierAWBNo";

        const string pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp = "DeliveryBoyEmployeeID#";
        const string pconst_grdJobDelivery_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID";
        const string pconst_grdJobDelivery_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode@";
        const string pconst_grdJobDelivery_DeliveryBoyEmployee = "DeliveryBoyEmployee$";
        const string pconst_grdJobDelivery_PackedByID = "PackedByID";
        const string pconst_grdJobDelivery_PackedByCode = "PackedByCode";
        const string pconst_grdJobDelivery_PackedBy = "PackedBy";
        const string pconst_grdJobDelivery_Unit = "Unit";
        const string pconst_grdJobDelivery_UnitRate = "UnitRate";
        const string pconst_grdJobDelivery_ProductID = "ProductID";
        const string pconst_grdJobDelivery_ProductCode = "ProductCode";
        const string pconst_grdJobDelivery_Product = "Product";
        const string pconst_grdJobDelivery_JobDesignID = "JobDesignID";
        const string pconst_grdJobDelivery_JobDesignCode = "JobDesignCode@";
        const string pconst_grdJobDelivery_JobDesign = "JobDesign$";
        const string pconst_grdJobDelivery_JobDesignComp = "JobDesign";
        const string pconst_grdJobDelivery_MobileNumber = "MobileNumber";
        const string pconst_grdJobDelivery_DeliveryConfirmed = "DeliveryConfirmed";
        const string pconst_grdJobDelivery_Remark = "Remark";
        const string pconst_grdJobDelivery_Remark1 = "Remark1";
        const string pconst_grdJobDelivery_Createdby = "Createdby";
        const string pconst_grdJobDelivery_CreationDate = "CreationDate";
        const string pconst_grdJobDelivery_ModifyBy = "ModifyBy";
        const string pconst_grdJobDelivery_ModificationDate = "ModificationDate";
        const string pconst_grdJobDelivery_Source = "Source";
        ////*** Changes required grid column index constants
        const int pconst_grdJobDelivery_ColIndex_Edit = 0;
        const int pconst_grdJobDelivery_ColIndex_Delete = 1;
        const int pconst_grdJobDelivery_ColIndex_JobDeliveryDetailID = 2;
        const int pconst_grdJobDelivery_ColIndex_ReferenceID = 3;
        const int pconst_grdJobDelivery_ColIndex_JobDeliveryID = 4;
        const int pconst_grdJobDelivery_ColIndex_JobEntryID = 5;
        const int pconst_grdJobDelivery_ColIndex_JobEntryReferenceID = 6;
        const int pconst_grdJobDelivery_ColIndex_JobEntryNo = 7;
        const int pconst_grdJobDelivery_ColIndex_TransactionDate = 8;

        const int pconst_grdJobDelivery_ColIndex_CustomerID = 9;
        const int pconst_grdJobDelivery_ColIndex_CustomerCode = 10;
        const int pconst_grdJobDelivery_ColIndex_Customer = 11;

        const int pconst_grdJobDelivery_ColIndex_JobDeliveryModeID = 12;
        const int pconst_grdJobDelivery_ColIndex_JobDeliveryMode = 13;
        const int pconst_grdJobDelivery_ColIndex_CourierID = 14;
        const int pconst_grdJobDelivery_ColIndex_CourierCode = 15;
        const int pconst_grdJobDelivery_ColIndex_Courier = 16;
        const int pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo = 17;


        const int pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID = 18;
        const int pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode = 19;
        const int pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee = 20;


        const int pconst_grdJobDelivery_ColIndex_PackedByID = 21;
        const int pconst_grdJobDelivery_ColIndex_PackedByCode = 22;
        const int pconst_grdJobDelivery_ColIndex_PackedBy = 23;

        const int pconst_grdJobDelivery_ColIndex_Unit = 24;
        const int pconst_grdJobDelivery_ColIndex_UnitRate = 25;
        const int pconst_grdJobDelivery_ColIndex_ProductID = 26;
        const int pconst_grdJobDelivery_ColIndex_ProductCode = 27;
        const int pconst_grdJobDelivery_ColIndex_Product = 28;
        const int pconst_grdJobDelivery_ColIndex_JobDesignID = 29;
        const int pconst_grdJobDelivery_ColIndex_JobDesignCode = 30;
        const int pconst_grdJobDelivery_ColIndex_JobDesign = 31;
        const int pconst_grdJobDelivery_ColIndex_MobileNumber = 32;
        const int pconst_grdJobDelivery_ColIndex_DeliveryConfirmed = 33;
        const int pconst_grdJobDelivery_ColIndex_Remark = 34;
        const int pconst_grdJobDelivery_ColIndex_Remark1 = 35;
        const int pconst_grdJobDelivery_ColIndex_Createdby = 36;
        const int pconst_grdJobDelivery_ColIndex_CreationDate = 37;
        const int pconst_grdJobDelivery_ColIndex_ModifyBy = 38;
        const int pconst_grdJobDelivery_ColIndex_ModificationDate = 39;


        //Group TCD
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD";
        const string pconst_grdInvoiceTCD_TCD1 = "TCD1";
        const string pconst_grdInvoiceTCD_Percentage = "Percentage";
        const string pconst_grdInvoiceTCD_Amount = "Amount";
        const string pconst_grdInvoiceTCD_SupplierID = "SupplierID";
        const string pconst_grdInvoiceTCD_SupplierCode = "SupplierCode";
        const string pconst_grdInvoiceTCD_Supplier = "Supplier";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInvoiceTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
        const string pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdInvoiceTCD_ModuleID = "ModuleID";
        const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_IsDocumentLevel = "IsDocumentLevel";
        const string pconst_grdInvoiceTCD_IsItemWise = "IsItemWise";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_Remark = "Remark";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 5;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 6;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 7;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 8;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 9;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 10;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 12;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 13;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 14;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 17;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 19;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 20;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 21;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 22;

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
                rqfvGrpCustomer.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvGrpCustomerGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                //rqfvTotalweight.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvDeliverytype.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                //rqfvDeliveryMode.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                rqfvDeliverytypeGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                //rqfvDeliveryModeGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                //rqfvOutgoingCourierNo.Enabled = false; 

                rqfvOrganizationUnitSearch.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                cvEffectiveFromToDate.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvEmployeeCode.ErrorMessage = ("Please Provide Generated By.");
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobDelivery_DataSet"] as DataSet) == null ? null : (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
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
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                //hdfNumberingSystemID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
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
                DeliveryTypeChange();

                if (Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local))
                {
                    lblGroupCustomerCode.Text = "Customer";
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CustomerCode].Display = false;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Customer].Display = false;
                }
                else
                {
                    lblGroupCustomerCode.Text = "Grp customer";
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CustomerCode].Display = true;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Customer].Display = true;
                }

                cmbDeliverytype.Enabled = false;
                txtGroupCustomerCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtGroupCustomerDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                hdfGroupCustomerID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                hdfCustomerBranchID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();

                txtThirdPartyCustomerCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomerCode"].ToString();
                txtThirdPartyCustomerDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomer"].ToString();
                hdfThirdPartyCustomerID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomerID"].ToString();
                hdfThirdPartyBranchID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomerBranchID"].ToString();

                //cmbDeliveryMode.SelectedValue = "0"; //(Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryModeID"].ToString();
                //ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;
                //DeliveryModeChange();
                //cmbDeliveryMode.Enabled = false;


                txtJobDeliveryNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemarks.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                lblCity.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["City_Name"].ToString();
                hdfDeliveryZoneID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["DeliveryZoneID"].ToString();
                //txtTotalweight.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TotalWeight"].ToString();
                //txtOutgoingcourier.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                //txtOutgoingdescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                //txtOutgoingCourierAWBNo.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"].ToString();
                //hdfoutgoingcourierid.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();

                txtEmployeeCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                hdfEmployeeID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();


                lblCreatedBy.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString();

                cmbCurrency.SelectedValue = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbCurrency.Enabled = false;
                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtExchangeRate.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                DeliveryTypeChange();
                ViewState["CustomerCode"] = txtGroupCustomerCode.Text.Trim();
                ActivateRelatedButtons();
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, false);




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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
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
                    ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDelivery_Detail_Original"] = (ViewState["PP_TJobDelivery_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varJobDeliveryID == 0 && varGetDetail == false)
                {
                    (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_TJobDelivery_Detail_Original"] = (ViewState["PP_TJobDelivery_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID);
                    if ((Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), true, false, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), false, false, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
                    }
                    ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDelivery_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, txtOutgoingCourierAWBNo.Text, varGetDetail);
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
                    ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDelivery_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information_JobDelivery(varJobDeliveryID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    decimal varTotalPrice = 0;

                    grdJobDelivery.DataSource = (DataSet)ViewState["PP_TJobDelivery_Detail"];
                    grdJobDelivery.VirtualItemCount = (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdJobDelivery.Rebind();

                    for (int i = 0; i < (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        varTotalPrice = varTotalPrice + Math.Round(Convert.ToDecimal((ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i]["TotalPrice"].ToString()), 2);// + varAlloyRate), 2);
                    }
                    txtGrossAmount.Text = varTotalPrice.ToString();
                    Set_Invoice_TCD();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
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
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)
                    && (txtJobDeliveryNo.Text != "")))
                    {
                        string CheckUniqueKeyMessage = new BL_Common.Form_Common_Method().Fn_CheckUniqueKey_Transaction(txtJobDeliveryNo.Text.Trim(), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery));
                        if (CheckUniqueKeyMessage != "")
                        {
                            ajxmngr.Alert(CheckUniqueKeyMessage);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }
                if ((grdJobDelivery.EditItems.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail], pconst_grdJobDelivery_JobEntryNo, pconst_grdJobDelivery_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobDelivery, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0], pconst_grdJobDelivery_ColIndex_JobDeliveryDetailID, pconst_grdJobDelivery_ColIndex_Delete, false, pconst_grdJobDelivery_ColIndex_JobEntryID, pconst_grdJobDelivery_ColIndex_JobEntryReferenceID, pconst_grdJobDelivery_ColIndex_ProductID, pconst_grdJobDelivery_ColIndex_JobDesignID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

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

                DataSet MyDataSet = (ViewState["PP_TJobDelivery_Detail"] as DataSet);
                //if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local))
                //{
                if (MyDataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_Delete]) == false)
                        {
                            if (Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeTypeID]) == 0)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_JobDeliveryModeID);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier) && Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_CourierID]) == 0)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                if ((objLogin_Information.MultiLanguageSupported == true))
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_CourierCode);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_Courier);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier) && MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_OutgoingCourierAWBNo].ToString() == "")
                            {
                                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_OutgoingCourierAWBNo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //if (Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy) && Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_DeliveryBoyEmployeeID]) == 0)//Commented by Vikash
                            if (Convert.ToByte(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy) && Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_DeliveryBoyEmployeeID]) == 0)//Added by Vikash
                            {
                                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                if ((objLogin_Information.MultiLanguageSupported == true))
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_DeliveryBoyEmployeeCode);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, i, pconst_grdJobDelivery_DeliveryBoyEmployee);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (MyDataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_Delete]) == true && Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryDetailID]) != 0)
                        {
                            int varJobEntryID, varJobEntryreferenceID;
                            varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobEntryReferenceID]);
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            //if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist_Delete((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                            //    varJobEntryID, varJobEntryreferenceID, 1) == true)

                            string varIsExist = "";
                            varIsExist = objWS_ProductionPlanning.PP_Common_Check_Referenceexist_Delete((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                                varJobEntryID, varJobEntryreferenceID, 1);
                            if (varIsExist != "")
                            {
                                ajxmngr.Alert(varIsExist);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (MyDataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i]["Delete"]) == false)
                        {
                            if (MyDataSet.Tables[0].Columns.Contains(pconst_grdJobDelivery_TransactionDate))
                            {
                                DateTime varImpressionDate = Convert.ToDateTime(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_TransactionDate]);
                                string varImpNo = MyDataSet.Tables[0].Rows[i]["JobEntryNo"].ToString();

                                if (Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate) < varImpressionDate)
                                {
                                    ajxmngr.Alert("Job Delivery Date can not be less than Impression Date" + "(" + varImpressionDate.ToShortDateString() + ")" + " for Impression No. " + varImpNo);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }

                // }
                //grid repeated row information Screen wise

                DataRow[] dr = (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Select("Delete = false");
                if (dr.Length > 0)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        for (int j = 0; j < dr.Length; j++)
                        {
                            if (i != j)
                            {
                                if ((dr[i][pconst_grdJobDelivery_JobEntryNo.Remove(pconst_grdJobDelivery_JobEntryNo.IndexOf("#"))].ToString() == dr[j][pconst_grdJobDelivery_JobEntryNo.Remove(pconst_grdJobDelivery_JobEntryNo.IndexOf("#"))].ToString()) && (dr[i][pconst_grdJobDelivery_JobEntryReferenceID].ToString() == dr[j][pconst_grdJobDelivery_JobEntryReferenceID].ToString()))
                                {
                                    if ((dr[i][pconst_grdJobDelivery_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (dr[j][pconst_grdJobDelivery_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    {
                                        grdJobDelivery.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                        grdJobDelivery.Items[i].BackColor = System.Drawing.Color.Tan;
                                        grdJobDelivery.Items[j].BackColor = System.Drawing.Color.Tan;
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (dr[i][pconst_grdJobDelivery_ProductID].ToString() == dr[j][pconst_grdJobDelivery_ProductID].ToString())
                                    {
                                        if ((dr[i][pconst_grdJobDelivery_JobDesignComp].ToString() == "") || (dr[j][pconst_grdJobDelivery_JobDesignComp].ToString() == ""))
                                        {
                                            grdJobDelivery.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                            grdJobDelivery.Items[i].BackColor = System.Drawing.Color.Tan;
                                            grdJobDelivery.Items[j].BackColor = System.Drawing.Color.Tan;
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (dr[i][pconst_grdJobDelivery_JobDesignComp].ToString() == dr[j][pconst_grdJobDelivery_JobDesignComp].ToString())
                                        {
                                            grdJobDelivery.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                            grdJobDelivery.Items[i].BackColor = System.Drawing.Color.Tan;
                                            grdJobDelivery.Items[j].BackColor = System.Drawing.Color.Tan;
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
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
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryTypeID"] = Convert.ToInt32(cmbDeliverytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliverytype.SelectedValue);
                ////Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TotalWeight"] = txtTotalweight.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value);

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtOutgoingcourier.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Courier"] = txtOutgoingdescription.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"] = txtOutgoingCourierAWBNo.Text;


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomerCode"] = txtThirdPartyCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomer"] = txtThirdPartyCustomerDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ThirdPartyCustomerID"] = hdfThirdPartyCustomerID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text.Trim());

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                cmbDeliverytype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtJobDeliveryNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                txtOutgoingdescription.Text = "";

                txtGroupCustomerCode.Text = "";
                txtGroupCustomerDescription.Text = "";
                hdfGroupCustomerID.Value = "";
                hdfCustomerBranchID.Value = "";
                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";

                hdfPackedByID.Value = "";
                txtPackedByCode.Text = "";
                txtPackedBy.Text = "";

                //Neha
                txtThirdPartyCustomerCode.Text = "";
                txtThirdPartyCustomerDescription.Text = "";
                hdfThirdPartyCustomerID.Value = "";
                hdfThirdPartyBranchID.Value = "";

                txtRemarks.Text = "";
                //txtTotalweight.Text = "";
                //txtCustomerDescription.Text = "";
                //txtCustomerCode.Text = "";

                dtpJobDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                hdfEmployeeID.Value = "";
                txtEmployeeDescription.Text = "";
                txtEmployeeCode.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtNetAmount.Text = "";

                hdfoutgoingcourierid.Value = "";
                hdfSoftwareSubComponentID.Value = "";
                hdfGroupCustomerID.Value = "";
                hdfJobDeliveryNo.Value = "";
                //hdfOrganizationunitIdSearch.Value = "";
                hdfoutgoingcourierid.Value = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCD.Text = "";
                txtGroupTCDCode.Text = "";
                cmbCurrency.SelectedValue = "";
                cmbCurrency.Enabled = true;
                txtExchangeRate.Text = "";
                txtExchangeRate.Enabled = true;
                cmbDeliverytype.Enabled = true;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                //Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                //(Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Clear(); 
                //grdInvoiceTCD.Rebind();
                //DeliveryTypeChange();
                //DeliveryModeChange();
                //GridColumnChange();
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }


                ViewState["cmbDeliverytype_Old"] = cmbDeliverytype.SelectedValue;
                ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TJobDelivery_DataAdapter"] = null;
                Session["PP_TJobDelivery_DataSet"] = null;
                ViewState["JobDeliveryID"] = 0;
                ViewState["ReferenceID"] = 0;
                set_Link_Button_Information();
                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, false);

                //(ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                //(ViewState["PP_TJobDelivery_Detail_Original"] as DataSet).Tables[0].Rows.Clear();
                ViewState["ConfirmationPostBackSave"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
                //grdJobDelivery.DataSource = (ViewState["PP_TJobDelivery_Detail"] as DataSet);
                //grdJobDelivery.DataBind();

                lblCity.Text = "";
                hdfDeliveryZoneID.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Value_To_DateTime_Controls();
            cmbDeliverytype.SelectedValue = objLogin_Information.LoginCompany == "Illusion" ? Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local)) : Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer));
            // cmbDeliveryMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
            cmbDeliveryMode.SelectedValue = objLogin_Information.LoginCompany == "Illusion" ? Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)) : Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));

            // Set_Control_DeliveryType_Wise();
            Set_Default_OU_Value();
            cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
            if (cmbCurrency.SelectedValue != "")
            {
                txtExchangeRate.Text = Math.Round(Convert.ToDecimal(1), 2).ToString();
                txtExchangeRate.ReadOnly = true;
            }
        }

        #endregion

        #region Set_Control_DeliveryType_Wise

        protected void Set_Control_DeliveryType_Wise()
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

                //cmbNumberingType.Items.Clear();
                //cmbNumberingType.DataBind();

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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
                rqfvJobDeliveryNo.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                rqfvJobDeliveryNo.Enabled = false;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
            }
        }

        #endregion

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail"];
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
                    //***Check Delivery person Validation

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
                                    DataSet_Row[pconst_grdJobDelivery_JobDeliveryDetailID] = 0;
                                    DataSet_Row[pconst_grdJobDelivery_JobDeliveryID] = Convert.ToInt32(ViewState["JobDeliveryID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJobDelivery.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdJobDelivery.ID)
                                {
                                    DataSet_Row[pconst_grdJobDelivery_Edit] = true;
                                }
                                ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobDelivery.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail"];
                    if (e.Item.OwnerGridID == grdJobDelivery.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString()));
                    }
                    ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (varColumnUniqueName == pconst_grdJobDelivery_JobEntryNo)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_JobEntryNo);
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_JobDeliveryModeID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_JobDeliveryModeID);
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_CourierIDComp)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_CourierCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_Courier);
                    }
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_OutgoingCourierAWBNoComp)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_OutgoingCourierAWBNoComp);
                }
                if (varColumnUniqueName == pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp)
                {
                    //ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    ajxmngr.Alert("Please provide QC Person.");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_DeliveryBoyEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_DeliveryBoyEmployee);
                    }
                }
                //if (varColumnUniqueName == pconst_grdJobDelivery_ProductID)
                //{
                //    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobDelivery, varItemIndex, pconst_grdJobDelivery_ProductCode);
                //}
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo, txtJobDeliveryNo.ID, imgbtnJobdeliveryno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtGroupCustomerCode, txtGroupCustomerCode.ID, imgbtnGroupCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtThirdPartyCustomerCode, txtThirdPartyCustomerCode.ID, imgbtnThirdPartyCustomer.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtPackedByCode, txtPackedByCode.ID, imgbtnPackedBy.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, hlnkHelp);

        }

        private void ActivateRelatedButtons()
        {
            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery);
            //Start...Srinivas   
            string pattern = "[\\~#%&*{}/:<>?|\"-]";
            string replacement = "-";
            Regex regEx = new Regex(pattern);
            string varJobDeliveryNo = Regex.Replace(regEx.Replace(txtJobDeliveryNo.Text.Trim(), replacement), @"\s+", " ");
            lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["JobDeliveryID"]) + " ,'" + Server.UrlEncode(varJobDeliveryNo).Replace("'", "\\'") + "','" + Server.UrlEncode("").Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "')");
            //End...Srinivas
            lnkbtnReminderForMaterial.Attributes.Add("OnClick", "Open_ReminderForMaterial('" + Convert.ToInt32(ViewState["JobDeliveryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "')");
            lnkbtnComments.Attributes.Add("OnClick", "Open_Comments('" + Convert.ToInt32(ViewState["JobDeliveryID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "')");
        }

        private void DeActivateRelatedButtons()
        {
            lnkbtnReminderForMaterial.Attributes.Remove("Onclick");
            lnkbtnComments.Attributes.Remove("Onclick");
            lnkbtnUploadDocuments.Attributes.Remove("Onclick");//srinivas
        }

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnUploadDocuments.Enabled = true;//srinivas
                lnkbtnComments.Enabled = true;
                lnkbtnReminderForMaterial.Enabled = true;
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnUploadDocuments.Enabled = false;//srinivas
                lnkbtnReminderForMaterial.Enabled = false;
                lnkbtnComments.Enabled = false;
            }
        }
        #endregion

        protected void cmbGridDeliveryMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //Set_UniqueNames(varGridEditablevarGridEditableItem);
            //DeliveryMode_Changed(varGridEditablevarGridEditableItem);

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNoComp;

                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
                    if ((objLogin_Information.MultiLanguageSupported == true))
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
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;

                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = false;

                        (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }

                    (varGridEditableItem[pconst_grdJobDelivery_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text = "";
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;

                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdJobDelivery_CourierID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox));
            }
        }

        private void DeliveryMode_Changed(GridEditableItem item)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Get_Values(item);
            if ((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue != "" && (item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    (item[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                }
                else
                {
                    (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = false;

                        (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }
            }
            else
            {
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        private void Get_Values(GridEditableItem item)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
            //GridEditableItem item = (GridEditableItem)e1.Item;

            if (((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue == "") || ((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue == "0"))
            {
                if (cmbDeliveryMode.SelectedValue == "" || cmbDeliveryMode.SelectedValue == "0")
                {
                    (item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)).ToString();
                }
                else
                {
                    (item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue = cmbDeliveryMode.SelectedValue;
                }
                if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNoComp;

                    (item[pconst_grdJobDelivery_CourierIDComp].Controls[0] as RadNumericTextBox).Text = hdfoutgoingcourierid.Value;
                    (item[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = txtOutgoingcourier.Text;
                    (item[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = txtOutgoingdescription.Text;
                    (item[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox).Text = txtOutgoingCourierAWBNo.Text;
                }
                else if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;

                    (item[pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp].Controls[0] as RadNumericTextBox).Text = hdfDeliveryBoyEMPID.Value;
                    (item[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = txtDeliveryBoyEMPCode.Text;
                    (item[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).Text = txtDeliveryBoyEMP.Text;
                }
                else
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                }
            }
            else
            {
                if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNoComp;
                }
                else if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                }
                else
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
                }
            }

            if (hdfPackedByID.Value != "")
            {
                (item[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox).Text = hdfPackedByID.Value;
                (item[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox).Text = txtPackedByCode.Text;
                (item[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox).Text = txtPackedBy.Text;
            }

        }

        //private void Set_UniqueNames(GridEditableItem item)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    //GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
        //    //GridEditableItem item = (GridEditableItem)e1.Item;

        //    if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
        //    {
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierIDComp;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNoComp;
        //    }
        //    else if (Convert.ToByte((item[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
        //    {
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
        //    }
        //    else
        //    {
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CourierID].UniqueName = pconst_grdJobDelivery_CourierID;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdJobDelivery_DeliveryBoyEmployeeID;
        //        grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_OutgoingCourierAWBNo].UniqueName = pconst_grdJobDelivery_OutgoingCourierAWBNo;
        //    }
        //}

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }


                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobDelivery"] = true;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_DeliveryMode"] = false;

                    ViewState["cmbDeliverytype_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["GridColumnVisible"] = true;
                    ViewState["JobDeliveryID"] = 0;
                    ViewState["ReferenceID"] = 0;

                    Fill_Combo();

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginCompanyCode == "IDL")
                    {
                        cmbDeliverytype.SelectedValue = "1";
                        cmbDeliveryMode.SelectedValue = "2";
                    }

                    DeliveryTypeChange();
                    DeliveryModeChange();

                    set_Link_Button_Information();

                    Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), true, false);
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

                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMJobDelivery);

                    //  BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMJobDelivery , 3071, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    //if (objLogin_Information.LoginCompanyCode == "Solitaire Smile")
                    //{
                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan_SS.rpt"));

                    //    if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                    //        objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    //        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                    //        Convert.ToInt32(ViewState["JobDeliveryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]),
                    //        objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0,
                    //   (null as DataSet), Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value), Convert.ToDateTime(dtpJobDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //    {
                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //        return;
                    //    }
                    //}
                    //else 
                    bool ReportStatus = false;
                    var ReportName = "/Reports/rpt_pp_Delivery_Challan_Bulk.rpt";
                    ReportStatus = objWS_ProductionPlanning.DefaultReportStatus(objLogin_Information.LoginCompanyID, 0,
                       (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkDelivery, ReportName);
                    //ReportStatus = objWS_ProductionPlanning.DefaultReportStatus(objLogin_Information.LoginCompanyID, 0,
                    //   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, ReportName);
                    //if (objLogin_Information.LoginCompanyCode == "IDL")
                    //{
                    if (ReportStatus)
                    {
                        myReportDocument.Load(Server.MapPath(@"~" + ReportName));                    
                        DataSet dsNew = new DataSet();
                        DataTable dtNew = new DataTable();
                        dtNew.Columns.Add("JobDeliveryID", typeof(int));
                        dtNew.Columns.Add("ReferenceID", typeof(int));
                        dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
                        dsNew.Tables.Add(dtNew);
                        dsNew.Tables[0].TableName = "Challan";

                        DataRow dr = dtNew.NewRow();
                        dr["JobDeliveryID"] = Convert.ToInt32(ViewState["JobDeliveryID"]);
                        dr["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);
                        dr["JobDeliveryTransactionNumber"] = txtJobDeliveryNo.Text.Trim();

                        dtNew.Rows.Add(dr);

                        if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk(Session, this, myReportDocument,
                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        objLogin_Information.LoginUserID,
                                        Convert.ToInt32(ViewState["JobDeliveryID"]), objLogin_Information.LoginCompanyID,
                                        Convert.ToInt32(ViewState["ReferenceID"]),
                                        Convert.ToString(dsNew.DataSetName),
                                        Convert.ToString(dsNew.Tables[0].TableName),
                                        false, 0, 0, dsNew, out myReportDocument)
                             == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                    else
                    {

                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));
                        try
                        {
                            string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                            LogoFolderPath = "/OULogo/";
                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                        }
                        catch (Exception)
                        {

                        }

                        if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                            objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                            Convert.ToInt32(ViewState["JobDeliveryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]),
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0,
                       (null as DataSet), Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value), Convert.ToDateTime(dtpJobDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }

                    objWS_ProductionPlanning.Dispose();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varJobDeliveryTransactionNumber;
                    int varJobDeliveryID;
                    int varError_Number = 0;
                    int varJobDeliveryReferenceID;

                    try
                    {

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //Set_Invoice_TCD();
                            //string TestJobDeliveryID = ViewState["JobDeliveryID"].ToString();
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters                                                           
                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Update(
                                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                                objLogin_Information.LoginRoleTypeID,
                                objLogin_Information.LoginOrganizationUnitID,
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(ViewState["JobDeliveryID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]),
                                txtJobDeliveryNo.Text,
                                Convert.ToDateTime(dtpJobDate.SelectedDate),
                                txtReferenceEntryNo.Text,
                                Convert.ToDateTime(dtpEntryDate.SelectedDate),
                                Convert.ToByte(cmbDeliverytype.SelectedValue),
                                Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value),
                                txtRemarks.Text,
                                (short)objLogin_Information.LoginUserID,
                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                                (DataSet)ViewState["PP_TJobDelivery_Detail"],
                                null,
                                Convert.ToInt32(hdfThirdPartyCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfThirdPartyCustomerID.Value),
                                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                                Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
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

                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt16(cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, (short)objLogin_Information.LoginUserID, (short)objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (DataSet)ViewState["PP_TJobDelivery_Detail"], null, out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, Convert.ToInt32(hdfThirdPartyCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfThirdPartyCustomerID.Value),
                                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),
                                Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text),
                                Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text),
                                Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text),
                                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["JobDeliveryTransactionNumber"] = varJobDeliveryTransactionNumber;
                                ViewState["JobDeliveryID"] = varJobDeliveryID;
                                ViewState["ReferenceID"] = varJobDeliveryReferenceID;

                                // if (objLogin_Information.LoginCompanyCode == "IDL")
                                {
                                    ExportToPDF(varJobDeliveryID, varJobDeliveryReferenceID, varJobDeliveryTransactionNumber);
                                }

                                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBackSave"] = true;
                                return;
                                // Clear_Page_Control(true);
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJobDeliveryTransactionNumber;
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
                    catch (Exception ex)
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
                        ViewState["ConfirmationPostBackSave"] = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

        private void ExportToPDF(int JobDeliveryID, int ReferenceID, string JobDeliveryTransactionNumber)
        {
            if (JobDeliveryTransactionNumber.Trim().Contains("/") == false)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();

                try
                {
                    if (objLogin_Information.LoginCompanyCode == "IDL")
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan_Bulk.rpt"));
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));
                    }

                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.JobDelivery);
                    string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    string CurrentMonth = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("MMMM");
                    string CurrentYear = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("yyyy");
                    string CurrentDate = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("dd");

                    string filName = "";
                    string AzurePath = "";

                    int varError_Number;
                    string PhysicalfolderPath = Path.Combine(folderPath, CurrentYear, CurrentMonth, CurrentDate);


                    filName = PhysicalfolderPath + "/" + JobDeliveryTransactionNumber.ToUpper() + ".PDF";
                    AzurePath = Path.Combine(CurrentYear, CurrentMonth, CurrentDate);

                    DataSet dsNew = new DataSet();
                    DataTable dtNew = new DataTable();
                    dtNew.Columns.Add("JobDeliveryID", typeof(int));
                    dtNew.Columns.Add("ReferenceID", typeof(int));
                    dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
                    dsNew.Tables.Add(dtNew);
                    dsNew.Tables[0].TableName = "Challan";

                    DataRow dr = dtNew.NewRow();
                    dr["JobDeliveryID"] = JobDeliveryID;
                    dr["ReferenceID"] = ReferenceID;
                    dr["JobDeliveryTransactionNumber"] = JobDeliveryTransactionNumber;

                    dtNew.Rows.Add(dr);

                    myReportDocument = objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk_Export(Session, this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    objLogin_Information.LoginUserID,
                                    JobDeliveryID, objLogin_Information.LoginCompanyID,
                                    ReferenceID,
                                    Convert.ToString(dsNew.DataSetName),
                                    Convert.ToString(dsNew.Tables[0].TableName),
                                    false, 0, 0, dsNew);


                    if (File.Exists(filName))
                        File.Delete(filName);

                    if (!System.IO.Directory.Exists(PhysicalfolderPath))
                    {
                        System.IO.Directory.CreateDirectory(PhysicalfolderPath);
                    }

                    myReportDocument.Refresh();
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.JobDelivery, filName, AzurePath, "");

                    string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                    

                    varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(JobDeliveryTransactionNumber, filName, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (int)BL_Common.Common.Enum_FolderID.JobDelivery);



                    myReportDocument.Close();
                    myReportDocument.Dispose();
                }

                catch (Exception ex)
                {
                    myReportDocument.Close();
                    myReportDocument.Dispose();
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
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobDeliveryNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate, 0);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate),
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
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
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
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
            Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, true);
            if (ViewState["PP_TJobDelivery_Detail"].ToString() != "")
            {
                if ((ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
                Set_Invoice_TCD();
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            DataSet MyDataSet = (ViewState["PP_TJobDelivery_Detail"] as DataSet);

            if (MyDataSet.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                {
                    int varJobEntryID, varJobEntryreferenceID;
                    varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobEntryID]);
                    varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdJobDelivery_JobEntryReferenceID]);
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                    //    varJobEntryID, varJobEntryreferenceID, 1) == true)
                    string varIsExist = "";
                    varIsExist = objWS_ProductionPlanning.PP_Common_Check_Referenceexist_Delete((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                        varJobEntryID, varJobEntryreferenceID, 1);
                    if (varIsExist != "")
                    {
                        ajxmngr.Alert(varIsExist);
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
                    Sql_MyDataSet = (DataSet)Session["PP_TJobDelivery_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    var varLoginUserID = objLogin_Information.LoginUserID;

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count;
                    int varDeletedJobDeliveryID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    //if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist_Delete((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                    //    varDeletedJobDeliveryID, varReferenceID, 0) == false)
                    string varIsExist = "";
                    varIsExist = (objWS_ProductionPlanning.PP_Common_Check_Referenceexist_Delete((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                        varDeletedJobDeliveryID, varReferenceID, 0));
                    if (varIsExist == "")
                    {

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            //varError_Number = new BL_Common.Form_Common_Method().Update_ALIGNER_CaseStatus(varDeletedJobDeliveryID, varReferenceID, (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, false);

                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Delete(varDeletedJobDeliveryID, varReferenceID, txtJobDeliveryNo.Text.Trim(), objLogin_Information.LoginUserID);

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
                    else
                    {
                        ajxmngr.Alert(varIsExist);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    ajxmngr.Alert(ex.Message);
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
                Set_Invoice_TCD();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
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
                Set_Invoice_TCD();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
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
                    Set_Invoice_TCD();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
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
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    if (objLogin_Information.LoginCompanyCode == "IDL")
                    {
                        cmbDeliverytype.SelectedValue = "1";
                        cmbDeliveryMode.SelectedValue = "2";
                    }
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
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void dsJobDeliveryMode_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsJobDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdJobDelivery_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdJobDelivery.DataSource = (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail];
                grdJobDelivery.DataSource = (DataSet)ViewState["PP_TJobDelivery_Detail"];
            }
        }

        protected void grdJobDelivery_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_JobDelivery"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail"];
                for (int i = 0; i < grdJobDelivery.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobDelivery, (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDeliveryDetail], pconst_grdJobDelivery_Edit, pconst_grdJobDelivery_Delete, i);
                }
                ViewState["SetReadOnlyColumn_JobDelivery"] = false;
            }

        }

        protected void grdJobDelivery_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobDelivery, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdJobDelivery);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).Attributes.Add("onfocus", "fireCommand_Barcode('" + grdJobDelivery.ID + "', '" + e.Item.ItemIndex + "', " + grdJobDelivery.Items.Count + " );");

                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryConfirmed].Controls[0] as CheckBox).Enabled = false;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                DeliveryMode_Changed(item);

                //GridColumnChange();

                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobDelivery_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobDelivery, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobDelivery_Remark].Controls[0] as TextBox));
                }

                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "fireCommand_Barcode", "fireCommand_Barcode('" + grdJobDelivery + "', '" + e.Item.ItemIndex + "', " + grdJobDelivery.Items.Count + " );", true);

            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJobDelivery_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJobDelivery_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobDelivery_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbGridDeliveryMode_SelectedIndexChanged);


                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);


                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPackedByGrid_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_PackedByCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourier_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourier_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDelivery_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDelivery.ID);

                }

            }
        }

        protected void grdJobDelivery_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (hdfGroupCustomerID.Value == "")
            {
                if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
                {
                    ajxmngr.Alert("Please Provide Group Customer.");
                }
                else
                {
                    ajxmngr.Alert("Please Provide Customer.");
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                e.Canceled = true;
                return;
            }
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
                ViewState["PP_TJobDelivery_Detail"] = null;
                ViewState["PP_TJobDelivery_Detail"] = (ViewState["PP_TJobDelivery_Detail_Original"] as DataSet).Copy();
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
                    ViewState["RefDocReferenceID"] = grdJobDelivery.Items[e.Item.ItemIndex][pconst_grdJobDelivery_JobEntryReferenceID].Text;
                    ViewState["RefDocID"] = grdJobDelivery.Items[e.Item.ItemIndex][pconst_grdJobDelivery_JobEntryID].Text;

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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        e.Canceled = true;
                        return;
                    }
                    else if (cmbDeliverytype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
                        e.Canceled = true;
                        return;
                    }
                    else if (Convert.ToInt16(cmbDeliverytype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                    {
                        if (hdfGroupCustomerID.Value == "")
                        {
                            ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                            e.Canceled = true;
                            return;
                        }
                    }
                    //else if (cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                    //    e.Canceled = true;
                    //}
                    else
                    {
                        if (grdJobDelivery.EditItems.Count != 0 || grdJobDelivery.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail"];
                ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyEmployeeCode.ToString()), out My_DataRow
            //    , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_DeliveryBoyEmployeeCode.ToString()), out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.TwentyOne, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                }
            }

        }

        protected void txtPackedByGrid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_PackedByCode.ToString()), out My_DataRow
            //    , (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_PackedByCode.ToString()), out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            (varGridEditableItem[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox));
                }
                else
                {
                    //(varGridEditableItem[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox).Value = 0;
                    //(varGridEditableItem[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox).Text = "";
                    //(varGridEditableItem[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Remark].Controls[0] as TextBox));
                }
            }

        }


        protected void txtCourier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_CourierCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdJobDelivery_CourierIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobDelivery_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobDelivery_CourierIDComp].Controls[0] as RadNumericTextBox).Text == "")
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox));
            }


        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                // System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
                //if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), true, false);
                //}
                //else
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), false, false);
                //}
                string CaseNotAvailable = "";
                DataSet ds = new DataSet();
                ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDeliveryProcessCompleted(objLogin_Information.LoginUserID,
                    objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value),
                    Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate),
                    out CaseNotAvailable);

                ViewState["ds"] = ds;


                if (CaseNotAvailable != "")
                {
                    ajxmngr.Alert(CaseNotAvailable);
                    (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_TransactionDate].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Source].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    return;
                }
                else
                {
                    if (ds != null && ds.Tables[0].Rows.Count > 0)
                    {
                        (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["JobEntryReferenceID"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_TransactionDate].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["TransactionDate"].ToString();


                        (varGridEditableItem[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["Customer"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["ProductID"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["ProductCode"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["Product"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = ds.Tables[0].Rows[0]["JobDesignID"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["JobDesignCode"].ToString();
                        (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["JobDesign"].ToString();

                        (varGridEditableItem[pconst_grdJobDelivery_Source].Controls[0] as TextBox).Text = ds.Tables[0].Rows[0]["Source"].ToString();
                    }
                }

                if ((varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Customer].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_TransactionDate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_Source].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox));
                }
                else
                {
                    // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "fireCommand_Barcode", "fireCommand_Barcode(" + grdJobDelivery + ", " + varGridEditableItem.ItemIndex + ", " + grdJobDelivery.Items.Count + " );", true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox));
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if (Convert.ToInt32((varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, 0, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, "", (sender as TextBox).Text, Convert.ToInt32(hdfGroupCustomerID.Value == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), true, false);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, 0, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, "", (sender as TextBox).Text, 0, false, true);
                }
                (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                if ((varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = "";
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox));
                    }
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox));
            }
        }

        protected void txtJobDesign_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, "", (sender as TextBox).Text, Convert.ToInt32(hdfGroupCustomerID.Value == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), true, false);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, "", (sender as TextBox).Text, 0, false, true);
                }
                (varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                if ((varGridEditableItem[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_MobileNumber].Controls[0] as TextBox));
                }

                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));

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
                cmbNumberingType.Items.Clear();
                //  cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                hdfNumberingTypeID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtJobDeliveryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow);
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
            else
            {
                if (txtJobDeliveryNo.Text != "")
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
            }

        }

        //protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        //{
        //    if (hdfOrganizationUnitID.Value != "")
        //    {
        //        if (cmbDeliverytype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            DataRow My_DataRow;

        //            if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
        //            {
        //                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(),false, true, false, 0, 0);
        //            }
        //            else
        //            {
        //                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(),false, false, false, 0, 0);
        //            }
        //            ViewState["ImageButtonClicked"] = false;
        //            hdfCustomerID.Value = My_DataRow["ID"].ToString();
        //            txtCustomerCode.Text = My_DataRow["Code"].ToString();
        //            txtCustomerDescription.Text = My_DataRow["Description"].ToString();

        //            if (hdfCustomerID.Value != "")
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //            }
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode); 
        //    }
        //}

        protected void txtGroupCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                if ((hdfGroupCustomerID.Value != "") && ((grdJobDelivery.Items.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true)))
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Customer"] = true;
                    return;
                }

                DataRow My_DataRow;
                if (Convert.ToByte(cmbDeliverytype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local))
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false, false, false, 0, 0);
                }
                else
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false, true, false, 0, 0);
                }
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false,true, false, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfGroupCustomerID.Value = My_DataRow["ID"].ToString();
                txtGroupCustomerCode.Text = My_DataRow["Code"].ToString();
                txtGroupCustomerDescription.Text = My_DataRow["Description"].ToString();
                ViewState["CustomerCode"] = My_DataRow["Code"].ToString();
                hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
                cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"].ToString();
                if (My_DataRow["CurrencyID"].ToString() != "" && My_DataRow["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.Enabled = false;
                    if (Convert.ToByte(My_DataRow["CurrencyID"]) == objLogin_Information.LocalCurrencyID)
                    {
                        txtExchangeRate.Text = "1";
                        txtExchangeRate.ReadOnly = true;
                    }
                    else
                    {
                        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                        txtExchangeRate.ReadOnly = false;
                    }
                }
                else
                {
                    cmbCurrency.Enabled = true;
                    txtExchangeRate.Text = "";
                    txtExchangeRate.ReadOnly = false;
                }
                if (hdfGroupCustomerID.Value != "")
                {
                    hdfDeliveryZoneID.Value = new BL_Common.Form_Common_Method().Get_Customer_City(Convert.ToInt32(hdfGroupCustomerID.Value)).ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtThirdPartyCustomerCode);
                }
                else
                {
                    hdfDeliveryZoneID.Value = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                }
            }

            else
            {
                txtGroupCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtThirdPartyCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtThirdPartyCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtThirdPartyCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtThirdPartyCustomerCode.Text.ToString(), false, false, false, 0, 0);

                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtGroupCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtGroupCustomerCode.Text.ToString(), false,true, false, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfThirdPartyCustomerID.Value = My_DataRow["ID"].ToString();
                txtThirdPartyCustomerCode.Text = My_DataRow["Code"].ToString();
                txtThirdPartyCustomerDescription.Text = My_DataRow["Description"].ToString();
                hdfThirdPartyBranchID.Value = My_DataRow["BranchID"].ToString();

                if (hdfThirdPartyCustomerID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtThirdPartyCustomerCode);
                }
            }

            else
            {
                txtThirdPartyCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
            txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
            txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

            if (hdfoutgoingcourierid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
            }
        }

        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
            //    , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.TwentyOne, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }


        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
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
                if (cmbDeliverytype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
                }
            }
        }

        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DeliveryModeChange();

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

            //if (((cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            //    || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdJobDelivery.Items.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true)))
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_DeliveryMode"] = true;
            //    return;
            //}
            //else
            //{
            //    DeliveryModeChange();
            //    //GridColumnChange();
            //    ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;
            //}

        }

        private void DeliveryTypeChange()
        {
            if (cmbDeliverytype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //hdfGroupCustomerID.Value = "";
                //txtGroupCustomerCode.Text = "";
                //txtGroupCustomerDescription.Text = "";
                //lblGroupCustomerCode.Font.Bold = false;


                txtGroupCustomerCode.ReadOnly = false;
                imgbtnGroupCustomerCode.Enabled = true;
                rqfvGrpCustomer.Enabled = true;
                rqfvGrpCustomerGetDetail.Enabled = true;
                lblGroupCustomerCode.Font.Bold = true;

                if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
                {
                    lblGroupCustomerCode.Text = "Grp customer";
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CustomerCode].Display = true;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Customer].Display = true;
                    rqfvGrpCustomer.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                    rqfvGrpCustomerGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                }
                else // if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local)))
                {
                    lblGroupCustomerCode.Text = "Customer";
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_CustomerCode].Display = false;
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_Customer].Display = false;

                    rqfvGrpCustomer.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                    rqfvGrpCustomerGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                }
            }
            else
            {
                txtGroupCustomerCode.ReadOnly = true;
                imgbtnGroupCustomerCode.Enabled = false;
                rqfvGrpCustomer.Enabled = false;
                rqfvGrpCustomerGetDetail.Enabled = false;
                txtGroupCustomerCode.Font.Bold = false;
            }
        }

        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtOutgoingcourier.ReadOnly = false;
                imgbtnCourier.Enabled = true;
                txtOutgoingCourierAWBNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                btnChangeTrackingNo.Enabled = true;
                SearchDefaultCourier();
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnDeliveryBoyEMP.Enabled = true;
                btnChangeTrackingNo.Enabled = false;
            }
            else
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                btnChangeTrackingNo.Enabled = false;
            }
        }

        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee].Display = true;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_MobileNumber].Display = true;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode].Display = true;
            }
            else
            {
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee].Display = false;
                grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_MobileNumber].Display = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode].Display = true;
                }
                else
                {
                    grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode].Display = false;
                }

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

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOutgoingcourier_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }

        protected void imgbtnJobdeliveryno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDeliveryNo_TextChanged(sender, e);
        }
        //protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCustomerCode_TextChanged(sender, e);
        //}

        protected void imgbtnGroupCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnThirdPartyCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtThirdPartyCustomerCode_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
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
                                    (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                                    grdJobDelivery.Rebind();
                                    DeliveryTypeChange();
                                }
                                else
                                {
                                    cmbDeliverytype.SelectedValue = ViewState["cmbDeliverytype_Old"].ToString();

                                }
                                ViewState["ConfirmationPostBack"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDeliverytype.ID.ToString(), false);
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Clear();
                                    grdJobDelivery.Rebind();
                                    txtGroupCustomerCode_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtGroupCustomerCode.Text = ViewState["CustomerCode"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtGroupCustomerCode.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdJobDelivery.ID.ToString(), false);
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DeliveryMode"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    for (int i = 0; i < (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                    {
                                        (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                        (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployeeCode] = "";
                                        (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee] = "";
                                        (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdJobDelivery_ColIndex_MobileNumber] = "";

                                    }
                                    grdJobDelivery.Rebind();

                                    DeliveryModeChange();
                                    //GridColumnChange();
                                }
                                else
                                {
                                    cmbDeliveryMode.SelectedValue = ViewState["cmbDeliveryMode_Old"].ToString();

                                }
                                ViewState["ConfirmationPostBack_DeliveryMode"] = false;
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBackSave"]) == true)
                            {
                                if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobDeliveryTransactionNumber"];
                                    btnPrint_Click(sender, e);
                                    Clear_Page_Control(true);
                                }
                                else
                                {
                                    Clear_Page_Control(true);
                                    if (objLogin_Information.LoginCompanyCode == "IDL")
                                    {
                                        cmbDeliverytype.SelectedValue = "1";
                                        cmbDeliveryMode.SelectedValue = "2";
                                    }
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobDeliveryTransactionNumber"];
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_JobEntryNo)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CustomerCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Customer].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobEntryNo].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDeliveryModeID].Controls[0] as RadComboBox));
                                                        }

                                                    }

                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_ProductCode)
                                                    {
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }

                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_JobDesignCode)
                                                    {
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox);
                                                        varControlArrayList.Add(null);
                                                        varControlArrayList.Add(null);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_MobileNumber].Controls[0] as RadNumericTextBox));
                                                        }
                                                    }
                                                    Session["grdJobDelivery_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                            }
                                        }

                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_DeliveryBoyEmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                                        hdfSearchComponent.Value = "";
                                                        Session["grdJobDelivery_Row"] = null;
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    //if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_DeliveryBoyEmployee)
                                                    //{
                                                    //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                                    //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                    //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                    //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    //    hdfSearchComponent.Value = "";
                                                    //    Session["grdJobDelivery_Row"] = null;
                                                    //}
                                                    // Session["grdJobDelivery_Row"] = null;
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                                varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                                varControlArrayList.Add(txtDeliveryBoyEMP);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);//Result_Pattern_1
                                                if (hdfDeliveryBoyEMPID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_PackedByCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length); //Result_Pattern_1
                                                        hdfSearchComponent.Value = "";
                                                        Session["grdJobDelivery_Row"] = null;
                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedBy].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtPackedByCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPackedByID);
                                                varControlArrayList.Add(txtPackedByCode);
                                                varControlArrayList.Add(txtPackedBy);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);//Result_Pattern_1
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                }
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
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
                                                    cmbNumberingType.Items.Clear();
                                                    cmbNumberingType.DataBind();


                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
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
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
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

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {

                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdJobDelivery.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDelivery_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_CourierCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierIDComp].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Session["grdJobDelivery_Row"] = null;

                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierIDComp].Controls[0] as RadNumericTextBox).Text == "")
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
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox));
                                                        }

                                                    }
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtOutgoingcourier.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfoutgoingcourierid);
                                                varControlArrayList.Add(txtOutgoingcourier);
                                                varControlArrayList.Add(txtOutgoingdescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfoutgoingcourierid.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfGroupTCDID.Value != "")
                                                {
                                                    Set_Invoice_TCD();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                                                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                    txtTCDAmount.Text = "";
                                                    txtDiscount.Text = "";
                                                    txtNetAmount.Text = (
                                                    (
                                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)) -
                                                    (
                                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                                    ).ToString();

                                                    grdInvoiceTCD.Rebind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {

                                            //if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            //{
                                            //    varControlArrayList.Add(hdfCustomerID);
                                            //    varControlArrayList.Add(txtCustomerCode);
                                            //    varControlArrayList.Add(txtCustomerDescription);
                                            //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            //    if (hdfCustomerID.Value == "")
                                            //    {
                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            //    }
                                            //    else
                                            //    {
                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                            //    }
                                            //}

                                            if (varSearchComponent[2].ToString() == txtGroupCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupCustomerID);
                                                varControlArrayList.Add(txtGroupCustomerCode);
                                                varControlArrayList.Add(txtGroupCustomerDescription);
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(cmbCurrency);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_28, varSearchComponent.Length);

                                                if (hdfGroupCustomerID.Value == "")
                                                {
                                                    hdfDeliveryZoneID.Value = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
                                                }
                                                else
                                                {
                                                    hdfDeliveryZoneID.Value = new BL_Common.Form_Common_Method().Get_Customer_City(Convert.ToInt32(hdfGroupCustomerID.Value)).ToString();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                                                }
                                                if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
                                                {
                                                    cmbCurrency.Enabled = false;
                                                    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                    {
                                                        txtExchangeRate.Text = "1";
                                                        txtExchangeRate.ReadOnly = true;
                                                    }
                                                    else
                                                    {
                                                        txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                                                        txtExchangeRate.ReadOnly = false;
                                                    }
                                                }
                                                else
                                                {
                                                    cmbCurrency.Enabled = true;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtThirdPartyCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfThirdPartyCustomerID);
                                                varControlArrayList.Add(txtThirdPartyCustomerCode);
                                                varControlArrayList.Add(txtThirdPartyCustomerDescription);
                                                varControlArrayList.Add(hdfThirdPartyBranchID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_28, varSearchComponent.Length);

                                                if (hdfThirdPartyCustomerID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtThirdPartyCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                }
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_JobDesign].Controls[0] as TextBox), e);
                    }
                }
                if ((varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_DeliveryBoyEmployee].UniqueName.ToString()))
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox), e);
                        }
                    }
                }
                if ((varGridSearchComponent[3] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[3]) == HttpUtility.UrlEncode(grdJobDelivery.Columns[pconst_grdJobDelivery_ColIndex_PackedByCode].UniqueName.ToString()))
                {
                    txtPackedByGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_PackedByCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_CourierCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Courier].Controls[0] as TextBox), e);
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


        protected void btnChangeTrackingNo_Click(object sender, EventArgs e)
        {
            if (txtOutgoingCourierAWBNo.Text != "")
            {
                if ((grdJobDelivery.EditItems.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                    return;
                }
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobDelivery_Detail"] as DataSet);
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobDelivery_JobDeliveryModeID.Remove(pconst_grdJobDelivery_JobDeliveryModeID.Length - 1)]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobDelivery_OutgoingCourierAWBNo] = txtOutgoingCourierAWBNo.Text.Trim();
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobDelivery_Edit] = true;
                        }
                    }
                    ViewState["PP_TJobDelivery_Detail"] = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.Rebind();
                }
            }

        }

        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
            objWS_ProductionPlanning.Dispose();
        }
        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                Set_Invoice_TCD();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartDate);
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtTCDAmount.Text = "";
                txtDiscount.Text = "";
                txtNetAmount.Text = (
                                 (
                                 Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                 Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)) -
                                 (
                                  Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                 ).ToString();


                grdInvoiceTCD.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }

        }
        private void Set_Invoice_TCD()
        {
            if (Session["Common_Invoice_TCD_DataSet"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpJobDate.SelectedDate == null)
                {
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }

                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtNetAmount.Text = (
                                     (
                                     Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)) -
                                     (
                                      Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                     ).ToString();
                }
                else
                {
                    //Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtDiscount.Text = "";
                    txtNetAmount.Text = "";

                    txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)) -
                                    (
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                }
                grdInvoiceTCD.Rebind();
                objWS_General.Dispose();
            }
        }
        #region Update_Into_TCD_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if (Convert.ToInt32((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDID]) == Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                        {
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Supplier] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Remark] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text;
                        }
                    }
                }
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            return returnVal;
        }

        #endregion


        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    {
                        grdInvoiceTCD.Items[i].Edit = true;
                    }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
        }
        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0, varTotalDiscountAmount = 0;
            if ((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                    }
                    else
                    {
                        varTotalDiscountAmount = varTotalDiscountAmount + Convert.ToDecimal(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                    }
                }
                txtTCDAmount.Text = (varTotalAmount).ToString();
                txtDiscount.Text = varTotalDiscountAmount.ToString();

                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)) -
                                    (
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                                    ).ToString();
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;

                }

            }


        }
        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

            }
        }
        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToInt32(ViewState["CustomerInvoiceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion
        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            }
            grdInvoiceTCD.Rebind();
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {
            Update_Into_TCD_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text)) -
                                    (
                                     Convert.ToDecimal(txtDiscount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscount.Text))
                   + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            grdInvoiceTCD.Rebind();
            objWS_General.Dispose();
        }
        protected void txtGeneralLedgerAccount_TextChanged(object sender, EventArgs e)
        {
            // GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }
        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                ReportDocument myReportDocument = new ReportDocument();

                if (objLogin_Information.LoginCompanyCode == "Solitaire Smile")
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan_SS.rpt"));
                }
                else if (objLogin_Information.LoginCompanyCode == "IDL")
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan_Bulk.rpt"));
                }
                else
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));
                    try
                    {
                        string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                        LogoFolderPath = "/OULogo/";
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                    }
                    catch (Exception)
                    {

                    }
                }

                string varInvoiceNo = txtJobDeliveryNo.Text;

                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments);
                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
                string filName = folderPath + varInvoiceNo.ToUpper() + ".PDF";

                string AzurePath = CurrentYear + "/" + CurrentMonth + "/";

                if (!System.IO.Directory.Exists(folderPath))
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }
                if (varInvoiceNo.Trim().Contains("/") == false)
                {

                    try
                    {
                        if (objLogin_Information.LoginCompanyCode == "IDL")
                        {
                            DataSet dsNew = new DataSet();
                            DataTable dtNew = new DataTable();
                            dtNew.Columns.Add("JobDeliveryID", typeof(int));
                            dtNew.Columns.Add("ReferenceID", typeof(int));
                            dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
                            dsNew.Tables.Add(dtNew);
                            dsNew.Tables[0].TableName = "Challan";

                            DataRow dr = dtNew.NewRow();
                            dr["JobDeliveryID"] = Convert.ToInt32(ViewState["JobDeliveryID"]);
                            dr["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);
                            dr["JobDeliveryTransactionNumber"] = txtJobDeliveryNo.Text.Trim();

                            dtNew.Rows.Add(dr);

                            myReportDocument = objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk_Export(Session, this, myReportDocument,
                                            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                            objLogin_Information.LoginUserID,
                                            Convert.ToInt32(ViewState["JobDeliveryID"]), objLogin_Information.LoginCompanyID,
                                            Convert.ToInt32(ViewState["ReferenceID"]),
                                            Convert.ToString(dsNew.DataSetName),
                                            Convert.ToString(dsNew.Tables[0].TableName),
                                            false, 0, 0, dsNew);
                        }
                        else
                        {
                            myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_TJobDelivery(Session, this, myReportDocument,
                            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["JobDeliveryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]),
                            objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0, (null as DataSet), (null as DataSet));
                        }
                        if (File.Exists(filName))
                            File.Delete(filName);

                        myReportDocument.Refresh();
                        myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                        // Azure Start 
                        new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments, filName, AzurePath, "");
                        //Azure End

                        //sudhir
                        BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                        documentFilesDTO.DocumentID = 0;
                        documentFilesDTO.VersionNumber = 1;
                        documentFilesDTO.RelatedVersionID = 1;
                        documentFilesDTO.RelatedVersionNumber = 1;
                        documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments;
                        documentFilesDTO.StatusID = 1;
                        documentFilesDTO.Description = null;
                        documentFilesDTO.FileName = varInvoiceNo;
                        documentFilesDTO.VirtualFilePath = null;
                        documentFilesDTO.PhysicalFilePath = folderPath;
                        documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                        documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                        documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                        documentFilesDTO.LastUpdatedOn = DateTime.Now;
                        documentFilesDTO.IsDeleted = false;
                        documentFilesDTO.PublishOn = DateTime.Now;
                        documentFilesDTO.ExpirationOn = DateTime.Now;
                        documentFilesDTO.FileSize = "0";
                        documentFilesDTO.FileType = "pdf";
                        documentFilesDTO.UploadedFileName = txtJobDeliveryNo.Text;
                        documentFilesDTO.TransactionNumber = txtJobDeliveryNo.Text;
                        Guid emailAttachmentID = Guid.NewGuid();
                        documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                        new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                        SendMail(emailAttachmentID);
                    }
                    catch (Exception ex)
                    {

                        myReportDocument.Close();
                        myReportDocument.Dispose();
                        ajxmngr.Alert(ex.Message);
                        return;
                    }
                }

                myReportDocument.Close();
                myReportDocument.Dispose();
                ajxmngr.Alert("Email Sent Successfully.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
        }

        protected void SendMail(Guid emailAttachmentID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet JobDelivery_Detail_DataSet;
            JobDelivery_Detail_DataSet = (ViewState["PP_TJobDelivery_Detail"] as DataSet);

            int varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService;

            DateTime dt = Convert.ToDateTime(dtpJobDate.SelectedDate);
            string InvoiceDate = dt.ToShortDateString();

            DataView view = new DataView(JobDelivery_Detail_DataSet.Tables[0]);
            DataTable distinctValues = view.ToTable(true, "JobEntryNo");

            string varCount = NumbersToWords(distinctValues.Rows.Count);

            if (JobDelivery_Detail_DataSet != null)
            {
                DataSet setupForOU = new DataSet();
                setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo.Text, null);
                string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);

                string EmailMessageTemplate = string.Empty;
                EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageTextSender((short)varSoftwareSubComponentID);
                if (!String.IsNullOrEmpty(EmailMessageTemplate))
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<count>>", varCount);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CourierName>>", (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[0]["Courier"].ToString());
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<TrackingNo>>", (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[0]["OutgoingCourierAWBNo"].ToString());
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<InvoiceDate>>", InvoiceDate);
                }
                //Database insertion code
                BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

                objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                objEmailTransactionDTO.EmailCC = "";
                objEmailTransactionDTO.EmailBcc = "";
                objEmailTransactionDTO.Subject = "Shipment sent - " + (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[0]["Courier"].ToString() + " Tracking No. " + (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[0]["OutgoingCourierAWBNo"].ToString() + " - " + InvoiceDate;
                objEmailTransactionDTO.MessageText = EmailMessageTemplate;
                objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
                objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objEmailTransactionDTO.Status = 0;
                objEmailTransactionDTO.EmailTypeID = 1;
                objEmailTransactionDTO.SituationCode = (short)3071;
                objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID; //objLogin_Information.LoginOrganizationUnitID;
                objEmailTransactionDTO.SituationDescription = "Job Delivered";
                objEmailTransactionDTO.TransactionNumber = txtJobDeliveryNo.Text;
                objEmailTransactionDTO.CustomerID = Convert.ToInt32(hdfThirdPartyCustomerID.Value == "" ? hdfGroupCustomerID.Value : hdfThirdPartyCustomerID.Value);
                objEmailTransactionDTO.BranchID = (Convert.ToInt32(hdfThirdPartyBranchID.Value == "" ? "0" : hdfThirdPartyBranchID.Value) == 0 ? Convert.ToInt32(hdfCustomerBranchID.Value == "" ? "0" : hdfCustomerBranchID.Value) : Convert.ToInt32(hdfThirdPartyBranchID.Value == "" ? "0" : hdfThirdPartyBranchID.Value));
                objEmailTransactionDTO.JobEntryNo = txtJobDeliveryNo.Text;
                objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                objEmailTransactionDTO.DoctorID = 0;//Convert.ToInt32(JobDelivery_Detail_DataSet.Tables[0].Rows[0]["DoctorID"]);
                objEmailTransactionDTO.IsManual = true;
                BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                // update Document_Files with emailAttachmentID wehre 27 and transa/..
                if (objEmailTransactionDTO.EmailAttachmentsID != null)
                {
                    BL_Common.Form_Common_Method.Update_Document_Files(objEmailTransactionDTO, (int)BL_Common.Common.Enum_FolderID.JobDeliveryDocuments, txtJobDeliveryNo.Text);
                }

            }
        }
        public static string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                return "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0)
                        if (t == 0)
                            sb.Append(words0[u]);
                        else if (t == 1)
                            sb.Append(words1[u]);
                        else
                            sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }
        protected void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            if (txtExchangeRate.Text == "0" || txtExchangeRate.Text == " ")
            {
                ajxmngr.Alert("Exchange rate should be greater than zero");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                txtExchangeRate.Text = "";
            }
            else
            {
                //Get_Base_Amount();
                //grdInvoiceInformation.Rebind();
            }
        }
        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(e.Value) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = "1";
                txtExchangeRate.ReadOnly = true;
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }



        protected void imgbtnPackedBy_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPackedByCode_TextChanged(sender, e);
        }

        protected void txtPackedByCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtPackedByCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPackedByCode.ID, out My_DataRow
            //    , (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtPackedByCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPackedByCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            ViewState["ImageButtonClicked"] = false;
            hdfPackedByID.Value = My_DataRow["ID"].ToString();
            txtPackedByCode.Text = My_DataRow["Code"].ToString();
            txtPackedBy.Text = My_DataRow["Description"].ToString();

            if (hdfPackedByID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackedByCode);
            }
        }
    }
}
