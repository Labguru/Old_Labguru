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
using AjaxControlToolkit;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TPurchaseOrder : System.Web.UI.Page
    {
        //*** Replace MM_Tpurchaseorder With the your table bbname
        //*** Replace WS_materialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Common objWS_Common;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_MM_Tpurchaseorder = 0;
        const byte pconstDataSet_Table_MM_Tpurchaseorderdetail = 0;
        const byte pconstDataSet_Table_GroupTCDDetail = 1;
        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        const string pconst_grdBlankSpace = "&nbsp;";
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_ItemNatureID = "ItemNatureID";
        const string pconst_grdItemInformation_ItemNatureID_Comp = "ItemNatureID#";

        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemID_OLD = "ItemID_OLD";
        const string pconst_grdItemInformation_ItemIDComp = "ItemID#";

        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_ItemComp = "Item#";
        const string pconst_grdItemInformation_Item1 = "Item1";

        const string pconst_grdItemInformation_UOMID = "UOMID";
        const string pconst_grdItemInformation_UOMID_OLD = "UOMID_OLD";
        const string pconst_grdItemInformation_UOMIDComp = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$$";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";
        const string pconst_grdItemInformation_PriceList = "PriceList$$";
        const string pconst_grdItemInformation_OrderUnits = "OrderUnits#";
        const string pconst_grdItemInformation_Rate = "Rate#";

        const string pconst_grdItemInformation_Amount = "Amount#";
        const string pconst_grdItemInformation_TCDAmount = "TCDAmount";
        const string pconst_grdItemInformation_ItemTCDAmount = "ItemTCDAmount";
        const string pconst_grdItemInformation_SuspenseAmount = "SuspenseAmount";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        const string pconst_grdItemInformation_NetRate = "NetRate";

        const string pconst_grdItemInformation_RequiredDate = "RequiredDate";
        const string pconst_grdItemInformation_GroupTCDID = "GroupTCDID";
        const string pconst_grdItemInformation_GroupTCDCode = "GroupTCDCode@";
        const string pconst_grdItemInformation_GroupTCD = "GroupTCD$$";
        const string pconst_grdItemInformation_ItemTCD = "ItemTCD";
        const string pconst_grdItemInformation_StandardCost = "Cost";
        const string pconst_grdItemInformation_CompanyID = "CompanyID";
        const string pconst_grdItemInformation_CompanyCode = "CompanyCode@";
        const string pconst_grdItemInformation_Company = "Company$$";
        const string pconst_grdItemInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdItemInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdItemInformation_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WarehouseCode = "WarehouseCode@";
        const string pconst_grdItemInformation_Warehouse = "Warehouse$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";

        const string pconst_grdItemInformation_IGSTRate = "IGSTRate";
        const string pconst_grdItemInformation_IGSTAmount = "IGSTAmount";
        const string pconst_grdItemInformation_CGSTRate = "CGSTRate";
        const string pconst_grdItemInformation_CGSTAmount = "CGSTAmount";
        const string pconst_grdItemInformation_SGSTRate = "SGSTRate";
        const string pconst_grdItemInformation_SGSTAmount = "SGSTAmount";

        const string pconst_grdItemInformation_CreatedBy = "CreatedBy";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_PurchaseOrderDetailID = "PurchaseOrderDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_PurchaseOrderID = "PurchaseOrderID";
        const string pconst_grdItemInformation_SchedulingDetailIsExists = "SchedulingDetailIsExists";
        const string pconst_grdItemInformation_GroupTCDDetailIsExists = "GroupTCDDetailIsExists";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_ItemAttribute = "ItemAttribute";
        const string pconst_grdItemInformation_NetQtyItemAttribute = "NetQuantity";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_ItemDiscountAmount = "ItemTCDDiscountAmount";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_GoodsReceiptUnits = "GoodsReceiptUnits";
        const string pconst_grdItemInformation_Maximum = "Maximum";
        const string pconst_grdItemInformation_Minimum = "Minimum";
        const string pconst_grdItemInformation_FixedRate = "FixedRate";



        //*** Changes required grid column index constants

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_ItemNatureID = 3;
        const int pconst_grdItemInformation_ColIndex_ItemID = 4;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 5;
        const int pconst_grdItemInformation_ColIndex_Item = 6;
        const int pconst_grdItemInformation_ColIndex_Item1 = 7;
        const int pconst_grdItemInformation_ColIndex_UOMID = 8;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 9;
        const int pconst_grdItemInformation_ColIndex_UOM = 10;
        const int pconst_grdItemInformation_ColIndex_ItemAttribute = 11;
        const int pconst_grdItemInformation_ColIndex_OrderUnits = 12;
        const int pconst_grdItemInformation_ColIndex_PriceListID = 13;
        const int pconst_grdItemInformation_ColIndex_PriceListCode = 14;
        const int pconst_grdItemInformation_ColIndex_PriceList = 15;
        const int pconst_grdItemInformation_ColIndex_Rate = 16;
        const int pconst_grdItemInformation_ColIndex_Amount = 17;
        const int pconst_grdItemInformation_ColIndex_TCDAmount = 18;
        const int pconst_grdItemInformation_ColIndex_Amount_INR = 19;
        const int pconst_grdItemInformation_ColIndex_ItemTCDAmount = 20;
        const int pconst_grdItemInformation_ColIndex_ItemTCDDiscountAmount = 21;
        const int pconst_grdItemInformation_ColIndex_SuspenseAmount = 22;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 23;
        const int pconst_grdItemInformation_ColIndex_NetRate = 24;
        const int pconst_grdItemInformation_ColIndex_RequiredDate = 25;
        const int pconst_grdItemInformation_ColIndex_GroupTCDID = 26;
        const int pconst_grdItemInformation_ColIndex_GroupTCDCode = 27;
        const int pconst_grdItemInformation_ColIndex_GroupTCD = 28;
        const int pconst_grdItemInformation_ColIndex_ItemTCD = 29;
        const int pconst_grdItemInformation_ColIndex_StandardCost = 30;
        const int pconst_grdItemInformation_ColIndex_CompanyID = 31;
        const int pconst_grdItemInformation_ColIndex_CompanyCode = 32;
        const int pconst_grdItemInformation_ColIndex_Company = 33;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 34;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 35;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 36;
        const int pconst_grdItemInformation_ColIndex_WarehouseID = 37;
        const int pconst_grdItemInformation_ColIndex_WarehouseCode = 38;
        const int pconst_grdItemInformation_ColIndex_Warehouse = 39;
        const int pconst_grdItemInformation_ColIndex_Remark = 40;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 41;

        const int pconst_grdCustomerDirectInvoice_ColIndex_CGSTRate = 42;
        const int pconst_grdCustomerDirectInvoice_ColIndex_CGSTAmount = 43;
        const int pconst_grdCustomerDirectInvoice_ColIndex_SGSTRate = 44;
        const int pconst_grdCustomerDirectInvoice_ColIndex_SGSTAmount = 45;
        const int pconst_grdCustomerDirectInvoice_ColIndex_IGSTRate = 46;
        const int pconst_grdCustomerDirectInvoice_ColIndex_IGSTAmount = 47;

        const int pconst_grdItemInformation_ColIndex_CreatedBy = 48;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 49;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 50;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 51;
        const int pconst_grdItemInformation_ColIndex_PurchaseOrderDetailID = 52;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 53;
        const int pconst_grdItemInformation_ColIndex_PurchaseOrderID = 54;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 55;
        const int pconst_grdItemInformation_ColIndex_Maximum = 56;
        const int pconst_grdItemInformation_ColIndex_Minimum = 57;
        const int pconst_grdItemInformation_ColIndex_FixedRate = 58;

        //******
        const string pconst_grdInvoiceTCD_Edit = "Edit";
        const string pconst_grdInvoiceTCD_Delete = "Delete";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID#";
        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD$";
        const string pconst_grdInvoiceTCD_TCDType = "TCDType";
        const string pconst_grdInvoiceTCD_HasEffectOnNetRate = "HasEffectOnNetRate";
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
        const string pconst_grdInvoiceTCD_SerialNo = "SerialNo";
        const string pconst_grdInvoiceTCD_Remark = "Remark";
        const string pconst_grdInvoiceTCD_TCDAppliedOnID = "TCDAppliedOnID";
        const string pconst_grdInvoiceTCD_TCDAccountRuleID = "TCDAccountRuleID";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_SupplierIsMandatory = "SupplierIsMandatory";
        const string pconst_grdInvoiceTCD_Value = "Value";
        const string pconst_grdInvoiceTCD_SlabBased = "SlabBased";
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvPurchaseOrganizationCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvNumberingSystem.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvDocumentNumber.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvDocumentDate.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvStatus.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString();
                //rqfvPurchaseTypeCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSupplierType.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvSupplierCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvBranchCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyThree]["Description"].ToString();
                rqfvSuppliername.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString();
                rqfvPayTermCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString();
                rqfvExchangeRate.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvPurchaseCategory.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvShortCloseCode.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString();
                rqfvRefDocNo.ErrorMessage = (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo]["Description"].ToString();
                rqfvShippingMode.ErrorMessage = ("Please select Shipping Mode");
                rqfvShippingTerm.ErrorMessage = ("Please select Shipping Term");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TPurchaseOrder_DataSet"] == null ? null : (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_TPurchaseOrder_DataSet"] == null ? null : (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
                //  BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseOrder_DataSet_Detail"];

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {

                    DateTime varEffectiveFrom;
                    DateTime varEffectiveTo;

                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblDocumentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpDocumentDate.SelectedDate), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblDocumentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.NullDate, Convert.ToDateTime(dtpDocumentDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtExchangeRate.Text)).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


                    if (Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date <= newGSTEffectDate.Date)
                    {
                        if (txtPurchaseTypeGroupcode.Text == "")
                        {
                            ajxmngr.Alert("Please Provide Purchase Type Group Code.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }


                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemNatureID, pconst_grdItemInformation_ColIndex_ItemCode, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_RequiredDate, pconst_grdItemInformation_ColIndex_OrganizationUnitID, pconst_grdItemInformation_ColIndex_WarehouseID) == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet);

                    if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.Regular)
                    {
                        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = SQL_MyDataSet_MultiLanguage_Information;

                    if (Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GetDetail_NotUsed_Invalid_Reference]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet);
                        if (
                            (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                            || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }
                        else
                        {
                            ViewState["RecordToBeDeleted"] = false;
                        }
                    }
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)]) == "")
                            {
                                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToByte(hdfPurchasingOrganizationLevelID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]) == 0 && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]) == 0)
                                {
                                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyThree]["Description"].ToString());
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

                            //string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                            //DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));


                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            DataSet dsMM_TDirectSale_GetItemGSTRate;
                            dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemIDComp.Remove(pconst_grdItemInformation_ItemIDComp.Length - 1)]), 0,
                                Convert.ToInt32(cmbCurrency.SelectedValue),
                                 Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                                  , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                            if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0 && Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date > newGSTEffectDate.Date)
                            {
                                for (int j = 0; j < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; j++)
                                {
                                   

                                    if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeID"].ToString()),
                                      objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                     Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                    {
                                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TypeCode"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
                                    {
                                       if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TCDID"].ToString()),
                                        objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                        Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                                        (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                         Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {
                                            ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[j]["TCDCode"]);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }
                    }


                    //if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize) || cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.ShortClose)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    //{



                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TPurchaseOrder_SavingValidations(Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDouble(hdfSupplierMinOrderValue.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierMinOrderValue.Value), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value), objLogin_Information.LoginUserID,
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason), Convert.ToInt32(hdfShortCloseReasonUDTID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonUDTID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRefDocNumber.Text.Trim(), txtDocumentNumber.Text.Trim(), Convert.ToDateTime(dtpDocumentDate.SelectedDate),
                        //Convert.ToByte(cmbStatus.SelectedValue), 
                        (byte)BL_Common.Common.Enum_Common_Status.Authorize,
                        Convert.ToByte(cmbAmendmentNo.Items.Count));

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Purchasing_Organization:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Purchasing_Organization]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Supplier]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_PayTerm]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine:
                            {
                                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour:
                        //    {
                        //        ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFour:
                            {
                                ajxmngr.Alert("Provide Purchase Type Group is Not Mapped With Authorization Group of Login User");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix:
                            {
                                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                    // new checking related to supplier;
                    objWS_Common = new WS_DentaSoft.WS_Common();
                    if (Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                    {
                        varReturnValue = objWS_Common.Saving_Validation_For_Supplier(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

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

                    }

                    // << Check for item is deactivated or not ...............
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            decimal varMinRate = 0;
                            varReturnValue = 0;
                            varReturnValue = (objWS_MaterialManagement.MM_TPurchaseOrder_SavingValidations_Grid(Session, Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtDocumentNumber.Text.Trim(), Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemNatureID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_CompanyID]), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PriceListID]), 0, Convert.ToDateTime(dtpDocumentDate.SelectedDate), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequiredDate])), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_GroupTCDID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WarehouseID]), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.IndexOf("#"))]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.IndexOf("#"))]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_GoodsReceiptUnits]), out varMinRate, Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRefDocNumber.Text.Trim()));
                            if (varReturnValue != 0)
                            {
                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemUnavailable_OrgUnit]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty:
                                        {
                                            ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifty]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequiredDate, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive:
                                        {
                                            ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyFive]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrderUnits, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Group_TCD]["Description"].ToString());
                                            if (objLogin_Information.MultiLanguageSupported == true)
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_GroupTCDCode, true);
                                            }
                                            else
                                            {
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_GroupTCD, true);
                                            }

                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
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

                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Currency_Mismatch]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_TransactionDate_Mismatch]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Item_UOM_Mismatch]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Units_Mismatch]["Description"].ToString());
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
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_FixRate]["Description"].ToString() + varMinRate);
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Rate_Slab_Mismatch]["Description"].ToString() + varMinRate);
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Rate, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed:
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PriceList_Fixed]["Description"].ToString());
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
                                }
                            }
                        }
                        //// For Suppiler 30/08/2017
                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination),
                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                            objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                            Convert.ToDateTime(dtpDocumentDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Supplier_Payable_Account),
                            0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + txtSupplierCode.Text);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpDocumentDate.SelectedDate), Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                       objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                       Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                    {
                        ajxmngr.Alert("Applied General Ledger Account is not proper for : " + txtPurchaseTypeGroupcode.Text);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet) != null && (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete]) == false &&
                           //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                           Convert.ToByte((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                           BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCDID"]),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, 0,
                                Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                 Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied TCD Account is not available for : " + (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0].Rows[i]["TCD"]);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    //}
                    //if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) || ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) && cmbAmendmentNo.Items.Count > 0))
                    if (cmbAmendmentNo.Items.Count > 0)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        int varReturn = 0;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                            {
                                varReturn = (objWS_MaterialManagement.MM_TPurchaseOrder_SavingValidations_Grid_Amend_Delete(Session, Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtDocumentNumber.Text.Trim(), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID]), Convert.ToDateTime(dtpDocumentDate.SelectedDate), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.IndexOf("#"))]), Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.IndexOf("#"))]), Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRefDocNumber.Text.Trim()));
                                if (varReturn != 0)
                                {
                                    switch (varReturn)
                                    {
                                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySeven:
                                            {
                                                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftySeven]["Description"].ToString());
                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_Delete, false);
                                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                            }
                                    }
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varSituationID, bool varFromGetDetail, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TPurchaseOrder_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TPurchaseOrder_Search_Detail_Information(
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    0, Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                    Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                    Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                    Convert.ToInt32(hdfSaleOrderID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderID.Value),
                    Convert.ToInt32(hdfSaleOrderReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderReferenceID.Value),
                    true, Convert.ToInt32(cmbOrderDuration.SelectedValue), "", 0, varSituationID);
                    ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TPurchaseOrder_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);

                    setLoginCompanyOUDetails_New(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value), SQL_MyDataSet_Detail_Information);

                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        private void CheckForExistingDataAndAddNew(DataSet SQL_MyDataSet_Detail_Information)
        {
            DataRow dr_Old;
            DataRow[] dr_New = null;
            int varRefDocDetailID, varRefDocReferenceID;
            DataSet SQL_MyDataSet_Detail_Information_Old = (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Copy();
            if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varRefDocDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID]);
                    varRefDocReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReferenceID]);

                    if (SQL_MyDataSet_Detail_Information_Old.Tables[0].Select("RefDocDetailID=" + varRefDocDetailID + " and ReferenceID=" + varRefDocReferenceID).Length == 0)
                    {
                        dr_New = SQL_MyDataSet_Detail_Information.Tables[0].Select("RefDocDetailID=" + varRefDocDetailID + " and ReferenceID=" + varRefDocReferenceID);
                        dr_Old = SQL_MyDataSet_Detail_Information_Old.Tables[0].NewRow();
                        for (int j = 0; j < dr_New[0].ItemArray.Length; j++)
                        {
                            dr_Old[j] = dr_New[0].ItemArray[j];
                        }
                        SQL_MyDataSet_Detail_Information_Old.Tables[0].Rows.Add(dr_Old);
                    }
                }
                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information_Old;
            }
            else
            {
                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
            }


        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(byte varSituationID, bool varFromGetDetail, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varSituationID, varFromGetDetail, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseOrder_DataSet_Detail"];
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Report = new WS_DentaSoft.WS_Reports();
            try
            {
                btnUpdateStatus.Enabled = true;
                pvarDataSet_RowCounter = varRowCounter;// Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["PurchaseOrderID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseOrderID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbOrdertype.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrderTypeID"].ToString();


                cmbShippingMode.SelectedItem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShippingMode"].ToString();
                cmbShippingTerm.SelectedItem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShippingTerm"].ToString();

                hdfPurchaseTypeGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"].ToString();
                txtPurchaseTypeGroupcode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"].ToString();
                txtPurchaseTypeGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategory"].ToString();

                if (hdfPurchaseTypeGroupID.Value != "" && hdfPurchaseTypeGroupID.Value != "0")
                {
                    txtPurchaseTypeGroupcode.Enabled = false;
                    imgbtnPurchaseTypeGroup.Enabled = false;
                }
                else
                {
                    txtPurchaseTypeGroupcode.Enabled = true;
                    imgbtnPurchaseTypeGroup.Enabled = true;
                }
                //cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                txtDocumentNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpDocumentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(dtpDocumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[varRowCounter]["Transactiondate"]));
                ViewState["OldDate"] = dtpDocumentDate.SelectedDate;

                //<<rupesh
                dtpOperationalDate_Top.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                //>>

                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Amendmentno"].ToString();
                txtReferenceEntryNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Entrydate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[varRowCounter]["Entrydate"]));
                //dtpProformaInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceDate"]);



                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceDate"]).ToString() == "" || (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceDate"]).ToString() == null)
                {
                    dtpProformaInvoiceDate.SelectedDate = null;
                    //Set_Calendar_Property(txtPaymentDueDate, objLogin_Information.ServerDate);
                }
                else
                {
                    dtpProformaInvoiceDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceDate"]);
                    //Set_Calendar_Property(txtPaymentDueDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PM_ACC_TSupplierOrderInvoice].Rows[pvarDataSet_RowCounter]["PaymentDueDate"]));
                }

                ViewState["StatusID"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["StatusID"]);
                ViewState["GRExists"] = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GRExists"]);

                //ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                hdfPurchaseOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"].ToString();
                hdfPurchasingOrganizationLevelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseOrganizationTypeID"].ToString();
                txtPurchaseOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"].ToString();
                txtPurchaseOrganizationDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"].ToString();
                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();

                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                //Nikhil
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                //Nikhil

                Set_Numbering_System_ViewState();
                setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                txtPurchaseOrganizationCode.ReadOnly = true;
                cmbNumberingSystem.Enabled = false;
                ViewState["RecordToBeDeleted"] = false;
                hdfPayTermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTermDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                txtProformaInvoiceNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceNo"].ToString();
                hdfTCDCode.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDCode"].ToString();
                hdfGroupTCDID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                //if (Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value) != 0)
                //{
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));

                //}
                //else
                //{
                //    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));

                //}
                // txtNetAmount.Text = objWS_General.Compute_Net_Amount(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocTransactionNumber"].ToString();
                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"].ToString() != "")
                {
                    txtRefDocdate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocTransactionDate"]).ToShortDateString());
                    lblReferenceDocNo.Font.Bold = true;
                    rqfvRefDocNo.Enabled = true;
                }
                else
                {
                    txtRefDocdate.Text = "";
                    lblReferenceDocNo.Font.Bold = false;
                    rqfvRefDocNo.Enabled = false;
                }
                ViewState["RefDocID"] = hdfRefDocID.Value;
                ViewState["RefDocRefID"] = hdfRefDocReferenceID.Value;
                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                }
                else if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                }
                cmbSupplierType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"].ToString();
                hdfSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                hdfSupplierMinOrderValue.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["MinimumOrderValue"].ToString();
                txtSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplierDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                ViewState["Supplier"] = txtSupplierCode.Text;
                int SupId = Convert.ToInt32(hdfSupplierID.Value);
                var SupplierEmailId = objWS_Report.GetEmailPurchaseOrderInvoice(hdfSupplierID.Value);
                txtEmailTo.Text = SupplierEmailId;
                hdfSupplierBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierBranchID"].ToString();
                txtBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["BranchCode"].ToString();
                txtBranch.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                lblStatusSet.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                ActivateRelatedButtons();
                txtSupplierName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();
                //cmbSupplierType.Enabled = false;
                SetSupplierTypeControls(false, true);

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtExchangeRate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                txtRefSaleOrder.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrder"].ToString();
                hdfRefSaleOrderID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderID"].ToString();
                hdfRefSaleOrderReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderReferenceID"].ToString();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Remark"].ToString();


                txtGrossAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Amount"]), 2).ToString();
                txtTCDAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDAmount"]), 2).ToString();
                txtDiscountAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"]), 2).ToString();
                txtTotalItemTCDAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"].ToString();
                txtTotalItemDiscountAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"].ToString();
                txtAdjustmentAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"].ToString();
                txtSuspenseAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SuspenseAmount"]), 2).ToString();
                txtGSTAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GSTAmount"]), 2).ToString();
                txtNetAmount.Text = Math.Round(Convert.ToDecimal(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["NetAmount"]), 2).ToString();



                cmbBillTO.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["BillToOUID"].ToString();
                cmbShipTO.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShipToOUID"].ToString();
                cmbOrderDuration.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PODurationID"].ToString();
                cmbOrderStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrderStatusID"].ToString();
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, pnlTCDAmount);


                hdfShortCloseReasonUDTID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();
                txtShortCloseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtShortClose.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();
                //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
                //{
                //    txtShortCloseCode.ReadOnly = false;
                //    imgbtnShortClose.Enabled = true;
                //    lblShortClose.Font.Bold = true;
                //    //rqfvShortCloseCode.Enabled = true;
                //}
                //else
                //{
                //    txtShortCloseCode.ReadOnly = true;
                //    imgbtnShortClose.Enabled = false;
                //    lblShortClose.Font.Bold = false;
                //    //rqfvShortCloseCode.Enabled = false;
                //}
                SetRefDocComboElements(true);
                cmbCurrency.Enabled = false;
                ViewState["PurchaseCategory"] = cmbOrdertype.SelectedValue;
                if (cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ViewState["TransactionNumber"] = txtRefDocNumber.Text;
                }
                else
                {
                    ViewState["TransactionNumber"] = "";
                }
                //*** Screen wise changes                
                if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                ViewState["ProperReference_GetDetail"] = true;
                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(cmbAmendmentNo.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count.ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count.ToString());
                }
                Set_Control_Status_Wise();
                if (hdfPurchaseTypeGroupID.Value == "")
                {
                    txtPurchaseTypeGroupcode.ReadOnly = false;
                    imgbtnPurchaseTypeGroup.Enabled = true;
                    rqfvPurchaseTypeGroupcode.Enabled = false;
                }
                else
                {
                    txtPurchaseTypeGroupcode.ReadOnly = true;
                    imgbtnPurchaseTypeGroup.Enabled = false;
                    rqfvPurchaseTypeGroupcode.Enabled = false;
                }
                //Grid New Code
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                ViewState["Detail_Info_Changed"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false, false);
                // Set_Grid_Value_From_DataSet_TCDDetail(Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //Grid New Code
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;

                // Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString();
                lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString();

                txtSaleOrderNo.Text = "";
                hdfSaleOrderID.Value = "";
                hdfSaleOrderReferenceID.Value = "";
                txtSaleOrderDate.Text = "";
                imgbtnSaleOrderNo.Enabled = false;
                txtSaleOrderNo.ReadOnly = true;
                btnGetItems.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Status_Wise
        protected void Set_Control_Status_Wise()
        {

            if (cmbAmendmentNo.Items.Count > 0)//((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) || ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) && cmbAmendmentNo.Items.Count > 0))
            {
                //txtPurchaseTypeGroupcode.ReadOnly = true;
                //imgbtnPurchaseTypeGroup.Enabled = false;
                //rqfvPurchaseTypeGroupcode.Enabled = false;

                cmbSupplierType.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                imgbtnSupppler.Enabled = false;
                txtBranchCode.ReadOnly = true;
                imgbtnBranch.Enabled = false;
                cmbAddress.Enabled = false;
                //   btnAddressDetail.Enabled = false;
                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                cmbOrdertype.Enabled = false;
                rqfvPurchaseCategory.Enabled = false;

                cmbRefDocType.Enabled = false;

                txtRefDocNumber.ReadOnly = true;
                imgbtnReferenceDocNo.Enabled = false;
                btnGetDetail.Enabled = false;

            }
            else
            {
                //txtPurchaseTypeGroupcode.ReadOnly = false;
                //imgbtnPurchaseTypeGroup.Enabled = true;
                //rqfvPurchaseTypeGroupcode.Enabled = true;

                cmbSupplierType.Enabled = true;
                //txtSupplierCode.ReadOnly = false;
                //imgbtnSupppler.Enabled = true;
                //txtBranchCode.ReadOnly = false;
                //imgbtnBranch.Enabled = false;
                //txtSupplierName.ReadOnly = true;
                cmbOrdertype.Enabled = true;
                rqfvPurchaseCategory.Enabled = true;
                cmbRefDocType.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnReferenceDocNo.Enabled = true;
                btnGetDetail.Enabled = true;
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
                Sql_MyDataSet = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseOrderID"] = Convert.ToInt32(ViewState["PurchaseOrderID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrderTypeID"] = Convert.ToInt32(cmbOrdertype.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategoryID"] = hdfPurchaseTypeGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategoryCode"] = txtPurchaseTypeGroupcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseCategory"] = txtPurchaseTypeGroup.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtDocumentNumber.Text.Trim();
                }
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Amendmentno"] = Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpDocumentDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"] = Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"] = txtPurchaseOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"] = txtPurchaseOrganizationDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseOrganizationTypeID"] = hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OnetimeRegularID"] = Convert.ToInt32(cmbSupplierType.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShippingMode"] = cmbShippingMode.SelectedItem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShippingTerm"] = cmbShippingTerm.SelectedItem.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplierDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["MinimumOrderValue"] = hdfSupplierMinOrderValue.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierMinOrderValue.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSupplierName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ExchangeRate"] = txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTermDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrder"] = txtCustomerDescription.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderReferenceID"] = Convert.ToInt32(hdfCustomerRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerRefID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SupplierBranchID"] = hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["BranchCode"] = txtBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Branch"] = txtBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrder"] = txtRefSaleOrder.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderID"] = hdfRefSaleOrderID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefSaleOrderID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SaleOrderReferenceID"] = hdfRefSaleOrderReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefSaleOrderReferenceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceDate"] = dtpProformaInvoiceDate.SelectedDate;
                BL_Common.Form_Common_Method.TranslateNumerals_Panel(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, pnlTCDAmount);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["Amount"] = txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDAmount"] = txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ItemTCDAmount"] = txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemTCDAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["AdjustmentAmount"] = txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["GSTAmount"] = txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["NetAmount"] = txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDDiscountAmount"] = txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ItemTCDDiscountAmount"] = txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalItemDiscountAmount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["SuspenseAmount"] = txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSuspenseAmount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = hdfShortCloseReasonUDTID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonUDTID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtShortCloseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtShortClose.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["BillToOUID"] = cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ShipToOUID"] = cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PODurationID"] = cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["OrderStatusID"] = cmbOrderStatus.SelectedValue == "" ? "0" : cmbOrderStatus.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ProformaInvoiceNo"] = txtProformaInvoiceNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["TCDCode"] = hdfTCDCode.Value;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TPurchaseOrder_DataSet"] = Sql_MyDataSet;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            try
            {
                ViewState["GRExists"] = 0;
                btnUpdateStatus.Enabled = false;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //*** Screen wise changes
                ViewState["PurchaseOrderID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["ProperReference_GetDetail"] = true;
                ViewState["PurchaseOrderTCDID"] = 0;
                ViewState["RefDocNo"] = "";
                ViewState["RefDocType"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbOrdertype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfPurchaseTypeGroupID.Value = "";
                txtPurchaseTypeGroupcode.Text = "";
                txtPurchaseTypeGroup.Text = "";
                txtNumberingSystem.Text = "";
                lnkbtnViewErrorDetails.Visible = false;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDocumentNumber.Text = "";
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbSupplierType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbAmendmentNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpDocumentDate.SelectedDate = null;
                ViewState["OldDate"] = dtpDocumentDate.SelectedDate;
                txtReferenceEntryNo.Text = "";

                cmbShippingMode.SelectedItem.Text = "";
                cmbShippingTerm.SelectedItem.Text = "";

                dtpEntryDate.SelectedDate = null;
                dtpProformaInvoiceDate.SelectedDate = null;
                hdfPurchaseOrganizationID.Value = "";
                hdfPurchasingOrganizationLevelID.Value = "";
                txtPurchaseOrganizationCode.Text = "";
                txtPurchaseOrganizationDescription.Text = "";
                cmbOrdertype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfSupplierID.Value = "";
                txtSupplierCode.Text = "";
                hdfSupplierMinOrderValue.Value = "";
                txtSupplierDescription.Text = "";
                txtSupplierName.Text = "";
                cmbAddress.Enabled = false;
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtRefDocdate.Text = "";
                txtPayTermDescription.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbRefDocType.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerRefID.Value = "";
                txtRemark.Text = "";
                SetSupplierTypeControls(false, true);
                txtPurchaseOrganizationCode.ReadOnly = false;
                cmbNumberingSystem.Enabled = true;
                //cmbSupplierType.Enabled = true;
                cmbAmendmentNo.SelectedValue = "";
                cmbAmendmentNo.Items.Clear();
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                btnAddressDetail.Enabled = false;
                hdfCompanyID.Value = "";
                hdfOrganizationUnitID.Value = "";
                ViewState["RecordToBeDeleted"] = false;
                cmbRefDocType.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnReferenceDocNo.Enabled = true;
                cmbOrdertype.Enabled = true;
                cmbBillTO.SelectedValue = "0";
                cmbShipTO.SelectedValue = "0";
                cmbOrderDuration.SelectedValue = "0";
                txtSaleOrderNo.Text = "";
                hdfSaleOrderID.Value = "";
                hdfSaleOrderReferenceID.Value = "";
                txtSaleOrderDate.Text = "";
                imgbtnSaleOrderNo.Enabled = true;
                txtSaleOrderNo.ReadOnly = false;
                btnGetItems.Enabled = true;
                txtProformaInvoiceNo.Text = "";
                hdfTCDCode.Value = "";
                //*** Screen wise changes
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                txtPurchaseTypeGroupcode.Enabled = true;
                imgbtnPurchaseTypeGroup.Enabled = true;
                lblStatusSet.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblShortCloseBy.Text = "";
                lblShortCloseDate.Text = "";
                lnkbtnViewErrorDetails.Visible = false;
                txtRefSaleOrder.Text = "";
                hdfRefSaleOrderID.Value = "";
                hdfRefSaleOrderReferenceID.Value = "";
                txtPurchaseTypeGroupcode.ReadOnly = false;
                imgbtnPurchaseTypeGroup.Enabled = true;
                rqfvPurchaseTypeGroupcode.Enabled = false;
                cmbRefDocType.Enabled = true;
                txtRefDocNumber.ReadOnly = false;
                imgbtnReferenceDocNo.Enabled = true;
                btnGetDetail.Enabled = true;
                cmbOrdertype.Enabled = true;
                rqfvPurchaseCategory.Enabled = true;
                rqfvRefDocNo.Enabled = true;
                txtTCDAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtGSTAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";

                txtShortCloseCode.ReadOnly = true;
                imgbtnShortClose.Enabled = false;
                lblShortClose.Font.Bold = false;
                //rqfvShortCloseCode.Enabled = false;

                hdfShortCloseReasonUDTID.Value = "";
                txtShortCloseCode.Text = "";
                txtShortClose.Text = "";
                txtGSTAmount.Text = "";
                txtNetAmount.Text = "";
                ViewState["ConfirmationPostBack_RefDocType"] = false;
                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                lblReferenceDocNo.Font.Bold = false;
                rqfvRefDocNo.Enabled = false;
                ViewState["ConfirmationPostBack_PO"] = false;
                ViewState["ConfirmationPostBack_PurchaseCategory"] = false;
                ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    itm.Enabled = false;
                }
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //Set_Calendar_Property(dtpDocumentDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_TPurchaseOrder_DataSet_DataAdapter"] = null;
                ViewState["MM_TPurchaseOrder_DataSet"] = null;
                ActivateRelatedButtons();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
                SetLoginPurchasingOrganizationDetail();

                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                ViewState["Detail_Info_Changed"] = false;
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation.DataSource = ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet;
                grdItemInformation.DataBind();
                txtGrossAmount.Text = "";
                cmbCurrency.Enabled = true;
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] = null;
                cmbOrderStatus.SelectedValue = "0";
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }

                //grdGroupTCDDetail.Rebind();
                //Grid New Code
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType_Top, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportTypeforSendMail, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFinancialYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrdertype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSupplierType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillTO, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShipTO, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, 0, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_OrderStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShippingTerm, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Delivery, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShippingMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ShippingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtDocumentNumber, txtDocumentNumber.ID, imgbtnDocumentNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode, txtPurchaseOrganizationCode.ID, imgbtnPurchaseOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupppler.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName, txtSupplierName.ID, imgbtnSupplierName.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_Reference_QuickSearch, txtRefSaleOrder, txtRefSaleOrder.ID, imgbtnRefSaleOrder.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode, txtPurchaseTypeGroupcode.ID, imgbtnPurchaseTypeGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtBranchCode, txtBranchCode.ID, imgbtnBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseCode, txtShortCloseCode.ID, imgbtnShortClose.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason));

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSaleOrderNo, txtSaleOrderNo.ID, imgbtnSaleOrderNo.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder);

        }

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpDocumentDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            ViewState["OldDate"] = dtpDocumentDate.SelectedDate;
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpDocumentDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbOrdertype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_purchase_purchasetype);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbSupplierType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbReportType_Top.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbReportTypeforSendMail.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            //cmbFinancialYear.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            SetSupplierTypeControls(false, true);
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
            txtExchangeRate.ReadOnly = true;
            setGridColumnsAsPerTheLoginType();
            SetRefDocComboElements(true);
            SetLoginPurchasingOrganizationDetail();
        }

        private void SetLoginPurchasingOrganizationDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
            {
                //txtPurchaseOrganizationCode.Text = objLogin_Information.LoginPurchaseOrganizationCode;
                //txtPurchaseOrganizationDescription.Text = objLogin_Information.LoginPurchaseOrganization;
                //hdfPurchaseOrganizationID.Value = objLogin_Information.LoginPurchaseOrganizationID.ToString();
                //hdfPurchasingOrganizationLevelID.Value = objLogin_Information.LoginPurchaseOrganizationLevelID.ToString();
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtPurchaseOrganizationCode.ReadOnly = true;
                imgbtnPurchaseOrganization.Enabled = false;
                if (txtPurchaseOrganizationCode.Text != "")
                {
                    // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                        setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                    }
                    else
                    {
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                try
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), true, true, txtPurchaseOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchaseOrganizationCode.Text, 0, false, true, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    hdfPurchaseOrganizationID.Value = My_DataRow["ID"].ToString();
                    txtPurchaseOrganizationCode.Text = My_DataRow["Code"].ToString();
                    txtPurchaseOrganizationDescription.Text = My_DataRow["Description"].ToString();
                    hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
                    hdfCompanyID.Value = Convert.ToString(My_DataRow["CompanyID"].ToString() == "" ? objLogin_Information.LoginCompanyID : My_DataRow["CompanyID"]);
                    hdfOrganizationUnitID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"].ToString() == "" ? objLogin_Information.LoginOrganizationUnitID : My_DataRow["OrganizationUnitID"]);

                    cmbBillTO.SelectedValue = hdfOrganizationUnitID.Value;
                    cmbShipTO.SelectedValue = hdfOrganizationUnitID.Value;

                    if (txtPurchaseOrganizationCode.Text != "")
                    {
                        txtPurchaseOrganizationCode.ReadOnly = true;
                        imgbtnPurchaseOrganization.Enabled = false;
                        // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),0,0,0, true, true);
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);


                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Numbering_System_ViewState();
                            setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                        }
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //
                    hdfCompanyID.Value = "";
                    hdfOrganizationUnitID.Value = "";
                    hdfPurchaseOrganizationID.Value = "";
                    hdfPurchasingOrganizationLevelID.Value = "";
                    txtPurchaseOrganizationCode.Text = "";
                    txtPurchaseOrganizationDescription.Text = "";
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
                txtPurchaseOrganizationDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
            }
        }

        private void setGridColumnsAsPerTheLoginType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Company].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = false;
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Company].Visible = false;
            }


        }

        private void setGridColumnsAsPerThePOLevel(byte varPOLevel)
        {
            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Company].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = true;
            }
            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Company].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_WarehouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Warehouse].Visible = false;
            }

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + ",'" + ViewState["PurchaseOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + ",'" + ViewState["PurchaseOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.One;
            }
            Page page = HttpContext.Current.CurrentHandler as Page;

            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + ",'" + ViewState["PurchaseOrderID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true," + varSituationID + ")", true);
        }


        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PurchaseOrderID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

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

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                    ajxmngr.Alert("Purchase Order  is available only for 'Organization Unit' Login");
                    lblMessage.Text = "Purchase Order is available only for 'Organization Unit' Login";
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                    btnSaveAndAuthorize.Enabled = false;
                    btnSaveAndAuthorize_Top.Enabled = false;
                    return;
                }
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder);
                    ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, hlnkHelp);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTPurchaseOrder);

                    ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["PurchaseOrderID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["StatusID"] = 0;
                    ViewState["PurchaseOrderTCDID"] = 0;
                    ViewState["ConfirmationPostBack_PurchaseCategory"] = false;
                    ViewState["ConfirmationPostBack_RefDocNo"] = false;
                    ViewState["ConfirmationPostBack_RefDocType"] = false;
                    ViewState["RecordToBeDeleted"] = false;
                    ViewState["ConfirmationPostBack_PO"] = false;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["ProperReference_GetDetail"] = true;
                    ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
                    trSupName.Visible = false;
                    ViewState["GRExists"] = 0;
                    Set_Validator_Error_Message();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, null);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTPurchaseOrder, 5010, 2, "A", "Metacube", "Common_i18N");
                    Set_Operation_Button();
                    Fill_Combo();
                    Set_Screen_Default_Information();
                    lnkbtnViewErrorDetails.Visible = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false, true);
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                    //Grid New Code
                    ActivateRelatedButtons();
                    btnUpdateStatus.Enabled = false;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                        //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                        //grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                    }
                    else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                    }

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtDocumentNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }


                    // Dynamic Order process 

                    cmbOrderDuration.Items.Add(new RadComboBoxItem("", "0"));
                    for (int i = 1; i <= 12; i++)
                    {
                        cmbOrderDuration.Items.Add(new RadComboBoxItem(i + " Month", (i * 30).ToString()));
                    }
                    cmbOrderDuration.SelectedValue = "0";
                    //

                    if (Request["Supp"] != null)
                    {
                        cmbOrderDuration.SelectedValue = "1";
                        txtSupplierCode.Text = Convert.ToString(Request["Supp"]);
                        txtSupplierCode_TextChanged(null, null);
                        ViewState["FromQuery"] = "1";
                        btnGetDetail_Click(null, null);
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                }
            }
            //else
            //{
            //    ajxmngr.AjaxSettings.AddAjaxSetting(btnrdwinClose, btnrdwinClose);
            //}
        }

       
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_General = new WS_DentaSoft.WS_General();
                    if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                        //if (Che ckForSupplierIsMandatory() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        //{

                        Save();
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            int varError_Number = 0;
                            int varPurchaseOrderID = 0;
                            int varRFQReferenceID = 0;
                            string varTransactionNumber = "";
                            btnCalculateTCD_Click(sender, e);
                            //switch (Convert.ToByte(cmbStatus.SelectedValue))
                            //{
                            // case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            //{
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varTransactionNumber, out varPurchaseOrderID, out varRFQReferenceID);

                            }
                            //}
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            //    {
                            //        if ((bool)ViewState["ScreenInEditMode"] == true)
                            //        {
                            //            varError_Number = Update_Record(true);
                            //            if (varError_Number == 0)
                            //            {
                            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                            //            }
                            //            else
                            //            {
                            //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                            //            }
                            //        }
                            //    }
                            //    break;
                            //case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            //    {
                            //        if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            //        {
                            //            Amend_Record(false);
                            //        }
                            //    }
                            //    break;

                            //case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                            //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            //    {
                            //        Update_Record_Status();
                            //    }
                            //    break;
                            //}
                        }
                    }
                    //}
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }

            }

        }

        protected bool Save()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == 2 &&
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0 &&
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) !=
                    objLogin_Information.LoginOrganizationUnitID &&
                    BL_Common.Common.const_CheckSession == true)
            {
                ajxmngr.Alert("It seems that you are using Labguru in Multiple Tabs which is not allowed on this page.Kindly re-start Labguru in Single Tab only and proceed.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return false;
            }
            return false;
        }
        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varTransactionNumber, out int varPOID, out int varPOReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varTransactionNumber = "";
            varPOID = 0;
            varPOReferenceID = 0;
            int varError_Number = 0;
            try
            {
                if (varFromAmendment == true)
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                }
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TPurchaseOrder_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 1,
                            Convert.ToByte(cmbOrdertype.SelectedValue),
                             Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                             Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                            txtDocumentNumber.Text.Trim(), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentNo.SelectedValue) + 1), Convert.ToDateTime(dtpDocumentDate.SelectedDate),
                            txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value),
                            Convert.ToByte(cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value), Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue), txtSupplierName.Text.Trim(),
                            Convert.ToByte(cmbCurrency.SelectedValue),
                            Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim()), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerRefID.Value),
                            Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                            Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                            Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                            Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                            Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                            Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                            txtRemark.Text.Trim(),
                            (bool)ViewState["AutomaticNumberingSystem"], (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet),
                            (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet).Copy(),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet).Copy()),
                            ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet)),
                            (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet),
                            varFromAuthorized, varFromAmendment,
                            Convert.ToInt32(cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue),
                            Convert.ToInt32(cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue),
                            Convert.ToInt32(cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue),
                            txtProformaInvoiceNo.Text.Trim(),
                            Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate)),
                            out varTransactionNumber, out varPOID, out varPOReferenceID,
                            Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount.Text)),
                            cmbShippingMode.SelectedItem.Text,
                            cmbShippingTerm.SelectedItem.Text);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["PurchaseOrderNumber"] = varTransactionNumber;
                        ViewState["ReferenceID"] = varPOReferenceID;
                        ViewState["PurchaseOrderID"] = varPOID;
                        txtDocumentNumber.Text = varTransactionNumber;
                        //if (cmbStatus.SelectedValue == "2")
                        //{
                        ExportToPDF();
                        //}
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
                    //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                    //}
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                varError_Number = objWS_MaterialManagement.MM_TPurchaseOrder_Update(Convert.ToInt32((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["PurchaseOrderID"].ToString()), Convert.ToInt32((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                    Convert.ToByte(cmbOrdertype.SelectedValue), Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value),
                                    txtDocumentNumber.Text.Trim(),
                                    Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), Convert.ToDateTime(dtpDocumentDate.SelectedDate),
                                    txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                                    Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value),
                                    Convert.ToByte(cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                    Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value),
                                    Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue),
                                    txtSupplierName.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue),
                                    Convert.ToDecimal(txtExchangeRate.Text.Trim() == "" ? "0" : txtExchangeRate.Text.Trim()), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                    Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToInt16(cmbRefDocType.SelectedValue),
                                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerRefID.Value),
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)),
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)),
                                    Convert.ToDecimal(txtTotalItemTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemTCDAmount.Text)),
                                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)),
                                    Convert.ToDecimal(txtTotalItemDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTotalItemDiscountAmount.Text)),
                                    Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)),
                                    Convert.ToDecimal(txtSuspenseAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSuspenseAmount.Text)),
                                    txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                                    Convert.ToInt32(cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue),
                                    Convert.ToInt32(cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue),
                                    Convert.ToInt32(cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue),
                                    (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet),
                                    (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet),
                                    (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_TCDDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet).Copy(),
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet).Copy()),
                                    ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet)),
                                    (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder)] as DataSet),
                                    varFromAuthorized, txtProformaInvoiceNo.Text.Trim(),
                                    Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate)),
                                    Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGSTAmount.Text)),
                                    cmbShippingMode.SelectedItem.Text,
                            cmbShippingTerm.SelectedItem.Text);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        //if (cmbStatus.SelectedValue == "2")
                        // {
                        ExportToPDF();
                        // }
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
                    //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                    //}
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }

                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
            return varError_Number;
        }
        #endregion

        //#region Update_Record_Status

        //protected void Update_Record_Status()
        //{
        //    try
        //    {
        //        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, false, Convert.ToInt32(hdfShortCloseReasonUDTID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfShortCloseReasonUDTID.Value), null, null) == 0)
        //        {
        //            Set_Operation_Button();
        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //    }
        //    finally
        //    {

        //    }

        //}

        //#endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varAmendmentNo)
        {
            cmbAmendmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentNo); i >= 0; i--)
            {
                if (varAmendmentNo == 0)
                {
                    cmbAmendmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendmentNo.SelectedValue = varAmendmentNo.ToString();
            ViewState["RecordWise_Max_AmendmentNo"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        //protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        objWS_General = new WS_DentaSoft.WS_General();
        //        if (objWS_General.Update_Into_TCD_Detail_DataSet_New((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            //if (SQL_MyDataSet_Detail_Information != null)
        //            //{
        //            ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

        //        //if (CheckForSupplierIsMandatory() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        //{


        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            int varError_Number = 0;
        //            int varPurchaseOrderID = 0;
        //            int varRFQReferenceID = 0;
        //            string varTransactionNumber = "";
        //            btnCalculateTCD_Click(sender, e);
        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    if ((bool)ViewState["ScreenInEditMode"] == true)
        //                    {
        //                        varError_Number = Update_Record(true);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        varError_Number = Insert_Record(false, true, out varTransactionNumber, out varPurchaseOrderID, out varRFQReferenceID);
        //                        if (varError_Number == 0)
        //                        {
        //                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
        //                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //                        }
        //                    }
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Common_Status.Amend:
        //                    {
        //                        if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
        //                        {
        //                            Amend_Record(true);
        //                        }
        //                    }
        //                    break;
        //            }
        //        }
        //        //}
        //        //}
        //    }
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TPurchaseOrder_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            try
            {
                //*** Screen wise changes for parameter solve by kartikey
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TPurchaseOrder_Search(0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, txtDocumentNumber.Text.Trim(), Convert.ToByte(0), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, "", 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", objLogin_Information.NullDate, false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TPurchaseOrder_Search(0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToByte(cmbOrdertype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrdertype.SelectedValue),
                        Convert.ToInt32(hdfPurchaseTypeGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseTypeGroupID.Value), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtDocumentNumber.Text.Trim(), Convert.ToByte(0), Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEntryDate.SelectedDate)),
                        Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfSupplierBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierBranchID.Value), txtSupplierName.Text.Trim(), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(hdfRefSaleOrderID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefSaleOrderID.Value), Convert.ToInt32(hdfRefSaleOrderReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefSaleOrderReferenceID.Value), 0,
                        Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), txtRemark.Text.Trim(), txtProformaInvoiceNo.Text.Trim(), Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpProformaInvoiceDate.SelectedDate)),
                        false, out SQL_MyDataAdapter, out Sql_MyDataSet);
                }

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["MM_TPurchaseOrder_DataSet"] = Sql_MyDataSet;
                    Session["MM_TPurchaseOrder_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    //if (ViewState["GRExists"].ToString() == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed).ToString())
                    if (Convert.ToBoolean(ViewState["GRExists"]) == true)
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnDelete.Enabled = false;
                        btnDelete_Top.Enabled = false;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                        btnSave_Top.Enabled = true;
                        btnDelete.Enabled = true;
                        btnDelete_Top.Enabled = true;
                    }
                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (
                   dtpDocumentDate.SelectedDate != Convert.ToDateTime((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Transactiondate"])
                    || txtReferenceEntryNo.Text != Convert.ToString((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReferenceEntryNo"])
                    || txtExchangeRate.Text != (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ExchangeRate"].ToString()
                    || cmbCurrency.SelectedValue != Convert.ToString((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CurrencyID"])
                    || dtpEntryDate.SelectedDate != Convert.ToDateTime((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["EntryDate"])
                    || hdfGroupTCDID.Value != (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["GroupTCDID"].ToString()
                    || hdfPayTermID.Value != (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["PayTermID"].ToString()
                )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                return false;
            }
        }

        #endregion

        #region Version_Record

        //protected int Amend_Record(bool varFromAuthorized)
        //{
        //    int varPurchaseOrderID = 0;
        //    int varPurchaseOrderReferenceID = 0;
        //    int varError_Number = 0;
        //    string varTransactionNumber = "";

        //    try
        //    {
        //        if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
        //        {
        //            ViewState["AutomaticNumberingSystem"] = false;
        //            varError_Number = Insert_Record(true, varFromAuthorized, out varTransactionNumber, out varPurchaseOrderID, out varPurchaseOrderReferenceID);

        //            //$$$ If amendment is sucessful
        //            if (varError_Number == 0)
        //            {
        //                ViewState["PurchaseOrderID"] = varPurchaseOrderID;
        //                ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
        //                ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
        //                if (Update_Into_DataSet() == true)
        //                {
        //                    Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
        //                    Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //                    ViewState["PurchaseOrderID"] = varPurchaseOrderID;
        //                    ViewState["ReferenceID"] = varPurchaseOrderReferenceID;
        //                    Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false, false);
        //                    cmbAmendmentNo.SelectedValue = ViewState["RecordWise_Max_AmendmentNo"].ToString();
        //                    if (varFromAuthorized)
        //                    {
        //                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
        //                        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
        //                    }
        //                    else
        //                    {
        //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
        //                    }
        //                    Set_Operation_Button();
        //                }
        //                //$$$ If update into dataset is not sucessful
        //                else
        //                {
        //                    Clear_Page_Control();
        //                    Set_Operation_Button();
        //                    if (varFromAuthorized == true)
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
        //                    }
        //                    else
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
        //                    }

        //                }
        //            }
        //            //$$$ If amend is not sucessful
        //            else
        //            {
        //                //$$$ If Unique Key Violation 
        //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                }
        //                //$$$ If Other than Unique Key Violation
        //                else
        //                {
        //                    if (varFromAuthorized == true)
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
        //                    }
        //                    else
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
        //                    }

        //                }
        //            }
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());

        //        }
        //    }
        //    catch
        //    {
        //        varError_Number = -1;
        //        if (varFromAuthorized == true)
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
        //        }
        //    }
        //    finally
        //    {

        //    }
        //    return varError_Number;
        //}

        #endregion

        #region cmbAmendmentNo_SelectedIndexChanged

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SqlDataAdapter Sql_MyDataSet_Amendment = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SqlDataAdapter SQL_MyDataAdapter_Amendmentno = new SqlDataAdapter();
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter

                    SearchResult = objWS_MaterialManagement.MM_TPurchaseOrder_Search(0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, txtDocumentNumber.Text.Trim(), Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, 0, "", 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", objLogin_Information.NullDate, true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        ///Set_New_Operation_Button();
                        Set_Operation_Button();
                        Set_Navigate_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement.Dispose();
                    Sql_MyDataSet = null;
                    Sql_MyDataSet_Amendment = null;
                }
            }
        }

        #endregion

        #endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;

            DataSet Sql_MyDataSet = new DataSet();

            try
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


                    Sql_MyDataSet = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet);
                    int varTotalCount = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count;
                    int varDeletedPurchaseOrderID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["PurchaseOrderID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"];
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.MM_TPurchaseOrder_Delete(varDeletedPurchaseOrderID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["MM_TPurchaseOrder_DataSet"] = Sql_MyDataSet;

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
                                Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
            }

            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
            }

        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                // if (ViewState["StatusID"].ToString() == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed).ToString())
                if (Convert.ToBoolean(ViewState["GRExists"]) == true)
                {
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                    btnDelete.Enabled = false;
                    btnDelete_Top.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    btnSave_Top.Enabled = true;
                    btnDelete.Enabled = true;
                    btnDelete_Top.Enabled = true;
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Version_Combo(Convert.ToByte((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                //if (ViewState["StatusID"].ToString() == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed).ToString())
                if (Convert.ToBoolean(ViewState["GRExists"]) == true)
                {
                    btnSave.Enabled = false;
                    btnSave_Top.Enabled = false;
                    btnDelete.Enabled = false;
                    btnDelete_Top.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    btnSave_Top.Enabled = true;
                    btnDelete.Enabled = true;
                    btnDelete_Top.Enabled = true;
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Version_Combo(Convert.ToByte((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    if (lblStatusSet.Text == "Close")
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                        btnSave_Top.Enabled = true;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                btnSave.Visible = true;
                btnSave_Top.Visible = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            if (cmbReportType.SelectedValue == "22")
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder_Supplier.rpt"));
            }
            else if (cmbReportType.SelectedValue == "5")
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder.rpt"));
            }
            else if (cmbReportType.SelectedValue == "12") //regular 
            {
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TPurchaseOrder_Regular.rpt"));
            }
            if (objWS_Report.Purchase_Order(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"]) as DataSet), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
                Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)),
                Convert.ToInt32(hdfSupplierBranchID.Value),
                Convert.ToInt32(cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue),
                Convert.ToInt32(cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue),
                Convert.ToInt32(cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue),
                cmbBillTO.SelectedItem.Text,
                cmbShipTO.SelectedItem.Text,
                cmbOrderDuration.SelectedItem.Text,
                (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            if (txtDocumentNumber.Text == null || txtDocumentNumber.Text == "")
            {
                ajxmngr.Alert("Please Enter Voucher No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                return;
            }
            else
            {
                tltpSendMail.Visible = true;
                tltpSendMail.Show();
            }
                     
        }
        protected void btnMailSend_Click(object sender, EventArgs e)
        {
            var name = "";            
            if (txtEmailTo.Text == null || txtEmailTo.Text == "")
            {
                ajxmngr.Alert("Please Enter Email Id ");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailTo);
                return;
            }
            if (txtSubject.Text == null || txtSubject.Text == "")
            {
                ajxmngr.Alert("Please Enter Email Subject");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                return;
            }
            if (txtEmailBody.Text == null || txtEmailBody.Text == "")
            {
                ajxmngr.Alert("Please Enter Email Body");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailBody);
                return;
            }
            ReportDocument myReportDocument = new ReportDocument();
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {             
                if (cmbReportType.SelectedValue == "22")
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder_Supplier.rpt"));
                }
                else if (cmbReportType.SelectedValue == "5")
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder.rpt"));
                }
                else if (cmbReportType.SelectedValue == "12") //regular 
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_mm_TPurchaseOrder_Regular.rpt"));
                }
                string str = cmbReportTypeforSendMail.SelectedItem.Text.Trim();
                str = str.Replace(" ", "");
                string varPurchaseOrderNo = txtDocumentNumber.Text + "_" + str;
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.PurchaseOrderInvoice);
                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
                string filName = folderPath + varPurchaseOrderNo.ToUpper() + ".PDF";

                string AzurePath = CurrentYear + "/" + CurrentMonth + "/";

                if (!System.IO.Directory.Exists(folderPath))
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }


                myReportDocument = objWS_Report.Purchase_Order_For_SendMail(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"]) as DataSet), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                    Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
                    Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                    Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)),
                    Convert.ToInt32(hdfSupplierBranchID.Value),
                    Convert.ToInt32(cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue),
                    Convert.ToInt32(cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue),
                    Convert.ToInt32(cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue),
                    cmbBillTO.SelectedItem.Text,
                    cmbShipTO.SelectedItem.Text,
                    cmbOrderDuration.SelectedItem.Text,
                    (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]);

                if (File.Exists(filName))
                    File.Delete(filName);

                myReportDocument.Refresh();
                myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                // Azure Start 
                new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.PurchaseOrderInvoice, filName, AzurePath, "");
                //Azure End

                BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                documentFilesDTO.DocumentID = 0;
                documentFilesDTO.VersionNumber = 1;
                documentFilesDTO.RelatedVersionID = 1;
                documentFilesDTO.RelatedVersionNumber = 1;
                documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.PurchaseOrderInvoice;
                documentFilesDTO.StatusID = 1;
                documentFilesDTO.Description = null;
                documentFilesDTO.FileName = varPurchaseOrderNo;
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
                documentFilesDTO.UploadedFileName = txtDocumentNumber.Text + "_" + str;
                documentFilesDTO.TransactionNumber = txtDocumentNumber.Text;
                Guid emailAttachmentID = Guid.NewGuid();
                documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                SendMail(emailAttachmentID);
                ajxmngr.Alert("Email Sent Successfully.");
                txtSubject.Text = "";
                txtEmailCC.Text = "";
                txtEmailBody.Content = "";
            }
            catch (Exception ex)
            {
                myReportDocument.Close();
                myReportDocument.Dispose();
                ajxmngr.Alert(ex.Message);
                return;
            }       
        }
        protected void SendMail(Guid emailAttachmentID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet PurchaseOrdr_Detail_DataSet;
            PurchaseOrdr_Detail_DataSet = (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet);

            int varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder;
            //int varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_ClientService;

            //DateTime dt = Convert.ToDateTime(dtpJobDate.SelectedDate);
            DateTime dt = Convert.ToDateTime(dtpDocumentDate.SelectedDate);
            string InvoiceDate = dt.ToShortDateString();
            
            string str = cmbReportTypeforSendMail.SelectedItem.Text.Trim();
            str = str.Replace(" ", "");

            DataView view = new DataView(PurchaseOrdr_Detail_DataSet.Tables[0]);
            DataTable distinctValues = view.ToTable(true, "PurchaseOrderId");

          

            if (PurchaseOrdr_Detail_DataSet != null)
            {
                //DataSet setupForOU = new DataSet();
                //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtDocumentNumber.Text, null);
                ////setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, "JDID-2021-4772", null);
                //string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
                //int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);

                //string EmailMessageTemplate = string.Empty;
                //EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageTextSender((short)varSoftwareSubComponentID);
                //if (!String.IsNullOrEmpty(EmailMessageTemplate))
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<count>>", varCount);
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CourierName>>", (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[0].Rows[0]["PurchaseOrderId"].ToString());
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<TrackingNo>>", (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[0].Rows[0]["PurchaseOrderId"].ToString());
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<InvoiceDate>>", InvoiceDate);
                //}
                //Database insertion code
                BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                objEmailTransactionDTO.EmailTo = txtEmailTo.Text.Trim();
                objEmailTransactionDTO.EmailToName = txtEmailTo.Text.Trim();
                objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                objEmailTransactionDTO.EmailCC = "";
                objEmailTransactionDTO.EmailBcc = "";
                //objEmailTransactionDTO.Subject = "Shipment sent - " + (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[0].Rows[0]["Courier"].ToString() + " Tracking No. " + (ViewState["PP_TJobDelivery_Detail"] as DataSet).Tables[0].Rows[0]["OutgoingCourierAWBNo"].ToString() + " - " + InvoiceDate;
                objEmailTransactionDTO.Subject = txtSubject.Text; //"Purchase Order Invoice- " + (ViewState["MM_TPurchaseOrder_DataSet"] as DataSet).Tables[0].Rows[0]["PurchaseOrderId"].ToString();
                objEmailTransactionDTO.MessageText = txtEmailBody.Text; ///"Text";
                objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
                objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objEmailTransactionDTO.Status = 0;
                objEmailTransactionDTO.EmailTypeID = 1;
                objEmailTransactionDTO.SituationCode = (short)5010;
                objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                objEmailTransactionDTO.SituationDescription = "Purchase Order Invoice";   //"Purchase Order";
                objEmailTransactionDTO.TransactionNumber = txtDocumentNumber.Text;  //"JDID-2021-4757";  //txtDocumentNumber.Text;
                objEmailTransactionDTO.CustomerID = Convert.ToInt32(hdfOrganizationUnitID.Value);
                objEmailTransactionDTO.BranchID = (Convert.ToInt32(hdfPurchaseOrganizationID.Value));//596;//
                objEmailTransactionDTO.JobEntryNo = str + "_" + txtDocumentNumber.Text; //"JDID-2021-4757";//
                objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                objEmailTransactionDTO.DoctorID = 0;//Convert.ToInt32(JobDelivery_Detail_DataSet.Tables[0].Rows[0]["DoctorID"]);
                objEmailTransactionDTO.IsManual = true;
                BL_Common.Form_Common_Method.Save_EmailTransaction_PurchaseOrderInvoice(objEmailTransactionDTO, null);
                // update Document_Files with emailAttachmentID wehre 27 and transa/..
                if (objEmailTransactionDTO.EmailAttachmentsID != null)
                {
                    BL_Common.Form_Common_Method.Update_Document_Files(objEmailTransactionDTO, (int)BL_Common.Common.Enum_FolderID.PurchaseOrderInvoice, txtDocumentNumber.Text);
                }

            }
        }
        private void ExportToPDF()
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            string varInvoiceNo = txtDocumentNumber.Text.Trim().Replace('/', '-');

            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Purchase_Order);
            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

            string AzurePath = "PurchaseOrder";

            string filName = folderPath + varInvoiceNo.ToUpper() + ".PDF";

            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }
            if (varInvoiceNo.Trim().Contains("/") == false)
            {
                try
                {
                    //if (cmbReportType.SelectedValue != "5")
                    //{
                    //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder_Supplier.rpt"));
                    //}
                    //else
                    //{
                    //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder.rpt"));
                    //}
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TPurchaseOrder.rpt"));
                    if (objWS_Report.Export_Purchase_Order(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"]) as DataSet), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToByte(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
                        Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                        Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)),
                        Convert.ToInt32(hdfSupplierBranchID.Value),
                        Convert.ToInt32(cmbBillTO.SelectedValue == "" ? "0" : cmbBillTO.SelectedValue),
                        Convert.ToInt32(cmbShipTO.SelectedValue == "" ? "0" : cmbShipTO.SelectedValue),
                        Convert.ToInt32(cmbOrderDuration.SelectedValue == "" ? "0" : cmbOrderDuration.SelectedValue),
                        cmbBillTO.SelectedItem.Text,
                        cmbShipTO.SelectedItem.Text,
                        cmbOrderDuration.SelectedItem.Text,
                        (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        return;
                    }

                    if (File.Exists(filName))
                        File.Delete(filName);

                    myReportDocument.Refresh();
                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                    new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.Purchase_Order, filName, AzurePath, AzurePath);
                    ////sudhir
                    //BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    //documentFilesDTO.DocumentID = 0;
                    //documentFilesDTO.VersionNumber = 1;
                    //documentFilesDTO.RelatedVersionID = 1;
                    //documentFilesDTO.RelatedVersionNumber = 1;
                    //documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.Customer_Service_Invoice;
                    //documentFilesDTO.StatusID = 1;
                    //documentFilesDTO.Description = null;
                    //documentFilesDTO.FileName = varInvoiceNo;
                    //documentFilesDTO.VirtualFilePath = null;
                    //documentFilesDTO.PhysicalFilePath = folderPath;
                    //documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    //documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    //documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    //documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    //documentFilesDTO.IsDeleted = false;
                    //documentFilesDTO.PublishOn = DateTime.Now;
                    //documentFilesDTO.ExpirationOn = DateTime.Now;
                    //documentFilesDTO.FileSize = "0";
                    //documentFilesDTO.FileType = "pdf";
                    //documentFilesDTO.UploadedFileName = txtTransactionNumber.Text;
                    //documentFilesDTO.TransactionNumber = txtTransactionNumber.Text;
                    //Guid emailAttachmentID = Guid.NewGuid();
                    //documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                    //new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                    //SendMail(emailAttachmentID);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    myReportDocument.Close();
                    myReportDocument.Dispose();
                    ajxmngr.Alert(ex.Message);
                    return;
                }
            }

            myReportDocument.Close();
            myReportDocument.Dispose();
            objWS_MaterialManagement.Dispose();
            // ajxmngr.Alert("Email Sent Successfully.");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);

        }






        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TPurchaseOrder_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TPurchaseOrder_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorder].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet((ViewState["MM_TPurchaseOrder_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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

                    if (Convert.ToBoolean(ViewState["GRExists"]) == true)
                    {
                        btnSave.Enabled = false;
                        btnSave_Top.Enabled = false;
                        btnDelete.Enabled = false;
                        btnDelete_Top.Enabled = false;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                        btnSave_Top.Enabled = true;
                        btnDelete.Enabled = true;
                        btnDelete_Top.Enabled = true;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;

        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column_Invoice"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_OrderUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }
        //Grid New Code
        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TPurchaseOrder_DataSet_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        private void SetItemNatureControls(GridEditableItem varGridEditableItem, byte varItemNatureID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if ((varGridEditableItem[pconst_grdItemInformation_RefDocDetailID].Controls[0] as RadNumericTextBox).Text != "" && (varGridEditableItem[pconst_grdItemInformation_RefDocDetailID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).Enabled = false;
                (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    // (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    // (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //(varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    // (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;

                }

                if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
            }
            else
            {
                if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;
                    }
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
                else if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox));
                }
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            //  BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage1(Session, grdItemInformation, e, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            // BL_Common.Grid_Common_Function.Set_Grid_Column_TabIndex(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int varModuleDetailID, varModuleReferenceID;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text);
                varModuleReferenceID = Convert.ToInt32((item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                LinkButton lnkbtnItemTCD = (LinkButton)item[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD");



                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_OrderUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));

                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                if ((item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular).ToString();
                }
                SetItemNatureControls(item, Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue));
                setLoginCompanyOUDetails(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value), e);

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && varModuleDetailID.ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;


                    //if ((cmbStatus.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) || ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))) && cmbAmendmentNo.Items.Count > 0))
                    if (cmbAmendmentNo.Items.Count > 0)
                    {
                        SetColumnAvailableForAmend(Convert.ToByte((item[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue), e);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);

                    }
                }

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_OrderUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

                // (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                // (item[pconst_grdItemInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    if (objLogin_Information.AllowChangePurchaseRate)
                    {
                        (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = false;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                }

                (item[pconst_grdItemInformation_TCDAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_TCDAmount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


            }

            if (e.Item is GridCommandItem)
            {
                //  text to be taken from database
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;


            }
        }
        private void SetColumnAvailableForAmend(byte varItemNatureID, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem item = (GridEditableItem)e.Item;
            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
            (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
            else
            {
                (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
            (item[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
            (item[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
            (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            //Nikhil
            //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).Enabled = false;
            //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).DatePopupButton.Enabled = false;
            //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).DateInput.ReadOnly = true;
            //(item[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;

            // (item[pconst_grdItemInformation_RequiredDate].FindControl("txtRequiredDate") as TextBox).ReadOnly = true;

            (item[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
            (item[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            (item[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
            (item[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
            }
        }
        private void setLoginCompanyOUDetails(byte varPOLevel, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem item = (GridEditableItem)e.Item;

            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                (item[pconst_grdItemInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                (item[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
            }
        }
        private void setLoginCompanyOUDetails_New(byte varPOLevel, DataSet SQL_MyDataSet_Detail_Information)
        {

            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_CompanyID] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OrganizationUnitID] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                }

                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;

            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWarehouseCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).TextChanged += new EventHandler(txtRate_TextChanged);
                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtGroupTCDCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, ((e.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWarehouseCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).TextChanged += new EventHandler(txtRate_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox));

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOfGST(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox), null, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox),
                  ((e.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox),
                   ((e.Item as GridEditableItem)[pconst_grdItemInformation_IGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_CGSTAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_SGSTAmount].Controls[0] as TextBox));


                //  BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_OrderUnits, pconst_grdItemInformation_Rate, pconst_grdItemInformation_Amount);
            }
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if ((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_PurchaseOrderDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_PurchaseOrderDetailID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed.");
                    return;
                }
            }
            //if ((e.CommandName == RadGrid.EditCommandName)  ||
            //    (e.CommandName == RadGrid.InitInsertCommandName))
            //{
            //    if ((bool)ViewState["ScreenInEditMode"] == true)
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit Not Allowed.");
            //        return;
            //    }
            //}
            hdfSearchComponent.Value = "";
            if (hdfPurchaseOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                e.Canceled = true;
                return;
            }
            if (hdfSupplierID.Value == "")
            {
                ajxmngr.Alert("Please Provide Supplier.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                e.Canceled = true;
                return;
            }
            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && e.CommandName == RadGrid.InitInsertCommandName)
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                e.Canceled = true;
                return;
            }
            //if ((cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType) || txtRefDocNumber.Text != "" )
            //{
            //    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySeven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            //    e.Canceled = true;
            //    return;
            //}

            if (
                   (e.CommandName == RadGrid.PerformInsertCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                  )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = null;
                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = (ViewState["MM_TPurchaseOrder_DataSet_Detail_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                        return;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                        return;
                    }
                }
            }

        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemIDComp)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_PriceListIDComp)
                //{
                //    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_PriceListCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_PriceList, false);
                //    }
                //}
                if (varColumnUniqueName == pconst_grdItemInformation_OrderUnits)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_OrderUnits, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Rate, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Amount)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyEight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Amount, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemNatureID_Comp)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemNatureID_Comp, false);
                }

                if (varColumnUniqueName == pconst_grdItemInformation_UOMIDComp)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemComp, false);
                }

                if (varColumnUniqueName == "#")
                {
                    ajxmngr.Alert("Please Provide TCD");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdInvoiceTCD, varItemIndex, "TCD$", false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseOrder_DataSet_Detail"];
                    ViewState["MM_TPurchaseOrder_DataSet_Detail_Compare"] = (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Copy();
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
                            if (DataSet_Row[pconst_grdItemInformation_GroupTCDID].ToString() != 0.ToString() && ViewState["ItemLevelTCDAmount"] != null)
                            {
                                //DataSet_Row[pconst_grdItemInformation_TCDAmount] = CalculateTCDAmount(DataSet_Row);
                                DataSet_Row[pconst_grdItemInformation_ItemTCDAmount] = ViewState["ItemLevelTCDAmount"].ToString();
                                DataSet_Row[pconst_grdItemInformation_ItemDiscountAmount] = ViewState["ItemLevelDiscountAmount"].ToString();
                                DataSet_Row[pconst_grdItemInformation_SuspenseAmount] = ViewState["ItemLevelSuspenseAmount"].ToString();
                                //DataSet_Row[pconst_grdItemInformation_NetRate] = CalculateNetRate(DataSet_Row);
                                ViewState["ItemLevelTCDAmount"] = null;
                                ViewState["ItemLevelDiscountAmount"] = null;
                                ViewState["ItemLevelSuspenseAmount"] = null;
                            }


                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_PurchaseOrderDetailID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_ItemGrid(DataSet_Row, e) == true)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if ((cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && txtRefDocNumber.Text == "")
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem(" + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TPurchaseOrder_DataSet_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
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

        #region Check_For_Grid_Change

        protected bool Check_For_Change_ItemGrid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (ViewState["MM_TPurchaseOrder_DataSet_Detail_Compare"] as DataSet);
            try
            {
                if (
                    (DataSet_Row[pconst_grdItemInformation_UOMCode.Remove(pconst_grdItemInformation_UOMCode.Length - 1)].ToString() != Convert.ToString(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UOMCode.Remove(pconst_grdItemInformation_UOMCode.Length - 1)].ToString()) ||
                    (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.Length - 1)]) != Convert.ToDecimal(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.Length - 1)])) ||
                    (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)]) != Convert.ToDecimal(SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.Length - 1)])))
                    //  (DataSet_Row[pconst_grdItemInformation_GroupTCDCode.Remove(pconst_grdItemInformation_GroupTCDCode.Length - 1)].ToString() != SQL_MyDataSet.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_GroupTCDCode.Remove(pconst_grdItemInformation_GroupTCDCode.Length - 1)].ToString()))
                    )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return false;
            }
        }
        #endregion

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbCurrency.SelectedValue == objLogin_Information.LocalCurrencyID.ToString())
            {
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
            else
            {
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingSystem.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType_Top.SelectedValue = cmbReportType.SelectedValue;
            cmbReportTypeforSendMail.SelectedValue = cmbReportType.SelectedValue;
        }

        protected void cmbReportType_Top_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbReportType.SelectedValue = cmbReportType_Top.SelectedValue;
            cmbReportTypeforSendMail.SelectedValue = cmbReportType_Top.SelectedValue;
        }

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblDocumentNumber.Font.Bold = true;
                lblDocumentNumber.Font.Italic = true;
                rqfvDocumentNumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblDocumentNumber.Font.Bold = false;
                lblDocumentNumber.Font.Italic = false;
                rqfvDocumentNumber.Enabled = false;
                if (dtpDocumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
                }
            }
        }

        #endregion

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? (objLogin_Information.LoginCompanyID).ToString() : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            (varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = My_DataRow["StandardCost"].ToString();

            //int varModuleDetailID, varModuleReferenceID;
            //LinkButton lnkbtnAttribute = new LinkButton();
            //if ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text != "" && ((varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text);
            //    varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

            //    lnkbtnAttribute = (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemAttribute].FindControl("lnkbtnAttribute");
            //    lnkbtnAttribute.Visible = true;
            //    lnkbtnAttribute.Attributes.Add("onclick", "Open_MM_CommonItemAttributeWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + (varGridEditableItem[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox).Text + "," + varModuleDetailID + "," + varModuleReferenceID + "," + ViewState["PurchaseOrder_Detail_SerialNo"].ToString() + ")");
            //}
            //else
            //{
            //    lnkbtnAttribute.Visible = false;
            //}
            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
            {
                string msg1 = BL_Common.Form_Common_Method.Check_Item_HSNCode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (int)BL_Common.Common.Enum_SituationID.None);

                if (msg1 != "")
                {
                    (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                    ajxmngr.Alert(msg1);
                    return;
                }
            }

            DataSet Pricelist_Alldata = new DataSet();
            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                if (Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date > newGSTEffectDate.Date)
                {

                    DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text),
                       0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                        , objLogin_Information.LoginOrganizationUnitID);

                    if (dsMM_TDirectSale_GetItemGSTRate != null)
                    {

                        if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                            {
                                //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"]),
                                //     objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                //    Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                                //    (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                //{
                                //    (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                //    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                //    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                //    ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"]);
                                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);

                                //    return;
                                //}

                                if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                    objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                    Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                     Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                {
                                    (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                    ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                    return;
                                }

                            }
                        }

                        ViewState["StateID"] = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0]["StateID"];

                        if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                            ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);

                            return;
                        }

                        if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                        {
                            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                            ajxmngr.Alert("Provided Supplier State not found");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);

                            return;
                        }

                        //if (Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate]) == 0 ||
                        //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate]) == 0 ||
                        //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate]) == 0)
                        if (dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count == 0)
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                            ajxmngr.Alert("Item Tax not mapped for Code : " + (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text);

                            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                            return;
                        }

                        if (Convert.ToInt32(ViewState["StateID"]) == 1)//With in State of OU and Customer or Supplier
                        {

                            (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate].ToString();
                            (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "0";
                        }
                        else //Outside State of OU and Customer or Supplier
                        {
                            (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "0";
                            (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "0";
                            (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate].ToString();
                        }

                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                        ajxmngr.Alert("GST Not Found");
                        return;
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "0";
                    (varGridEditableItem[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "0";
                    (varGridEditableItem[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "0";
                }




                Pricelist_Alldata = objWS_MaterialManagement.Get_PP_MPricelist_Rate(Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_PriceListType.Purchase), 0, Convert.ToDateTime(dtpEntryDate.SelectedDate));
                if (Pricelist_Alldata.Tables[0].Rows.Count != 0)
                {
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["ActualRate"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceListID"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceListCode"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceList"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["MinimumRate"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["MaximumRate"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(Pricelist_Alldata.Tables[0].Rows[0]["FixedRate"].ToString());
                    if (Convert.ToBoolean(Pricelist_Alldata.Tables[0].Rows[0]["FixedRate"]) == true)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                    (varGridEditableItem[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";

                    ajxmngr.Alert("Provided Item not belongs to selected Supplier pricelist.");
                }
                objWS_MaterialManagement.Dispose();
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text = "";
            }
            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_OrderUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);

            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;


        }

        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (dtpDocumentDate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                return;
            }
            else if (cmbCurrency.SelectedValue == "" || cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFour]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }
            else if ((varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                return;
            }
            else if ((varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                (sender as TextBox).Text = "";
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
                }
                return;
            }
            else if ((varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text == "" || (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox));
                return;
            }
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_PriceListCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), dtpDocumentDate.SelectedDate, ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), ((varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Purchase), Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text)), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WarehouseCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, (sender as TextBox).Text.ToString(), 0, false, true, false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.Three));
            (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                }
                (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), pconst_grdItemInformation_CompanyCode.ToString(), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_CompanyID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                }
                (varGridEditableItem[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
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

        protected void txtShortCloseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShortCloseCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason, txtShortCloseCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseCode.Text.ToString(), false, true, txtShortCloseCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason, 1, 1, 0, "", txtShortCloseCode.Text, false, true);

            hdfShortCloseReasonUDTID.Value = My_DataRow["ID"].ToString();
            txtShortCloseCode.Text = My_DataRow["Code"].ToString();
            txtShortClose.Text = My_DataRow["Description"].ToString();
            if (txtShortCloseCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseCode);
            }


        }

        protected void cmbStatus_SelectedIndexChanged(object sende, EventArgs e)
        {
            //if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            //{
            //    txtShortCloseCode.ReadOnly = false;
            //    imgbtnShortClose.Enabled = true;
            //    lblShortClose.Font.Bold = true;
            //    //rqfvShortCloseCode.Enabled = true;
            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //    //DataRow My_DataRow;
            //    // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseCode.Text.Trim(), false, true, txtShortCloseCode.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason, txtShortCloseCode.Text.Trim(), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            //    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtShortCloseCode.Text.ToString(), false, true, txtShortCloseCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.UDT_PurchaseOrder_Short_Close_Reason, 1, 1, 0, "", txtShortCloseCode.Text, false, true);

            //    //hdfShortCloseReasonUDTID.Value = My_DataRow["ID"].ToString();
            //    //txtShortCloseCode.Text = My_DataRow["Code"].ToString();
            //    //txtShortClose.Text = My_DataRow["Description"].ToString();
            //    hdfShortCloseReasonUDTID.Value = "";
            //    txtShortCloseCode.Text = "";
            //    txtShortClose.Text = "";
            //}
            //else
            //{
            //    txtShortCloseCode.ReadOnly = true;
            //    imgbtnShortClose.Enabled = false;
            //    lblShortClose.Font.Bold = false;
            //    //rqfvShortCloseCode.Enabled = false;
            //    hdfShortCloseReasonUDTID.Value = "";
            //    txtShortCloseCode.Text = "";
            //    txtShortClose.Text = "";
            //}
            if (cmbAmendmentNo.Items.Count > 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendmentNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNo);
            }
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow, 0, 0, txtPayTermCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_Common_Status.Activate, true, false, true, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);

            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTermDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfPayTermID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
        }

        protected void txtPurchaseOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //if (hdfPurchaseOrganizationID.Value != "" && (grdItemInformation.Items.Count > 0 || hdfSupplierID.Value !=""))
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_PO"] = true;
            //    return;
            //}
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_PO"] = true;
                return;
            }
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchaseOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseOrganizationCode.ID, out My_DataRow);
            hdfPurchaseOrganizationID.Value = My_DataRow["ID"].ToString();
            txtPurchaseOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtPurchaseOrganizationDescription.Text = My_DataRow["Description"].ToString();
            hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
            hdfCompanyID.Value = My_DataRow["CompanyID"].ToString();
            hdfOrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                ViewState["PurchaseOrganizationCode"] = txtPurchaseOrganizationCode.Text;
                //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
            }

            if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Text = "";
                txtRefDocdate.Text = "";
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
            {
                if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) || Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
                {
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplierDescription.Text = "";
                    hdfSupplierBranchID.Value = "";
                    txtBranchCode.Text = "";
                    txtBranch.Text = "";
                    cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                    //currencyChange();
                    hdfPayTermID.Value = "";
                    txtPayTermCode.Text = "";
                    txtPayTermDescription.Text = "";

                    hdfGroupTCDID.Value = "";
                    txtGroupTCDCode.Text = "";
                    txtGroupTCDDescription.Text = "";
                }

            }
        }

        private void SetSupplierTypeControls(bool varDesableAll, bool varCallingFromSetControl)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varDesableAll == false)
            {
                if (cmbSupplierType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbSupplierType.SelectedValue != "")
                {
                    if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                    {
                        txtSupplierName.ReadOnly = false;
                        imgbtnSupplierName.Enabled = true;
                        lblSupplierName.Font.Bold = true;
                        lblSupplier.Font.Bold = false;
                        lblBranch.Font.Bold = false;
                        imgbtnBranch.Enabled = false;
                        imgbtnSupppler.Enabled = false;
                        txtSupplierCode.Text = "";
                        txtSupplierDescription.Text = "";
                        hdfSupplierID.Value = "";
                        txtBranchCode.Text = "";
                        txtBranch.Text = "";
                        hdfSupplierBranchID.Value = "";
                        txtSupplierCode.ReadOnly = true;
                        txtBranchCode.ReadOnly = true;
                        cmbAddress.Enabled = true;
                        rqfvSuppliername.Enabled = true;
                        rqfvSupplierCode.Enabled = false;
                        rqfvBranchCode.Enabled = false;
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, true, false, true);
                        if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbSupplierType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                            btnAddressDetail.Enabled = true;
                            if (varCallingFromSetControl == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                            }
                        }
                        else
                        {
                            btnAddressDetail.Enabled = false;
                            btnAddressDetail.Attributes.Remove("onclick");
                            if (varCallingFromSetControl == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                            }
                        }

                    }
                    else
                    {
                        btnAddressDetail.Enabled = false;
                        txtSupplierName.ReadOnly = true;
                        imgbtnSupplierName.Enabled = false;
                        txtSupplierName.Text = "";
                        lblSupplierName.Font.Bold = false;
                        lblSupplier.Font.Bold = true;
                        lblBranch.Font.Bold = false;
                        imgbtnSupppler.Enabled = true;
                        txtSupplierCode.ReadOnly = false;
                        txtBranchCode.ReadOnly = false;
                        imgbtnBranch.Enabled = true;
                        cmbAddress.Enabled = false;
                        rqfvSuppliername.Enabled = false;
                        rqfvSupplierCode.Enabled = true;
                        rqfvBranchCode.Enabled = false;
                        cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        if (varCallingFromSetControl == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        }
                    }
                }
                else
                {
                    txtSupplierName.ReadOnly = true;
                    imgbtnSupplierName.Enabled = false;
                    lblSupplierName.Font.Bold = false;
                    lblSupplier.Font.Bold = false;
                    lblBranch.Font.Bold = false;
                    imgbtnSupppler.Enabled = false;
                    txtSupplierName.Text = "";
                    txtSupplierCode.Text = "";
                    txtSupplierDescription.Text = "";
                    hdfSupplierID.Value = "";
                    txtBranchCode.Text = "";
                    txtBranch.Text = "";
                    hdfSupplierBranchID.Value = "";
                    txtSupplierCode.ReadOnly = true;
                    txtBranchCode.ReadOnly = true;
                    imgbtnBranch.Enabled = false;
                    cmbAddress.Enabled = false;
                    btnAddressDetail.Enabled = false;
                    rqfvSuppliername.Enabled = false;
                    rqfvSupplierCode.Enabled = false;
                    rqfvBranchCode.Enabled = false;
                    cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
            }
            else
            {
                cmbSupplierType.Enabled = false;
                txtSupplierName.ReadOnly = true;
                imgbtnSupplierName.Enabled = false;
                imgbtnSupppler.Enabled = false;
                txtSupplierCode.ReadOnly = true;
                txtBranchCode.ReadOnly = true;
                imgbtnBranch.Enabled = false;
                cmbAddress.Enabled = false;
                rqfvSuppliername.Enabled = false;
                rqfvSupplierCode.Enabled = false;
                rqfvBranchCode.Enabled = false;
                cmbAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }

        }

        protected void cmbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetSupplierTypeControls(false, false);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfPurchaseOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                txtSupplierCode.Text = "";
                return;
            }
            if (hdfSupplierID.Value != "" && (grdItemInformation.Items.Count > 0 || (grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Supplier"] = true;
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Six));
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            hdfSupplierBranchID.Value = My_DataRow["BranchID"].ToString();
            txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
            txtBranch.Text = My_DataRow["Branch"].ToString();
            cmbCurrency.Enabled = false;
            Get_Supplier_Related_Info();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                {
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplierDescription.Text = "";
                    cmbCurrency.SelectedValue = "0";
                    hdfSupplierBranchID.Value = "";
                    txtBranchCode.Text = "";
                    txtBranch.Text = "";

                    ajxmngr.Alert("Supplier is Blocked and Black Listed by Admin for Non Payment ,Please Contact Admininstrator for More Detail");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }

                SetRelatedInformation(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
                cmbCurrency_SelectedIndexChanged(sender, e);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                cmbCurrency.SelectedValue = (objLogin_Information.LocalCurrencyID).ToString();
                txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Local_Exchange_Rate.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }

            if (My_DataRow["ID"].ToString() == "")
            {
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTermDescription.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
                cmbCurrency.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            //else
            //{
            //Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
            //Get_Supplier_Related_Info();
            //txtTCDAmount.Text = "0";
            //txtDiscountAmount.Text = "0";
            //txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
            //}
            objWS_MaterialManagement.Dispose();
        }
        private void SetRelatedInformation(int varSupplierID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, varSupplierID, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? (objLogin_Information.LocalCurrencyID).ToString() : My_DataRow["CurrencyID"].ToString();
            hdfSupplierMinOrderValue.Value = My_DataRow["MinimumOrderValue"].ToString();


        }

        protected void imgbtnSupplierName_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSuppliername_TextChanged(sender, e);
        }

        protected void txtSuppliername_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierName.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), txtSupplierName.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
            //Set_Focus_To_Next_Control(txtSupplierName);
            ViewState["SupplierName"] = txtSupplierName.Text.ToString();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (hdfSupplierID.Value == "" || hdfSupplierID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), 0, txtBranchCode.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
            hdfSupplierBranchID.Value = My_DataRow["ID"].ToString();
            txtBranchCode.Text = My_DataRow["Code"].ToString();
            txtBranch.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }

        }
        //txtPurchasecategorycode_TextChanged        
        protected void txtPurchaseTypeGroupcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet DataSet_Get_TCDPurchaseSale = new DataSet();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory, txtPurchasecategorycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasecategorycode.ID, out My_DataRow, true, false);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup, txtPurchaseTypeGroupcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseTypeGroupcode.ID, out My_DataRow, objLogin_Information.LoginOrganizationUnitID);

            hdfPurchaseTypeGroupID.Value = My_DataRow["ID"].ToString();
            txtPurchaseTypeGroupcode.Text = My_DataRow["Code"].ToString();
            txtPurchaseTypeGroup.Text = My_DataRow["Description"].ToString();
            hdfTCDCode.Value = My_DataRow["TCDCode"].ToString();
            hdfTCDID.Value = My_DataRow["TCDID"].ToString();
            //hdfPCTCDDescription.Value = My_DataRow["ParentTCDDescription"].ToString();            


            if (dtpDocumentDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Invoice Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                return;
            }


            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                if (dtpDocumentDate.SelectedDate != null && Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date <= newGSTEffectDate.Date)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProformaInvoiceNo);

                    DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfPurchaseTypeGroupID.Value), 0, null);
                    if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                    {
                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                           Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                        for (int i = 0; i < DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count; i++)
                        {
                            if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count != 0)
                            {
                                ViewState["InvoiceTCDID"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDID"].ToString();
                                ViewState["InvoiceTCDCode"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDCode"].ToString();

                                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                    Convert.ToString(ViewState["InvoiceTCDCode"]),
                                    Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                            }
                        }
                    }
                    else
                    {
                        (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                        txtTCDAmount.Text = "0.00";
                        txtDiscountAmount.Text = "0.00";
                        txtNetAmount.Text = (
                                    (
                                    Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                    Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                    ) -
                                    (

                                     Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text))
                                    ).ToString();
                        grdInvoiceTCD.Rebind();

                    }
                    if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"] == null ? "" : ViewState["InvoiceTCDCode"]),
                            Convert.ToString(ViewState["PreviousTCDCode"] == null ? "" : ViewState["PreviousTCDCode"]), 1);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                        Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                    Convert.ToString(ViewState["PreviousTCDCode"]), 1);
            }

        }
        private void AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(string TCDCode, string PreviousTCDCode, int AddOrRemove)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            if (AddOrRemove == 0)
            {

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];

                if (TCDCode != "")
                {
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD,
                    TCDCode, true, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                    HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCDCode.ToString()), out My_DataRow);

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                            }
                        }
                        else
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                            }
                        }

                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToString(My_DataRow["Code"]) == Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]))
                        {
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "False";
                            ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                           
                            grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                            grdInvoiceTCD.DataBind();
                            return;
                        }
                    }

                    if (My_DataRow != null && My_DataRow["Code"].ToString() != "")
                    {
                        DataTable dt = SQL_MyDataSet_Detail_Information.Tables[0].Copy();
                        dt.Rows.Clear();
                        dt.Rows.Add();

                        BL_Common.Common.Get_InvoiceTCDDetailsOFPurchaseOrSaleType(dt, My_DataRow);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dt.Rows[0].ItemArray);
                            //OR //SQL_MyDataSet_Detail_Information.Tables[0].ImportRow(dt.Rows[0]);
                            ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                            grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                            grdInvoiceTCD.DataBind();
                        }

                    }
                }
                else //Remove PreviousTCDCode Exists
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }
                        }
                        else
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];

                                grdInvoiceTCD.DataBind();
                            }

                        }

                    }
                }

            }
            else if (AddOrRemove == 1)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];

                if (SQL_MyDataSet_Detail_Information.Tables[0] != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode
                                || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == PreviousTCDCode)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_Delete] = "True";
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            //if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInvoiceTCD_TCDCode.Remove(pconst_grdInvoiceTCD_TCDCode.Length - 1)]) == TCDCode)
                            //{
                            //    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Remove(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]);
                            //}
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();
                        }
                    }
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;

                    grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    grdInvoiceTCD.DataBind();
                }
            }
        }

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfPurchaseOrganizationID.Value != "")
            {

                if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {

                    if ((Convert.ToBoolean(ViewState["ProperReference_GetDetail"]) == true) && grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_RefDocNo"] = true;
                        return;
                    }
                    else
                    {
                        DataRow My_DataRow = null;
                        if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
                        {
                            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, "", txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, "", txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Four);
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                        }
                        else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                        }
                        ViewState["ProperReference_GetDetail"] = false;
                        ViewState["ImageButtonClicked"] = false;
                        txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                        hdfRefDocID.Value = My_DataRow["ID"].ToString();
                        hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                        if (My_DataRow["TransactionDate"].ToString() != "")
                        {
                            txtRefDocdate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                        }
                        else
                        {
                            txtRefDocdate.Text = "";
                        }
                        ViewState["RefDocNo"] = txtRefDocNumber.Text;
                        ViewState["ConfirmationPostBack_RefDocNo"] = false;

                        if (txtRefDocNumber.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                        }
                        ViewState["ImageButtonClicked"] = false;
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
            }
        }

        private void GetPurchaseQuotationDetails(int varPurchaseQuotationID, int varPurchaseQuotationReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), varPurchaseQuotationID, varPurchaseQuotationReferenceID, 0, "", Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            cmbSupplierType.SelectedValue = My_DataRow["OnetimeRegularID"].ToString();
            hdfSupplierID.Value = My_DataRow["SupplierID"].ToString();
            txtSupplierCode.Text = My_DataRow["SupplierCode"].ToString();
            txtSupplierDescription.Text = My_DataRow["Supplier"].ToString();
            txtSupplierName.Text = My_DataRow["SupplierName"].ToString();
            hdfSupplierBranchID.Value = My_DataRow["SupplierBranchID"].ToString();
            txtBranchCode.Text = My_DataRow["SupplierBranchCode"].ToString();
            txtBranch.Text = My_DataRow["SupplierBranch"].ToString();
            cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString() == "" ? (objLogin_Information.LocalCurrencyID).ToString() : My_DataRow["CurrencyID"].ToString();
            txtExchangeRate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, My_DataRow["ExchangeRate"].ToString());
            hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
            txtPayTermCode.Text = My_DataRow["PayTermCode"].ToString();
            txtPayTermDescription.Text = My_DataRow["PayTerm"].ToString();
            hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
            SetSupplierTypeControls(true, false);
            if (hdfSupplierID.Value != "" && hdfSupplierID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                SetRelatedInformation(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
            }

            if (hdfGroupTCDID.Value != "" && hdfGroupTCDID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                ViewState["Set_Edit_Delete_Column_Invoice"] = true;
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtNetAmount.Text = "";
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";
                txtTotalItemDiscountAmount.Text = "";
                txtSuspenseAmount.Text = "";
                txtDiscountAmount.Text = "";
                grdInvoiceTCD.Rebind();
            }

        }

        protected void txtRefSaleOrder_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtRefSaleOrder.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefSaleOrder.ID, out My_DataRow);//, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtRefSaleOrder.Text.Trim(), objLogin_Information.NullDate,
            //(short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            txtRefSaleOrder.Text = My_DataRow["Transactionnumber"].ToString();
            hdfRefSaleOrderID.Value = My_DataRow["ID"].ToString();
            hdfRefSaleOrderReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefSaleOrder);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }


        protected void txtSaleOrderNo_TextChanged(object sender, EventArgs e)
        {
            if (hdfPurchaseOrganizationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                txtSaleOrderNo.Text = "";
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                return;
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                txtSaleOrderNo.Text = "";
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                return;
            }

            if (Convert.ToInt16(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                txtSaleOrderNo.Text = "";
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                return;
            }

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, txtSaleOrderNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrderNo.ID, out My_DataRow,
            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
            0,
            // Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            0,
            0,
            Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
            0, 0, "", txtSaleOrderNo.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;

            txtSaleOrderNo.Text = My_DataRow["Transactionnumber"].ToString();
            hdfSaleOrderID.Value = My_DataRow["ID"].ToString();
            hdfSaleOrderReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                txtSaleOrderDate.Text = Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetItems);
            }
            else
            {
                txtSaleOrderDate.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
            }
        }


        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
            {
            try
            {
                double varTotalNetAmount = 0;
                double varItemWiseTotalTCDAmount = 0;
                double varItemwiseTotalDiscountAmount = 0;
                double varTotalUnits = 0;
                double varTotalRates = 0;
                double varTotalTCDAmount = 0;


                double varTotalIGSTAmount = 0;
                double varTotalCGSTAmount = 0;
                double varTotalSGSTAmount = 0;

                double varGSTAmount = 0;
                if ((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    CalculateHeaderAmount(ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet, false,
                        out varTotalNetAmount,
                 out varItemWiseTotalTCDAmount, out varItemwiseTotalDiscountAmount, out varTotalUnits, out varTotalRates, out varTotalTCDAmount,
                out varTotalIGSTAmount, out varTotalCGSTAmount, out varTotalSGSTAmount, out varGSTAmount

                        );
                    if (e.Column.UniqueName == pconst_grdItemInformation_Amount)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                        txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                        txtGSTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varGSTAmount.ToString());

                        txtNetAmount.Text = (
                                   (
                                     Convert.ToDecimal(varTotalNetAmount) +
                                     Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                     Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                     Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                   ) -
                                   (

                                    Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text))
                                   ).ToString();
                    }
                    if (e.Column.UniqueName == pconst_grdItemInformation_ItemTCDAmount)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemWiseTotalTCDAmount.ToString());
                        txtTotalItemTCDAmount.Text = varItemWiseTotalTCDAmount.ToString();
                    }
                    if (e.Column.UniqueName == pconst_grdItemInformation_ItemDiscountAmount)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varItemwiseTotalDiscountAmount.ToString());
                        // txtTotalItemDiscountAmount.Text = varItemwiseTotalDiscountAmount.ToString();
                    }
                    if (e.Column.UniqueName == pconst_grdItemInformation_OrderUnits)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalUnits.ToString());
                    }
                    if (e.Column.UniqueName == pconst_grdItemInformation_Rate)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalRates.ToString());
                    }
                    if (e.Column.UniqueName == pconst_grdItemInformation_TCDAmount)
                    {
                        e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalTCDAmount.ToString());
                    }

                }

            }
            catch (Exception ex)
            {

                throw;
            }
       


        }



        private void CalculateHeaderAmount(DataSet PurchaseOrder_DataSet_Detail,bool isfromImport,out double varTotalNetAmount,
             out double varItemWiseTotalTCDAmount, out  double varItemwiseTotalDiscountAmount, out double varTotalUnits, out  double varTotalRates, out  double varTotalTCDAmount,
            out double varTotalIGSTAmount, out  double varTotalCGSTAmount, out  double varTotalSGSTAmount, out double  varGSTAmount)
        {
             varTotalNetAmount = 0;
             varItemWiseTotalTCDAmount = 0;
             varItemwiseTotalDiscountAmount = 0;
             varTotalUnits = 0;
             varTotalRates = 0;
             varTotalTCDAmount = 0;


             varTotalIGSTAmount = 0;
             varTotalCGSTAmount = 0;
             varTotalSGSTAmount = 0;

             varGSTAmount = 0;
            foreach (DataRow row in (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows)
            {
                if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                {
                    varTotalNetAmount = varTotalNetAmount + Convert.ToDouble(row[pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]);
                    varItemWiseTotalTCDAmount = varItemWiseTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemTCDAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemTCDAmount]);
                    varItemwiseTotalDiscountAmount = varItemwiseTotalDiscountAmount + Convert.ToDouble(row[pconst_grdItemInformation_ItemDiscountAmount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdItemInformation_ItemDiscountAmount]);
                    varTotalUnits = varTotalUnits + Convert.ToDouble(row[pconst_grdItemInformation_OrderUnits.Remove(pconst_grdItemInformation_OrderUnits.IndexOf("#"))]);
                    varTotalRates = varTotalRates + Convert.ToDouble(row[pconst_grdItemInformation_Rate.Remove(pconst_grdItemInformation_Rate.IndexOf("#"))]);
                    varTotalTCDAmount = varTotalTCDAmount + Convert.ToDouble(row[pconst_grdItemInformation_TCDAmount]);


                    varTotalIGSTAmount = varTotalIGSTAmount + Convert.ToDouble(row[pconst_grdItemInformation_IGSTAmount]);
                    varTotalCGSTAmount = varTotalCGSTAmount + Convert.ToDouble(row[pconst_grdItemInformation_CGSTAmount]);
                    varTotalSGSTAmount = varTotalSGSTAmount + Convert.ToDouble(row[pconst_grdItemInformation_SGSTAmount]);

                    varGSTAmount = varTotalIGSTAmount + varTotalCGSTAmount + varTotalSGSTAmount;


                }
            }
            if(isfromImport==true)
            {
                txtGrossAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalNetAmount.ToString());
                txtGSTAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varGSTAmount.ToString());

                txtNetAmount.Text = (
                           (
                             Convert.ToDecimal(varTotalNetAmount) +
                             Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                             Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                             Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                           ) -
                           (

                            Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text))
                           ).ToString();
                txtTotalItemTCDAmount.Text = varItemWiseTotalTCDAmount.ToString();
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //   BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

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
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }
                    }
                    break;
                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_dtpTransactionDate"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows.Clear();
                                grdItemInformation.Rebind();

                                (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                grdInvoiceTCD.Rebind();
                                ViewState["OldDate"] = dtpDocumentDate.SelectedDate;
                            }
                            else
                            {
                                if (ViewState["OldDate"] == null)
                                    dtpDocumentDate.SelectedDate = null;
                                else
                                    dtpDocumentDate.SelectedDate = Convert.ToDateTime(ViewState["OldDate"]);
                            }
                            ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtDocumentNumber.Text = ViewState["PurchaseOrderNumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PurchaseOrderNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PurchaseOrderNumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["PurchaseOrderNumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["PurchaseOrderNumber"];
                                }
                            }
                            ViewState["PurchaseOrderNumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocType"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbRefDocType.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;

                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    if (txtRefDocNumber.Text != "")
                                    {
                                        txtRefDocdate.Text = "";
                                        txtRefDocNumber.Text = "";
                                        hdfRefDocID.Value = "";
                                        hdfRefDocReferenceID.Value = "";
                                        ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID, false);
                                    }

                                    lblReferenceDocNo.Font.Bold = false;
                                    txtRefDocNumber.ReadOnly = true;
                                    imgbtnReferenceDocNo.Enabled = false;
                                    rqfvRefDocNo.Enabled = false;
                                }
                                else if (cmbRefDocType.SelectedValue != ViewState["RefDocType"].ToString())
                                {
                                    lblReferenceDocNo.Font.Bold = true;
                                    txtRefDocNumber.ReadOnly = false;
                                    imgbtnReferenceDocNo.Enabled = true;
                                    rqfvRefDocNo.Enabled = true;
                                    txtRefDocNumber.Text = "";
                                    txtRefDocdate.Text = "";
                                }
                                else
                                {
                                    lblReferenceDocNo.Font.Bold = true;
                                    txtRefDocNumber.ReadOnly = false;
                                    imgbtnReferenceDocNo.Enabled = true;
                                    rqfvRefDocNo.Enabled = true;
                                }
                                ViewState["RefDocType"] = cmbRefDocType.SelectedValue;

                                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                }
                                else if (txtRefDocNumber.Text == "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                }
                                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
                                {
                                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                                }
                                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                                {
                                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                                }
                                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                                {
                                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                                }
                                else
                                {
                                    txtRefDocNumber.Attributes.Remove("onclick");
                                }
                            }
                            else
                            {
                                //rqfvRefDocType_GetDetail.Enabled = true;
                                cmbRefDocType.SelectedValue = ViewState["RefDocType"].ToString();
                            }
                            // Set_Focus_To_Next_Control(cmbRefDocType);
                            ViewState["ConfirmationPostBack_RefDocType"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNumber.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["ProperReference_GetDetail"] = false;

                                DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
                                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, 0, "", txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                }
                                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                }
                                else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                                {
                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                                }
                                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                                txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                                if (My_DataRow["TransactionDate"].ToString() != "")
                                {
                                    txtRefDocdate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, Convert.ToDateTime(My_DataRow["TransactionDate"]).ToShortDateString());
                                }
                                else
                                {
                                    txtRefDocdate.Text = "";
                                }

                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            }
                            else
                            {
                                txtRefDocNumber.Text = ViewState["RefDocNo"].ToString();
                            }

                            if (txtRefDocNumber.Text == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                            }

                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PO"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPurchaseOrganizationCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetail.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtRefDocNumber.Text = "";
                                txtRefDocdate.Text = "";

                                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false, true);
                                txtPurchaseOrganizationCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtPurchaseOrganizationCode.Text = ViewState["PurchaseOrganizationCode"].ToString();
                            }
                            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_PO"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }


                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_PurchaseCategory"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtRefDocNumber.Text = "";
                                hdfRefDocID.Value = "";
                                hdfRefDocReferenceID.Value = "";
                                txtRefDocdate.Text = "";
                                txtGrossAmount.Text = "";
                                txtTCDAmount.Text = "";
                                txtTotalItemTCDAmount.Text = "";
                                txtAdjustmentAmount.Text = "";
                                txtTotalItemDiscountAmount.Text = "";
                                txtSuspenseAmount.Text = "";
                                txtDiscountAmount.Text = "";
                                SetRefDocComboElements(true);
                                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                            }
                            else
                            {

                                cmbOrdertype.SelectedValue = ViewState["PurchaseCategory"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbOrdertype.ID.ToString(), false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceTCD.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_PurchaseCategory"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Supplier"]) == true)
                        {
                            //int varError_Number = 0;
                            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtSupplierCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdItemInformation.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnCalculateTCD.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["UpdateReferenceData"] = true;
                                //if (cmbStatus.SelectedValue == "1")
                                //{
                                //    for (int i = 0; i < (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                //    {
                                //        if ((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows.Count != 0 && Convert.ToInt32((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows[i]["PurchaseOrderID"]) != 0)
                                //        {
                                //            varError_Number = objWS_MaterialManagement.Delete_PO_Detail_Information_ON_Customer_Chenge(Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows[i]["PurchaseOrderDetailID"]));
                                //        }
                                //    }
                                //} 
                                (ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdItemInformation.Rebind();
                                txtNetAmount.Text = "0";
                                txtGrossAmount.Text = "0";
                                txtSupplierCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtSupplierCode.Text = ViewState["Supplier"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }
                            ViewState["ConfirmationPostBack_Supplier"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent[2].ToString(), "", false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, varSearchComponent_Grid[2].ToString(), "", false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch:
                                        {
                                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceTCD.ID, false);
                                            if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_TCDCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
                                                    }
                                                    if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
                                                    }

                                                    if (((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                                                    }

                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                DataSet Pricelist_Alldata = new DataSet();
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        string msg1 = BL_Common.Form_Common_Method.Check_Item_HSNCode(Session, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                                            Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? "0" : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), (int)BL_Common.Common.Enum_SituationID.None);

                                                        if (msg1 != "")
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                            ajxmngr.Alert(msg1);
                                                            return;
                                                        }

                                                        BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_OrderUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdItemInformation, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
                                                        //((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox));
                                                    }

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                                                        string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                                                        DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                                                        if (dtpDocumentDate.SelectedDate != null && Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date > newGSTEffectDate.Date)
                                                        {

                                                            DataSet dsMM_TDirectSale_GetItemGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text),
                                                                 0, Convert.ToInt32(cmbCurrency.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)
                                                                  , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                                                            if (dsMM_TDirectSale_GetItemGSTRate != null)
                                                            {

                                                                if (dsMM_TDirectSale_GetItemGSTRate != null && dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count > 0)
                                                                {
                                                                    for (int i = 0; i < dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count; i++)
                                                                    {
                                                                        //if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TCDID"]),
                                                                        //     objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                                        //    Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase,
                                                                        //    (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                                                        //{
                                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                        //    ajxmngr.Alert("Applied TCD Account is not available for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"]);
                                                                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);

                                                                        //    return;
                                                                        //}

                                                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory), Convert.ToInt32(dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeID"].ToString()),
                                                                            objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(cmbCurrency.SelectedValue), 0,
                                                                            Convert.ToDateTime(dtpDocumentDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                                                             Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                                                        {
                                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows[i]["TypeCode"].ToString());
                                                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                                            return;
                                                                        }

                                                                    }
                                                                }

                                                                ViewState["StateID"] = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0]["StateID"];
                                                                if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                    ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);

                                                                    return;
                                                                }

                                                                if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                    ajxmngr.Alert("Provided Supplier State not found");
                                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);

                                                                    return;
                                                                }

                                                                //if (Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate]) == 0 ||
                                                                //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate]) == 0 ||
                                                                //    Convert.ToDecimal(dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate]) == 0)
                                                                if (dsMM_TDirectSale_GetItemGSTRate.Tables[1].Rows.Count == 0)
                                                                {
                                                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                                    ajxmngr.Alert("Item Tax not mapped for Code : " + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text);

                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                    return;
                                                                }

                                                                if (Convert.ToInt32(ViewState["StateID"]) == 1)//With in State of OU and Customer or Supplier
                                                                {

                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_CGSTRate].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_SGSTRate].ToString();
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "0";
                                                                }
                                                                else //Outside State of OU and Customer or Supplier
                                                                {
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "0";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "0";
                                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = dsMM_TDirectSale_GetItemGSTRate.Tables[0].Rows[0][pconst_grdItemInformation_IGSTRate].ToString();
                                                                }

                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, (e1.Item as GridEditableItem).ItemIndex, pconst_grdItemInformation_ItemCode, false);
                                                                ajxmngr.Alert("GST Not Found");
                                                                return;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CGSTRate].Controls[0] as TextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SGSTRate].Controls[0] as TextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_IGSTRate].Controls[0] as TextBox).Text = "0";

                                                        }

                                                        Pricelist_Alldata = objWS_MaterialManagement.Get_PP_MPricelist_Rate(Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_PriceListType.Purchase), 0, Convert.ToDateTime(dtpEntryDate.SelectedDate));
                                                        if (Pricelist_Alldata.Tables[0].Rows.Count != 0)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["ActualRate"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceListID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceListCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["PriceList"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["MinimumRate"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text = Pricelist_Alldata.Tables[0].Rows[0]["MaximumRate"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(Pricelist_Alldata.Tables[0].Rows[0]["FixedRate"].ToString());
                                                            if (Convert.ToBoolean(Pricelist_Alldata.Tables[0].Rows[0]["FixedRate"]) == true)
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StandardCost].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                                                            ajxmngr.Alert("Provided Item not belongs to selected Supplier pricelist.");
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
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
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_OrderUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                            if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                                                            }
                                                            else if (Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                                                            }
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrderUnits].Controls[0] as RadNumericTextBox));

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
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_PriceListCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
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
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                                        }
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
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

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox));

                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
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
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
                                                        }
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox) : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdItemInformation_Row"] = null;

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPayTermID);
                                                varControlArrayList.Add(txtPayTermCode);
                                                varControlArrayList.Add(txtPayTermDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfPayTermID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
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
                                                varControlArrayList.Add(txtGroupTCDDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtGroupTCDDescription.Text != "")
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                                                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                    txtTCDAmount.Text = "";
                                                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtGrossAmount.Text);
                                                    txtTotalItemTCDAmount.Text = "";
                                                    txtTotalItemDiscountAmount.Text = "";
                                                    txtSuspenseAmount.Text = "";
                                                    txtDiscountAmount.Text = "";
                                                    txtAdjustmentAmount.Text = "";

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                }



                                            }
                                            if (varSearchComponent_Grid.Length > 1)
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
                                                        hdfSearchComponent.Value = "";
                                                        // LinkButton lnkbtnItemTCD = (LinkButton)(e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD");
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            //int varModuleDetailID, varModuleReferenceID;
                                                            //varModuleDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text);
                                                            // varModuleReferenceID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                                                            // lnkbtnItemTCD.Visible = true;
                                                            hdfSoftwareSubComponentID.Value = "";
                                                            // lnkbtnItemTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + varModuleDetailID + "," + varModuleReferenceID + ",'" +dtpDocumentDate.SelectedDate + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text + "','" + ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text + "'," + ViewState["PurchaseOrder_Detail_SerialNo"].ToString() + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.ITEMLEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR) + ")");
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            // lnkbtnItemTCD.Visible = false;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
                                                        }

                                                    }
                                                    Session["grdItemInformation_Row"] = null;

                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierBranchID);
                                                varControlArrayList.Add(txtBranchCode);
                                                varControlArrayList.Add(txtBranch);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfSupplierBranchID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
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
                                                varControlArrayList.Add(txtPurchaseOrganizationDescription);
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(hdfPurchasingOrganizationLevelID);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfPurchaseOrganizationID.Value != "")
                                                {
                                                    ViewState["PurchaseOrganizationCode"] = txtPurchaseOrganizationCode.Text;
                                                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), true, true);
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                        setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingSystem.Items.Clear();
                                                        txtNumberingSystem.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                                                }

                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(txtRefDocdate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                ViewState["ProperReference_GetDetail"] = false;
                                                ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                                if (hdfRefDocID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                                }
                                                //if (hdfRefDocID.Value != "")
                                                //{
                                                //    ViewState["TransactionNumber"] = txtRefDocNumber.Text;

                                                //    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                                                //    {
                                                //        GetPurchaseQuotationDetails(Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value));
                                                //    }

                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                //}
                                                //else
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                                //}

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtDocumentNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (txtDocumentNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);

                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (varSearchComponent[2].ToString() == txtShortCloseCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfShortCloseReasonUDTID);
                                                varControlArrayList.Add(txtShortCloseCode);
                                                varControlArrayList.Add(txtShortClose);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfShortCloseReasonUDTID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShortCloseCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSaleOrderNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleOrderID);
                                                varControlArrayList.Add(hdfSaleOrderReferenceID);
                                                varControlArrayList.Add(txtSaleOrderNo);
                                                varControlArrayList.Add(txtSaleOrderDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfSaleOrderID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetItems);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierCode.ID)
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplierDescription);
                                                varControlArrayList.Add(cmbCurrency);
                                                varControlArrayList.Add(hdfSupplierBranchID);
                                                varControlArrayList.Add(txtBranchCode);
                                                varControlArrayList.Add(txtBranch);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                ViewState["Supplier"] = txtSupplierCode.Text;
                                                if (hdfSupplierID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                }
                                                else
                                                {
                                                    SetRelatedInformation(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value));
                                                    cmbCurrency_SelectedIndexChanged(sender, e);
                                                    cmbCurrency.Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);

                                                }
                                                if (hdfSupplierID.Value == "")
                                                {
                                                    hdfPayTermID.Value = "";
                                                    txtPayTermCode.Text = "";
                                                    txtPayTermDescription.Text = "";
                                                    hdfGroupTCDID.Value = "";
                                                    txtGroupTCDCode.Text = "";
                                                    txtGroupTCDDescription.Text = "";
                                                    cmbCurrency.Enabled = true;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                }
                                                else
                                                {
                                                    if (objWS_MaterialManagement.Check_MM_MSupplier_Deactivate(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == true)
                                                    {
                                                        hdfSupplierID.Value = "";
                                                        txtSupplierCode.Text = "";
                                                        txtSupplierDescription.Text = "";
                                                        cmbCurrency.SelectedValue = "0";
                                                        hdfSupplierBranchID.Value = "";
                                                        txtBranchCode.Text = "";
                                                        txtBranch.Text = "";

                                                        ajxmngr.Alert("Supplier is Blocked and Black Listed by Admin for Non Payment ,Please Contact Admininstrator for More Detail");
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                        return;
                                                    }
                                                    Get_Supplier_Related_Info();
                                                    Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                                                    txtTCDAmount.Text = "0";
                                                    txtDiscountAmount.Text = "0";
                                                    txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString());
                                                }
                                                hdfSoftwareSubComponentID.Value = "";

                                            }
                                            if (varSearchComponent_Grid.Length > 1)
                                            {
                                                if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_SupplierCode)
                                                    {
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                        if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["grdInvoiceTCD_Row"] = null;
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtSupplierName.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtSupplierName);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                //Set_Focus_To_Next_Control(txtSupplierName);
                                                ViewState["SupplierName"] = txtSupplierName.Text.ToString();
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdItemInformation_CompanyCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CompanyID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Company].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as RadNumericTextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["grdItemInformation_Row"] = null;
                                                }

                                            }

                                        }
                                        break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseCategory:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtPurchasecategorycode.ID.ToString())
                                    //        {
                                    //            ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
                                    //            varControlArrayList.Add(hdfPurchaseCategoryID);
                                    //            varControlArrayList.Add(txtPurchasecategorycode);
                                    //            varControlArrayList.Add(txtPurchaseCategory);
                                    //            varControlArrayList.Add(hdfTCDID);
                                    //            varControlArrayList.Add(hdfTCDCode);

                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                    //            if (hdfPurchaseCategoryID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasecategorycode);
                                    //                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                    //                    Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                                    //            }
                                    //            else
                                    //            {
                                    //                ViewState["InvoiceTCDID"] = hdfTCDID.Value;
                                    //                ViewState["InvoiceTCDCode"] = hdfTCDCode.Value;
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProformaInvoiceNo);
                                    //                AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                    //                Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                                    //            }
                                    //        }

                                    //    }
                                    //    break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchaseTypeGroup:
                                        {
                                            DataSet DataSet_Get_TCDPurchaseSale = new DataSet();
                                            if (varSearchComponent[2].ToString() == txtPurchaseTypeGroupcode.ID.ToString())
                                            {
                                                ViewState["PreviousTCDCode"] = hdfTCDCode.Value;
                                                varControlArrayList.Add(hdfPurchaseTypeGroupID);
                                                varControlArrayList.Add(txtPurchaseTypeGroupcode);
                                                varControlArrayList.Add(txtPurchaseTypeGroup);
                                                varControlArrayList.Add(hdfTCDID);
                                                varControlArrayList.Add(hdfTCDCode);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_15, varSearchComponent.Length);
                                                if (hdfPurchaseTypeGroupID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);

                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                        Convert.ToString(ViewState["PreviousTCDCode"]), 1);
                                                }
                                                else
                                                {
                                                    string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
                                                    DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));

                                                    if (dtpDocumentDate.SelectedDate != null && Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date <= newGSTEffectDate.Date)
                                                    {
                                                        DataSet_Get_TCDPurchaseSale = new BL_Common.Form_Common_Method().Get_TCDPurchaseSale(Convert.ToInt32(hdfPurchaseTypeGroupID.Value), 0, null);
                                                        if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count > 0)
                                                        {
                                                            AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"] == null ? "" : ViewState["InvoiceTCDCode"]),
                                                                       Convert.ToString(ViewState["PreviousTCDCode"] == null ? "" : ViewState["PreviousTCDCode"]), 1);

                                                            for (int i = 0; i < DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count; i++)
                                                            {

                                                                if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count != 0)
                                                                {
                                                                    ViewState["InvoiceTCDID"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDID"].ToString();
                                                                    ViewState["InvoiceTCDCode"] = DataSet_Get_TCDPurchaseSale.Tables[0].Rows[i]["TCDCode"].ToString();

                                                                    AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(
                                                                        Convert.ToString(ViewState["InvoiceTCDCode"]),
                                                                        Convert.ToString(ViewState["PreviousTCDCode"]), 0);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                                                            txtTCDAmount.Text = "0.00";
                                                            txtDiscountAmount.Text = "0.00";
                                                            txtNetAmount.Text = (
                                                                        (
                                                                        Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                                                        Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                                                         Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                                                        ) -
                                                                        (

                                                                         Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text))
                                                                        ).ToString();
                                                            grdInvoiceTCD.Rebind();

                                                        }
                                                        if (DataSet_Get_TCDPurchaseSale != null && DataSet_Get_TCDPurchaseSale.Tables[0].Rows.Count == 0)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                                            AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"] == null ? "" : ViewState["InvoiceTCDCode"]),
                                                                Convert.ToString(ViewState["PreviousTCDCode"] == null ? "" : ViewState["PreviousTCDCode"]), 1);
                                                        }
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProformaInvoiceNo);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                                                        AddOrRemoveInvoiceTCDCodeOfPurchaseCategoryCode(Convert.ToString(ViewState["InvoiceTCDCode"] == null ? "" : ViewState["InvoiceTCDCode"]),
                                                            Convert.ToString(ViewState["PreviousTCDCode"] == null ? "" : ViewState["PreviousTCDCode"]), 1);
                                                    }
                                                }
                                            }

                                        }
                                        break;
                                }
                            }
                        }
                    }
                    objWS_MaterialManagement.Dispose();
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[2] == grdItemInformation.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);

                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                    {
                        ViewState["ImageButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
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
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_PriceList].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtGroupTCDCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtWarehouseCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WarehouseCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtWarehouseCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Warehouse].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_CompanyCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Company].Controls[0] as TextBox), e);
                        }
                    }

                }

                if (varGridSearchComponent[2] == grdInvoiceTCD.ID)
                {
                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                    {

                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), e);
                        }
                    }

                    if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtTCD_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void txtTCD_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD_QuickSearch,
            (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
            HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCDCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, 0, 0);

            (varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDCode].Controls[0] as TextBox).Text = My_DataRow["TCDCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).Text = My_DataRow["TCD"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).Text = My_DataRow["TCDType"].ToString();

            (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).Text = My_DataRow["Percentage"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).Text = My_DataRow["Amount"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["SupplierID"].ToString(); ;
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["SupplierCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Supplier"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["GeneralLedgerAccountID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccountCode"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["GeneralLedgerAccount"].ToString();
            //(varGridEditableItem[pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["CommonGroupTCDDetailID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleSoftwareSubComponentID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_ModuleReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ModuleReferenceID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Text = My_DataRow["Fixed"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDBasisID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDLevelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDLevelID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SerialNo].Controls[0] as RadNumericTextBox).Text = My_DataRow["SerialNo"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox).Text = My_DataRow["Remark"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAppliedOnID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAppliedOnID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_TCDAccountRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["TCDAccountRuleID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Value].Controls[0] as RadNumericTextBox).Text = My_DataRow["Value"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_RoundTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["RoundTypeID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierIsMandatory].Controls[0] as CheckBox).Text = My_DataRow["SupplierIsMandatory"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SlabBased].Controls[0] as CheckBox).Text = My_DataRow["SlabBased"].ToString();

            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = false;
            }
            if (Convert.ToByte((varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = false;
            }

            if ((varGridEditableItem[pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_Amount].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdInvoiceTCD_Percentage].Controls[0] as TextBox).ReadOnly = true;
            }

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdInvoiceTCD_HasEffectOnNetRate].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["HasEffectOnNetRate"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
            }
        }

        protected void txtDocumentNumber_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, txtDocumentNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentNumber.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtDocumentNumber.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
            }
        }

        protected void imgbtnDocumentNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentNumber_TextChanged(sender, e);
        }

        protected void imgbtnPurchaseOrganization_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnPayTerm_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_TextChanged(sender, e);
        }

        protected void imgbtnReferenceDocNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);

        }

        protected void imgbtnSupppler_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChanged(sender, e);
        }

        protected void imgbtnRefSaleOrder_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefSaleOrder_TextChanged(sender, e);
        }

        protected void imgbtnSaleOrderNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrderNo_TextChanged(sender, e);
        }

        protected void imgbtnPurchaseTypeGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            //txtPurchasecategorycode_TextChanged(sender, e);
            txtPurchaseTypeGroupcode_TextChanged(sender, e);
        }

        protected void imgbtnShortClose_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtShortCloseCode_TextChanged(sender, e);

        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, (byte)objLogin_Information.LoginLanguageID, 1, false, true);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus);
        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = false;

                    }
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));

                }
                else
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;

                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;

                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                    (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");

                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";
                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Attributes.Remove("onkeydown");
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox));
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                (sender as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
              (sender as TextBox).Text, 0, false, false, BL_Common.Common.Enum_SituationID.None);

            }
            (varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            if ((varGridEditableItem[pconst_grdItemInformation_UOMIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, objLogin_Information.MultiLanguageSupported == true ? (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox) : (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_OrderUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                }
                else if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemNatureID_Comp].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                {
                    (varGridEditableItem[pconst_grdItemInformation_PriceListID].Controls[0] as RadNumericTextBox).Text = "";
                }

                (varGridEditableItem[pconst_grdItemInformation_PriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_PriceList].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OrderUnits].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hdfPurchaseOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                return;
            }
            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            //  if (grdItemInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocType"] = true;
                return;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                lblReferenceDocNo.Font.Bold = true;
                rqfvRefDocNo.Enabled = true;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                lblReferenceDocNo.Font.Bold = true;
                rqfvRefDocNo.Enabled = true;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                lblReferenceDocNo.Font.Bold = true;
                rqfvRefDocNo.Enabled = true;

            }
            else
            {
                txtRefDocNumber.Text = "";
                txtRefDocdate.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Attributes.Remove("onkeydown");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                lblReferenceDocNo.Font.Bold = false;
                rqfvRefDocNo.Enabled = false;
            }
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else if (txtRefDocNumber.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;


        }

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetSupplierAddressAttrubute();
        }

        private void SetSupplierAddressAttrubute()
        {
            if (cmbAddress.SelectedValue != "" && cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                btnAddressDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + Convert.ToInt32(cmbAddress.SelectedValue) + "," + Convert.ToInt32(ViewState["PurchaseOrderID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PurchaseOrderID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]) + "," + 1 + "," + cmbSupplierType.SelectedValue + ",'" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblCode") as Label).Text.Trim() + "','" + (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text.Trim() + "')");
                btnAddressDetail.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAddressDetail);
            }
            else
            {
                btnAddressDetail.Enabled = false;
                btnAddressDetail.Attributes.Remove("onclick");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
        }

        protected void cmbOrdertype_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetRefDocComboElements(false);
        }

        private void SetRefDocComboElements(bool varEditMode)
        {
            if (varEditMode == false)
            {
                if ((cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && grdItemInformation.Items.Count > 0) || txtRefDocNumber.Text != "")
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortySix]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_PurchaseCategory"] = true;
                    return;
                }
            }
            if (Convert.ToByte(cmbOrdertype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchase_category.General))
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        itm.Enabled = true;
                    }
                }
            }
            else if (Convert.ToByte(cmbOrdertype.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchase_category.Dropship))
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        itm.Enabled = true;
                    }
                }

            }
            else
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    itm.Enabled = false;
                }
                txtRefDocNumber.Text = "";
                txtRefDocdate.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Attributes.Remove("onkeydown");
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblReferenceDocNo.Font.Bold = false;
                rqfvRefDocNo.Enabled = false;
            }
            if (varEditMode == false)
            {
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            ViewState["PurchaseCategory"] = cmbOrdertype.SelectedValue;
        }

        # region

        //<<< Old existing code of tcd **********


        protected void dtpDocumentDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            //Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
            string[] varGSTEffectiveDate = Convert.ToString(BL_Common.Common.Const_GSTEffectiveDate).Split('-').ToArray();
            DateTime newGSTEffectDate = new DateTime(Convert.ToInt32(varGSTEffectiveDate[0]), Convert.ToInt32(varGSTEffectiveDate[1]), Convert.ToInt32(varGSTEffectiveDate[2]));
            Page_Locking_Setup();
            if (dtpDocumentDate.SelectedDate != null && Convert.ToDateTime(dtpDocumentDate.SelectedDate).Date <= newGSTEffectDate.Date)
            {
                txtPurchaseTypeGroupcode.Text = "";
                txtPurchaseTypeGroup.Text = "";
            }

            if (grdItemInformation.Items.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm("Are you sure want to clear Item Detail and TCD Detail ?", btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_dtpTransactionDate"] = true;
                return;
            }
            ViewState["ConfirmationPostBack_dtpTransactionDate"] = false;
            ViewState["OldDate"] = dtpDocumentDate.SelectedDate;

        }


        //>>>>>>>>>**************


        # endregion

        # region  INVOICELEVELTCD

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varPurchaseOrderTCDID)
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceTCD);
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPurchaseOrderTCDID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt,
                    0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                    Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                    Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));

                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID,
                        BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder,
                        Convert.ToInt32(ViewState["PurchaseOrderID"]), Convert.ToInt32(ViewState["ReferenceID"]),
                        Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                        Convert.ToDateTime(dtpDocumentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpDocumentDate.SelectedDate)),
                        Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL),
                         Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),
                        Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad, int varPurchaseOrderTCDID)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad, varPurchaseOrderTCDID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    grdInvoiceTCD.DataBind();

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_Invoice_TCD"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInvoiceTCD, (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[0], pconst_grdInvoiceTCD_Edit, pconst_grdInvoiceTCD_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdInvoiceTCD,
                pconst_grdInvoiceTCD_Percentage,
                pconst_grdInvoiceTCD_Amount);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage1(Session, grdItemInformation, e, (ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_TCDType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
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
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdInvoiceTCD_Percentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdInvoiceTCD, pconst_grdInvoiceTCD_Percentage, pconst_grdInvoiceTCD_Amount);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), (item[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));

            }
        }

        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalAmount = 0;
            decimal varDiscountAmount = 0;
            decimal varSuspenseAmount = 0;
            if ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToBoolean(row["Delete"]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount && Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == true)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]);
                        }
                        if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) == (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                        {
                            varDiscountAmount = varDiscountAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]);
                        }
                        if (Convert.ToBoolean(row[pconst_grdInvoiceTCD_HasEffectOnNetRate]) == false)
                        {
                            varSuspenseAmount = varSuspenseAmount + Convert.ToDecimal(row[pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]);
                        }
                    }
                }
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varTotalAmount.ToString());
                    txtTCDAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalAmount.ToString());
                    txtDiscountAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varDiscountAmount.ToString());
                    txtSuspenseAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varSuspenseAmount.ToString());
                    //decimal varNetAmount = (Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) + objWS_General.Compute_Net_Amount_New(Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAdjustmentAmount.Text)), Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtGrossAmount.Text)), (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]));
                    //txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varNetAmount.ToString());

                    txtNetAmount.Text = (
                                      (
                                      Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) +
                                      Convert.ToDecimal(txtGSTAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGSTAmount.Text) +
                                      Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text) +
                                       Convert.ToDecimal(txtAdjustmentAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAdjustmentAmount.Text)
                                      ) -
                                      (

                                       Convert.ToDecimal(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDiscountAmount.Text))
                                      ).ToString();
                }
            }
        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox).TextChanged += new EventHandler(txtTCD_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_TCD.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForSupplierIsMandatory()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierIsMandatory]) == true && SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyFive]["Description"].ToString() + (i + 1).ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void btnCalculateTCD_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            //if (txtGrossAmount.Text == "" || txtGrossAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    ajxmngr.Alert("For TCD Calculation Gross Amount Is Compulsory.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCalculateTCD);
            //    grdItemInformation.Rebind();
            //    return;
            //}

            if (objWS_General.Update_Into_TCD_Detail_DataSet_New1((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet), grdInvoiceTCD, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)), 0, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Invoice_TCD_Information], SQL_MyDataSet_Detail_Information.Tables[0], SQL_MyDataSet_Detail_Information.Tables[0], false);
                grdInvoiceTCD.Rebind();
                CalculateTCDAmount((ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet), Convert.ToDouble(txtDiscountAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDiscountAmount.Text)), Convert.ToDouble(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtTCDAmount.Text)), Convert.ToDouble(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtGrossAmount.Text)));
                grdItemInformation.Rebind();
            }
            //}
            ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

        }

        private void CalculateTCDAmount(DataSet SQL_MyDataSet_Detail_Information, double varInvoiceTCDDiscountAmount, double varInvoiceTCDAmount, double varGrossAmount)
        {
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows.Count; i++)
            {

                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_Delete]) == false)
                {
                    double varAmount = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]);

                    double varItemDiscount = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);

                    if (Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_Amount.Remove(pconst_grdItemInformation_Amount.Length - 1)]) == 0)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_TCDAmount] = 0;
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_ItemDiscountAmount] = 0;
                    }
                    else
                    {

                        double varTCDAmount;
                        if (varInvoiceTCDAmount == 0)
                        {
                            varTCDAmount = 0;
                        }
                        else
                        {
                            varTCDAmount = Math.Round(((varAmount * (varInvoiceTCDAmount == 0 ? 1 : varInvoiceTCDAmount)) / (varGrossAmount == 0 ? 1 : varGrossAmount)), 2);
                        }
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_TCDAmount] = varTCDAmount;

                        //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_TCDAmount] = ((varAmount * varInvoiceTCDAmount) / varGrossAmount);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_ItemDiscountAmount] = ((varAmount * varInvoiceTCDDiscountAmount) / varGrossAmount);


                        double varIGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_IGSTRate]);
                        double varCGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_CGSTRate]);
                        double varSGSTRate = Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_SGSTRate]);

                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_IGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varIGSTRate) / 100), 2);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_CGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varSGSTRate) / 100), 2);
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_Tpurchaseorderdetail].Rows[i][pconst_grdItemInformation_SGSTAmount] = Math.Round((((varAmount - varItemDiscount) * varCGSTRate) / 100), 2);

                    }
                }

            }

            ViewState["MM_TPurchaseOrder_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
        }


        # endregion


        protected void txtGroupTCD_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);

            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();
            if (hdfGroupTCDID.Value != "")
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
            }
            else
            {
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtTCDAmount.Text = "";
                txtNetAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, txtGrossAmount.Text);
                txtTotalItemTCDAmount.Text = "";
                txtAdjustmentAmount.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }

        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_GroupTCDCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            // LinkButton lnkbtnItemTCD = new LinkButton();

            if ((varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
            {
                //int varModuleDetailID, varModuleReferenceID;
                //varModuleDetailID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_PurchaseOrderDetailID].Controls[0] as RadNumericTextBox).Text);
                // varModuleReferenceID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                // lnkbtnItemTCD = (LinkButton)varGridEditableItem[pconst_grdItemInformation_ItemTCD].FindControl("lnkbtnItemTCD");
                // lnkbtnItemTCD.Visible = true;
                hdfSoftwareSubComponentID.Value = "";
                // lnkbtnItemTCD.Attributes.Add("onclick", "Open_CommonItemLevelTCDWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder) + "," + varModuleDetailID + "," + varModuleReferenceID + ",'" +dtpDocumentDate.SelectedDate + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCDID].Controls[0] as RadNumericTextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_GroupTCD].Controls[0] as TextBox).Text + "','" + (varGridEditableItem[pconst_grdItemInformation_Amount].Controls[0] as TextBox).Text + "'," + ViewState["PurchaseOrder_Detail_SerialNo"].ToString() + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.ITEMLEVEL) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR) + ")");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));

            }
            else
            {
                //lnkbtnItemTCD.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_GroupTCDCode].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            if (hdfPurchaseOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                return;
            }
            else if (Convert.ToInt16(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) == 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                ajxmngr.Alert("Please Provide Supplier");
                return;
            }
            //else if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            //    return;
            //}
            else if (cmbRefDocType.SelectedValue != "0" && txtRefDocNumber.Text == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyTwo]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                return;
            }
            else if (cmbOrderDuration.SelectedValue == "0" && cmbRefDocType.SelectedValue == "0" && Convert.ToString(ViewState["FromQuery"]) == "0")
            {
                ajxmngr.Alert("Please Select Order Duration");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderDuration);
                return;
            }
            else
            {
                ViewState["ProperReference_GetDetail"] = true;
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                {
                    GetPurchaseQuotationDetails(Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value));
                    cmbCurrency_SelectedIndexChanged(sender, e);
                }
                byte varSituationID = 0;
                if (txtRefDocNumber.Text != "")
                {
                    varSituationID = (byte)(BL_Common.Common.Enum_SituationID.One);
                }
                else
                {
                    varSituationID = (byte)(BL_Common.Common.Enum_SituationID.Four);
                }

                Set_Grid_Value_From_DataSet(varSituationID, true, false);
            }
        }


        protected void btnGetItems_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt16(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                ajxmngr.Alert("Please Provide Supplier");
                return;
            }
            if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                return;
            }
            else if (Convert.ToInt16(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FiftyNine]["Description"].ToString());
                return;
            }
            else if (hdfSaleOrderID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixty]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrderNo);
                return;
            }

            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.Three), true, false);
            }
        }


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>

        // <<<<<<<<<<<<<<<<<<  new coding related to globalization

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
                    //Set_Calendar_Property(sender, varSelectedDate);
                    Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch (Exception ex)
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        //protected void calDocumentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceDocumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDocumentDate.SelectedDate.ToShortDateString()));
        //    Set_Grid_Value_From_DataSet_Invoice_TCD(false, false, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
        //    Set_Focus_To_Next_Control(dtpDocumentDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}


        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpDocumentDate.ID)
        //    {
        //        calDocumentDate.VisibleDate = varDate;
        //        calDocumentDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }

        //}

        // >>>>>>>>>>>>>>>>>>>>

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtPurchaseOrganizationCode || sender == imgbtnPurchaseOrganization)
            {
                if (txtPurchaseOrganizationCode.Text == "" && txtPurchaseOrganizationCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                }
                else if (dtpDocumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }

                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentNumber);
                }
                else if (dtpDocumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }

                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == dtpDocumentDate)
            {
                if (dtpDocumentDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }

                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            //else if (sender == cmbStatus)
            //{
            //    if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbStatus.SelectedValue == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    }
            //    else if (dtpEntryDate.SelectedDate == null)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            //    }
            //    else if (txtPurchaseTypeGroupcode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
            //    }

            //    else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
            //    }
            //    else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
            //    }
            //    else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            //    }
            //    else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            //    }
            //    else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            //    }
            //    else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
            //    }
            //    else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            //    }
            //    else if (txtRefDocNumber.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            //    }
            //}
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }

                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtPurchaseTypeGroupcode || sender == imgbtnPurchaseTypeGroup)
            {
                if (txtPurchaseTypeGroupcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseTypeGroupcode);
                }

                else if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbSupplierType)
            {
                if (cmbSupplierType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtSupplierCode || sender == imgbtnSupppler)
            {
                if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time) && txtSupplierName.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierName);
                }
                else if (Convert.ToByte(cmbSupplierType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular) && txtSupplierCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbCurrency)
            {
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbCurrency.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                }
                else if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtExchangeRate)
            {
                if (txtExchangeRate.Text == "" && txtExchangeRate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                }
                else if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbOrdertype)
            {
                if (cmbOrdertype.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                }
                else if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtRefDocNumber)
            {
                if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

        }

        private void Get_Supplier_Related_Info()
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value) != 0 && Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow,
                    Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);

                hdfPayTermID.Value = My_DataRow["PayTermID"].ToString();
                txtPayTermCode.Text = My_DataRow["ParentPayTermCode"].ToString();
                txtPayTermDescription.Text = My_DataRow["ParentPayTerm"].ToString();

                hdfGroupTCDID.Value = My_DataRow["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = My_DataRow["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = My_DataRow["GroupTCD"].ToString();
            }
            else
            {
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTermDescription.Text = "";

                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";
            }
        }

        protected void btnOrder_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_OrderStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderStatus);
            tltpOrderStatus.Show();

        }
        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Update_PO_OrderStatus(Session, 5010, txtDocumentNumber.Text.Trim(), Convert.ToByte(cmbOrderStatus.SelectedValue));
            ajxmngr.Alert("Status Updated Successfully");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdateStatus);
        }

        protected void Update_Single_Row_In_Dataset_TCD(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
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
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    DataSet_Row[pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = 0;
                                    DataSet_Row[pconst_grdInvoiceTCD_Delete] = false;
                                    DataSet_Row[pconst_grdInvoiceTCD_Edit] = false;
                                    int count1 = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"].ToString())
                                        {
                                            count1++;
                                            break;
                                        }
                                    }

                                    if (count1 > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count1 = 0;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_TCD].Controls[0] as TextBox));
                                    }
                                }
                                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdInvoiceTCD.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                                {
                                    int count = 0;
                                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                    {
                                        if (DataSet_Row["TCDID"] == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDID"])
                                        {
                                            count++;
                                            break;
                                        }
                                    }
                                    if (count > 0)
                                    {
                                        ajxmngr.Alert("TCD already exists in grid.");
                                        count = 0;
                                        return;
                                    }
                                    else
                                    {
                                        DataSet_Row[pconst_grdInvoiceTCD_Edit] = true;
                                    }
                                }
                                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdInvoiceTCD.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];
                    if (e.Item.OwnerGridID == grdInvoiceTCD.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdInvoiceTCD_Delete].ToString()));
                    }
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdInvoiceTCD_ItemCommand(object source, GridCommandEventArgs e)
        {


            objWS_General = new WS_DentaSoft.WS_General();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_TCD(e);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = null;
                ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = (ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Copy();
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
                //if (txtGrossAmount.Text == "" || txtGrossAmount.Text == "0")
                //{
                //    ajxmngr.Alert("Cannot Add TCD When Gross Amount is Zero.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceTCD);
                //    e.Canceled = true;
                //    return;
                //}
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdInvoiceTCD.EditItems.Count != 0) || (grdInvoiceTCD.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.CancelCommandName)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PurchaseOrder_Invoice_TCD_DataSet"];
                    ViewState["PurchaseOrder_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }

        }
        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            ViewState["All"] = false;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            grdItemInformation.Focus();
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text == "")
            {
                ajxmngr.Alert("Please Provide Items Code !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                return;
            }
            if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text) != 0 && Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text) != 0)
            {
                if ((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text != "" && Convert.ToBoolean((varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked) == false)
                {
                    if (Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) >= Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text)
                        && Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text) <= Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker));
                    }
                    else
                    {
                        string MinimumRate = Math.Round(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Minimum].Controls[0] as TextBox).Text)).ToString();
                        string MaximumRate = Math.Round(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_Maximum].Controls[0] as TextBox).Text)).ToString();
                        ajxmngr.Alert("Rate Should be Between " + MinimumRate + " To " + MaximumRate);
                        (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "";
                        //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varGridEditableItem.ItemIndex, pconst_grdItemInformation_Rate, false);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                if ((sender as TextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdItemInformation_Rate].Controls[0] as TextBox).Text = "0";
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequiredDate].Controls[0] as RadDatePicker));
            }
        }

        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpDocumentDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder), Convert.ToInt32(objLogin_Information.LoginUserID), dtpDocumentDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                btnSave_Top.Enabled = false;
                dtpDocumentDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDocumentDate);
                return;
            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void txtEmailTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] values = txtEmailTo.Text.Trim().Split(',');
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailTo);
                ajxmngr.Alert("Please Enter Email To ");
                //tltpSendMail.Show();
                return;
            }
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailTo);
                        ajxmngr.Alert("Please Enter Valid Email To : " + values[i]);
                        txtEmailTo.Text = "";
                        tltpSendMail.Show();
                        return;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailTo);
                    }
                }
                //tltpSendMail.Visible = true;
                tltpSendMail.Show();
            }
        }

        protected void txtEmailCC_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (txtEmailCC.Text != "")
            {
                string[] values = txtEmailCC.Text.Trim().Split(',');
                for (int i = 0; i < values.Length; i++)
                {
                    if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailCC);
                        ajxmngr.Alert("Please Enter Valid Email CC : " + values[i]);
                        txtEmailCC.Text = "";
                        //tltpSendMail.Show();
                        return;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailCC);
                    }
                }
                //tltpSendMail.Visible = true;
                tltpSendMail.Show();
            }
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
           
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((ViewState["PurchaseOrder_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                ajxmngr.Alert("TCD Detalis Before File upload Not Allow..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAttached);
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, true, Convert.ToInt32(ViewState["PurchaseOrderTCDID"]));
                txtTCDAmount.Text = "";
                txtNetAmount.Text = "";
                //grdInvoiceTCD.DataSource = null;
                //grdInvoiceTCD.DataBind();

                return;
            }
            //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TVoucher_Detail"];

            //if (Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID) == 0 )
            // {
            //     ajxmngr.Alert("File can be upload in OU level login");
            //     BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            //     return;
            // }


            if (Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? "0" : hdfPurchaseOrganizationID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Organization Unit.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseOrganizationCode);
                return;
            }

            if (Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? "0" : cmbNumberingSystem.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Numbering Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                return;
            }

           

            if (dtpDocumentDate.SelectedDate == null || dtpDocumentDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Voucher Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            if (dtpEntryDate.SelectedDate==null || dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Entry Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }
            if (Convert.ToInt32(cmbShippingMode.SelectedValue == "" ? "0" : cmbShippingMode.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Shipping Mode.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShippingMode);
                return;
            }
            if (Convert.ToInt32(cmbShippingTerm.SelectedValue == "" ? "0" : cmbShippingTerm.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Shipping Term.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShippingTerm);
                return;
            }
            if (Convert.ToInt32(cmbSupplierType.SelectedValue == "" ? "0" : cmbSupplierType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Supplier Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSupplierType);
                return;
            }
            if(txtProformaInvoiceNo.Text==null || txtProformaInvoiceNo.Text.Trim()=="")
            {
                ajxmngr.Alert("Please Provide Proforma Invoice No.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProformaInvoiceNo);
                return;
            }

            if (dtpProformaInvoiceDate.SelectedDate == null || dtpProformaInvoiceDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Proforma Invoice Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpProformaInvoiceDate);
                return;
            }

            if (Convert.ToInt32(hdfSupplierID.Value == "" ? "0" : hdfSupplierID.Value) == 0)
            {
                ajxmngr.Alert("Please Provide Supplier.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                return;
            }

            if (Convert.ToInt32(cmbOrdertype.SelectedValue == "" ? "0" : cmbOrdertype.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Order Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrdertype);
                return;
            }
            
            if (Convert.ToInt32(cmbCurrency.SelectedValue == "" ? "0" : cmbCurrency.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Currency.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                return;
            }

            if (txtExchangeRate.Text=="" || txtExchangeRate.Text==null)
            {
                ajxmngr.Alert("Please Select Exchange Rate.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
                return;
            }
            
            DataSet ds_result = new DataSet();


            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "PurchaseOrder")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "PurchaseOrder")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;
                    //DateTime varEffectiveFrom;
                    //DateTime varEffectiveTo;
                    //varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    //varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    string varErrorMessage;
                    ds_result = objWS_MaterialManagement.PurchaseOrder_Import
                                    (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(),
                                    objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfPurchaseOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseOrganizationID.Value),
                                     Convert.ToInt32(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                   Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                    objLogin_Information.LoginUserID,
                                   Convert.ToDateTime(dtpDocumentDate.SelectedDate),
                                   out varErrorMessage);
                    if (varErrorMessage == "")
                    {
                        ViewState["UploadErrorDetails"] = ds_result.Tables[0];

                        if (ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                        {
                            string varMessage = Convert.ToString(ds_result.Tables[1].Rows[0]["Message"]);
                            if (ds_result != null && Convert.ToBoolean(ds_result.Tables[1].Rows[0]["IsSuccess"]) == true)
                            {
                                grdItemInformation.DataSource = ds_result;
                                grdItemInformation.DataBind();
                                ViewState["MM_TPurchaseOrder_DataSet_Detail"] = ds_result;
                                ViewState["MM_TPurchaseOrder_DataSet_Detail_Original"] = ds_result.Copy();
                                //grdItemInformation_CustomAggregate(sender,);

                                double varTotalNetAmount = 0;
                                double varItemWiseTotalTCDAmount = 0;
                                double varItemwiseTotalDiscountAmount = 0;
                                double varTotalUnits = 0;
                                double varTotalRates = 0;
                                double varTotalTCDAmount = 0;


                                double varTotalIGSTAmount = 0;
                                double varTotalCGSTAmount = 0;
                                double varTotalSGSTAmount = 0;

                                double varGSTAmount = 0;
                                CalculateHeaderAmount(ViewState["MM_TPurchaseOrder_DataSet_Detail"] as DataSet, true,
                                   out varTotalNetAmount,
                            out varItemWiseTotalTCDAmount, out varItemwiseTotalDiscountAmount, out varTotalUnits, out varTotalRates, out varTotalTCDAmount,
                           out varTotalIGSTAmount, out varTotalCGSTAmount, out varTotalSGSTAmount,out varGSTAmount
                               );
                                btnCalculateTCD_Click(null, null);

                                lnkbtnViewErrorDetails.Visible = false;
                                //ajxmngr.Alert(varMessage);
                            }
                            else
                            {
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert(varMessage);
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert(varErrorMessage);
                        return;
                    }
                }
                else
                {
                    ajxmngr.Alert("File type shoulb be .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        
    }
}
