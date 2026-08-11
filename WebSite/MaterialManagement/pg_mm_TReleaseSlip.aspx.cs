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
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TReleaseSlip : System.Web.UI.Page
    {
        //*** Replace MM_TReleaseSlip With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TReleaseSlip = 0;
        const byte pconstDataSet_Table_MM_TReleaseSlipDetail = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_ReleaseSlipDetailID = "ReleaseSlipDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_ReleaseSlipID = "ReleaseSlipID";
        const string pconst_grdItemInformation_ContractDetailID = "ContractDetailID";
        const string pconst_grdItemInformation_ContractReferenceID = "ContractReferenceID";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_ContractUnits = "ContractUnits";
        const string pconst_grdItemInformation_ContractBalanceUnits = "ContractBalanceUnits";
        const string pconst_grdItemInformation_ReleaseSlipUnits = "ReleaseSlipUnits#";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";
        const string pconst_grdItemInformation_PriceList = "PriceList$$";
        const string pconst_grdItemInformation_Rate = "Rate#";
        const string pconst_grdItemInformation_StandardCost = "Cost";
        const string pconst_grdItemInformation_Amount = "Amount#";
        const string pconst_grdItemInformation_Amount_Not_Compulsory = "Amount";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdItemInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdItemInformation_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WarehouseCode = "WarehouseCode@";
        const string pconst_grdItemInformation_Warehouse = "Warehouse$$";
        const string pconst_grdItemInformation_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemInformation_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdItemInformation_GroupTCD = "GroupTCD$$";
        const string pconst_grdItemInformation_ItemTCD = "ItemTCD";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";

        const string pconst_grdItemInformation_RequiredDate_TextBoxID = "txtRequiredDate";
        const string pconst_grdItemInformation_RequiredDate_CalenderID = "calRequiredDate";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_ReleaseSlipDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_ReleaseSlipID = 5;
        const int pconst_grdItemInformation_ColIndex_ContractDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_ContractReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_ItemID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 9;
        const int pconst_grdItemInformation_ColIndex_Item = 10;
        const int pconst_grdItemInformation_ColIndex_UOMID = 11;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 12;
        const int pconst_grdItemInformation_ColIndex_UOM = 13;
        const int pconst_grdItemInformation_ColIndex_ContractUnits = 14;
        const int pconst_grdItemInformation_ColIndex_ContractBalanceUnits = 15;
        const int pconst_grdItemInformation_ColIndex_ReleaseSlipUnits = 16;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 17;
        const int pconst_grdItemInformation_ColIndex_PriceListCode = 18;
        const int pconst_grdItemInformation_ColIndex_PriceList = 19;
        const int pconst_grdItemInformation_ColIndex_Rate = 20;
        const int pconst_grdItemInformation_ColIndex_Amount = 21;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 22;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 23;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 24;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 25;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 26;
        const int pconst_grdItemInformation_ColIndex_NetRate = 27;
        const int pconst_grdItemInformation_ColIndex_StandardCost = 28;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 29;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 30;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 31;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 32;
        const int pconst_grdItemInformation_ColIndex_WarehouseID = 33;
        const int pconst_grdItemInformation_ColIndex_WarehouseCode = 34;
        const int pconst_grdItemInformation_ColIndex_Warehouse = 35;
        const int pconst_grdItemInformation_ColIndex_GroupTCDID = 36;
        const int pconst_grdItemInformation_ColIndex_GroupTCDCode = 37;
        const int pconst_grdItemInformation_ColIndex_GroupTCD = 38;
        const int pconst_grdItemInformation_ColIndex_ItemTCD = 39;
        const int pconst_grdItemInformation_ColIndex_Remark = 40;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 41;
        const int pconst_grdItemInformation_ColIndex_Createdby = 42;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 43;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 44;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 45;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 46;

        //******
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
        const string pconst_grdInvoiceTCD_TCDLevelID = "TCDLevelID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_TCDType = 5;
        const int pconst_grdInvoiceTCD_ColIndex_HasEffectOnNetRate = 6;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 7;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 8;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 9;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 10;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 14;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 17;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 19;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 20;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 21;
        const int pconst_grdInvoiceTCD_ColIndex_TCDLevelID = 22;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvPurchaseOrganizationCode.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvReleaseSlipNo.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReleaseSlipDate.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfcmbStatus.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvContractPONo.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvtxtPayTermCode.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvShortCloseReason.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString();
                //rqfvOrganizationUnitCode.ErrorMessage = (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TReleaseSlip_DataSet"] == null ? null : (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TReleaseSlip_DataSet"] == null ? null : (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TReleaseSlip_Detail"];

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$ Check Privileges
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReleaseSlipDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblReleaseSlipDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_UOMID, pconst_grdItemInformation_ColIndex_ReleaseSlipUnits, pconst_grdItemInformation_ColIndex_OrganizationUnitID, pconst_grdItemInformation_ColIndex_WarehouseID) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                                
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] = SQL_MyDataSet_MultiLanguage_Information;

                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (ViewState["MM_TReleaseSlip_DataSet"] as DataSet);
                    if (Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["ContractID"]) || Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["ContractReferenceID"]))
                    {
                        ViewState["RecordToBeDeleted"] = true;
                    }
                    else
                    {
                        ViewState["RecordToBeDeleted"] = false;
                    }
                }

                if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.ShortClose)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    //if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_tschedulingagreement_shortclosereason, Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value)) == true)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    //else
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                //<< validation related to compulsury fields
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReleaseSlipUnits.Remove(pconst_grdItemInformation_ReleaseSlipUnits.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReleaseSlipUnits, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)])) == 0)
                        {
                            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Amount_Not_Compulsory])) == 0)
                        {
                            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Amount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToByte(hdfPurchasingOrganizationLevelID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]) == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnit, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }



                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    objWS_Common = new WS_DentaSoft.WS_Common();

                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TReleaseSlip_SavingValidations(Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), Convert.ToDateTime(txtReleaseSlipDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text))), Convert.ToDateTime(txtContractPODate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(txtContractPODate.Text)));

                    switch (varReturnValue)
                    {

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPOAmendment);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                            {
                                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }

                    varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                           Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_InvalidUser_Rights]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Supplier_Unavailable_OrgUnit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                    }

                    // << Check for item is deactivated or not ...............

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            decimal varReleaseSlipUnits = 0;
                            varReleaseSlipUnits = GetItemWiseSumOfQuantity(SQL_MyDataSet_Detail_Information, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]));
                            varReturnValue = 0;
                            varReturnValue = objWS_MaterialManagement.MM_TReleaseSlip_SavingValidations_Item(Session, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate])), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]), varReleaseSlipUnits, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseSlipUnits_Old"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReleaseSlipUnits_Old"].ToString()), txtContractPONo.Text, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)), 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID]), Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_UOMCode, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }





                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_PriceListCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_PriceList, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ItemCode, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());

                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnit, true);

                                        }
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        if (objLogin_Information.MultiLanguageSupported == true)
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_WarehouseCode, true);
                                        }
                                        else
                                        {
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Warehouse, true);

                                        }

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                    {
                                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReleaseSlipUnits, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }
                    }

                    ////<< to check non contracted items being released
                    //int varItemID = 0;
                    //bool varNonContractedItem = false;
                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //{
                    //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ContractDetailID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ContractReferenceID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //    {
                    //        varItemID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]);
                    //        for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                    //        {
                    //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_Delete]) == false && SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ContractDetailID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType && SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ContractReferenceID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    //            {
                    //                if (varItemID == Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_Delete]))
                    //                {
                    //                    varNonContractedItem = true;
                    //                    break;
                    //                }
                    //            }
                    //        }
                    //    }                      

                    //}
                    //if (varNonContractedItem == true)
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //}
                    ////>>

                }
                //$$ Grid Compulsory Column Validations

                // for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                //    {
                //        if (objWS_MaterialManagement.Check_Item_ISDeactivated(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID.Remove(pconst_grdItemInformation_ItemID.Length - 1)]), objLogin_Information.LoginCompanyID) == true)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }


                //        if (objWS_MaterialManagement.Check_MM_MUOM_Deactivate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)])) == true)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Select, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        if (objWS_Logistic.Admin_MOrganizationUnit_Check_Admin_MOrganizationUnit_deactivate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID])) == true)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        //if (objWS_WarehouseManagement.Check_WM_MWarehouse_Deactivate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID])) == true)
                //        //{
                //        //    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //        //     ViewState["Set_Edit_Delete_Column"]= true;
                //        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_WarehouseCode, true);
                //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //}

                //        if (objWS_Finance.Check_Admin_MCompany_Deactivate(objLogin_Information.LoginCompanyID) == true)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }


                //        if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID.Remove(pconst_grdItemInformation_PriceListID.Length - 1)])) == 0)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_PriceListCode, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                //        }
                //        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReleaseSlipUnits.Remove(pconst_grdItemInformation_ReleaseSlipUnits.Length - 1)])) == 0)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReleaseSlipUnits, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                //        }
                //        if (Convert.ToDecimal((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)])) == 0)
                //        {
                //            ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //             ViewState["Set_Edit_Delete_Column"]= true;
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                //        }
                //    }
                //}
            }

            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private decimal GetItemWiseSumOfQuantity(DataSet SQL_MyDataSet_Detail_Information, int ItemID)
        {
            decimal varReleasedTotalQty = 0;
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID=" + ItemID + "and Delete=" + false);
            //DataRow[] dr1 =SQL_MyDataSet_Detail_Information.Tables[0].Select("sum(ReleaseSlipUnits) where ItemID=" +ItemID);
            if (dr.Length > 0)
            {
                for (int i = 0; i < dr.Length; i++)
                {
                    varReleasedTotalQty = varReleasedTotalQty + Convert.ToDecimal(dr[i][pconst_grdItemInformation_ReleaseSlipUnits.Remove(pconst_grdItemInformation_ReleaseSlipUnits.Length - 1)]);
                }
            }
            return varReleasedTotalQty;

        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool Max_Amendment_No)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                ViewState["ReleaseSlipID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReleaseSlipID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();

                //hdfPurchaseOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"].ToString();
                txtPurchaseOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"].ToString();
                ViewState["PurchasingOrganizationCode"] = txtPurchaseOrganizationCode.Text;

                txtPurchaseOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"].ToString();
                txtPurchaseOrganizationCode.ReadOnly = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                }
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                cmbNumberingSystem.Enabled = false;
                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbAmendmentno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                txtReleaseSlipNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtReleaseSlipDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                Set_Calendar_Property(txtReleaseSlipDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[varRowCounter]["Transactiondate"]));
                
                txtReferenceEntryNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[varRowCounter]["EntryDate"]));
                
                hdfContractID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractID"].ToString();
                hdfContractReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractReferenceID"].ToString();
                txtContractPONo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractNo"].ToString();
                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractDate"]) == DBNull.Value || Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractDate"]) == objLogin_Information.NullDate)
                {
                    txtContractPODate.Text = "";
                }
                else
                {
                    txtContractPODate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractDate"].ToString()).ToShortDateString());
                }
                ViewState["RefDocNo_Old"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractNo"].ToString();
                ViewState["RefDocID_Old"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractID"].ToString();
                ViewState["RefDocRefID_Old"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractReferenceID"].ToString();

                //txtContractPODate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractDate"].ToString();
                txtContractType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Contracttype"].ToString();
                hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbCurrency.Enabled = false;
                txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString());
                hdfPayTermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                hdfShortCloseReasonID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtShortCloseReasonCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtShortCloseReason.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();
                hdfPurchaseOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"].ToString();
                hdfPurchasingOrganizationLevelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PurchaseOrganizationTypeID"].ToString();
                setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPOAmendment, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Common_Amendment, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo.Text.Trim(), (byte)BL_Common.Common.Enum_SituationID.None);
                Set_Control_Status_Wise();
                cmbPOAmendment.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractAmendmentNo"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                ViewState["ProperReference_GetDetail"] = true;
                Status_Changed();

                ViewState["Set_Edit_Delete_Column"]= true;
                ViewState["Detail_Info_Changed"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] = null;

                if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                }

                txtGrossAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Amount"].ToString();
                txtTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["TCDAmount"].ToString();
                txtDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"].ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["SuspenseAmount"].ToString();
                txtNetAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["NetAmount"].ToString();
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, pnlTCDAmount);
                
                Set_Blank_Values();
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                //*** Screen wise changes

                ActivateRelatedButtons();
                if (Max_Amendment_No == true)
                {
                    ViewState["AmendmentNo"] = Convert.ToByte(cmbAmendmentno.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count.ToString());

                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count.ToString());

                }
                cmbAmendmentno.Enabled = true;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }

        }

        #endregion

        #region  Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varSituationID, int varReleaseSlipID, int varReferenceID, int varContractID, int varContractReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TReleaseSlip_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TReleaseSlip_Search_Detail_Information(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, varReleaseSlipID, varReferenceID, varContractID, varContractReferenceID, true, true, varSituationID);

                    ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TReleaseSlip_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(byte varSituationID, int varReleaseSlipID, int varReferenceID, int varContractID, int varContractReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varSituationID, varReleaseSlipID, varReferenceID, varContractID, varContractReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TReleaseSlip_Detail"];
                    grdItemInformation.DataBind();
                    setGridColumnsAsPerTheLoginType();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["ReleaseSlipID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        #endregion

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalNetAmount = 0;
            double varItemWiseTotalTCDAmount = 0;
            double varItemwiseTotalDiscountAmount = 0;

            if ((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount_Not_Compulsory]);
                        varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemTCDAmount]);
                        varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemDiscountAmount]);
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalNetAmount.ToString());
                ViewState["GrossAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,varTotalNetAmount.ToString());
                //txtGrossAmount.Text = varTotalNetAmount.ToString();
            }

            if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varItemWiseTotalTCDAmount.ToString());
                ViewState["TotalItemTCDAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,varItemWiseTotalTCDAmount.ToString());
                //txtTotalItemTCDAmount.Text = varItemWiseTotalTCDAmount.ToString();
            }
            if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
            {
                e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varItemwiseTotalDiscountAmount.ToString());
                ViewState["TotalItemDiscountAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,varItemWiseTotalTCDAmount.ToString());
                //txtTotalItemDiscountAmount.Text = varItemwiseTotalDiscountAmount.ToString();
            }

        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_TReleaseSlip_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes ReferenceID
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReleaseSlipID"] = Convert.ToInt32(ViewState["ReleaseSlipID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtReleaseSlipNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractID"] = Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractReferenceID"] = Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractNo"] = txtContractPONo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtContractPODate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Contracttype"] = txtContractType.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtExchangerate.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtShortCloseReasonCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtShortCloseReason.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, pnlTCDAmount);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemTCDAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtAdjustmentAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtNetAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtDiscountAmount.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemDiscountAmount.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtSuspenseAmount.Text.Trim());

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TReleaseSlip_DataSet"] = Sql_MyDataSet;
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

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip) + ",'" + ViewState["ReleaseSlipID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip) + ",'" + ViewState["ReleaseSlipID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip) + ",'" + ViewState["ReleaseSlipID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes

                ViewState["ReleaseSlipID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                hdfReleaseSlipNo.Value = "";
                txtReleaseSlipNo.Text = "";
                txtReleaseSlipDate.Text = "";
                txtReferenceEntryNo.Text = "";
                txtEntryDate.Text = "";
                hdfContractID.Value = "";
                hdfContractReferenceID.Value = "";
                txtContractPONo.Text = "";
                txtContractPONo.ReadOnly = false;
                imgbtnContractPONo.Enabled = true;
                txtContractPODate.Text = "";
                hdfContracttypeID.Value = "";
                txtContractType.Text = "";
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangerate.Text = "";
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";
                txtRemark.Text = "";
                hdfShortCloseReasonID.Value = "";
                txtShortCloseReasonCode.Text = "";
                txtShortCloseReason.Text = "";
                rqfvShortCloseReason.Enabled = false;
                lblShortCloseReason.Font.Bold = false;
                txtShortCloseReasonCode.ReadOnly = true;
                imgbtnShortCloseReason.Enabled = false;
                ViewState["StatusID"] = 0;
                ViewState["ReleaseSlip_Detail_SerialNo"] = 0;
                ViewState["RecordWise_Max_Amendmentno"] = 0;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAmendmentno.SelectedValue = "";
                cmbAmendmentno.Items.Clear();
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["ProperReference_GetDetail"] = true;
                
                cmbPOAmendment.Items.Clear();

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                
                btnGetDetail.Enabled = true;
                ViewState["ScreenInEditMode"] = false;
                ActivateRelatedButtons();
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["RecordToBeDeleted"] = false;

                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                txtNetAmount.Text = "";
                Status_Changed();
               
                Set_Calendar_Property(txtReleaseSlipDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfPurchaseOrganizationID.Value = "";
                    txtPurchaseOrganizationCode.Text = "";
                    txtPurchaseOrganization.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    txtPurchaseOrganizationCode.ReadOnly = false;
                    imgbtnPurchaseOrganization.Enabled = true;
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingSystem.Items.Clear();
                    cmbNumberingSystem.Enabled = true;
                    txtNumberingSystem.Text = "";
                    lblReleaseSlipNumber.Font.Bold = true;
                    lblReleaseSlipNumber.Font.Italic = true;
                    rqfvReleaseSlipNo.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }

                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), true);
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingSystem.Text = "";
                }

                Session["MM_TReleaseSlip_DataSet_DataAdapter"] = null;
                ViewState["MM_TReleaseSlip_DataSet"] = null;
                hdfSearchComponent.Value = "";
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] = null;





                //*** Screen wise changes set focus on first control of page.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip), objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractNumber, txtContractNumber.ID, imgbtContractNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtReleaseSlipNo, txtReleaseSlipNo.ID, imgbtnReleaseSlipNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode, txtPurchaseOrganizationCode.ID, imgbtnPurchaseOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo, txtContractPONo.ID, imgbtnContractPONo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseReasonCode, txtShortCloseReasonCode.ID, imgbtnShortCloseReason.ID, "", 0, "", BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip_ShortCloseReason);

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip);

        }
        #endregion

        protected void Set_Date_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtReleaseSlipDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtReleaseSlipDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            
        }

        //#region Set_Default_Values

        //protected void Set_Default_Values()
        //{
        //    cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        //}

        //#endregion

        //protected void Set_Default_Value_In_Controls()
        //{
        //    cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        //    cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
        //    Set_Date_Value_In_Controls();
        //    SetLoginPurchasingOrganizationDetail(varSearchNumberingSystem);
        //    setGridColumnsAsPerTheLoginType();

        //}

        #region SetLoginPurchasingOrganizationDetail

        private void SetLoginPurchasingOrganizationDetail(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
            {
                //txtPurchaseOrganizationCode.Text = objLogin_Information.LoginPurchaseOrganizationCode;
                //txtPurchaseOrganization.Text = objLogin_Information.LoginPurchaseOrganization;
                //hdfPurchaseOrganizationID.Value = objLogin_Information.LoginPurchaseOrganizationID.ToString();
                //hdfPurchasingOrganizationLevelID.Value = objLogin_Information.LoginPurchaseOrganizationLevelID.ToString();
                //txtPurchaseOrganizationCode.ReadOnly = true;
                //imgbtnPurchaseOrganization.Enabled = false;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();

                if (varSearchNumberingSystem == true)
                {

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                        setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                        Set_Focus_To_Next_Control(txtPurchaseOrganizationCode);
                    }
                    else
                    {
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                    }

                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), false, true, txtPurchaseOrganizationCode.ID, out My_DataRow);
                hdfPurchaseOrganizationID.Value = My_DataRow["ID"].ToString();
                txtPurchaseOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtPurchaseOrganization.Text = My_DataRow["Description"].ToString();
                hdfCompanyID.Value = Convert.ToString(My_DataRow["CompanyID"].ToString() == "" ? objLogin_Information.LoginCompanyID : My_DataRow["CompanyID"]);
                hdfOrganizationUnitID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"].ToString() == "" ? objLogin_Information.LoginOrganizationUnitID : My_DataRow["OrganizationUnitID"]);

                if (txtPurchaseOrganizationCode.Text == "")
                {
                    setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                    txtPurchaseOrganizationCode.ReadOnly = false;
                    imgbtnPurchaseOrganization.Enabled = true;
                    //Set_Focus_To_Next_Control(txtPurchasingOrganizationCode);
                }
                else
                {
                    txtPurchaseOrganizationCode.ReadOnly = true;
                    imgbtnPurchaseOrganization.Enabled = false;
                    if (varSearchNumberingSystem == true)
                    {

                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                            setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                            Set_Focus_To_Next_Control(txtPurchaseOrganizationCode);
                        }
                        else
                        {
                            txtNumberingSystem.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                        }
                    }

                }


                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                hdfPurchaseOrganizationID.Value = "";
                txtPurchaseOrganizationCode.Text = "";
                txtPurchaseOrganization.Text = "";
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                Set_Focus_To_Next_Control(txtPurchaseOrganizationCode);
            }
        }

        #endregion

        private void setGridColumnsAsPerTheLoginType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = false;
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = true;
            }
        }

        private void setGridColumnsAsPerThePOLevel(byte varPOLevel)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = true;
            }
            else if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = false;
            }
            else if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Organization_Level) || varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Referencing_Purchase_Organization) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = true;
            }


        }

        private void setLoginCompanyOUDetails(byte varPOLevel, GridItemEventArgs e)
        {
            GridEditableItem item = (GridEditableItem)e.Item;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level) || varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                if ((item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
                    (item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                }
            }
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtPurchaseOrganizationCode)
            {
                if (txtPurchaseOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReleaseSlipNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                }

                else if (txtReleaseSlipDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                
                //else if (cmbAmendmentno.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentno);
                //}
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                //else if (txtPayTermCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                //}
                //else if (txtExchangerate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);

                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }


            }

            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtReleaseSlipNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                }

                else if (txtReleaseSlipDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
               
                //else if (cmbAmendmentno.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentno);
                //}
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                //else if (txtPayTermCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                //}
                //else if (txtGroupTCDCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                //}
                //else if (txtExchangerate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);

                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == txtReleaseSlipNo)
            {
                if (txtReleaseSlipNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                }
                else if (txtReleaseSlipDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                
                //else if (cmbAmendmentno.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentno);
                //}
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                //else if (txtPayTermCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                //}
                //else if (txtGroupTCDCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                //}
                //else if (txtExchangerate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);

                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == txtReleaseSlipDate)
            {
                if (txtReleaseSlipDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }

                 else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtEntryDate)
            {
                if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }

                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == txtContractPONo)
            {
                if (txtContractPONo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                }
                 else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }

            }
            else if (sender == txtPayTermCode)
            {
                if (txtPayTermCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                else if (txtGroupTCDCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
                //else if (txtExchangerate.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangerate);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }

            }
            else if (sender == txtSupplierCode)
            {
                if (txtSupplierCode.Text.Trim() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else
                {
                    Set_Focus_To_Next_Control(txtPayTermCode);
                }
            }
            else if (sender == txtGroupTCDCode)
            {
                if (txtGroupTCDCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
             
            }

        }

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtReleaseSlipDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangerate.ReadOnly = true;
            SetLoginPurchasingOrganizationDetail();
            setGridColumnsAsPerTheLoginType();
        }

        private void SetLoginPurchasingOrganizationDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
            {
                //txtPurchaseOrganizationCode.Text = objLogin_Information.LoginPurchaseOrganizationCode;
                //txtPurchaseOrganization.Text = objLogin_Information.LoginPurchaseOrganization;
                //hdfPurchaseOrganizationID.Value = objLogin_Information.LoginPurchaseOrganizationID.ToString();
                //hdfPurchasingOrganizationLevelID.Value = objLogin_Information.LoginPurchaseOrganizationLevelID.ToString();
                //txtPurchaseOrganizationCode.ReadOnly = true;
                //imgbtnPurchaseOrganization.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                try
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), true, true, txtPurchaseOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchaseOrganizationCode.Text, false, true, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    hdfPurchaseOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtPurchaseOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtPurchaseOrganization.Text = My_DataRow["Description"].ToString();
                    hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
                    hdfCompanyID.Value = Convert.ToString(My_DataRow["CompanyID"].ToString() == "" ? objLogin_Information.LoginCompanyID : My_DataRow["CompanyID"]);
                    hdfOrganizationUnitID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"].ToString() == "" ? objLogin_Information.LoginOrganizationUnitID : My_DataRow["OrganizationUnitID"]);
                    if (txtPurchaseOrganizationCode.Text != "")
                    {
                        txtPurchaseOrganizationCode.ReadOnly = true;
                        imgbtnPurchaseOrganization.Enabled = false;
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Numbering_System_ViewState();
                            setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                        }
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                catch
                {
                    hdfCompanyID.Value = "";
                    hdfOrganizationUnitID.Value = "";
                    hdfPurchaseOrganizationID.Value = "";
                    hdfPurchasingOrganizationLevelID.Value = "";
                    txtPurchaseOrganizationCode.Text = "";
                    txtPurchaseOrganization.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }

            }
            else
            {
                hdfCompanyID.Value = "";
                hdfOrganizationUnitID.Value = "";
                hdfPurchaseOrganizationID.Value = "";
                hdfPurchasingOrganizationLevelID.Value = "";
                txtPurchaseOrganizationCode.Text = "";
                txtPurchaseOrganization.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
            }
        }

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Revised))
            {
                txtContractPONo.ReadOnly = true;
                imgbtnContractPONo.Enabled = false;
                btnGetDetail.Enabled = false;
            }
            else
            {
                txtContractPONo.ReadOnly = false;
                imgbtnContractPONo.Enabled = true;
                btnGetDetail.Enabled = true;

            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip);
                    ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTReleaseSlip);

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ReleaseSlipID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["StatusID"] = 0;
                    ViewState["ReleaseSlip_Detail_SerialNo"] = 0;
                    ViewState["RecordWise_Max_Amendmentno"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["RecordToBeDeleted"] = false;

                    lblReleaseSlipNumber.Font.Bold = true;
                    lblReleaseSlipNumber.Font.Italic = true;

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }
                    Set_Blank_Values();
                    ActivateRelatedButtons();
                    Fill_Combo();

                    Set_Screen_Default_Information();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), true);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].HeaderStyle.Font.Italic = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].HeaderStyle.Font.Italic = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].HeaderStyle.Font.Italic = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].HeaderStyle.Font.Italic = false;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }

                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtReleaseSlipNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    // Setting_Focust_To_First_Possible_Control();
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        #region Set_Amend_Combo

        private void Set_Amendment_Combo(byte varAmendmentno)
        {
            cmbAmendmentno.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentno); i >= 0; i--)
            {
                if (varAmendmentno == 0)
                {
                    cmbAmendmentno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,i.ToString()), "" + i));
                }
            }
            cmbAmendmentno.SelectedValue = varAmendmentno.ToString();
            ViewState["RecordWise_Max_Amendmentno"] = cmbAmendmentno.SelectedValue;
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(object sender, bool varFromAmendment, bool varFromAuthorized, out string varTransactionnumberout, out int varReleaseSlipID, out int varReleaseSlipReferenceID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varTransactionnumberout = "";
            varReleaseSlipID = 0;
            varReleaseSlipReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromAmendment == true)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                }
                varError_Number = objWS_MaterialManagement.MM_TReleaseSlip_Insert(objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                   Convert.ToByte(cmbStatus.SelectedValue), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                                   txtReleaseSlipNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentno.SelectedValue) + 1), txtReferenceEntryNo.Text.Trim(),
                                   Convert.ToDateTime((txtEntryDate.Text == "" ? objLogin_Information.NullDate : (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))))),
                                   Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value.ToString()), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value.ToString()),
                                   Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangerate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType:BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtExchangerate.Text.Trim())),
                                   Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value.ToString()),
                                   Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value.ToString()),
                                   Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)),
                                   Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTCDAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemTCDAmount.Text)),
                                   Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtDiscountAmount.Text)),
                                   Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemDiscountAmount.Text)),
                                   Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtAdjustmentAmount.Text)),
                                   Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtSuspenseAmount.Text)),
                                   Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value),
                                   txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"],
                                   (ViewState["MM_TReleaseSlip_Detail"] as DataSet),
                                   (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet),
                                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] as DataSet)), varFromAuthorized, varFromAmendment, out varTransactionnumberout, out varReleaseSlipID, out varReleaseSlipReferenceID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        //Update_Into_DataSet();
                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["ReleaseSlipNo"] = varTransactionnumberout;
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_Save"] = true;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(object sender, bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TReleaseSlip_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TReleaseSlip_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReleaseSlipID"]),
                                            Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceID"]), txtReleaseSlipNo.Text.Trim(),
                                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentno.SelectedValue) + 1), txtReferenceEntryNo.Text.Trim(),
                                            Convert.ToDateTime((txtEntryDate.Text == "" ? objLogin_Information.NullDate : (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))))),
                                            Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value.ToString()),
                                            Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value.ToString()),
                                            Convert.ToByte(cmbCurrency.SelectedValue),
                                            Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtExchangerate.Text.ToString())),
                                            Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value.ToString()),
                                            Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value.ToString()),
                                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)),
                                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTCDAmount.Text)),
                                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemTCDAmount.Text)),
                                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtDiscountAmount.Text)),
                                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemDiscountAmount.Text)),
                                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtAdjustmentAmount.Text)),
                                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtSuspenseAmount.Text)),
                                            Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value),
                                            txtRemark.Text.Trim(),
                                            (bool)(ViewState["AutomaticNumberingSystem"]), varFromAuthorized,
                                            Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                                            (ViewState["MM_TReleaseSlip_Detail"] as DataSet),
                                            (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet),
                                            (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip)] as DataSet).Copy());


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                        Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), pvarDataSet_RowCounter, true);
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
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Short_Close

        protected void Short_Close()
        {

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value), null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseSuccessfully]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ShortCloseFailed]["Description"].ToString());
            }
        }

        #endregion


        #region Code_For_Amendment

        protected bool Check_For_Change()
        {
            try
            {
                DataSet Sql_MyDataSet = (DataSet)ViewState["MM_TReleaseSlip_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if (
                    txtReleaseSlipDate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,Convert.ToDateTime((ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString()) ||
                    hdfContractID.Value != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractID"].ToString() ||
                    hdfContractReferenceID.Value != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ContractReferenceID"].ToString() ||
                    Convert.ToDecimal(txtExchangerate.Text) != Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,(ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString()))||
                    hdfPayTermID.Value != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString() ||
                    hdfGroupTCDID.Value != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString() ||
                    (hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value) != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString() ||
                    txtRemark.Text != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Remark"].ToString() ||
                    txtReferenceEntryNo.Text != (ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString() ||
                    txtEntryDate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,Convert.ToDateTime((ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString()))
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

        //private bool Check_For_Change_ItemGrid()//Check this
        //{
        //    int varPriceListID;
        //    decimal varRate = 0;
        //    string varRemark;
        //    decimal varReleaseSlipUnits = 0;
        //    for (int i = 0; i < (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows.Count; i++)
        //    {
        //        varPriceListID = Convert.ToInt32((grdItemInformation.Items[i][pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text);
        //        varRate = Convert.ToDecimal((grdItemInformation.Items[i][pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).Text);
        //        varReleaseSlipUnits = Convert.ToDecimal((grdItemInformation.Items[i][pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation.Items[i][pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).Text);
        //        varRemark = ((grdItemInformation.Items[i][pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text);


        //        if (
        //            (varRemark != ((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_Remark]).ToString())
        //            || (varPriceListID != Convert.ToInt32((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_PriceListID.Remove(pconst_grdItemInformation_PriceListID.Length - 1)])
        //            || (varReleaseSlipUnits != Convert.ToDecimal((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_ReleaseSlipUnits.Remove(pconst_grdItemInformation_ReleaseSlipUnits.Length - 1)])
        //            || (varRate != Convert.ToDecimal((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)])
        //            ))))
        //        {
        //            return true;
        //        }

        //    }
        //    return false;
        //}

        #region Check_For_Grid_Change

        protected bool Check_For_Change_ItemGrid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Copy();
            try
            {
                if (DataSet_Row[pconst_grdItemInformation_ItemCode].ToString() != Convert.ToString(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ItemCode].ToString()) ||
                     (DataSet_Row[pconst_grdItemInformation_UOMCode.Remove(pconst_grdItemInformation_UOMCode.Length - 1)].ToString() != SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UOMCode.Remove(pconst_grdItemInformation_UOM.Length - 1)].ToString()) ||
                     (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)]) != Convert.ToDecimal(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)].ToString()) ||
                     (DataSet_Row[pconst_grdItemInformation_OrganizationUnitCode.Remove(pconst_grdItemInformation_OrganizationUnitCode.Length - 1)].ToString() != SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_OrganizationUnitCode.Remove(pconst_grdItemInformation_OrganizationUnitCode.Length - 1)].ToString()) ||
                     (DataSet_Row[pconst_grdItemInformation_WarehouseCode.Remove(pconst_grdItemInformation_WarehouseCode.Length - 1)].ToString() != SQL_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_WarehouseCode.Remove(pconst_grdItemInformation_WarehouseCode.Length - 1)].ToString())
                     ))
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


        #region Amend_Record

        protected int Amend_Record(object sender, bool varFromAuthorized)
        {
            int varReleaseSlipID = 0;
            int varReleaseSlipReferenceID = 0;
            int varError_Number = 0;
            string varTransactionnumberout = "";
            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(sender, true, varFromAuthorized, out varTransactionnumberout, out varReleaseSlipID, out varReleaseSlipReferenceID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["ReleaseSlipID"] = varReleaseSlipID;
                        ViewState["RecordWise_Max_Amendmentno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                            Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
            }
            return varError_Number;
        }

        #endregion

        #region cmbAmendmentno_SelectedIndexChanged

        protected void cmbAmendmentno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendmentno.SelectedValue == ViewState["RecordWise_Max_Amendmentno"].ToString())
            {
                Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for parameter

                    SearchResult = objWS_MaterialManagement.MM_TReleaseSlip_Search(0, 0, 0, 0, 0, txtReleaseSlipNo.Text.Trim(), objLogin_Information.NullDate, Convert.ToByte(cmbAmendmentno.SelectedValue), true, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();
                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnSaveAndAuthorize_Top.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentno);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #endregion

        private void Status_Changed()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                rqfvShortCloseReason.Enabled = true;
                lblShortCloseReason.Font.Bold = true;
                txtShortCloseReasonCode.ReadOnly = false;
                imgbtnShortCloseReason.Enabled = true;
            }
            else
            {
                rqfvShortCloseReason.Enabled = false;
                lblShortCloseReason.Font.Bold = false;
                txtShortCloseReasonCode.ReadOnly = true;
                imgbtnShortCloseReason.Enabled = false;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TReleaseSlip.rpt"));
            if (objWS_Report.Release_Slip(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["ReleaseSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), ((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"]) as DataSet), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, Convert.ToInt32(ViewState["ReleaseSlipID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), Convert.ToDateTime(txtReleaseSlipDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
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
                try
                {
                    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                    {
                        if (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] == null || (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                        {
                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        }
                        btnCalculateTCD_Click(sender, e);
                    }
                    else
                    {
                        txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["GrossAmount"].ToString());
                        txtTCDAmount.Text = "";
                        txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemTCDAmount"].ToString());
                        txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemDiscountAmount"].ToString());
                        txtAdjustmentAmount.Text = "";
                        txtDiscountAmount.Text = "";
                        txtSuspenseAmount.Text = "";
                        ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = null;
                    }

                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varTransactionnumberout = "";
                        int varReleaseSlipID = 0;
                        int varReleaseSlipReferenceID = 0;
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
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(sender, false, false, out varTransactionnumberout, out varReleaseSlipID, out varReleaseSlipReferenceID);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(sender, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                        }
                                    }
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                    {
                                        Amend_Record(sender, false);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                }
                                break;


                            case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                                {
                                    Short_Close();
                                }
                                break;
                        }
                    }
                }
                catch  
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                    {
                        if (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] == null || (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                        {
                            Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                        }
                        btnCalculateTCD_Click(sender, e);
                    }
                    else
                    {
                        txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["GrossAmount"].ToString());
                        txtTCDAmount.Text = "";
                        txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemTCDAmount"].ToString());
                        txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemDiscountAmount"].ToString());
                        txtAdjustmentAmount.Text = "";
                        txtDiscountAmount.Text = "";
                        txtSuspenseAmount.Text = "";
                        ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = null;
                    }

                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varTransactionnumberout = "";
                        int varError_Number = 0;
                        int varReleaseSlipID = 0;
                        int varReleaseSlipReferenceID = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(sender, false, true, out varTransactionnumberout, out varReleaseSlipID, out varReleaseSlipReferenceID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionnumberout;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(sender, true);
                                }
                                else
                                {
                                    varError_Number = Update_Record(sender, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());

                                    }
                                }
                                break;

                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                DataRow My_DataRow;
                if (Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value) == 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseReasonCode.Text.ToString(), false, true, txtShortCloseReasonCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_ReleaseSlip_Short_Close_Reason_Type, txtShortCloseReasonCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                    txtShortCloseReasonCode.Text = My_DataRow["Code"].ToString();
                    txtShortCloseReason.Text = My_DataRow["Description"].ToString();
                    hdfShortCloseReasonID.Value = My_DataRow["ID"].ToString();
                }

            }
            else
            {
                txtShortCloseReasonCode.Text = "";
                txtShortCloseReason.Text = "";
                hdfShortCloseReasonID.Value = "";
            }
            Status_Changed();
            Set_Focus_To_Next_Control(cmbStatus);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TReleaseSlip_Search(0, 0, 0, 0, 0, txtReleaseSlipNo.Text.Trim(), objLogin_Information.NullDate, 0, false, "", objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TReleaseSlip_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value),
                                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                    txtReleaseSlipNo.Text.Trim(), Convert.ToDateTime(txtReleaseSlipDate.Text == "" ? objLogin_Information.NullDate : (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)))), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), false, txtReferenceEntryNo.Text.Trim(),
                                    Convert.ToDateTime((txtEntryDate.Text == "" ? objLogin_Information.NullDate : (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))))),
                                    Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value.ToString()), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value.ToString()), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                    Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value.ToString()), Convert.ToInt16(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value.ToString()),
                                    Convert.ToInt32(hdfShortCloseReasonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonID.Value),
                                    txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TReleaseSlip_DataSet"] = Sql_MyDataSet;
                    Session["MM_TReleaseSlip_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                //Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                Set_Amendment_Combo(Convert.ToByte((ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Amendment_Combo(Convert.ToByte((ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_TReleaseSlip_DataSet"];

                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;
                    Set_Amendment_Combo(Convert.ToByte((ViewState["MM_TReleaseSlip_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord_Top);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TReleaseSlip_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TReleaseSlip_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TReleaseSlip].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet((ViewState["MM_TReleaseSlip_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (hdfPurchaseOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                e.Canceled = true;
                return;
            }

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.Canceled == true)
                {
                    return;
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TReleaseSlip_Detail"] = null;
                ViewState["MM_TReleaseSlip_Detail"] = (ViewState["MM_TReleaseSlip_Detail_Original"] as DataSet).Copy();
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TReleaseSlip_Detail"];

                }

                if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    ViewState["ReleaseSlip_Detail_SerialNo"] = 0;
                }
                if (e.CommandName != RadGrid.PerformInsertCommandName)
                {
                    ViewState["ReleaseSlip_Detail_SerialNo"] = 0;
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtContractPONo.Text == "")
                    {
                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                        e.Canceled = true;

                    }
                    else if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                    else
                    {
                        e.Canceled = false;
                    }

                }

            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                    for (int j = 0; j < (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls.Count); j++)
                    {
                        if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] is TextBox))
                        {
                            if ((grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_RequiredDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ContractUnits, pconst_grdItemInformation_ContractBalanceUnits, pconst_grdItemInformation_ReleaseSlipUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TReleaseSlip_Detail"];
                    ViewState["MM_TReleaseSlip_Detail"] = (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                            ViewState["Detail_Info_Changed"] = true;

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_ReleaseSlipDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_ItemGrid(DataSet_Row, e) == true)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (grdItemInformation.MasterTableView.CommandItemDisplay == GridCommandItemDisplay.Top)
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    if (Convert.ToDecimal((ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[e.Item.ItemIndex]["ReferenceUnits"].ToString()) != 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        e.Canceled = true;
                    }

                    if (e.Canceled == false)
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TReleaseSlip_Detail"];
                        ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                        ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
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
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ReleaseSlipUnits)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ReleaseSlipUnits, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Amount, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TReleaseSlip_Detail"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count+1).ToString();

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ContractUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ContractBalanceUnits].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
               // (item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_ContractUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_ContractBalanceUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


              //  BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_RequiredDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_ContractUnits, pconst_grdItemInformation_ContractBalanceUnits, pconst_grdItemInformation_ReleaseSlipUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);


                //if (txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Rate.ToString() || txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Units_And_Rate.ToString())
                //{
                //    (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                //}
                //else if (txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Units.ToString())
                //{
                //    (item[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                ViewState["ReleaseSlip_Detail_SerialNo"] = grdItemInformation.Items.Count + 1;
                setLoginCompanyOUDetails(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value), e);
                int varContractDetailID;
                varContractDetailID = Convert.ToInt32(((item[pconst_grdItemInformation_ContractDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ContractDetailID].Controls[0] as RadNumericTextBox).Text));
                if (varContractDetailID != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        // (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    }
                    //  (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                        //  (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    }
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    // (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
            }

            if (e.Item is GridCommandItem)
            {
               // hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdItemInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDgrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCD_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
               // BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationAmount(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));
          
            }
        }
       

        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varReleaseslipUnits = 0;

            if (txtContractType.Text == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_contracttype.Rate).ToString())
            {
                varReleaseslipUnits = 0;
            }
            else
            {
                varReleaseslipUnits = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,(varGridEditableItem[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox).Text));
            }

            if (txtReleaseSlipDate.Text != "" &&
             (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" &&
             (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "" &&
             cmbCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType
             )
            {
                if (txtContractType.Text != BL_Common.Common.Enum_Auto_mm_contracttype.Rate.ToString() && varReleaseslipUnits == 0)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReleaseSlipUnits].Controls[0] as TextBox));
                }
                else
                {

                    DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                    int varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);
                    int varUOMID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text);

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text)), varItemID, varUOMID, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase, varReleaseslipUnits, false, true, BL_Common.Common.Enum_SituationID.None);

                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ActualRate"].ToString());

                    if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                    {
                        if (txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Rate.ToString() ||
                            txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Units_And_Rate.ToString())
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                            }
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                        }

                    }
                }
            }
            else
            {
                if (txtReleaseSlipDate.Text == "")
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
                else if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }


        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                }
                (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtWareHouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, 0, false, true, false, false, BL_Common.Common.Enum_SituationID.Three);
            (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                }
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), e);
                    }
                }


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGroupTCDgrid_TextChanged((grdItemInformation.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGroupTCDgrid_TextChanged((grdItemInformation.Items[Convert.ToInt32(varGridSearchComponent[0])][pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void txtReleaseSlipNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, txtReleaseSlipNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReleaseSlipNo.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfReleaseSlipNo.Value = My_DataRow["ID"].ToString();
                    txtReleaseSlipNo.Text = My_DataRow["TransactionNumber"].ToString();
                    txtReleaseSlipDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(My_DataRow["TransactionDate"].ToString()).ToShortDateString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipDate);
            }
            hdfSoftwareSubComponentID.Value = "";
        }

        private void setContractPODetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtContractPONo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginPurchaseOrganizationID, Convert.ToInt32(hdfContractID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfContractReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtContractPONo.Text.Trim(),
                                                BL_Common.Common.Enum_SituationID.Two);
            hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
            txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
            txtSupplier.Text = My_DataRow["Supplier"].ToString();
            hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
            txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
            txtPayTerm.Text = My_DataRow["PayTerm"].ToString();
            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
            txtGroupTCD.Text = My_DataRow["GroupTCD"].ToString();


            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            cmbCurrency.Enabled = false;
            txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,My_DataRow["Exchangerate"].ToString());
            Set_Focus_To_Next_Control(txtContractPONo);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPOAmendment, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Common_Amendment, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo.Text.Trim(), (byte)BL_Common.Common.Enum_SituationID.None);

        }

        #region Grid_Data_Replace_RefDoc_Wise

        protected void Grid_Data_Replace_RefDoc_Wise()
        {
            if (txtContractPONo.Text != "")
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo, txtContractPONo.ID, imgbtnContractPONo.ID, "", 0, "");

                txtContractPONo.ReadOnly = false;
                rqfvContractPONo.Enabled = true;
                imgbtnContractPONo.Enabled = true;
                lblContractPONo.Font.Bold = true;
                rqfvContractPONo.Enabled = true;
                Set_Grid_Column_RefDocTypeWise();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);

            }


            else
            {
                Set_Grid_Column_RefDocTypeWise();
                hdfContractID.Value = "";
                hdfContractReferenceID.Value = "";
                txtContractPONo.Text = "";
                txtContractPODate.Text = "";
                txtContractPONo.ReadOnly = true;
                rqfvContractPONo.Enabled = false;
                imgbtnContractPONo.Enabled = false;

                //Set_Focus_To_Next_Control(cmbRefDocumentType);
            }
        }
        #endregion

        private void Set_Grid_Column_RefDocTypeWise()
        {
            if (grdItemInformation.Items.Count != 0)
            {

                BL_Common.Error_Message.ShowConfirm((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;

                ViewState["RefDocID_Old"] = hdfContractID.Value;
                ViewState["RefDocRefID_Old"] = hdfContractReferenceID.Value;
                //ViewState["RefDocNo_Old"] = txtContractPONo.Text;
                ViewState["RefDocDate_Old"] = txtContractPODate.Text;
                ViewState["Contracttype_Old"] = txtContractType.Text;
                ViewState["SupplierID_Old"] = hdfSupplierID.Value;
                ViewState["SupplierCode_Old"] = txtSupplierCode.Text;
                ViewState["Supplier_Old"] = txtSupplier.Text;
                ViewState["PayTermID_Old"] = hdfPayTermID.Value;
                ViewState["PayTermCode_Old"] = txtPayTermCode.Text;
                ViewState["PayTerm_Old"] = txtPayTerm.Text;
                ViewState["GroupTCDID_Old"] = hdfGroupTCDID.Value;
                ViewState["GroupTCDCode_Old"] = txtGroupTCDCode.Text;
                ViewState["GroupTCD_Old"] = txtGroupTCD.Text;
                ViewState["CurrencyID_Old"] = cmbCurrency.SelectedValue;
                cmbCurrency.Enabled = false;
                ViewState["Exchangerate_Old"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtExchangerate.Text);

                return;
            }
            else
            {
                //ViewState["RefDocType_Old"] = cmbRefDocumentType.SelectedValue;
            }
        }

        protected void txtContractPONo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdItemInformation.Items.Count > 0 && (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true))
            {
                Grid_Data_Replace_RefDoc_Wise();
            }

            else if (hdfPurchaseOrganizationID.Value == "")
            {
                txtContractPONo.Text = "";
                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                return;
            }
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtContractPONo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtContractPONo.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), 0, (hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtContractPONo.Text.Trim(),
                                           BL_Common.Common.Enum_SituationID.None);
            hdfContractID.Value = My_DataRow["ID"].ToString();
            hdfContractReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtContractPONo.Text = My_DataRow["TransactionNumber"].ToString();
            txtContractType.Text = My_DataRow["ContractType"].ToString();

            ViewState["ProperReference_GetDetail"] = false;

            if ((My_DataRow["TransactionDate"]).ToString() == "" || Convert.ToDateTime(My_DataRow["TransactionDate"]) == objLogin_Information.NullDate)
            {
                txtContractPODate.Text = "";
            }
            else
            {
                txtContractPODate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
            }

            Set_Focus_To_Next_Control(sender as Control);


        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();

        }

        private void Set_Numbering_System_ViewState()
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }

            else if (cmbNumberingSystem.SelectedValue == Convert.ToString(Convert.ToInt32((BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvReleaseSlipNo.Enabled = true;
                lblReleaseSlipNumber.Font.Bold = true;
                lblReleaseSlipNumber.Font.Italic = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvReleaseSlipNo.Enabled = false;
                lblReleaseSlipNumber.Font.Bold = false;
                lblReleaseSlipNumber.Font.Italic = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTerm_TextChanged(sender, e);
        }

        protected void imgbtnReleaseSlipNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReleaseSlipNo_TextChanged(sender, e);
        }

        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnContractPONo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtContractPONo_TextChanged(sender, e);
        }

        protected void imgbtnShortCloseReasonCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShortCloseReasonCode_TextChanged(sender, e);
        }

        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
               
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;


            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtPayTerm_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTerm.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }

        }

        protected void txtPurchaseOrganizationCode_TextChanged(object sender, EventArgs e)
        {

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PO"] = true;
                return;
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchaseOrganizationCode.Text, 0, false, true, 0, BL_Common.Common.Enum_SituationID.None);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.WithUser, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseOrganizationCode.ID, out My_DataRow);
                hdfPurchaseOrganizationID.Value = My_DataRow["ID"].ToString();
                txtPurchaseOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtPurchaseOrganization.Text = My_DataRow["Description"].ToString();
                hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
                hdfCompanyID.Value = My_DataRow["CompanyID"].ToString();
                hdfOrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();
                ViewState["ImageButtonClicked"] = false;

                ViewState["PurchasingOrganizationCode"] = txtPurchaseOrganizationCode.Text;


                if (My_DataRow["Code"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                    cmbNumberingSystem.Enabled = true;
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                        setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                        Set_Focus_To_Next_Control(txtPurchaseOrganizationCode);
                    }
                    else
                    {
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }

                }
                else
                {
                    if (cmbNumberingSystem.Items.Count != 0)
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }

                if (Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value) != 0)
                {
                    hdfContractID.Value = "";
                    txtContractPONo.Text = "";
                    txtContractType.Text = "";
                    txtContractPODate.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtContractPONo.ID, (sender as Control).ID, true);

                }
                if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                {
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";

                    cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtExchangerate.Text = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSupplierCode.ID, (sender as Control).ID, true);


                }


            }

        }

        protected void imgbtnPurchasingOrganization_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseOrganizationCode_TextChanged(sender, e);
        }

        protected void txtShortCloseReasonCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseReasonCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShortCloseReasonCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_ReleaseSlip_Short_Close_Reason_Type, txtShortCloseReasonCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
            hdfShortCloseReasonID.Value = My_DataRow["ID"].ToString();
            txtShortCloseReasonCode.Text = My_DataRow["Code"].ToString();
            txtShortCloseReason.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfShortCloseReasonID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            }
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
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


        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
            }
        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip), (ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }
                    }
                    break;
                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtReleaseSlipNo.Text = ViewState["ReleaseSlipNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ReleaseSlipNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ReleaseSlipNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ReleaseSlipNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ReleaseSlipNo"];
                                }
                            }
                            ViewState["ReleaseSlipNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PO"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0].Rows.Clear();
                            }
                            else
                            {
                                txtPurchaseOrganizationCode.Text = ViewState["PurchasingOrganizationCode"].ToString();
                            }

                            ViewState["ConfirmationPostBack_PO"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPurchaseOrganizationCode.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Session["MM_TReleaseSlip_Detail_Old"] = (ViewState["MM_TReleaseSlip_Detail"] as DataSet);
                                (ViewState["MM_TReleaseSlip_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                //T this code is used when user make confirm true..... after that it set detail's value refdoc wise
                                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                                {
                                    ViewState["IsFreshRecord_AfterConfirm"] = true;
                                }
                                // end T 

                                txtContractPONo.ReadOnly = false;
                                rqfvContractPONo.Enabled = true;
                                imgbtnContractPONo.Enabled = true;
                                hdfContractID.Value = "";
                                hdfContractReferenceID.Value = "";
                                txtContractPONo.Text = "";
                                txtContractPODate.Text = "";
                                Set_Grid_Column_RefDocTypeWise();
                                Set_Focus_To_Next_Control(txtContractPONo);
                                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                                grdItemInformation.Rebind();



                            }
                            else
                            {

                                hdfContractID.Value = Convert.ToString(ViewState["RefDocID_Old"]);
                                hdfContractReferenceID.Value = Convert.ToString(ViewState["RefDocRefID_Old"]);
                                txtContractPONo.Text = Convert.ToString(ViewState["RefDocNo_Old"]);
                                txtContractPODate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(ViewState["RefDocDate_Old"]).ToShortDateString());
                                txtContractPONo.ReadOnly = false;
                                rqfvContractPONo.Enabled = true;
                                imgbtnContractPONo.Enabled = true;
                                txtContractPONo.Text = ViewState["RefDocNo_Old"].ToString();
                                txtContractType.Text = ViewState["Contracttype_Old"].ToString();
                                hdfSupplierID.Value = ViewState["SupplierID_Old"].ToString();
                                txtSupplierCode.Text = ViewState["SupplierCode_Old"].ToString();
                                txtSupplier.Text = ViewState["Supplier_Old"].ToString();
                                hdfPayTermID.Value = ViewState["PayTermID_Old"].ToString();
                                txtPayTermCode.Text = ViewState["PayTermCode_Old"].ToString();
                                txtPayTerm.Text = ViewState["PayTerm_Old"].ToString();
                                hdfGroupTCDID.Value = ViewState["GroupTCDID_Old"].ToString();
                                txtGroupTCDCode.Text = ViewState["GroupTCDCode_Old"].ToString();
                                txtGroupTCD.Text = ViewState["GroupTCD_Old"].ToString();
                                cmbCurrency.SelectedValue = ViewState["CurrencyID_Old"].ToString();
                                cmbCurrency.Enabled = false;
                                txtExchangerate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["Exchangerate_Old"].ToString());
                                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), false);
                                Set_Focus_To_Next_Control(txtContractPONo);


                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtContractPONo.ID.ToString(), false);
                        }
                        else
                        {
                            txtContractPONo.Text = Convert.ToString(ViewState["RefDocNo_Old"]);


                        }
                    }
                    break;




                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip:
                                        {
                                            if (varSearchComponent[2].ToString() == txtReleaseSlipNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtReleaseSlipNo);
                                                varControlArrayList.Add(txtReleaseSlipDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtReleaseSlipNo.Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReleaseSlipNo);
                                                }
                                                else
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract:
                                        {
                                            if (varSearchComponent[2].ToString() == txtContractPONo.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfContractID);
                                                varControlArrayList.Add(hdfContractReferenceID);
                                                varControlArrayList.Add(txtContractPONo);
                                                varControlArrayList.Add(txtContractPODate);
                                                varControlArrayList.Add(txtContractType);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                ViewState["ProperReference_GetDetail"] = false;
                                                if (hdfContractID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                                                }
                                                else
                                                {
                                                    ViewState["RefDocNo_Old"] = txtContractPONo.Text;
                                                    Set_Focus_To_Next_Control(txtContractPONo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPurchaseOrganizationCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPurchaseOrganizationID);
                                                varControlArrayList.Add(txtPurchaseOrganizationCode);
                                                varControlArrayList.Add(txtPurchaseOrganization);
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(hdfPurchasingOrganizationLevelID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                ViewState["PurchasingOrganizationCode"] = txtPurchaseOrganizationCode.Text;

                                                if (hdfPurchaseOrganizationID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                        setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                                                        Set_Focus_To_Next_Control(txtPurchaseOrganizationCode);
                                                    }
                                                    else
                                                    {
                                                        txtNumberingSystem.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                                    }
                                                }
                                                else
                                                {
                                                    if (cmbNumberingSystem.Items.Count != 0)
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplier);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                                Set_Focus_To_Next_Control(txtSupplierCode);
                                            }

                                        }
                                        break;




                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTerm);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtPayTermCode);
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_GroupTCDCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                        LinkButton lnkbtnItemTCD = (LinkButton)(e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD");
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            int varModuleDetailID, varModuleReferenceID;
                                                            varModuleDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReleaseSlipDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReleaseSlipDetailID].Controls[0] as RadNumericTextBox).Text);
                                                            varModuleReferenceID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                                                            lnkbtnItemTCD.Visible = true;
                                                            lnkbtnItemTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip) + "," + varModuleDetailID + "," + varModuleReferenceID + ",'" + txtReleaseSlipDate.Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text + "'," + ViewState["ReleaseSlip_Detail_SerialNo"].ToString() + ")");
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (LinkButton)(e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD"));
                                                        }
                                                        else
                                                        {
                                                            lnkbtnItemTCD.Visible = false;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                                                        }

                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGroupTCDID);
                                                varControlArrayList.Add(txtGroupTCDCode);
                                                varControlArrayList.Add(txtGroupTCD);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Set_Focus_To_Next_Control(txtGroupTCDCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_ReleaseSlip_Short_Close_Reason_Type:
                                        {
                                            if (varSearchComponent[2].ToString() == txtShortCloseReasonCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfShortCloseReasonID);
                                                varControlArrayList.Add(txtShortCloseReasonCode);
                                                varControlArrayList.Add(txtShortCloseReason);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfShortCloseReasonID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseReasonCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    //int varModuleDetailID, varModuleReferenceID;
                                                    //LinkButton lnkbtnAttribute = new LinkButton();
                                                    //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    //{

                                                    //    varModuleDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text);
                                                    //    varModuleReferenceID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

                                                    //    lnkbtnAttribute = (LinkButton)(e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                                                    //    lnkbtnAttribute.Visible = true;
                                                    //    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["PurchaseOrder_Detail_SerialNo"].ToString() + ")");
                                                    //}
                                                    //else
                                                    //{
                                                    //    lnkbtnAttribute.Visible = false;
                                                    //}
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_UOMCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox));

                                                        }
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }

                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_PriceListCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Rate.ToString() ||
                                                                txtContractType.Text == BL_Common.Common.Enum_Auto_mm_contracttype.Units_And_Rate.ToString())
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                            }

                                                        }
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OrganizationUnitCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                                            }
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                                            }
                                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));

                                                            }
                                                        }

                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_WarehouseCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                                            }
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                                            }

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox));

                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));


                                                            }
                                                        }

                                                    }
                                                    Session["grdItemInformation_Row"] = null;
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
                    }
                    break;
            }

        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (hdfContractID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContractPONo);
                return;
            }
            else
            {
                setContractPODetail();
                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfContractID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractID.Value), Convert.ToInt32(hdfContractReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfContractReferenceID.Value), false);
                ViewState["ProperReference_GetDetail"] = true;
                Set_Focus_To_Next_Control(txtSupplierCode);
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            (varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            int varItemID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text);

            if (varItemID != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, varItemID, false, false, BL_Common.Common.Enum_SituationID.None);
                (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
                if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
                else
                {
                    //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_ReleaseSlipUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TReleaseSlip_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

            }
            hdfSearchComponent.Value = "";
        }

        protected void txtGroupTCDgrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            LinkButton lnkbtnItemTCD = new LinkButton();

            if ((varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                int varModuleDetailID, varModuleReferenceID;
                varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReleaseSlipDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReleaseSlipDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                lnkbtnItemTCD = (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD");
                lnkbtnItemTCD.Visible = true;
                lnkbtnItemTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip) + "," + varModuleDetailID + "," + varModuleReferenceID + ",'" + txtReleaseSlipDate.Text + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text + "'," + ViewState["ReleaseSlip_Detail_SerialNo"].ToString() + ")");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD"));
            }
            else
            {
                lnkbtnItemTCD.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void cmbPOAmendment_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfContractID.Value = cmbPOAmendment.SelectedValue;
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (ViewState["MM_TReleaseSlip_Detail"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ContractDetailID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ContractReferenceID] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Edit] = true;

            }
            ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
        }



        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.LoginLanguageID, objLogin_Information.OrganizationLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.LoginLanguageID, objLogin_Information.OrganizationLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip, Convert.ToInt32(ViewState["ReleaseSlipID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(txtReleaseSlipDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReleaseSlipDate.Text))), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();
                    if (txtGrossAmount.Text != "" && BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        objWS_General = new WS_DentaSoft.WS_General();
                        objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), 0, (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                        txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                        grdInvoiceTCD.Rebind();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    //if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    // {
                    grdInvoiceTCD.Items[i].Edit = true;
                    //  }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
     
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if ((item[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                }
                
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
        
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            decimal varDiscountAmount = 0;
            decimal varSuspenseAmount = 0;
            if ((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount_Not_Compulsory]);
                    }
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varDiscountAmount = varDiscountAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount_Not_Compulsory]);
                    }
                    if (Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == false)
                    {
                        varSuspenseAmount = varSuspenseAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount_Not_Compulsory]);
                    }
                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varSuspenseAmount.ToString());
                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());

                }

            }

        }

        protected void grdInvoiceTCD_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                e.Canceled = true;
            }
        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
          
            }
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                    }
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            //if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
            //}
            objWS_General = new WS_DentaSoft.WS_General();
            objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), 0, (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            //txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),(ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();

            //if (txtGrossAmount.Text != "")
            //{
            //    objWS_General = new WS_DentaSoft.WS_General();
            //    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            //    txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),(ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
            //}
            grdInvoiceTCD.Rebind();
        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            //if (objWS_General.Update_Into_TCD_Detail_DataSet((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
            //}
            objWS_General = new WS_DentaSoft.WS_General();
            objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), 0, (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            // txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),(ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
            // to be confirmed.........
            //if (txtGrossAmount.Text != "")
            //{
            //    objWS_General = new WS_DentaSoft.WS_General();
            //    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
            //    txtTCDAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text),(ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
            // }
            grdInvoiceTCD.Rebind();
        }

        #region Update_Into_TCD_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_TCD_Detail_DataSet()
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet);
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if ((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
                        {
                            if (Convert.ToInt32((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDID]) == Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Value] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                                }
                                else if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDBasisID]) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Value] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                                }

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierCode.Remove(pconst_grdInvoiceTCD_SupplierCode.Length - 1)] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Supplier.Remove(pconst_grdInvoiceTCD_Supplier.Length - 1)] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text;
                            }
                        }
                    }
                }
                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        protected void Set_Blank_Values()
        {
            ViewState["GrossAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text);
            ViewState["TotalItemTCDAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemTCDAmount.Text);
            ViewState["TotalItemDiscountAmount"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTotalItemDiscountAmount.Text);
        }

        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();

            txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["GrossAmount"].ToString());
            txtTotalItemTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemTCDAmount"].ToString());
            txtTotalItemDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,ViewState["TotalItemDiscountAmount"].ToString());

            if (txtGrossAmount.Text == "" || BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TCDCalculation_Amount_Zero]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
                return;
            }

            if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
            {
                if (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] == null || (ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count == 0 || Convert.ToInt32((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[0][pconst_grdInvoiceTCD_GroupTCDID].ToString()) != Convert.ToInt32(hdfGroupTCDID.Value))
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                }

                if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_TReleaseSlip_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_Slab_Information], SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    grdInvoiceTCD.Rebind();
                    CalculateTCDAmount((ViewState["MM_TReleaseSlip_Detail"] as DataSet), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtTCDAmount.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtGrossAmount.Text)));
                }
            }
        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_Amount_Not_Compulsory]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_TReleaseSlipDetail].Rows[i][pconst_grdItemInformation_Edit] = true;
                }
            }

            ViewState["MM_TReleaseSlip_Detail"] = SQL_MyDataSet_Detail_Information;
        }


        # endregion


        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Calendar_Property(sender, varSelectedDate);
                    Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calReleaseSlipDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReleaseSlipDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReleaseSlipDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReleaseSlipDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }


        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtReleaseSlipDate.ID)
            {
                calReleaseSlipDate.VisibleDate = varDate;
                calReleaseSlipDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
           
        }
    }
}
