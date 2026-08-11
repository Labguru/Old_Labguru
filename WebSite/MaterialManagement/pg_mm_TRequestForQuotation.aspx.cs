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
    public partial class pg_mm_TRequestForQuotation : System.Web.UI.Page
    {
        //*** Replace MM_TRequestForQuotation With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_TRequestForQuotation = 0;
        const byte pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail = 0;
        const byte pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Admin objWS_Admin;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const string pconst_grdSuppliersInformation_Edit = "Edit";
        const string pconst_grdSuppliersInformation_Delete = "Delete";
        const string pconst_grdSuppliersInformation_RFQSupplierDetailID = "RFQSupplierDetailID";
        const string pconst_grdSuppliersInformation_ReferenceID = "ReferenceID";
        const string pconst_grdSuppliersInformation_SerialNo = "SerialNo";
        const string pconst_grdSuppliersInformation_RFQID = "RFQID";
        const string pconst_grdSuppliersInformation_OnetimeRegularID = "OnetimeRegularID#";
        const string pconst_grdSuppliersInformation_SupplierID = "SupplierID";
        const string pconst_grdSuppliersInformation_SupplierIDComp = "SupplierID#";
        //const string pconst_grdSuppliersInformation_BranchIDComp = "BranchID#";
        const string pconst_grdSuppliersInformation_SupplierCode = "SupplierCode";
        const string pconst_grdSuppliersInformation_Supplier = "Supplier";
        const string pconst_grdSuppliersInformation_BranchID = "BranchID";
        const string pconst_grdSuppliersInformation_BranchCode = "BranchCode@";
        const string pconst_grdSuppliersInformation_Branch = "Branch$$";
        const string pconst_grdSuppliersInformation_SupplierName = "SupplierName";
        const string pconst_grdSuppliersInformation_SupplierName1 = "SupplierName1";
        const string pconst_grdSuppliersInformation_SupplierNameComp = "SupplierName#";
        const string pconst_grdSuppliersInformation_PayTermID = "PayTermID";
        const string pconst_grdSuppliersInformation_PayTermCode = "PayTermCode@";
        const string pconst_grdSuppliersInformation_PayTerm = "PayTerm$$";
        const string pconst_grdSuppliersInformation_ClassManagementIDComp = "ClassManagementID";
        const string pconst_grdSuppliersInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdSuppliersInformation_Createdby = "Createdby";
        const string pconst_grdSuppliersInformation_CreationDate = "CreationDate";
        const string pconst_grdSuppliersInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSuppliersInformation_ModificationDate = "ModificationDate";
        const string pconst_grdSuppliersInformation_ClassDetail = "ClassDetail";

        const int pconst_grdSuppliersInformation_ColIndex_Edit = 0;
        const int pconst_grdSuppliersInformation_ColIndex_Delete = 1;
        const int pconst_grdSuppliersInformation_ColIndex_RFQSupplierDetailID = 2;
        const int pconst_grdSuppliersInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdSuppliersInformation_ColIndex_SerialNo = 4;
        const int pconst_grdSuppliersInformation_ColIndex_RFQID = 5;
        const int pconst_grdSuppliersInformation_ColIndex_OnetimeRegularID = 6;
        const int pconst_grdSuppliersInformation_ColIndex_OnetimeRegular = 7;
        const int pconst_grdSuppliersInformation_ColIndex_SupplierID = 8;
        const int pconst_grdSuppliersInformation_ColIndex_SupplierCode = 9;
        const int pconst_grdSuppliersInformation_ColIndex_Supplier = 10;
        const int pconst_grdSuppliersInformation_ColIndex_BranchID = 11;
        const int pconst_grdSuppliersInformation_ColIndex_BranchCode = 12;
        const int pconst_grdSuppliersInformation_ColIndex_Branch = 13;
        const int pconst_grdSuppliersInformation_ColIndex_SupplierName = 14;
        const int pconst_grdSuppliersInformation_ColIndex_SupplierName1 = 15;
        const int pconst_grdSuppliersInformation_ColIndex_ClassManagementID = 16;
        const int pconst_grdSuppliersInformation_ColIndex_ClassManagementCode = 17;
        const int pconst_grdSuppliersInformation_ColIndex_ClassManagement = 18;
        const int pconst_grdSuppliersInformation_ColIndex_ClassDetail = 19;
        const int pconst_grdSuppliersInformation_ColIndex_PayTermID = 20;
        const int pconst_grdSuppliersInformation_ColIndex_PayTermCode = 21;
        const int pconst_grdSuppliersInformation_ColIndex_PayTerm = 22;

        const int pconst_grdSuppliersInformation_ColIndex_Createdby = 23;
        const int pconst_grdSuppliersInformation_ColIndex_CreationDate = 24;
        const int pconst_grdSuppliersInformation_ColIndex_ModifyBy = 25;
        const int pconst_grdSuppliersInformation_ColIndex_ModificationDate = 26;

        //*** Replace MM_trequestforquotationdetail With the your table name
        //*** Replace WS_materialManagement With Your Module Name
        //*** Add Form related Message In Table.


        //*** Changes required if module is different

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_RFQDetailID = "RFQDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_RFQID = "RFQID";
        const string pconst_grdItemInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdItemInformation_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_ItemTypeID = "ItemNatureID#";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemIDComp = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_ItemComp = "Item#";
        const string pconst_grdItemInformation_ItemDescription1 = "Item1";
        const string pconst_grdItemInformation_UOMID = "UOMID#";
        const string pconst_grdItemInformation_UOMCode = "UOMCode@";
        const string pconst_grdItemInformation_UOM = "UOM$";
        const string pconst_grdItemInformation_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdItemInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdItemInformation_ItemAttribute = "ItemAttribute";
        const string pconst_grdItemInformation_RequestedQuantity = "RequestedUnits#";
        const string pconst_grdItemInformation_MaxRate = "MaxRate";
        const string pconst_grdItemInformation_NetAmount = "NetAmount";
        //const string pconst_grdItemInformation_NetQtyItemAttribute = "NetQuantity";
        const string pconst_grdItemInformation_NeedDate = "RequiredDate";
        const string pconst_grdItemInformation_ReceivingCompanyID = "ReceivingCompanyID";
        const string pconst_grdItemInformation_ReceivingCompanyCode = "ReceivingCompanyCode@";
        const string pconst_grdItemInformation_ReceivingCompany = "ReceivingCompany$$";
        const string pconst_grdItemInformation_ReceivingOrganizationUnitID = "ReceivingOrganizationUnitID";
        const string pconst_grdItemInformation_ReceivingOrganizationUnitCode = "ReceivingOrganizationUnitCode@";
        const string pconst_grdItemInformation_ReceivingOrganizationUnit = "ReceivingOrganizationUnit$$";
        const string pconst_grdItemInformation_ReceivingWareHouseID = "ReceivingWareHouseID";
        const string pconst_grdItemInformation_ReceivingWareHouseCode = "ReceivingWareHouseCode@";
        const string pconst_grdItemInformation_ReceivingWareHouse = "ReceivingWareHouse$$";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_TransactionNumber = "TransactionNumber";
        const string pconst_grdItemInformation_TransactionDate = "TransactionDate";
        const string pconst_grdItemInformation_RefDocID = "RefDocID";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";


        const string pconst_grdItemInformation_RequiredDate_TextBoxID = "txtRequiredDate";
        const string pconst_grdItemInformation_RequiredDate_CalenderID = "calRequiredDate";

        
        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_RFQDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdItemInformation_ColIndex_RFQID = 4;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocDetailID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 8;
        const int pconst_grdItemInformation_ColIndex_ItemTypeID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemID = 10;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 11;
        const int pconst_grdItemInformation_ColIndex_Item = 12;
        const int pconst_grdItemInformation_ColIndex_ItemDescription1 = 13;
        const int pconst_grdItemInformation_ColIndex_UOMID = 14;
        const int pconst_grdItemInformation_ColIndex_UOMCode = 15;
        const int pconst_grdItemInformation_ColIndex_UOM = 16;
        const int pconst_grdItemInformation_ColIndex_DecimalAllowed = 17;
        const int pconst_grdItemInformation_ColIndex_ClassManagementID = 18;
        const int pconst_grdItemInformation_ColIndex_ItemAttribute = 19;
        const int pconst_grdItemInformation_ColIndex_RequestedQuantity = 20;
        const int pconst_grdItemInformation_ColIndex_MaxRate = 21;
        const int pconst_grdItemInformation_ColIndex_NetAmount = 22;
        const int pconst_grdItemInformation_ColIndex_NeedDate = 23;
        const int pconst_grdItemInformation_ColIndex_ReceivingCompanyID = 24;
        const int pconst_grdItemInformation_ColIndex_ReceivingCompanyCode = 25;
        const int pconst_grdItemInformation_ColIndex_ReceivingCompany = 26;
        const int pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitID = 27;
        const int pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode = 28;
        const int pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit = 29;
        const int pconst_grdItemInformation_ColIndex_ReceivingWareHouseID = 30;
        const int pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode = 31;
        const int pconst_grdItemInformation_ColIndex_ReceivingWareHouse = 32;
        const int pconst_grdItemInformation_ColIndex_TransactionNumber = 33;
        const int pconst_grdItemInformation_ColIndex_TransactionDate = 34;
        const int pconst_grdItemInformation_ColIndex_Remark = 35;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 36;
        const int pconst_grdItemInformation_ColIndex_Createdby = 37;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 38;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 39;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 40;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvRFQType.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingsystem.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvRFQNo.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRFQDate.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvRFQCloseDate.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvPurchasingOrganization.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvStatus.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                rqfvReasonType.ErrorMessage = (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet) == null ? null : (ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet) == null ? null : (ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);

                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToByte(cmbStatus.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled))
                {
                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblRFQDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblRFQDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text)).Date < Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text)).Date)
                    {
                        ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemTypeID, pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Item, pconst_grdItemInformation_ColIndex_NeedDate, pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitID, pconst_grdItemInformation_ColIndex_ReceivingWareHouseID, pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.ShortClose)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();

                        //if (objWS_Admin.Check_UserDefineType_Deactivate((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuoation_Short_Close_Reason, Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value)) == true)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Short_Close_Reason]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //else
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    DataSet SQL_MyDataSet_ItemDetail_Information;
                    SQL_MyDataSet_ItemDetail_Information = (DataSet)ViewState["MM_TRequestForQuotation_ItemDetail"];

                    for (int i = 0; i < SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                        {
                            if (Convert.ToDecimal(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequestedQuantity, false);
                            }
                            if (Convert.ToDecimal(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)]) != 0 && Convert.ToDecimal(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_MaxRate]) != 0 && Convert.ToDecimal(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NetAmount]) == 0)
                            {
                                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_NetAmount, false);
                            }

                        }
                    }
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    {
                        // << Check for item is deactivated or not ...............

                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        for (int i = 0; i < SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                            {
                                // need to change.........................................
                                int varReturnValue = 0;
                                varReturnValue = (objWS_MaterialManagement.MM_TRequestForQuotation_SavingValidations_Item(Session, Convert.ToByte(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemTypeID.Remove(pconst_grdItemInformation_ItemTypeID.Length - 1)]), Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReceivingCompanyID]), Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ItemID]), Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToDateTime(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NeedDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NeedDate])), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text)),
                                    Convert.ToDateTime(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_TransactionDate] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_TransactionDate]),
                                    Convert.ToInt16(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocSoftwareSubComponentID]),
                                    Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocID]),
                                     Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocReferenceID]),
                                      Convert.ToInt32(SQL_MyDataSet_ItemDetail_Information.Tables[0].Rows[i][pconst_grdItemInformation_RefDocDetailID])));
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
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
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

                                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                    //    {
                                    //        ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString() + (i + 1).ToString());
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }
                                    //case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                    //    {
                                    //        ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString() + (i + 1).ToString());
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_NeedDate, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberFrom);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString() + (i + 1).ToString());
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_RequestedQuantity, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                }
                            }
                        }
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSuppliersInformation, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[0], pconst_grdSuppliersInformation_OnetimeRegularID, pconst_grdSuppliersInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSuppliersInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSuppliersInformation_ColIndex_OnetimeRegularID, pconst_grdSuppliersInformation_ColIndex_SupplierID, pconst_grdSuppliersInformation_ColIndex_SupplierName) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    // saving validation for item detail grid
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && cmbStatus.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                    {

                        DataSet SQL_MyDataSet_SupplierDetail_Information;
                        SQL_MyDataSet_SupplierDetail_Information = (DataSet)ViewState["MM_TRequestForQuotation_Detail"];
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        for (int i = 0; i < SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows[i][pconst_grdSuppliersInformation_Delete]) == false)
                            {
                                int varReturnValue = 0;
                                varReturnValue = (objWS_MaterialManagement.MM_TRequestForQuotation_SavingValidations_Supplier(Convert.ToInt32(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)), Convert.ToByte(SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows[i][pconst_grdSuppliersInformation_OnetimeRegularID.Remove(pconst_grdSuppliersInformation_OnetimeRegularID.Length - 1)]), Convert.ToInt32(SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows[i][pconst_grdSuppliersInformation_SupplierID]), Convert.ToInt32(SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows[i][pconst_grdSuppliersInformation_PayTermID]), 0, Convert.ToInt32(SQL_MyDataSet_SupplierDetail_Information.Tables[0].Rows[i][pconst_grdSuppliersInformation_ClassManagementID])));
                                switch (varReturnValue)
                                {
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString() + (i + 1).ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString() + (i + 1).ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                                        {
                                            ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString() + (i + 1).ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                ViewState["RFQID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbRFQType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQTypeUsageSSCID"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), Convert.ToInt16(cmbRFQType.SelectedValue), objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required


                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                hdfOUID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystemDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                txtRFQNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                cmbAmendmentno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                txtRFQDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                Set_Calendar_Property(txtRFQDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[varRowCounter]["Transactiondate"]));
                
                txtReferenceEntryNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[varRowCounter]["EntryDate"]));
                
                txtRequestTrackingNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RequestTrackingNumber"].ToString();
                txtRFQCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQCloseDate"]).ToShortDateString());
                Set_Calendar_Property(txtRFQCloseDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[varRowCounter]["RFQCloseDate"]));
                
                hdfPurchasingOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"].ToString();
                txtPurchasingOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"].ToString();
                txtPurchasingOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"].ToString();
                hdfPurchasingOrganizationLevelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchaseOrganizationTypeID"].ToString();
                setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                // cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();

                txtReasonTypeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"].ToString();
                txtReasonType.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"].ToString();
                hdfReasonTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"].ToString();

                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
                Set_Numbering_System_ViewState();

                txtPurchasingOrganizationCode.ReadOnly = true;
                imgbtnPurchasingOrganization.Enabled = false;
                cmbRFQType.Enabled = false;
                cmbNumberingSystem.Enabled = false;


                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Status_Changed();
                //*** Screen wise changes
                //Grid New Code
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Supplier"] = true;
                ViewState["Detail_Info_Changed"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                Set_ItemGrid_Value_From_DataSet(Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, 0, false, false);
                //Grid New Code
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;
                //Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblShortCloseBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseBy"].ToString();
                lblShortCloseDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseDate"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                BL_Common.Grid_Common_Function.Clear_Grid(grdSuppliersInformation);
                //grdItemInformation.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Top;

                ActivateRelatedButtons();
                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(cmbAmendmentno.SelectedValue);

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count.ToString());
                    txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count.ToString());
                }
                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize || cmbAmendmentno.Items.Count > 0)
                {
                    cmbRefDocType.Enabled = false;
                    txtRefDocNumberFrom.ReadOnly = true;
                    imgbtnRefDocNumberFrom.Enabled = false;
                    txtRefDocNumberTo.ReadOnly = true;
                    imgbtnRefDocNumberTo.Enabled = false;
                    btnGetDetail.Enabled = false;
                }
                else
                {
                    cmbRefDocType.Enabled = true;
                    txtRefDocNumberFrom.ReadOnly = false;
                    imgbtnRefDocNumberFrom.Enabled = true;
                    txtRefDocNumberTo.ReadOnly = false;
                    imgbtnRefDocNumberTo.Enabled = true;
                    btnGetDetail.Enabled = true;
                }
                Set_Attribute_For_Reference_Doc_Type();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }

        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["RFQID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varRFQID, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdSuppliersInformation);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSuppliersInformation);
                    ViewState["MM_TRequestForQuotation_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequestForQuotation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varRFQID == 0)
                {
                    (ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TRequestForQuotation_Detail_Original"] = (ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TRequestForQuotation_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, 0, varReferenceID, varRFQID);

                    ViewState["MM_TRequestForQuotation_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequestForQuotation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varRFQID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varRFQID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSuppliersInformation.DataSource = (DataSet)ViewState["MM_TRequestForQuotation_Detail"];
                    grdSuppliersInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["MM_TRequestForQuotation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes ReferenceID

                 Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQID"] = Convert.ToInt32(ViewState["RFQID"]);
                 Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"] = Convert.ToInt32(ViewState["ReferenceID"]);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQTypeUsageSSCID"] = Convert.ToInt32(cmbRFQType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystemDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQID"] = Convert.ToInt32(ViewState["RFQID"]);


                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtRFQNo.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Transactiondate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["EntryDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RequestTrackingNumber"] = txtRequestTrackingNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQCloseDate"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationID"] = Convert.ToInt32(hdfPurchasingOrganizationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganizationCode"] = txtPurchasingOrganizationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["PurchasingOrganization"] = txtPurchasingOrganization.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeID"] = Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineTypeCode"] = txtReasonTypeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ShortCloseReasonUserDefineType"] = txtReasonType.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_TRequestForQuotation_DataSet"] = Sql_MyDataSet;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter].Delete();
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
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["StatusID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                ViewState["RFQID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                ViewState["pconst_grdSuppliersInformation_DetailSerialNo"] = 0;

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    hdfPurchasingOrganizationID.Value = "";
                    txtPurchasingOrganizationCode.Text = "";
                    txtPurchasingOrganization.Text = "";
                    hdfCompanyID.Value = "";
                    hdfOUID.Value = "";
                    hdfPurchasingOrganizationLevelID.Value = "";
                    txtPurchasingOrganizationCode.ReadOnly = false;
                    imgbtnPurchasingOrganization.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }

                txtRFQNo.Text = "";
                lblRFQNo.Font.Bold = true;
                lblRFQNo.Font.Italic = true;

                cmbRFQType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNumberingSystem.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystemDescription.Text = "";

                cmbRFQType.Enabled = true;

                txtRFQDate.Text = "";

                cmbAmendmentno.SelectedValue = "";
                cmbAmendmentno.Items.Clear();
                txtReferenceEntryNumber.Text = "";
                txtEntryDate.Text = "";
                txtRequestTrackingNo.Text = "";
                txtRFQCloseDate.Text = "";

                cmbCurrency.SelectedValue = "";
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRefDocType.Enabled = true;

                hdfRefDocFromID.Value = "";
                hdfRefDocFromRefID.Value = "";
                txtRefDocNumberFrom.Text = "";
                hdfRefDocToID.Value = "";
                hdfRefDocToRefID.Value = "";
                txtRefDocNumberTo.Text = "";
                txtRefDocDateFrom.Text = "";
                txtRefDocDateTo.Text = "";
                cmbRefDocType.Enabled = true;
                txtRefDocNumberFrom.ReadOnly = false;
                imgbtnRefDocNumberFrom.Enabled = true;
                txtRefDocNumberTo.ReadOnly = false;
                imgbtnRefDocNumberTo.Enabled = true;
                btnGetDetail.Enabled = true;

                hdfItemID.Value = "";
                txtItemCode.Text = "";
                txtItem.Text = "";
                txtRemark.Text = "";
                hdfReasonTypeID.Value = "";
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";
                
                Set_Calendar_Property(txtRFQDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtRFQCloseDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtRefDocDateFrom, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtRefDocDateTo, objLogin_Information.ServerDate);
               
                btnGetDetail.Enabled = true;

                ViewState["AutomaticNumberingSystem"] = false;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                //Grid New Code
                ViewState["RefDocSearch"] = false;
                ViewState["SupplierType"] = 0;

                // Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Supplier"] = true;

                ViewState["Detail_Info_Changed"] = false;
                (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["MM_TRequestForQuotation_ItemDetail_Original"] as DataSet).Tables[0].Rows.Clear();

                (ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["MM_TRequestForQuotation_Detail_Original"] as DataSet).Tables[0].Rows.Clear();

                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                grdItemInformation.DataSource = (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet);
                grdItemInformation.DataBind();

                BL_Common.Grid_Common_Function.Clear_Grid(grdSuppliersInformation);
                grdSuppliersInformation.DataSource = (ViewState["MM_TRequestForQuotation_Detail"] as DataSet);
                grdSuppliersInformation.DataBind();

                //Grid New Code

                //$$$ If code generation setting is automatic.


                //*** Screen wise changes
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = false;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = false;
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

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_TRequestForQuotation_DataSet_DataAdapter"] = null;
                ViewState["MM_TRequestForQuotation_DataSet"] = null;
                ActivateRelatedButtons();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;
                Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] = null;





                Set_Attribute_For_Reference_Doc_Type();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + ",'" + ViewState["RFQID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + ",'" + ViewState["RFQID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "MultiLanguageWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + ",'" + ViewState["RFQID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)", true);
        }

        #endregion

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtRFQDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            
            Set_Calendar_Property(txtRFQDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbCurrency.SelectedValue = Convert.ToByte(objLogin_Information.LocalCurrencyID).ToString();
            cmbRFQType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation);
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), Convert.ToInt16(cmbRFQType.SelectedValue), objLogin_Information.LoginLanguageID, true); //Software Subcomponet ID is required
            ViewState["StatusID"] = cmbStatus.SelectedValue;
            SetLoginPurchasingOrganizationDetail();
            setGridColumnsAsPerTheLoginType();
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation);
                    ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmRequestForQuotation);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Readonly_Columns_RefDoc"] = false;
                    ViewState["RefDocSearch"] = false;
                    ViewState["RFQID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_Supplier"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["SupplierType"] = 0;
                    ViewState["Regular"] = false;
                    ActivateRelatedButtons();
                    Set_ItemGrid_Value_From_DataSet(Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RequestReferenceID"]), true, false);
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Attribute_For_Reference_Doc_Type();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSuppliersInformation, null);


                    Set_Operation_Button();

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemDescription1].Visible = true;
                        grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                        grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemDescription1].Visible = false;
                    }
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtRFQNo.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());

                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        #region Set_Grid_Values_And_Default_Value_In_Controls
        private void setGridColumnsAsPerTheLoginType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouse].Visible = false;
            }
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = false;
            }


        }

        private void setGridColumnsAsPerThePOLevel(byte varPOLevel)
        {
            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouse].Visible = true;
            }
            else if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouse].Visible = false;
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode].Visible = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouse].Visible = true;
            }
            //if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Organization_Level) || varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Referencing_Purchase_Organization) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User) && objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            //{
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompanyCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingCompany].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnitCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingOrganizationUnit].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouseCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ReceivingWareHouse].Visible = true;
            //}            

        }

        private void SetLoginPurchasingOrganizationDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Purchasing_Organization_User))
            {
                //txtPurchasingOrganizationCode.Text = objLogin_Information.LoginPurchaseOrganizationCode;
                //txtPurchasingOrganization.Text = objLogin_Information.LoginPurchaseOrganization;
                //hdfPurchasingOrganizationID.Value = objLogin_Information.LoginPurchaseOrganizationID.ToString();
                //hdfPurchasingOrganizationLevelID.Value = objLogin_Information.LoginPurchaseOrganizationLevelID.ToString();
                txtPurchasingOrganizationCode.ReadOnly = true;
                imgbtnPurchasingOrganization.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                    setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                }
                else
                {
                    txtNumberingSystemDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode.Text.Trim(), false, true, txtPurchasingOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtPurchasingOrganizationCode.Text, false, true, 0, BL_Common.Common.Enum_SituationID.None);

                hdfPurchasingOrganizationID.Value = My_DataRow["ID"].ToString();
                txtPurchasingOrganizationCode.Text = My_DataRow["Code"].ToString();
                txtPurchasingOrganization.Text = My_DataRow["Description"].ToString();
                hdfCompanyID.Value = Convert.ToString(My_DataRow["CompanyID"].ToString() == "" ? objLogin_Information.LoginCompanyID : My_DataRow["CompanyID"]);
                hdfOUID.Value = Convert.ToString(My_DataRow["OrganizationUnitID"].ToString() == "" ? objLogin_Information.LoginOrganizationUnitID : My_DataRow["OrganizationUnitID"]);
                if (txtPurchasingOrganizationCode.Text != "")
                {
                    txtPurchasingOrganizationCode.ReadOnly = true;
                    imgbtnPurchasingOrganization.Enabled = false;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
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
            }
            else
            {
                hdfCompanyID.Value = "";
                hdfOUID.Value = "";
                txtPurchasingOrganization.Text = "";
                txtPurchasingOrganizationCode.Text = "";
                hdfPurchasingOrganizationID.Value = "";
                txtPurchasingOrganizationCode.ReadOnly = false;
                imgbtnPurchasingOrganization.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItemCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, txtRFQNo, txtRFQNo.ID, imgbtnRFQNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode, txtReasonTypeCode.ID, imgbtnReasonType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode, txtPurchasingOrganizationCode.ID, imgbtnPurchasingOrganization.ID, "", 0, "");

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystemDescription, txtNumberingSystemDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation);

        }
        #endregion

        #region Set_Attribute_For_Reference_Doc_Type
        protected void Set_Attribute_For_Reference_Doc_Type()
        {
            ViewState["RefDocToumentType"] = cmbRefDocType.SelectedValue;
            if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtRefDocNumberFrom.Attributes.Remove("onkeydown");
                txtRefDocNumberTo.Attributes.Remove("onkeydown");
            }
            else
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumberFrom, txtRefDocNumberFrom.ID, imgbtnRefDocNumberFrom.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumberTo, txtRefDocNumberTo.ID, imgbtnRefDocNumberTo.ID, "", 0, "");
                }
            }
        }
        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out string varRFQNo, out int varRFQID, out int varRFQReferenceID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varRFQNo = "";
            varRFQID = 0;
            varRFQReferenceID = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_TRequestForQuotation_Insert(
                BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToInt16(cmbRFQType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRFQType.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                txtRFQNo.Text.Trim(), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendmentno.SelectedValue) + 1), Convert.ToDateTime(txtRFQDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text))), txtReferenceEntryNumber.Text.Trim(),
                Convert.ToDateTime((txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text)))),
                txtRequestTrackingNo.Text.Trim(), Convert.ToDateTime((txtRFQCloseDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text)))),
                Convert.ToInt16(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value.ToString()),
                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                txtRemark.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet),
                (ViewState["MM_TRequestForQuotation_Detail"] as DataSet), ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet)), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet).Copy()), ((Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet)), varFromAuthorized, varFromAmendment, out varRFQNo, out varRFQID, out varRFQReferenceID);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["RFQNo"] = varRFQNo;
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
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

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["MM_TRequestForQuotation_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TRequestForQuotation_Update(
                    BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation,
                    //Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQID"]),
                    Convert.ToInt32(ViewState["RFQID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RFQID"]),
                    Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                    txtRFQNo.Text.Trim(),
                    Convert.ToDateTime(txtRFQDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text))),
                    txtReferenceEntryNumber.Text.Trim(),
                    Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text))), Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue),
                    txtRequestTrackingNo.Text.Trim(), Convert.ToDateTime(txtRFQCloseDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text))),
                    Convert.ToInt16(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value.ToString()),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), txtRemark.Text.Trim(),
                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet), (ViewState["MM_TRequestForQuotation_Detail"] as DataSet), ((Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_AddressContactInformation_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet)), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet).Copy()), ((Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_ItemAttribute_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation)] as DataSet)), varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TRequest_for_quotation.rpt"));
            if (objWS_Report.Request_for_qutation(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.LoginCompanyID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["RFQID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RFQID"]), 0, Convert.ToInt32(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), Convert.ToInt32(ViewState["RFQID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]),
                (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        //#region Update_Record_Status

        //protected void Update_Record_Status()
        //{
        //    try
        //    {
        //        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(ViewState["RFQID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue), 0, false, 0, null) == 0)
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

        #region Short_Close

        protected void Short_Close()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose), 0, false, Convert.ToInt32(hdfReasonTypeID.Value), null, null) == 0)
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

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varAmendmentNo)
        {
            cmbAmendmentno.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentNo); i >= 0; i--)
            {
                if (varAmendmentNo == 0)
                {
                    cmbAmendmentno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendmentno.SelectedValue = varAmendmentNo.ToString();
            ViewState["RecordWise_Max_AmendmentNo"] = cmbAmendmentno.SelectedValue;
        }

        #endregion

        private void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtPurchasingOrganizationCode || sender == imgbtnPurchasingOrganization)
            {
                if (txtPurchasingOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtRFQNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);
                }
                else if (txtRFQDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtRFQNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);
                }
                else if (txtRFQDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == txtRFQNo || sender == imgbtnRFQNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtRFQNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);
                }
                else if (txtRFQDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == txtRFQDate)
            {
                if (txtRFQDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == cmbStatus)
            {
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == txtEntryDate)
            {
                if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else if (cmbRFQType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
                }
                else if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == txtRFQCloseDate)
            {
                if (txtRFQCloseDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSuppliersInformation);
                }
            }
            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberFrom);
                }
                else if (txtRefDocNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                }
                else if (txtRefDocDateFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                }
                else if (txtRefDocDateTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNumberFrom)
            {
                if (txtRefDocNumberFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberFrom);
                }
                else if (txtRefDocNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                }
                else if (txtRefDocDateFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                }
                else if (txtRefDocDateTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNumberTo)
            {
                if (txtRefDocNumberTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                }
                else if (txtRefDocDateFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                }
                else if (txtRefDocDateTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocDateFrom)
            {
                if (txtRefDocDateFrom.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                }
                else if (txtRefDocDateTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateTo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocDateTo)
            {
               if (txtRefDocDateTo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateTo);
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

        #region Operation Buttons

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varRFQNo = "";
                        int varError_Number = 0;
                        int varRFQID = 0;
                        int varRFQReferenceID = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varRFQNo, out varRFQID, out varRFQReferenceID);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        Update_Record(true);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                        }
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                {
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                    {
                                        Amend_Record(false);
                                    }
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.ShortClose:
                                {
                                    Short_Close();
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                }
                                break;
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }

            }

        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varRFQID = 0;
                    int varRFQReferenceID = 0;
                    string varRFQNo = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varRFQNo, out varRFQID, out varRFQReferenceID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                }
                            }
                            break;

                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["MM_TRequestForQuotation_DataSet"];

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter solve by kartikey
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                //*** Screen wise changes for parameter
                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TRequestForQuotation_Search(
                                        BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation,
                                      Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                                      0, 0, 0, 0, txtRFQNo.Text.Trim(),
                                      0, false, objLogin_Information.NullDate, "", objLogin_Information.NullDate, "", objLogin_Information.NullDate, objLogin_Information.LoginPurchaseOrganizationID, 0, 0, "",
                                      out SQL_MyDataAdapter, out Sql_MyDataSet);//
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_TRequestForQuotation_Search(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation,
                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                                    0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt16(cmbRFQType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRFQType.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtRFQNo.Text.Trim(),
                                    Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), false, Convert.ToDateTime(txtRFQDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text))), txtRequestTrackingNo.Text.Trim(),
                                    Convert.ToDateTime(txtRFQCloseDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text))), Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                    Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value),
                                    txtRemark.Text.Trim(),
                                    out SQL_MyDataAdapter, out Sql_MyDataSet);//
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["MM_TRequestForQuotation_DataSet"] = Sql_MyDataSet;
                    Session["MM_TRequestForQuotation_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_MaterialManagement = null;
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        Sql_MyDataSet = (DataSet)ViewState["MM_TRequestForQuotation_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count;

                        int varDeletedRFQID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["RFQID"]; ;
                        int varReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[pvarDataSet_RowCounter]["ReferenceID"]; ;


                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_TRequestForQuotation_Delete(varDeletedRFQID, varReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_TRequestForQuotation_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.

                                if (cmbAmendmentno.Items.Count == 0)
                                {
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
                                        Set_Navigate_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    ViewState["RecordWise_Max_AmendmentNo"] = ((byte)ViewState["RecordWise_Max_AmendmentNo"] - 1).ToString();
                                    if (ViewState["RecordWise_Max_AmendmentNo"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        cmbAmendmentno.Items.Clear();
                                        cmbAmendmentno.SelectedValue = "";
                                    }
                                    else
                                    {
                                        Set_Version_Combo((byte)ViewState["RecordWise_Max_AmendmentNo"]);
                                    }


                                    DataSet Sql_MyDataSet_Temp = new DataSet();
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_MaterialManagement.MM_TRequestForQuotation_Search(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation,
                                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                                        0, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt16(cmbRFQType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRFQType.SelectedValue), Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue), txtRFQNo.Text.Trim(),
                                        Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), false, Convert.ToDateTime(txtRFQDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQDate.Text))), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtEntryDate.Text))), txtRequestTrackingNo.Text.Trim(), Convert.ToDateTime(txtRFQCloseDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRFQCloseDate.Text))), Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value), txtRemark.Text.Trim(),
                                        out SQL_MyDataAdapter, out Sql_MyDataSet);
                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet_Temp, BL_Common.Common.Const_On_First_Record, false);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        }

                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                        Sql_MyDataSet = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TRequestForQuotation_DataSet_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_TRequestForQuotation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control(true);
                Set_Operation_Button();
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (hdfPurchasingOrganizationID.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else
                {
                    ViewState["RefDocSearch"] = true;
                    //Set_ItemGrid_Value_From_DataSet(0, objLogin_Information.LoginReferenceID, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, false, true);
                    Set_ItemGrid_Value_From_DataSet(0, 0, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, false, true);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }
        }


        #endregion

        #region Navigation Buttons
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_TRequestForQuotation_DataSet"];

                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Grid grdSuppliersInformation
        protected void grdSuppliersInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Supplier"]) == true)
            {
                for (int i = 0; i < grdSuppliersInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSuppliersInformation, (ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation], pconst_grdSuppliersInformation_Edit, pconst_grdSuppliersInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Supplier"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdSuppliersInformation, pconst_grdSuppliersInformation_SerialNo, pconst_grdSuppliersInformation_CreationDate, pconst_grdSuppliersInformation_ModificationDate);
        }

        protected void grdSuppliersInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSuppliersInformation.DataSource = (DataSet)ViewState["MM_TRequestForQuotation_Detail"];
            }
        }

        protected void grdSuppliersInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSuppliersInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSuppliersInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSuppliersInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox), (item[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSuppliersInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox), (item[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox));
                }

                (item[pconst_grdSuppliersInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
               // (item[pconst_grdSuppliersInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
               
               // (item[pconst_grdSuppliersInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSuppliersInformation_SerialNo].Controls[0] as TextBox).Text = (grdSuppliersInformation.Items.Count).ToString();
                (item[pconst_grdSuppliersInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdSuppliersInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdSuppliersInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdSuppliersInformation, pconst_grdSuppliersInformation_SerialNo,pconst_grdSuppliersInformation_CreationDate, pconst_grdSuppliersInformation_ModificationDate);


                ImageButton imgbtnClassDetail = (ImageButton)item[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");
                if ((item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular).ToString();
                }

                int varModuleDetailID;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdSuppliersInformation_RFQSupplierDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSuppliersInformation_RFQSupplierDetailID].Controls[0] as RadNumericTextBox).Text);

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true && varModuleDetailID.ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).Enabled = true;
                }
                ViewState["pconst_grdSuppliersInformation_DetailSerialNo"] = grdSuppliersInformation.Items.Count + 1;
                SetSupplierTypeControls(item, Convert.ToByte((item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue));


            }

            if (e.Item is GridCommandItem)
            {
                if (Convert.ToByte(ViewState["SupplierType"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                        {
                            hdfFixedColumnText2.Value = pconst_grdSuppliersInformation_SupplierName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                        }
                        else
                        {
                            hdfFixedColumnText2.Value = pconst_grdSuppliersInformation_SupplierName1 + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                        }
                    }
                    else
                    {
                        hdfFixedColumnText2.Value = pconst_grdSuppliersInformation_SupplierCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    }


                }
                else
                {
                    hdfFixedColumnText2.Value = pconst_grdSuppliersInformation_SupplierCode + "," + pconst_grdSuppliersInformation_Supplier + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.One);
            }
        }

        private void SetSupplierTypeControls(GridEditableItem varGridEditableItem, byte varSupplierTypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["SupplierType"] = varSupplierTypeID;

            if (varSupplierTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
            {
                string txtModuleID, txtModuleReferenceID;
                txtModuleID = (varGridEditableItem[pconst_grdSuppliersInformation_RFQSupplierDetailID].Controls[0] as RadNumericTextBox).Text;
                txtModuleReferenceID = (varGridEditableItem[pconst_grdSuppliersInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text;

                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierID;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_BranchID].UniqueName = pconst_grdSuppliersInformation_BranchID;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierNameComp;

                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierNameComp].Controls[0] as TextBox).ReadOnly = false;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = false;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = true;
                string varClassCode, varDescription;
                RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(txtModuleID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID), Convert.ToInt32(txtModuleReferenceID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID), false, true, false, true);
                varClassCode = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblCode") as Label).Text;
                varDescription = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");
                imgbtnClassDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (txtModuleID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID.Trim()) + "," + (txtModuleReferenceID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID.Trim()) + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "','" + (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + "')");
                imgbtnClassDetail.Visible = true;
                cmbClassManagement.Enabled = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierNameComp].Controls[0] as TextBox));
            }
            else if (varSupplierTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
            {
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierIDComp;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierName;

                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).ReadOnly = true;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = true;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox));
                RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
                string varSupplierID = (varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(varSupplierID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSupplierID), 0, false, true, false, true);
                ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");
                imgbtnClassDetail.Attributes.Remove("onclick");//, "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + cmbClassManagement.SelectedValue + ",'" + (item[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text + "'," + 0 + ",'" + (item[pconst_grdSuppliersInformation_SerialNo].Controls[0] as RadNumericTextBox).Text + "'," + (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "')");
                imgbtnClassDetail.Visible = false;
                cmbClassManagement.Enabled = false;
            }
            else
            {
                RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierID;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_BranchID].UniqueName = pconst_grdSuppliersInformation_BranchID;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierName;
                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = false;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = false;
                grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = false;
                ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");
                imgbtnClassDetail.Attributes.Remove("onclick");//, "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + cmbClassManagement.SelectedValue + ",'" + (item[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text + "'," + 0 + ",'" + (item[pconst_grdSuppliersInformation_SerialNo].Controls[0] as RadNumericTextBox).Text + "'," + (item[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "')");
                imgbtnClassDetail.Visible = false;
                cmbClassManagement.Enabled = false;
            }
        }

        protected void grdSuppliersInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSuppliersInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("",true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSuppliersInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_BranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSuppliersInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPayTerm_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_PayTermCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSuppliersInformation.ID);
                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).TextChanged += new EventHandler(txtPayTerm_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_PayTermCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSuppliersInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).TextChanged += new EventHandler(txtBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_BranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSuppliersInformation.ID);

                }

                ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbOnetimeRegular_SelectedIndexChanged);

                // ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].Controls[0] as RadComboBox).AutoPostBack = true;
                // ((e.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(ClassManagement_SelectedIndexChanged);
            }
        }

        protected void grdSuppliersInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (hdfPurchasingOrganizationID.Value == "")
            {
                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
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
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdSuppliersInformation_SerialNo);
                }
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
                ViewState["Set_Edit_Delete_Column_Supplier"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdSuppliersInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdSuppliersInformation_OnetimeRegularID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSuppliersInformation, varItemIndex, pconst_grdSuppliersInformation_OnetimeRegularID, false);
                }

                if (varColumnUniqueName == pconst_grdSuppliersInformation_SupplierIDComp)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSuppliersInformation, varItemIndex, pconst_grdSuppliersInformation_SupplierCode, false);
                }

                if (varColumnUniqueName == pconst_grdSuppliersInformation_BranchID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSuppliersInformation, varItemIndex, pconst_grdSuppliersInformation_BranchCode, false);
                }


                if (varColumnUniqueName == pconst_grdSuppliersInformation_SupplierNameComp)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSuppliersInformation, varItemIndex, pconst_grdSuppliersInformation_SupplierNameComp, false);
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequestForQuotation_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex];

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
                                DataSet_Row[pconst_grdSuppliersInformation_Delete] = false;
                                DataSet_Row[pconst_grdSuppliersInformation_RFQSupplierDetailID] = 0;
                                //DataSet_Row[pconst_grdSuppliersInformation_SerialNo] = grdSuppliersInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows.Add(DataSet_Row);

                                ViewState["MM_TRequestForQuotation_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdSuppliersInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_SupplierGrid(DataSet_Row, e) == true)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                DataSet_Row[pconst_grdSuppliersInformation_Edit] = true;
                                ViewState["MM_TRequestForQuotation_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            if (grdSuppliersInformation.MasterTableView.CommandItemDisplay == GridCommandItemDisplay.Top)
                            {
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSuppliersInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequestForQuotation_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex][pconst_grdSuppliersInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex][pconst_grdSuppliersInformation_Delete]);
                    ViewState["MM_TRequestForQuotation_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        #region Text Change

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }
        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;

        }

        protected void txtBranch_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            ///string varClassCode, varDescription;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
            //varClassCode = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblCode") as Label).Text;
            //varDescription = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_BranchCode.ToString()), out My_DataRow,
                ((varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text), 0, (sender as TextBox).Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            // ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");

            if ((varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text != "")
            {
                ViewState["Regular"] = true;
                ViewState["Set_Edit_Delete_Column_Supplier"] = true;

                ViewState["SupplierID"] = (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text;
               // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(ViewState["SupplierID"]), 0, false, true, false, true);

                // imgbtnClassDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_BranchIDComp].Controls[0] as RadNumericTextBox).Text + "," + 0 + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "','" + (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + "')"); ;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox));
                //imgbtnClassDetail.Visible = true;
                // cmbClassManagement.Enabled = true;
            }
            else
            {
                // imgbtnClassDetail.Visible = false;
                // cmbClassManagement.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtReasonTypeCode_TextChanged(object sender, EventArgs e)
        {
            //change short close reason type SSCID
            try
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonTypeCode.ID, out My_DataRow,
                //    0, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuoation_Short_Close_Reason, txtReasonTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.ToString(), false, true, txtReasonTypeCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuoation_Short_Close_Reason, 1, 1, 0, "", txtReasonTypeCode.Text, false, true);
           
                hdfReasonTypeID.Value = My_DataRow["ID"].ToString();
                txtReasonTypeCode.Text = My_DataRow["Code"].ToString();
                txtReasonType.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfReasonTypeID.Value = "";
                txtReasonType.Text = "";
                txtReasonTypeCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
            }
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_SupplierCode.ToString()), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), (sender as TextBox).Text.Trim(), false, false, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            (varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BranchID"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).Text = My_DataRow["BranchCode"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).Text = My_DataRow["Branch"].ToString();
            //RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
            //ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");

            if ((varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox));
            }
            else
            {
                if ((varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ViewState["Regular"] = true;
                    ViewState["Set_Edit_Delete_Column_Supplier"] = true;

                    ViewState["SupplierID"] = (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_SupplierCode.ToString()), out My_DataRow,
                Convert.ToInt32((varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text),
                Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value),
                objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);

                    (varGridEditableItem[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PayTermID"].ToString();
                    (varGridEditableItem[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox).Text = My_DataRow["ParentPayTermCode"].ToString();
                    (varGridEditableItem[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).Text = My_DataRow["ParentPayTerm"].ToString();

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox));
                    }
                    //string varClassCode, varDescription;
                    // varClassCode = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblCode") as Label).Text;
                    // varDescription = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblDescription") as Label).Text;

                    //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["SupplierID"]), 0, false, true, false, true);

                    //  imgbtnClassDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_BranchIDComp].Controls[0] as RadNumericTextBox).Text + "," + 0 + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "','" + (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + "')");
                    // imgbtnClassDetail.Visible = true;
                    // cmbClassManagement.Enabled = true;
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox));
                }
                else
                {
                    // imgbtnClassDetail.Visible = false;
                    // cmbClassManagement.Enabled = false;
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox));
                    }
                }
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtPayTerm_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
           // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, (sender as TextBox).Text.Trim(), false,
              //  Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_PayTermCode.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm,
               (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_PayTermCode.ToString()), out My_DataRow);
                
            (varGridEditableItem[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox));
             
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPurchasingOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingOrganizationCode.ID, out My_DataRow);
            hdfPurchasingOrganizationID.Value = My_DataRow["ID"].ToString();
            txtPurchasingOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtPurchasingOrganization.Text = My_DataRow["Description"].ToString();
            hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
            hdfCompanyID.Value = My_DataRow["CompanyID"].ToString();
            hdfOUID.Value = My_DataRow["OrganizationUnitID"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["NumberingSystemID"] = cmbNumberingSystem.SelectedValue;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystemDescription.Text = "";
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystemDescription.Text = "";
            }
            Set_Focus_To_Next_Control(txtPurchasingOrganizationCode);
            setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);

                ViewState["ImageButtonClicked"] = false;
                hdfItemID.Value = My_DataRow["ID"].ToString();
                txtItemCode.Text = My_DataRow["Code"].ToString();
                txtItem.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["Code"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                }
            }
            else
            {
                hdfItemID.Value = "";
                txtItemCode.Text = "";
                txtItem.Text = "";
                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }
        }

        protected void txtRFQNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, txtRFQNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRFQNo.ID, out My_DataRow,
                    BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), objLogin_Information.LoginPurchaseOrganizationID, 0, 0, 0, txtRFQNo.Text.Trim(), BL_Common.Common.Enum_SituationID.One);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Transactionnumber"].ToString() != "")
                {
                    txtRFQNo.Text = My_DataRow["Transactionnumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQDate);
            }
        }

        protected void txtRefDocNumberFrom_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value) != 0)
            {
                if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow My_DataRow;
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNumberFrom.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumberFrom.ID, out My_DataRow,
                            Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumberFrom.Text.Trim(), BL_Common.Common.Enum_SituationID.Two);

                        ViewState["ImageButtonClicked"] = false;
                        txtRefDocNumberFrom.Text = My_DataRow["TransactionNumber"].ToString();
                        hdfRefDocFromID.Value = My_DataRow["ID"].ToString();
                        hdfRefDocFromRefID.Value = My_DataRow["ReferenceID"].ToString();

                        ViewState["RefDocFromID"] = hdfRefDocFromID.Value;
                        ViewState["RefDocFromRefID"] = hdfRefDocFromRefID.Value;
                        ViewState["RefDocFromumentNo"] = txtRefDocNumberFrom.Text;

                        if (My_DataRow["TransactionNumber"].ToString() != "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberFrom);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }
        }

        protected void txtRefDocNumberTo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value) != 0)
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue), txtRefDocNumberTo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumberTo.ID, out My_DataRow,
                        Convert.ToInt16(cmbRefDocType.SelectedValue), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), txtRefDocNumberTo.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

                    ViewState["ImageButtonClicked"] = false;
                    txtRefDocNumberTo.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfRefDocToID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocToRefID.Value = My_DataRow["ReferenceID"].ToString();

                    ViewState["RefDocToID"] = hdfRefDocToID.Value;
                    ViewState["RefDocToRefID"] = hdfRefDocToRefID.Value;
                    ViewState["RefDocToumentNo"] = txtRefDocNumberTo.Text;

                    if (My_DataRow["TransactionNumber"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }
        }

        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Two);
            (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseUOMID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOMCode"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["PurchaseUOM"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            
            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            if ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //}
                //else
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            hdfSearchComponent.Value = "";
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow);

            if (Convert.ToByte((varGridEditableItem[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), out My_DataRow,
                    (sender as TextBox).Text.Trim(), ((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), false, true, BL_Common.Common.Enum_SituationID.None);
            }

            (varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? false.ToString() : My_DataRow["DecimalAllowed"].ToString());
            
            //BL_Common.Grid_Common_Function.SetNumberFormat(varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, varGridEditableItem, (varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            if ((varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
            }
            else
            {
                //if ((varGridEditableItem[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //}
                //else
                //{
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["ImageButtonClicked"] = false;

        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["AutomaticNumberingSystem"] = false;
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                lblRFQNo.Font.Bold = true;
                lblRFQNo.Font.Italic = true;
                rqfvRFQNo.Enabled = true;
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                lblRFQNo.Font.Bold = true;
                lblRFQNo.Font.Italic = true;
                rqfvRFQNo.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblRFQNo.Font.Bold = false;
                lblRFQNo.Font.Italic = false;
                rqfvRFQNo.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingSystem);
        }

        #endregion

        #region DataSource

        protected void dsOnetimeRegularID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsOnetimeRegularID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
        }

        protected void dsClassManagementID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsClassManagementID, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(ViewState["SupplierID"]), 0, false, false, false, true);
        }

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRFQType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, true, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), objLogin_Information.LoginLanguageID, true);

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

        protected void cmbRFQType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["RefDocSearch"]) == true && Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_TransactionType"] = true;
                return;
            }
            cmbRefDocType.Items.Clear();
            if (cmbRFQType.SelectedValue != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), Convert.ToInt16(cmbRFQType.SelectedValue), objLogin_Information.LoginLanguageID, true);//Software Subcomponet ID is required
                ViewState["TransactionType"] = cmbRFQType.SelectedValue;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQCloseDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRFQType);
            }
            Set_Attribute_For_Reference_Doc_Type();
        }

        protected void cmbRefDocType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["RefDocSearch"]) == true && Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Changing_Reference_Document]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_RefDocType"] = true;
            //    return;
            //}
            Set_Attribute_For_Reference_Doc_Type();
            if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfRefDocFromID.Value = "";
                hdfRefDocFromRefID.Value = "";
                txtRefDocNumberFrom.Text = "";
                hdfRefDocToID.Value = "";
                hdfRefDocToRefID.Value = "";
                txtRefDocNumberTo.Text = "";
                txtRefDocDateFrom.Text = "";
                txtRefDocDateTo.Text = "";
                hdfItemID.Value = "";
                txtItemCode.Text = "";
                txtItem.Text = "";

                Set_ItemGrid_Value_From_DataSet(Convert.ToInt32(ViewState["RFQID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt16(ViewState["RefDocSoftwareSubComponentID"]), Convert.ToInt32(ViewState["RefDocID"]), Convert.ToInt32(ViewState["RequestReferenceID"]), true, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
            else
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumberFrom, txtRefDocNumberFrom.ID, imgbtnRefDocNumberFrom.ID, "", 0, "");
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumberTo, txtRefDocNumberTo.ID, imgbtnRefDocNumberTo.ID, "", 0, "");

            }

        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Numbering_System_ViewState();
        }

        protected void cmbOnetimeRegular_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbClassManagement = (varGridEditableItem[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
            ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as RadComboBox).SelectedValue != "")
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    string txtModuleID, txtModuleReferenceID;
                    txtModuleID = (varGridEditableItem[pconst_grdSuppliersInformation_RFQSupplierDetailID].Controls[0] as RadNumericTextBox).Text;
                    txtModuleReferenceID = (varGridEditableItem[pconst_grdSuppliersInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text;

                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierID;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_BranchID].UniqueName = pconst_grdSuppliersInformation_BranchID;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierNameComp;

                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_Supplier].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierID].Controls[0] as RadNumericTextBox).Text = "";

                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text = "";

                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierNameComp].Controls[0] as TextBox).ReadOnly = false;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = false;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = true;
                    string varClassCode, varDescription;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(txtModuleID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID), Convert.ToInt32(txtModuleReferenceID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID), false, true, false, true);
                    varClassCode = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblCode") as Label).Text;
                    varDescription = (cmbClassManagement.Items[cmbClassManagement.SelectedIndex].FindControl("lblDescription") as Label).Text;

                    imgbtnClassDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (txtModuleID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID.Trim()) + "," + (txtModuleReferenceID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID.Trim()) + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "','" + (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + "')");
                    imgbtnClassDetail.Visible = true;
                    cmbClassManagement.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierNameComp].Controls[0] as TextBox));


                }
                else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular))
                {
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierIDComp;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierName;

                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).Text = "";
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = true;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox));
                    string varSupplierID = (varGridEditableItem[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text;
                    imgbtnClassDetail.Attributes.Remove("onclick");//, "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (txtModuleID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID.Trim()) + "," + (txtModuleReferenceID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID.Trim()) + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "')");
                    imgbtnClassDetail.Visible = false;
                    cmbClassManagement.Enabled = false;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbClassManagement, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(varSupplierID == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSupplierID), 0, false, true, false, true);
                }
                else
                {
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierID].UniqueName = pconst_grdSuppliersInformation_SupplierID;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_BranchID].UniqueName = pconst_grdSuppliersInformation_BranchID;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].UniqueName = pconst_grdSuppliersInformation_SupplierName;
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_Supplier].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierName].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text = "";
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierCode].HeaderStyle.Font.Bold = false;
                    grdSuppliersInformation.Columns[pconst_grdSuppliersInformation_ColIndex_SupplierName].HeaderStyle.Font.Bold = false;
                    imgbtnClassDetail.Attributes.Remove("onclick");//, "Open_CommonAddressDetailWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + ((cmbClassManagement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbClassManagement.SelectedValue)) + "," + (txtModuleID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID.Trim()) + "," + (txtModuleReferenceID.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID.Trim()) + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "')");
                    imgbtnClassDetail.Visible = false;
                    cmbClassManagement.Enabled = false;
                }
            }
            ViewState["SupplierType"] = Convert.ToByte((sender as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadComboBox).SelectedValue);
        }

        protected void cmbClassManagement_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "")
            {
                RadNumericTextBox txtModuleID, txtModuleReferenceID;

                txtModuleID = (varGridEditableItem[pconst_grdSuppliersInformation_RFQSupplierDetailID].Controls[0] as RadNumericTextBox);
                txtModuleReferenceID = (varGridEditableItem[pconst_grdSuppliersInformation_ReferenceID].Controls[0] as RadNumericTextBox);
                ImageButton imgbtnClassDetail = (ImageButton)varGridEditableItem[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");
                ViewState["Set_Edit_Delete_Column_Supplier"] = true;
                string varClassCode, varDescription;
                varClassCode = ((sender as RadComboBox).Items[(sender as RadComboBox).SelectedIndex].FindControl("lblCode") as Label).Text;
                varDescription = ((sender as RadComboBox).Items[(sender as RadComboBox).SelectedIndex].FindControl("lblDescription") as Label).Text;


                if (Convert.ToByte((varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.One_Time))
                {
                    imgbtnClassDetail.Attributes.Add("onclick", "Open_CommonAddressDetailWindow(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation) + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info) + "," + (sender as RadComboBox).SelectedValue + "," + (txtModuleID.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleID.Text.Trim()) + "," + (txtModuleReferenceID.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtModuleReferenceID.Text.Trim()) + "," + Convert.ToInt16(ViewState["pconst_grdSuppliersInformation_DetailSerialNo"]) + "," + (varGridEditableItem[pconst_grdSuppliersInformation_OnetimeRegularID].Controls[0] as RadComboBox).SelectedValue + ",'" + varClassCode + "','" + varDescription + "','" + (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + "')");
                }

            }

        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status_Changed();
            Set_Focus_To_Next_Control(cmbStatus);
        }

        private void Status_Changed()
        {
            if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.ShortClose))
            {
                DataRow My_DataRow;
                if (Convert.ToInt32(hdfReasonTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonTypeID.Value) == 0)
                {
                   // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, true, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.ToString(), false, true, txtReasonTypeCode.ID, out My_DataRow, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuoation_Short_Close_Reason, txtReasonTypeCode.Text.Trim(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode.Text.ToString(), false, true, txtReasonTypeCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuoation_Short_Close_Reason, 1, 1, 0, "", txtReasonTypeCode.Text, false, true);
           
                    txtReasonTypeCode.Text = My_DataRow["Code"].ToString();
                    txtReasonType.Text = My_DataRow["Description"].ToString();
                    hdfReasonTypeID.Value = My_DataRow["ID"].ToString();
                }
                rqfvReasonType.Enabled = true;
                lblReasonType.Font.Bold = true;
                txtReasonTypeCode.Enabled = true;
                imgbtnReasonType.Enabled = true;
            }
            else
            {
                txtReasonTypeCode.Text = "";
                txtReasonType.Text = "";
                hdfReasonTypeID.Value = "";

                rqfvReasonType.Enabled = false;
                lblReasonType.Font.Bold = false;
                txtReasonTypeCode.Enabled = false;
                imgbtnReasonType.Enabled = false;
            }
        }

        #region Search_ItemDetail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ItemDetail_Information(int varRFQID, int varReferenceID, short varRefDocSoftwareSubComponentID, int varRefDocID, int varRequestReferenceID, bool varFromPageLoad, bool varFromGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequestForQuotation_ItemDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromGetDetail == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TRequestForQuotation_Search_ItemDetail_Information(
                        BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, 0, objLogin_Information.LoginReferenceID,
                        varRFQID, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value),
                        varRefDocSoftwareSubComponentID,
                        Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                        txtRefDocNumberFrom.Text.Trim(), txtRefDocNumberTo.Text.Trim(),
                        Convert.ToDateTime(txtRefDocDateFrom.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRefDocDateFrom.Text))),
                        Convert.ToDateTime(txtRefDocDateTo.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,false, txtRefDocDateTo.Text))),
                        Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value)
                        );

                    (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    ViewState["MM_TRequestForQuotation_ItemDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    CheckForRepeatedConstituent();
                    grdItemInformation.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TRequestForQuotation_Search_ItemDetail_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, 0, varReferenceID, varRFQID, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), 0, 0, "", "", objLogin_Information.NullDate, objLogin_Information.NullDate, 0);

                    ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TRequestForQuotation_ItemDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region CheckForRepeatedItemsContstituent
        private void CheckForRepeatedConstituent()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = i + 1; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdItemInformation_ColIndex_RefDocDetailID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RefDocDetailID].ToString())
                            {
                                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdItemInformation_ColIndex_RefDocReferenceID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RefDocReferenceID].ToString())
                                {
                                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID].ToString())
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                                    }
                                }
                            }
                        }
                    }
                    ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
                    DataSet SQL_MyDataSet_Detail_Information_updated = new DataSet();
                    SQL_MyDataSet_Detail_Information_updated = (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                        {
                            (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0].Rows[i].Delete();
                        }
                    }
                    (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).AcceptChanges();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        #endregion

        #region Set_ItemGrid_Value_From_DataSet//Grid New Code

        private void Set_ItemGrid_Value_From_DataSet(int varRFQID, int varReferenceID, short RefDocSoftwareSubComponentID, int RefDocID, int RequestReferenceID, bool varFromPageLoad, bool varFromGetDetail)
        {
            try
            {
                if (Search_ItemDetail_Information(varRFQID, varReferenceID, RefDocSoftwareSubComponentID, RefDocID, RequestReferenceID, varFromPageLoad, varFromGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_TRequestForQuotation_ItemDetail"];
                    grdItemInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Grid grdItemInformation

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);

                    for (int j = 0; j < (grdItemInformation.Items[i][pconst_grdItemInformation_NeedDate].Controls.Count); j++)
                    {
                        if ((grdItemInformation.Items[i][pconst_grdItemInformation_NeedDate].Controls[j] is TextBox))
                        {
                            if ((grdItemInformation.Items[i][pconst_grdItemInformation_NeedDate].Controls[j] as TextBox).Text != "")
                            {
                                (grdItemInformation.Items[i][pconst_grdItemInformation_NeedDate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_NeedDate].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedQuantity, pconst_grdItemInformation_MaxRate, pconst_grdItemInformation_NetAmount, pconst_grdItemInformation_TransactionDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_TRequestForQuotation_ItemDetail"];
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

                //BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_MaxRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                //BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdItemInformation_NetAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_MaxRate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_NetAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));

                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count).ToString();

                //if ((item[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdItemInformation_TransactionDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}


              //  BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdItemInformation, pconst_grdItemInformation_NeedDate, pconst_grdItemInformation_RequiredDate_TextBoxID, pconst_grdItemInformation_RequiredDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_RequestedQuantity, pconst_grdItemInformation_MaxRate, pconst_grdItemInformation_NetAmount, pconst_grdItemInformation_TransactionDate, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

                if ((item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular).ToString();
                }
                SetItemNatureControls(item, Convert.ToByte((item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue));
                setLoginCompanyOUDetails(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value), e);

                if (Convert.ToInt16((item[pconst_grdItemInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_RefDocSoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    (item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;

                    if ((Convert.ToByte((item[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue)) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                    {
                        (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    }
                    else
                    {
                        (item[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdItemInformation_ItemDescription1].Controls[0] as TextBox).ReadOnly = true;
                    }
                    (item[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).ReadOnly = true;
                }
            }

            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        private void SetItemNatureControls(GridEditableItem varGridEditableItem, byte varItemNatureID)
        {
            if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else if (varItemNatureID == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_ItemComp;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox));
            }
        }

        private void setLoginCompanyOUDetails(byte varPOLevel, GridItemEventArgs e)
        {
            GridEditableItem item = (GridEditableItem)e.Item;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level) || varPOLevel == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level))
            {
                (item[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text = (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)) == 0 ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (objLogin_Information.LoginCompanyID).ToString();
                (item[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode == null ? "" : (objLogin_Information.LoginCompanyCode).ToString();
                (item[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany == null ? "" : (objLogin_Information.LoginCompany).ToString();
                (item[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text = hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value;
                (item[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnitCode == null ? "" : (objLogin_Information.LoginOrganizationUnitCode).ToString();
                (item[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnit == null ? "" : (objLogin_Information.LoginOrganizationUnit).ToString();
            }
        }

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
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingOrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingWareHouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingCompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingOrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ReceivingWareHouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbItemNature_SelectedIndexChanged);

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationAmount(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_MaxRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_NetAmount].Controls[0] as RadNumericTextBox), null);
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAmount(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_MaxRate].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_NetAmount].Controls[0] as TextBox));
              

            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";

            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && e.CommandName == RadGrid.InitInsertCommandName)
            {
                ajxmngr.Alert("Can not add item when Ref. doc. type is selected");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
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
                    if (Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value) == 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                        e.Canceled = true;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemIDComp)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UOMID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOM, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UOMCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemComp)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemDescription1, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemComp, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ItemTypeID)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ItemTypeID, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_RequestedQuantity)
                {
                    ajxmngr.Alert((ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_RequestedQuantity, false);
                }
            }

            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequestForQuotation_ItemDetail"];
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
                        Display_Message_For_Compulsary_Column_ItemGrid(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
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
                                DataSet_Row[pconst_grdItemInformation_RFQDetailID] = 0;
                                // DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_ItemGrid(DataSet_Row, e) == true)
                                {
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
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
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TRequestForQuotation_ItemDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    ViewState["MM_TRequestForQuotation_ItemDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdItemInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            decimal varTotalNetAmount = 0;
            if ((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdItemInformation_Delete]) == false)
                    {
                        varTotalNetAmount = varTotalNetAmount + Convert.ToDecimal(row[pconst_grdItemInformation_NetAmount]);
                    }
                }
            }
            e.Result = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,varTotalNetAmount.ToString());
        }

        #endregion

        #region Check For Change
        private bool Check_For_Change_ItemGrid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
                (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ItemID]) != Convert.ToInt32((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]))
                || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)]) != Convert.ToDecimal((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RequestedQuantity.Remove(pconst_grdItemInformation_RequestedQuantity.Length - 1)]))
                || Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)]) != Convert.ToInt32((ViewState["MM_TRequestForQuotation_ItemDetail"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotationItemInfoDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UOMID.Remove(pconst_grdItemInformation_UOMID.Length - 1)])
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool Check_For_Change_SupplierGrid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
                (Convert.ToInt32(DataSet_Row[pconst_grdSuppliersInformation_SupplierID]) != Convert.ToInt32((ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex][pconst_grdSuppliersInformation_SupplierID]))
                || (Convert.ToString(DataSet_Row[pconst_grdSuppliersInformation_SupplierName]) != Convert.ToString((ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex][pconst_grdSuppliersInformation_SupplierName]))
                || Convert.ToInt32(DataSet_Row[pconst_grdSuppliersInformation_PayTermID]) != Convert.ToInt32((ViewState["MM_TRequestForQuotation_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_trequestforquotationSuppliersInfodetail].Rows[e.Item.ItemIndex][pconst_grdSuppliersInformation_PayTermID])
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


        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["NumberingSystemID"] = cmbNumberingSystem.SelectedValue;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystemDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
            }

        }
        #endregion

        #region btnrdwinclose // btnSearchComponent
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

                        if (Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation), (ViewState["MM_TRequestForQuotation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtRFQNo.Text = ViewState["RFQNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["RFQNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["RFQNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["RFQNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["RFQNo"];
                                }
                            }
                            ViewState["RFQNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchasingOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchasingOrganizationID);
                                            varControlArrayList.Add(txtPurchasingOrganizationCode);
                                            varControlArrayList.Add(txtPurchasingOrganization);
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(hdfOUID);
                                            varControlArrayList.Add(hdfPurchasingOrganizationLevelID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfPurchasingOrganizationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, Convert.ToInt32(hdfPurchasingOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationID.Value), true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    ViewState["NumberingSystemID"] = cmbNumberingSystem.SelectedValue;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystemDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                                }
                                                setGridColumnsAsPerThePOLevel(Convert.ToByte(hdfPurchasingOrganizationLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganizationLevelID.Value));
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingSystemDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganizationCode);
                                            }
                                            Set_Focus_To_Next_Control(txtPurchasingOrganizationCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReasonTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonTypeID);
                                            varControlArrayList.Add(txtReasonTypeCode);
                                            varControlArrayList.Add(txtReasonType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                           
                                          //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfReasonTypeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonTypeCode);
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
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingOrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).ReadOnly = false;
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).ReadOnly = true;
                                                        //  BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (txtItemCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ClassManagementID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                        //{
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                        //}
                                                        //else
                                                        //{
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                        //}
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSuppliersInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSuppliersInformation_SupplierCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Supplier].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierIDComp].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        //RadComboBox cmbClassManagement = ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox);
                                                        // ImageButton imgbtnClassDetail = (ImageButton)(e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassDetail].FindControl("imgbtnClassDetail");

                                                        if (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            ViewState["Regular"] = true;
                                                            ViewState["Set_Edit_Delete_Column_Supplier"] = true;
                                                            ViewState["SupplierID"] = ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox).Text;
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox), BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, Convert.ToInt32(ViewState["SupplierID"]), 0, false, false, false, true);

                                                            DataRow My_DataRow;
                                                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Purchasing_Info, "", false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSuppliersInformation_SupplierCode.ToString()), out My_DataRow, Convert.ToInt32(ViewState["SupplierID"]), Convert.ToInt32(hdfPurchasingOrganizationID.Value), Convert.ToDateTime(txtRFQDate.Text), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                                                            ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PayTermID"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox).Text = My_DataRow["ParentPayTermCode"].ToString();
                                                            ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox).Text = My_DataRow["ParentPayTerm"].ToString();


                                                        }

                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox));
                                                        }

                                                    }
                                                }
                                                Session["grdSuppliersInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSuppliersInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSuppliersInformation_PayTermCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                               
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox)));
                                                    }
                                                }
                                                Session["grdSuppliersInformation_Row"] = null;
                                            }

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
                                                    //BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, (e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdItemInformation_RequestedQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        //if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_DecimalAllowed].Controls[0] as CheckBox).Checked == true)
                                                        //{
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                                                        //}
                                                        //else
                                                        //{
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                                                        //}
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_RequestedQuantity].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRFQNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtRFQNo);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtRFQNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRFQNo);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumberFrom.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocFromID);
                                            varControlArrayList.Add(hdfRefDocFromRefID);
                                            varControlArrayList.Add(txtRefDocNumberFrom);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtRefDocNumberFrom.Text != "")
                                            {

                                                ViewState["RefDocFromID"] = hdfRefDocFromID.Value;
                                                ViewState["RefDocFromRefID"] = hdfRefDocFromRefID.Value;
                                                ViewState["RefDocFromumentNo"] = txtRefDocNumberFrom.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberFrom);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtRefDocNumberTo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocToID);
                                            varControlArrayList.Add(hdfRefDocToRefID);
                                            varControlArrayList.Add(txtRefDocNumberTo);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtRefDocNumberTo.Text != "")
                                            {

                                                ViewState["RefDocToID"] = hdfRefDocToID.Value;
                                                ViewState["RefDocToRefID"] = hdfRefDocToRefID.Value;
                                                ViewState["RefDocToumentNo"] = txtRefDocNumberTo.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDateFrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumberTo);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSuppliersInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSuppliersInformation_BranchCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_ClassManagementID].FindControl("cmbClassManagement") as RadComboBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox)));
                                                    }
                                                }
                                                Session["grdSuppliersInformation_Row"] = null;
                                            }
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
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingCompanyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox));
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
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ReceivingWareHouseCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                                        ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdItemInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;


                            }
                        }
                        break;

                    }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["ImageButtonClicked"] = true;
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_SupplierCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Supplier].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_BranchCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_Branch].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSuppliersInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPayTerm_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTermCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPayTerm_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSuppliersInformation_PayTerm].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox), e);
                    }
                }

            }
        }
        #endregion

        #region ImgageButton Click // Component Search
        protected void imgbtnReasonType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnRFQNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRFQNo_TextChanged(sender, e);
        }
        protected void imgbtnPurchasingOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingOrganizationCode_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNumberFrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumberFrom_TextChanged(sender, e);
        }

        protected void imgbtnRefDocNumberTo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumberTo_TextChanged(sender, e);
        }
        protected void imgbtnItemCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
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
                    txtRFQDate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,Convert.ToDateTime((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Transactiondate"]).ToShortDateString())
                    || txtReferenceEntryNumber.Text != Convert.ToString((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ReferenceEntryNumber"])
                    || txtRFQCloseDate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,Convert.ToDateTime((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RFQCloseDate"]).ToShortDateString())
                    || hdfPurchasingOrganizationID.Value != Convert.ToString((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["PurchasingOrganizationID"])
                    || cmbCurrency.SelectedValue != Convert.ToString((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CurrencyID"])
                    || txtRequestTrackingNo.Text != Convert.ToString((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["RequestTrackingNumber"])
                    || txtEntryDate.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,Convert.ToDateTime((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["EntryDate"]).ToShortDateString())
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

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varRFQID = 0;
            int varRFQReferenceID = 0;
            int varError_Number = 0;
            string varRFQNo = "";
            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    ViewState["AutomaticNumberingSystem"] = false;
                    varError_Number = Insert_Record(true, varFromAuthorized, out varRFQNo, out varRFQID, out varRFQReferenceID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["RFQID"] = varRFQID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                            Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                            cmbAmendmentno.SelectedValue = ViewState["RecordWise_Max_AmendmentNo"].ToString();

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
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());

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
            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region cmbAmendmentNo_SelectedIndexChanged

        protected void cmbAmendmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendmentno.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                Set_Control_Value_From_DataSet((ViewState["MM_TRequestForQuotation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SqlDataAdapter Sql_MyDataSet_Amendment = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SqlDataAdapter SQL_MyDataAdapter_Amendmentno = new SqlDataAdapter();
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_TRequestForQuotation_Search(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation,
                                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                                    0, 0, 0, 0, txtRFQNo.Text.Trim(),
                                    Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), true, objLogin_Information.NullDate, "", objLogin_Information.NullDate,
                                    "", objLogin_Information.NullDate, 0, 0, 0,
                                    "", out SQL_MyDataAdapter_Amendmentno, out Sql_MyDataSet);//

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        ///Set_New_Operation_Button();
                        Set_Operation_Button();
                        Set_Navigate_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TRequestForQuotation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                    Sql_MyDataSet_Amendment = null;
                }
            }
        }

        #endregion

        #endregion

        protected void dsItemType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), pconst_grdItemInformation_ReceivingCompanyCode.ToString(), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingCompany].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";

        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), pconst_grdItemInformation_ReceivingOrganizationUnitCode.ToString(), out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), (sender as TextBox).Text.ToString(), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).ReadOnly = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).ReadOnly = true;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtWareHouse_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), pconst_grdItemInformation_ReceivingWareHouseCode.ToString(), out My_DataRow, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_ReceivingCompanyID].Controls[0] as RadNumericTextBox).Text), 0, (sender as TextBox).Text.ToString(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.Three);

            (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseID].Controls[0] as RadNumericTextBox).Text == "")
            {
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ReceivingWareHouse].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ReceivingOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["ImageButtonClicked"] = false;
        }

        protected void cmbItemNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "" && (sender as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                {
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemIDComp;
                    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemComp].Controls[0] as TextBox));
                }
            }
            else
            {
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemID].UniqueName = pconst_grdItemInformation_ItemID;
                grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName = pconst_grdItemInformation_Item;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemTypeID].Controls[0] as RadComboBox));
            }
        }
        //>>

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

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

        protected void calRFQDate_SelectionChanged(object sender, EventArgs e)
        {
            pceRFQDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRFQDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtRFQDate);
            
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }
        
        protected void calRFQCloseDate_SelectionChanged(object sender, EventArgs e)
        {
            pceRFQCloseDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRFQCloseDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtRFQCloseDate);
            
        }
        protected void calRefDocDateFrom_SelectionChanged(object sender, EventArgs e)
        {
            pceRefDocDateFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRefDocDateFrom.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtRefDocDateFrom);
        }
        protected void calRefDocDateTo_SelectionChanged(object sender, EventArgs e)
        {
            pceRefDocDateTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calRefDocDateTo.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtRefDocDateTo);
        }

     
        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtRFQDate.ID)
            {
                calRFQDate.VisibleDate = varDate;
                calRFQDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtRFQCloseDate.ID)
            {
                calRFQCloseDate.VisibleDate = varDate;
                calRFQCloseDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtRefDocDateFrom.ID)
            {
                calRefDocDateFrom.VisibleDate = varDate;
                calRefDocDateFrom.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtRefDocDateTo.ID)
            {
                calRefDocDateTo.VisibleDate = varDate;
                calRefDocDateTo.SelectedDate = varDate;
            }
        }
    }
}

